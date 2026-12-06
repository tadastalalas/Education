using System;
using System.Collections.Generic;
using Education.Core;
using Education.Diagnostics;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace Education.Behaviors;

// EDU-FEATURE: Book vendors travel between towns, move around town during the day and restock weekly | gate: always
public partial class EducationBehaviour : CampaignBehaviorBase
{
    // vendor ids returned by GetVendorID
    private const int VendorIdEadric = 1;
    private const int VendorIdIngeborg = 2;
    private const int VendorIdAhsan = 3;

    // town locations the vendors move between during the day
    private const string VendorLocationTavern = "tavern";
    private const string VendorLocationCenter = "center";
    private const string VendorLocationLordsHall = "lordshall";

    // spawn tags (random animations, kind of)
    private const string VendorSpawnTagCommon = "npc_common";
    private const string VendorSpawnTagNotable = "sp_notable";
    private static readonly string[] VendorSpawnTags = new string[] { VendorSpawnTagCommon, VendorSpawnTagNotable };

    // clothing color when the vendor has no faction
    private const uint VendorFallbackClothingColor = 4291609515U;

    // populate vendorList
    private void InitVendors()
    {
        if (_vendorList == null) _vendorList = new List<Hero> { };

        // find vendors by template id to allow name translations
        // FindAll includes dead heroes; skip dead vendors so CreateVendors makes new ones
        foreach (Hero hero in Hero.FindAll((Hero x) => x.Occupation == Occupation.Special && !x.IsDead))
        {
            if (hero.CharacterObject != null && hero.CharacterObject.OriginalCharacter != null && hero.CharacterObject.OriginalCharacter.StringId.Contains(GameIds.BookVendorIdPart))
            {
                _vendorList.Add(hero);
            }
        }

        if (_vendorList.Count < EducationBalance.BookVendorCount)
        {
            CreateVendors();
        }
    }

    private void CreateVendors()
    {
        if (_vendorList == null) _vendorList = new List<Hero> { };

        CharacterObject vendor1CharacterObject = TaleWorlds.ObjectSystem.MBObjectManager.Instance.GetObject<CharacterObject>(GameIds.BookVendor1);
        CharacterObject vendor2CharacterObject = TaleWorlds.ObjectSystem.MBObjectManager.Instance.GetObject<CharacterObject>(GameIds.BookVendor2);
        CharacterObject vendor3CharacterObject = TaleWorlds.ObjectSystem.MBObjectManager.Instance.GetObject<CharacterObject>(GameIds.BookVendor3);

        if (vendor1CharacterObject == null || vendor2CharacterObject == null || vendor3CharacterObject == null)
        {
            EducationMessages.ShowRed(Texts.Ids.EducationCantCreateBook);
            return;
        }
        
        EnsureVendorCultureLoaded(vendor1CharacterObject);
        EnsureVendorCultureLoaded(vendor2CharacterObject);
        EnsureVendorCultureLoaded(vendor3CharacterObject);

        bool vendor1OK = false;
        bool vendor2OK = false;
        bool vendor3OK = false;

        for (int i = 0; i < _vendorList.Count; i++)
        {
            Hero vendor = _vendorList[i];
            if (vendor.CharacterObject.OriginalCharacter.StringId == GameIds.BookVendor1) vendor1OK = true;
            if (vendor.CharacterObject.OriginalCharacter.StringId == GameIds.BookVendor2) vendor2OK = true;
            if (vendor.CharacterObject.OriginalCharacter.StringId == GameIds.BookVendor3) vendor3OK = true;
        }

        TextObject vendorTO = new(Texts.Ids.TheBookVendor);

        if (!vendor1OK)
        {
            Hero vendor = HeroCreator.CreateSpecialHero(vendor1CharacterObject, null, null, null, EducationBalance.EadricAge);
            TextObject VendorFirstName = new(Texts.Ids.Eadric, null);
            TextObject VendorFullName = new(VendorFirstName.ToString() + vendorTO.ToString());
            vendor.SetName(VendorFullName, VendorFirstName);
            _vendorList.Add(vendor);
        }

        if (!vendor2OK)
        {
            Hero vendor = HeroCreator.CreateSpecialHero(vendor2CharacterObject, null, null, null, EducationBalance.IngeborgAge);
            TextObject VendorFirstName = new(Texts.Ids.Ingeborg, null);
            TextObject VendorFullName = new(VendorFirstName.ToString() + vendorTO.ToString());
            vendor.SetName(VendorFullName, VendorFirstName);
            _vendorList.Add(vendor);
        }

        if (!vendor3OK)
        {
            Hero vendor = HeroCreator.CreateSpecialHero(vendor3CharacterObject, null, null, null, EducationBalance.AhsanAge);
            TextObject VendorFirstName = new(Texts.Ids.Ahsan, null);
            TextObject VendorFullName = new(VendorFirstName.ToString() + vendorTO.ToString());
            vendor.SetName(VendorFullName, VendorFirstName);
            _vendorList.Add(vendor);
        }

        // TODO: barber does not show in the top tab, check top bar template and find out based on which property NPC is shown or not

        // TODO: hide from Encyclopedia ('CharacterObject.HiddenInEncylopedia' is read only)

        for (int i = 0; i < _vendorList.Count; i++)
        {
            Hero vendor = _vendorList[i];
            if (vendor.IsNotSpawned)
            {
                Settlement? randomSettlement = EducationHelpers.GetRandomTown();
                if (randomSettlement != null)
                {
                    vendor.SetNewOccupation(Occupation.Special);
                    vendor.ChangeHeroGold(EducationBalance.BookVendorStartingGold);
                    HeroHelper.SpawnHeroForTheFirstTime(vendor, randomSettlement);
                }
            }
            SetVendorSkills(vendor);
        }
        GiveBooksToVendors();
    }
    
