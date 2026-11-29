using System;
using System.Collections.Generic;
using System.Linq;
using Education.Core;
using Education.Diagnostics;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace Education.Behaviors;

// EDU-FEATURE: Scholars wander between settlements and train your party in a skill for gold per hour | gate: always
public partial class EducationBehaviour : CampaignBehaviorBase
{
    private const string ScholarImagePrefix = "education_scholar";
    private const string ScholarImageFallback = ScholarImagePrefix + "0";
    private const string ScholarLocationSeparator = ", ";
    private const int ScholarDebugPrintCount = 10;

    private void InitScholars()
    {
        List<Settlement> settlements = Settlement.FindAll((Settlement s) => s.IsTown || s.IsCastle || s.IsVillage).ToList<Settlement>();

        Random rand = new();
        for (int i=0; i < _totalScholars; i++)
        {
            if (_scholarSettlements[i] == null)
            {
                _scholarSettlements[i] = settlements[rand.Next(settlements.Count)];
            }
        }
    }

    private void MoveScholars()
    {
        Random rand = new();

        int moving = _totalScholars / EducationBalance.ScholarDailyMoveDivisor; // move a part of the scholars every day randomly

        for (int i=0; i < moving; i++)
        {

            int si = rand.Next(_totalScholars);

            Settlement s = _scholarSettlements[si];
            if (s == null) continue;

            Settlement ps = s;  // old settlement for debug

            // any settlement, not the closest ones: moving to close ones gathers all scholars in Battania (very close villages)
            Settlement newSettlement = SettlementHelper.FindRandomSettlement((Settlement x) => x.IsTown || x.IsVillage || x.IsCastle);
            if (newSettlement == null) continue;
            _scholarSettlements[si] = newSettlement;

            if (ModSettings.LoggingEnabled) EduLog.Debug("Scholar ["+si.ToString()+"] " + ps.Name.ToString() + "->" + _scholarSettlements[si].Name.ToString());
        }
    }

    public int GetScholarIndexbySettlement(Settlement settlement)
    {
        for ( int i = 0; i < _totalScholars; i++)
        {
            if (_scholarSettlements[i] == settlement) return i;
        }

        return -1;
    }

    private int GetScholarPrice(int scholarIndex)
    {
        int priceInd = scholarIndex % EducationBalance.ScholarLevelCount;
        switch (priceInd) {
            case 0: return EducationBalance.ScholarPriceNovice;
            case 1: return EducationBalance.ScholarPriceIntermediate;
            case 2: return EducationBalance.ScholarPriceAdvanced;
            case 3: return EducationBalance.ScholarPriceExpert;
        }
        return EducationBalance.ScholarPriceDefault;
    }

    private TextObject GetScholarLevel(int scholarIndex)
    {
        switch (scholarIndex % EducationBalance.ScholarLevelCount)
        {
            case 0: return new(Texts.Ids.Novice);
            case 1: return new(Texts.Ids.Intermediate);
            case 2: return new(Texts.Ids.Advanced);
            case 3: return new(Texts.Ids.Expert);
        }
        return new("UNDEFINED");
    }

    private string GetScholarImage(int scholarIndex)
    {
        if (scholarIndex < 0 || scholarIndex > _totalScholars - 1) return ScholarImageFallback;
        return ScholarImagePrefix + scholarIndex.ToString();
    }

    private SkillObject GetScholarSkill(int scholarIndex)
    {
        int skillInd = scholarIndex / EducationBalance.ScholarLevelCount;

        switch (skillInd)
        {
            case 0: return DefaultSkills.OneHanded;
            case 1: return DefaultSkills.TwoHanded;
            case 2: return DefaultSkills.Polearm;
            case 3: return DefaultSkills.Bow;
            case 4: return DefaultSkills.Crossbow;
            case 5: return DefaultSkills.Throwing;
            case 6: return DefaultSkills.Riding;
            case 7: return DefaultSkills.Athletics;
            case 8: return DefaultSkills.Crafting;
            case 9: return DefaultSkills.Scouting;
            case 10: return DefaultSkills.Tactics;
            case 11: return DefaultSkills.Roguery;
            case 12: return DefaultSkills.Charm;
            case 13: return DefaultSkills.Leadership;
            case 14: return DefaultSkills.Trade;
            case 15: return DefaultSkills.Steward;
            case 16: return DefaultSkills.Medicine;
            case 17: return DefaultSkills.Engineering;
        }
        return DefaultSkills.OneHanded;
    }

    private bool ScholarsNearby(Settlement currentSettlement)
    {

        if (currentSettlement == null) return false;

        List<Settlement> closestSettlements = EducationHelpers.GetClosestSettlementsFromSettlement(currentSettlement, EducationBalance.ScholarNearbySettlementsSearched);
        if (closestSettlements.Count == 0) return false;

        TextObject answer = new TextObject(Texts.Ids.TrySearchingIn);

        string locations = "";

        int foundScholars = 0;
        foreach (Settlement settlement in closestSettlements)
        {
            if (GetScholarIndexbySettlement(settlement) > -1)
            {
                locations = locations + settlement.EncyclopediaLinkWithName.ToString() + ScholarLocationSeparator;
                foundScholars++;
            }
        }

        if (foundScholars == 0) return false;

        // drop the trailing separator
        locations = locations.Remove(locations.Length - ScholarLocationSeparator.Length);

        if (foundScholars > 1)
        {
            // change last ',' to 'and'
            int lastIndex = locations.LastIndexOf(',');
            TextObject and = new TextObject(Texts.Ids.And);
            locations = locations.Substring(0, lastIndex) + " " + and.ToString() + locations.Substring(lastIndex + 1);
        }
        
        MBTextManager.SetTextVariable("SCHOLARS_NEARBY_LOCATIONS", answer.ToString() + locations, false);

        return true;
    }