    // Overhauls can drop the vanilla culture a vendor template uses (Dell'arte Della Guerra has no sturgia);
    // the game then keeps an empty placeholder culture without name lists and hero creation crashes.
    private static void EnsureVendorCultureLoaded(CharacterObject template)
    {
        CultureObject? culture = template.Culture;
        if (culture != null && culture.MaleNameList != null && culture.FemaleNameList != null) return;

        MBReadOnlyList<CultureObject> cultures = MBObjectManager.Instance.GetObjectTypeList<CultureObject>();
        for (int i = 0; i < cultures.Count; i++)
        {
            CultureObject candidate = cultures[i];
            if (!candidate.IsMainCulture || candidate.MaleNameList == null || candidate.FemaleNameList == null) continue;

            EduLog.Warn("Vendor " + template.StringId + ": culture " + (culture?.StringId ?? "-") + " not loaded, using " + candidate.StringId);
            ((BasicCharacterObject)template).Culture = candidate;
            return;
        }
    }

    // changing vendor location inside the city based on time of the day
    private void RelocateVendorInTownLocation()
    {

        if (Campaign.Current.GameMode != CampaignGameMode.Campaign || MobileParty.MainParty.CurrentSettlement == null || LocationComplex.Current == null || _vendorList == null) return;
        Settlement settlement = MobileParty.MainParty.CurrentSettlement;
        if (!settlement.IsTown) return;     // currently only towns

        // different location in town based on hour
        int hour = (int)CampaignTime.Now.CurrentHourInDay;
        string locationName;
        if (hour > EducationBalance.BookVendorTavernFromHour) locationName = VendorLocationTavern;
        else if (hour > EducationBalance.BookVendorCenterFromHour) locationName = VendorLocationCenter;
        else locationName = VendorLocationLordsHall;

        // random animations, kind of
        Random rand = new();
        string spawnTag = VendorSpawnTags[rand.Next(VendorSpawnTags.Length)];

        for (int i = 0; i < _vendorList.Count; i++)
        {
            Hero vendor = _vendorList[i];

            // update encyclopedia only if we met
            if (vendor.EncyclopediaText == null && vendor.HasMet)
            {
                SetVendorBackStory(vendor);
            }

            if (vendor.CurrentSettlement == settlement)
            {

                if (vendor.IsDead)
                {
                    // handling special case when vendor is dead but somehow still in the settlement -> resurrect
                    // when vendor truly dies, CurrentSettlement is null and he is gone
                    // bringing a vendor back runs the game's stat development, which crashes if HeroDeveloper is missing
                    if (vendor.HeroDeveloper != null) vendor.ChangeState(Hero.CharacterStates.Active);
                }
                else
                {
                    MoveVendorToLocation(vendor, locationName, spawnTag);
                }

            }
        }

    }

    // moves vendor to another location inside the same settlement (when player is in this settlement)
    private void MoveVendorToLocation(Hero vendor, string locationName, string spawnTag = VendorSpawnTagNotable)
    {
        if (LocationComplex.Current == null || LocationComplex.Current.GetLocationWithId(locationName) == null) return;

        IFaction mapFaction3 = vendor.MapFaction;
        uint color3 = (mapFaction3 != null) ? mapFaction3.Color : VendorFallbackClothingColor;
        IFaction mapFaction4 = vendor.MapFaction;
        uint color4 = (mapFaction4 != null) ? mapFaction4.Color : VendorFallbackClothingColor;

        Monster baseMonsterFromRace = TaleWorlds.Core.FaceGen.GetBaseMonsterFromRace(vendor.CharacterObject.Race);
        AgentData agentData = new AgentData(new PartyAgentOrigin(PartyBase.MainParty, vendor.CharacterObject, -1, default(UniqueTroopDescriptor), false)).Monster(baseMonsterFromRace).NoHorses(true).ClothingColor1(color3).ClothingColor2(color4);
        LocationCharacter locationCharacter = new(agentData, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddCompanionBehaviors), spawnTag, false,
                LocationCharacter.CharacterRelations.Friendly, null, true, false, null, false, true, true);

        Location location = LocationComplex.Current.GetLocationWithId(locationName);

        if (location == null) return;

        // remove the vendor's previous spot first, otherwise every menu open adds another copy
        Location? oldLocation = LocationComplex.Current.GetLocationOfCharacter(vendor);
        oldLocation?.RemoveCharacter(vendor);