    private void PrintScholars()
    {
        for (int i = 0; i < ScholarDebugPrintCount; i++)
        {
            EducationMessages.Show(_scholarSettlements[i].Name.ToString());
        }
    }

    private TextObject GetScholarName(int scholarIndex)
    {
        switch (scholarIndex)
        {
            case 0: return new(Texts.Ids.LadyPokesalot);
            case 1: return new(Texts.Ids.LadyBladeBelle);
            case 2: return new(Texts.Ids.FencingDevil);
            case 3: return new(Texts.Ids.Ironclad);
            case 4: return new(Texts.Ids.HoleyWatnic);
            case 5: return new(Texts.Ids.SimmonTheBrute);
            case 6: return new(Texts.Ids.Snakeface);
            case 7: return new(Texts.Ids.BlorgTheUsplit);
            case 8: return new(Texts.Ids.LadyThrustalot);
            case 9: return new(Texts.Ids.Speargertha);
            case 10: return new(Texts.Ids.IngvarTheImpaler);
            case 11: return new(Texts.Ids.GruumshTheGrim);
            case 12: return new(Texts.Ids.SirRobinOfThe);
            case 13: return new(Texts.Ids.RonaEagleEye);
            case 14: return new(Texts.Ids.DameArcheress);
            case 15: return new(Texts.Ids.MalikAlQaws);
            case 16: return new(Texts.Ids.PikTheDokson);
            case 17: return new(Texts.Ids.MalcolmTheFast);
            case 18: return new(Texts.Ids.EveTheHunter);
            case 19: return new(Texts.Ids.JohnWrongside);
            case 20: return new(Texts.Ids.MavikVogKacher);
            case 21: return new(Texts.Ids.BenzurTheLeftie);
            case 22: return new(Texts.Ids.RavensEye);
            case 23: return new(Texts.Ids.MasterLi);
            case 24: return new(Texts.Ids.LadyStirrupStruggler);
            case 25: return new(Texts.Ids.SirEdwardEquestrian);
            case 26: return new(Texts.Ids.LadyIsabellaOfThe);
            case 27: return new(Texts.Ids.BlackHorseman);
            case 28: return new(Texts.Ids.GoodwillGesturo);
            case 29: return new(Texts.Ids.LadySprintalot);
            case 30: return new(Texts.Ids.CountessFlexington);
            case 31: return new(Texts.Ids.EdTheRock);
            case 32: return new(Texts.Ids.JohnTheIronbender);
            case 33: return new(Texts.Ids.EdwardSmellstone);
            case 34: return new(Texts.Ids.HenryFurnaceheart);
            case 35: return new(Texts.Ids.NicholasAnvilborn);
            case 36: return new(Texts.Ids.LoraTheCurious);
            case 37: return new(Texts.Ids.TrackerZiggy);
            case 38: return new(Texts.Ids.StruckSwampman);
            case 39: return new(Texts.Ids.IxtamnetovTheGreenman);
            case 40: return new(Texts.Ids.VovaTheLoser);
            case 41: return new(Texts.Ids.VoralTheHorseface);
            case 42: return new(Texts.Ids.GerdaTeikitol);
            case 43: return new(Texts.Ids.GenBehindThePuddle);
            case 44: return new(Texts.Ids.KasapBloodhand);
            case 45: return new(Texts.Ids.NikoTheChildthief);
            case 46: return new(Texts.Ids.AlexTheLatrineGrabber);
            case 47: return new(Texts.Ids.UskiiTheLiberator);
            case 48: return new(Texts.Ids.LadyWinsome);
            case 49: return new(Texts.Ids.LadyGracealot);
            case 50: return new(Texts.Ids.DameCharmelle);
            case 51: return new(Texts.Ids.BaronessLovelyn);
            case 52: return new(Texts.Ids.SirBaaalot);
            case 53: return new(Texts.Ids.LordXi);
            case 54: return new(Texts.Ids.TitusValerius);
            case 55: return new(Texts.Ids.MasterGreenzee);
            case 56: return new(Texts.Ids.SimonTheShrewd);
            case 57: return new(Texts.Ids.MoisheTheCounter);
            case 58: return new(Texts.Ids.JacobTheJeweler);
            case 59: return new(Texts.Ids.MustafaTheGoldenPalm);
            case 60: return new(Texts.Ids.DondonSilenius);
            case 61: return new(Texts.Ids.PetroTheMule);
            case 62: return new(Texts.Ids.ReginaldDeCornhill);
            case 63: return new(Texts.Ids.UrsulaTheUnflappable);
            case 64: return new(Texts.Ids.VetTheBroomstick);
            case 65: return new(Texts.Ids.MadamTonicia);
            case 66: return new(Texts.Ids.BaronMercury);
            case 67: return new(Texts.Ids.ArchdukeParacelsusMagnificus);
            case 68: return new(Texts.Ids.HildaGeargrinder);
            case 69: return new(Texts.Ids.JasonTheBuilder);
            case 70: return new(Texts.Ids.ConstructorCedric);
            case 71: return new(Texts.Ids.ErikTheBoatmaker);
        }
        return new("UNDEFINED");
    }

}