        location.AddCharacter(locationCharacter);

    }

    private void RelocateVendorsToOtherTowns()
    {
        if (_vendorList == null || _vendorList.Count == 0) return;

        Random rand = new();

        for (int i = 0; i < _vendorList.Count; i++)
        {
            Hero vendor = _vendorList[i];
            if (vendor.CurrentSettlement != null)
            {
                // Teleporting a dead/disabled hero turns it back to active, and the game's OnHeroActivated handler crashes on it
                if (!vendor.IsActive) continue;
                List<Settlement> closestSettlements = EducationHelpers.GetClosestTownsFromSettlement(vendor.CurrentSettlement, EducationBalance.BookVendorRelocateNearestTowns);
                if (closestSettlements.Count > 0)
                {
                    int rndTown = rand.Next(closestSettlements.Count);
                    TeleportHeroAction.ApplyImmediateTeleportToSettlement(vendor, closestSettlements[rndTown]);
                }
            }
            else
            {
                // somehow vendor.CurrentSettlement == null
                if (!vendor.IsActive) continue;
                Settlement? rndTown = EducationHelpers.GetRandomTown();
                if (rndTown != null)
                {
                    TeleportHeroAction.ApplyImmediateTeleportToSettlement(vendor, rndTown);
                }
            }
        }
    }

    // returns true if a dead vendor was replaced (CreateVendors also restocks every vendor)
    private bool ReplaceDeadVendors()
    {
        if (_vendorList == null || _vendorList.RemoveAll(v => v.IsDead) == 0) return false;
        CreateVendors();
        return true;
    }

    // vendors never die of old age (Hero.CanDie asks this event; other causes still apply)
    private void CanVendorDie(Hero hero, KillCharacterAction.KillCharacterActionDetail causeOfDeath, ref bool result)
    {
        if (causeOfDeath == KillCharacterAction.KillCharacterActionDetail.DiedOfOldAge && _vendorList != null && _vendorList.Contains(hero)) result = false;
    }

    private int GetVendorID(CharacterObject co)
    {
        if (co.OriginalCharacter.StringId == GameIds.BookVendor2) return VendorIdIngeborg;
        if (co.OriginalCharacter.StringId == GameIds.BookVendor3) return VendorIdAhsan;
        return VendorIdEadric;
    }

    private void SetVendorBackStory(Hero vendor)
    {
        int vendorID = GetVendorID(vendor.CharacterObject);

        switch (vendorID)
        {
            case VendorIdEadric:
                vendor.EncyclopediaText = new TextObject(Texts.Ids.EadricIsAMiddle);
                break;
            case VendorIdIngeborg:
                vendor.EncyclopediaText = new TextObject(Texts.Ids.IngeborgIsAYoung);
                break;
            case VendorIdAhsan:
                vendor.EncyclopediaText = new TextObject(Texts.Ids.AhsanAnOldMan);
                break;
        }
    }

    private void SetVendorSkills(Hero vendor)
    {
        int vendorID = GetVendorID(vendor.CharacterObject);

        switch (vendorID)
        {
            case VendorIdEadric:
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Throwing, EducationBalance.EadricSkillThrowing);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Crossbow, EducationBalance.EadricSkillCrossbow);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Athletics, EducationBalance.EadricSkillAthletics);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Roguery, EducationBalance.EadricSkillRoguery);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Trade, EducationBalance.EadricSkillTrade);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Engineering, EducationBalance.EadricSkillEngineering);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Charm, EducationBalance.EadricSkillCharm);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Steward, EducationBalance.EadricSkillSteward);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Leadership, EducationBalance.EadricSkillLeadership);
                break;
            case VendorIdIngeborg:
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.TwoHanded, EducationBalance.IngeborgSkillTwoHanded);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Athletics, EducationBalance.IngeborgSkillAthletics);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Scouting, EducationBalance.IngeborgSkillScouting);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Charm, EducationBalance.IngeborgSkillCharm);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Trade, EducationBalance.IngeborgSkillTrade);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Medicine, EducationBalance.IngeborgSkillMedicine);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Steward, EducationBalance.IngeborgSkillSteward);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Leadership, EducationBalance.IngeborgSkillLeadership);
                break;
            case VendorIdAhsan:
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.OneHanded, EducationBalance.AhsanSkillOneHanded);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Athletics, EducationBalance.AhsanSkillAthletics);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Riding, EducationBalance.AhsanSkillRiding);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Tactics, EducationBalance.AhsanSkillTactics);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Trade, EducationBalance.AhsanSkillTrade);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Leadership, EducationBalance.AhsanSkillLeadership);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Charm, EducationBalance.AhsanSkillCharm);
                vendor.HeroDeveloper.SetInitialSkillLevel(DefaultSkills.Steward, EducationBalance.AhsanSkillSteward);
                break;
        }
    }

    // relation change is computed when the greeting is chosen and applied only when it is actually said,
    // because the condition can be evaluated more than once per conversation
    private int GetVendorMeetingRelationChange(Hero vendor)
    {

        // Eadric   small bonus once per week on meeting
        // Ingeborg big bonus once per week on meeting
        // Ahsan    loses relation on each meeting :D

        Random rand = new();

        int vendorID = GetVendorID(vendor.CharacterObject);
        CampaignTime lastMeetingTimeWithPlayer = vendor.LastMeetingTimeWithPlayer;

        if (vendorID == VendorIdEadric && lastMeetingTimeWithPlayer.ElapsedDaysUntilNow > EducationBalance.BookVendorRelationCooldownDays)
        {
            return EducationBalance.EadricMeetingRelationMin + rand.Next(EducationBalance.EadricMeetingRelationSpread);
        }
        else if (vendorID == VendorIdIngeborg && lastMeetingTimeWithPlayer.ElapsedDaysUntilNow > EducationBalance.BookVendorRelationCooldownDays)
        {
            return EducationBalance.IngeborgMeetingRelationMin + rand.Next(EducationBalance.IngeborgMeetingRelationSpread);
        }
        else if (vendorID == VendorIdAhsan)
        {
            return EducationBalance.AhsanMeetingRelation;
        }
        return 0;
    }

    private void ApplyPendingVendorRelationChange()
    {
        if (_pendingRelationVendor != null && _pendingRelationChange != 0)
        {
            ChangeRelationAction.ApplyRelationChangeBetweenHeroes(Hero.MainHero, _pendingRelationVendor, _pendingRelationChange, false);
        }
        _pendingRelationVendor = null;
        _pendingRelationChange = 0;
    }

    private void ShowVendorLocations()
    {

        if (_vendorList == null || !ModSettings.LoggingEnabled) return;

        for (int i = 0; i < _vendorList.Count; i++)
        {
            Hero vendor = _vendorList[i];
            EduLog.Debug(vendor.FirstName.ToString() + " in " + (vendor.CurrentSettlement?.Name?.ToString() ?? "-"));
        }
    }

    public bool IsAnyVendorInTown(Settlement settlement)
    {
        if (settlement == null) return false;
        if (!settlement.IsTown) return false;   // vendors only in towns
        if (_vendorList == null) return false;
        if (_vendorList.Count == 0) return false;

        for (int i = 0; i < _vendorList.Count; i++)
        {
            if (_vendorList[i].CurrentSettlement == settlement) return true;
        }
        return false;
    }

}
