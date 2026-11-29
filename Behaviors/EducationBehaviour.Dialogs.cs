using System;
using System.Collections.Generic;
using System.Linq;
using Education.Core;
using Education.Diagnostics;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace Education.Behaviors;

// EDU-FEATURE: Tavern keepers sell book vendor and scholar locations; book vendors trade books; weaponsmiths sell weapon parts | gate: always
public partial class EducationBehaviour : CampaignBehaviorBase
{
    private const int TavernDialogPriority = 100;
    private const int BookVendorDialogPriority = 110;
    private const int WeaponPartsDialogPriority = 100;
    private const int WeaponPartsOkDialogPriority = 110;

    // vanilla dialog tokens
    private const string StartToken = "start";
    private const string EndToken = "end";
    private const string TavernkeeperTalkToken = "tavernkeeper_talk";
    private const string TavernkeeperPretalkToken = "tavernkeeper_pretalk";
    private const string WeaponsmithTalkPlayerToken = "weaponsmith_talk_player";

    // tavern keeper - vendors
    private const string TavernkeeperBookToken = "tavernkeeper_book";
    private const string TavernkeeperBookAToken = "tavernkeeper_book_a";
    private const string TavernkeeperBookBToken = "tavernkeeper_book_b";
    private const string TavernkeeperBookSellerLocationToken = "tavernkeeper_book_seller_location";
    private const string TavernkeeperBooksThanksToken = "tavernkeeper_books_thanks";

    // tavern keeper - scholars
    private const string TavernkeeperScholarsToken = "tavernkeeper_scholars";
    private const string TavernkeeperScholarsAToken = "tavernkeeper_scholars_a";
    private const string TavernkeeperScholarsBToken = "tavernkeeper_scholars_b";
    private const string TavernkeeperScholarLocationToken = "tavernkeeper_scholar_location";
    private const string TavernkeeperScholarsThanksToken = "tavernkeeper_scholars_thanks";

    // book vendor
    private const string BookvendorTalkToken = "bookvendor_talk";
    private const string BookvendorToken = "bookvendor";
    private const string BookvendorYesToken = "bookvendor_yes";
    private const string BookvendorYesRespToken = "bookvendor_yes_resp";
    private const string BookvendorHelpToken = "bookvendor_help";
    private const string BookvendorByeToken = "bookvendor_bye";

    // weaponsmith - weapon parts
    private const string WeaponsmithPartsToken = "weaponsmith_parts";
    private const string WeaponsmithNewWeaponPartsToken = "weaponsmith_new_weapon_parts";
    private const string WeaponPartsOkToken = "weapon_parts_ok";

    // body/face animation tags for the vendor goodbye line
    private const string VendorByeBodyFacePolite = "[ib:demure][if:convo_bemused]";
    private const string VendorByeBodyFaceAngry = "[ib:hip][if:angry]";

    // number of voiced welcome/goodbye lines per vendor and gender
    private const int VendorVoicedLineCount = 10;

    private void AddDialogs(CampaignGameStarter starter)
    {

        if (_bookList == null) return;

        {   // Tavern Keeper - Vendors
            starter.AddPlayerLine(TavernkeeperBookToken, TavernkeeperTalkToken, TavernkeeperBookSellerLocationToken, "{TAVERN_KEEPER_GREETING}", TavernKeeperOnCondition, () => { GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, -EducationBalance.TavernVendorLocationPrice, false); }, TavernDialogPriority, tavernkeeper_book_tavernkeeper_book_seller_location_on_clickable_condition);

            starter.AddDialogLine(TavernkeeperBookAToken, TavernkeeperBookSellerLocationToken, TavernkeeperBooksThanksToken, Texts.Ids.YeahSawRecentlyLook, IsBookVendorInTown, null, TavernDialogPriority, null);

            starter.AddDialogLine(TavernkeeperBookAToken, TavernkeeperBookSellerLocationToken, TavernkeeperBooksThanksToken, Texts.Ids.IHeardYouCan, IsBookVendorNearby, null, TavernDialogPriority, null);

            starter.AddDialogLine(TavernkeeperBookBToken, TavernkeeperBookSellerLocationToken, TavernkeeperBooksThanksToken, Texts.Ids.NoHaventHeardLately, null, null, TavernDialogPriority, null);

            starter.AddPlayerLine(TavernkeeperBookToken, TavernkeeperBooksThanksToken, TavernkeeperPretalkToken, Texts.Ids.Thanks, null, null, TavernDialogPriority, null, null);
            starter.AddDialogLine(TavernkeeperBookToken, TavernkeeperPretalkToken, TavernkeeperTalkToken, Texts.Ids.AnythingElse, null, null, TavernDialogPriority, null);

        }

        {   // Tavern Keeper - Scholars
            starter.AddPlayerLine(TavernkeeperScholarsToken, TavernkeeperTalkToken, TavernkeeperScholarLocationToken, "{TAVERN_KEEPER_GREETING_SCHOLAR}", TavernKeeperOnCondition, () => { GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, -EducationBalance.TavernScholarLocationPrice, false); }, TavernDialogPriority, tavernkeeper_scholars_tavernkeeper_scholar_location_on_clickable_condition);

            starter.AddDialogLine(TavernkeeperScholarsAToken, TavernkeeperScholarLocationToken, TavernkeeperScholarsThanksToken, "{SCHOLARS_NEARBY_LOCATIONS}.", () => ScholarsNearby(Settlement.CurrentSettlement), null, TavernDialogPriority, null);

            starter.AddDialogLine(TavernkeeperScholarsBToken, TavernkeeperScholarLocationToken, TavernkeeperBooksThanksToken, Texts.Ids.NoHaventHeardLately, null, null, TavernDialogPriority, null);

            starter.AddPlayerLine(TavernkeeperScholarsToken, TavernkeeperScholarsThanksToken, TavernkeeperPretalkToken, Texts.Ids.Thanks, null, null, TavernDialogPriority, null, null);
            starter.AddPlayerLine(TavernkeeperScholarsToken, TavernkeeperScholarsThanksToken, TavernkeeperPretalkToken, Texts.Ids.GreatIWillMark, null, tavernkeeper_scholars_tavernkeeper_pretalk_on_consequence, TavernDialogPriority, null, null);
        }

        // Book Vendor
        {
            // greeting
            starter.AddDialogLine(BookvendorTalkToken, StartToken, BookvendorToken, "{=!}{VOICED_LINE}{TEXT_LINE}", BookVendorStartTalkOnCondition, ApplyPendingVendorRelationChange, BookVendorDialogPriority, null);

            starter.AddPlayerLine(BookvendorTalkToken, BookvendorToken, BookvendorYesToken, Texts.Ids.IWouldLikeTo, null, bookvendor_talk_bookvendor_yes_on_consequence, BookVendorDialogPriority, bookvendor_talk_bookvendor_yes_on_clickable_condition);

            starter.AddPlayerLine(BookvendorTalkToken, BookvendorToken, BookvendorByeToken, Texts.Ids.IDontNeedAnything, null, null, BookVendorDialogPriority, null, null);

            starter.AddDialogLine(BookvendorTalkToken, BookvendorYesToken, BookvendorYesRespToken, "{=!}{VOICED_LINE}{TEXT_LINE}", bookvendor_talk_bookvendor_yes_resp_on_condition, null, BookVendorDialogPriority, null);

            starter.AddPlayerLine(BookvendorTalkToken, BookvendorYesRespToken, BookvendorHelpToken, Texts.Ids.ThankYou, null, null, BookVendorDialogPriority, null);

            starter.AddDialogLine(BookvendorTalkToken, BookvendorHelpToken, BookvendorToken, "{=!}{VOICED_LINE}{TEXT_LINE}", bookvendor_talk_bookvendor_on_condition, null, BookVendorDialogPriority, null);

            starter.AddDialogLine(BookvendorTalkToken, BookvendorByeToken, EndToken, "{=!}{VOICED_LINE}{TEXT_LINE}{BODYFACE_LINE}", bookvendor_talk_end_on_condition, null, BookVendorDialogPriority, null);
        }

        // Smithing parts
        {
            GameTexts.SetVariable("WEAPON_ICON", "{=!}<img src=\"General\\TroopTypeIcons\\icon_troop_type_infantry\" extend=\"1\">");
            TextObject msg = new(Texts.Ids.IWantToLearn);

            starter.AddPlayerLine(WeaponsmithPartsToken, WeaponsmithTalkPlayerToken, WeaponsmithNewWeaponPartsToken, msg.ToString(),
                ProperWeaponPartsSeller, OpenWeaponPartsTrade, WeaponPartsDialogPriority, weaponsmith_parts_on_clickable_condition);
            starter.AddDialogLine(WeaponPartsOkToken, WeaponsmithNewWeaponPartsToken, WeaponsmithTalkPlayerToken, Texts.Ids.OkAnythingElse, () => true, null, WeaponPartsOkDialogPriority, null);
        }

    }

    private bool tavernkeeper_book_tavernkeeper_book_seller_location_on_clickable_condition(out TextObject explanation)
    {
        if (Hero.MainHero.Gold < EducationBalance.TavernVendorLocationPrice)
        {
            explanation = new TextObject(Texts.Ids.NotEnoughGold);
            return false;
        }
        else
        {
            // keep in sync with EducationBalance.TavernVendorLocationPrice
            explanation = new TextObject("5 {GOLD_ICON}");
            return true;
        }
    }

    private bool tavernkeeper_scholars_tavernkeeper_scholar_location_on_clickable_condition(out TextObject explanation)
    {
        if (Hero.MainHero.Gold < EducationBalance.TavernScholarLocationPrice)
        {
            explanation = new TextObject(Texts.Ids.NotEnoughGold);
            return false;
        }
        else
        {
            // keep in sync with EducationBalance.TavernScholarLocationPrice
            explanation = new TextObject("15 {GOLD_ICON}");
            return true;
        }
    }

    // marks nearby scholar settlements on the map
    private void tavernkeeper_scholars_tavernkeeper_pretalk_on_consequence()
    {
        foreach (Settlement settlement in EducationHelpers.GetClosestSettlementsFromSettlement(Settlement.CurrentSettlement, EducationBalance.TavernScholarMarkNearestSettlements))
        {
            if (GetScholarIndexbySettlement(settlement) > -1)
            {
                if (!Campaign.Current.VisualTrackerManager.CheckTracked(settlement))    // do not mark already marked settlements
                {
                    if (ModSettings.LoggingEnabled) EduLog.Debug("Marking " + settlement.Name.ToString());
                    Campaign.Current.VisualTrackerManager.RegisterObject(settlement);
                }
            }
        }
    }

    // opens the book trade with the vendor
    private void bookvendor_talk_bookvendor_yes_on_consequence()
    {
        Hero vendor = CharacterObject.OneToOneConversationCharacter.HeroObject;

        ItemRoster itemRoster2 = new();

        // copy books from vendor to roster for selling
        foreach (ItemObject item in GetVendorBooks(vendor))
        {
            itemRoster2.Add(new ItemRosterElement(item, 1, null));
        }

        _tradeRoster.Clear();

        // copy party books to _tradeRoster to compare after the sale and know what we bought/sold
        List<ItemObject> partyBooks = GetPartyBooks();
        foreach (ItemObject book in partyBooks)
        {
            _tradeRoster.Add(book);
        }

        Town town = Settlement.CurrentSettlement.Town;

        // Town name and gold
        InventoryScreenHelper.OpenScreenAsTrade(itemRoster2, town, InventoryScreenHelper.InventoryCategoryType.None, OnInventoryScreenDone);
    }

    private bool bookvendor_talk_bookvendor_yes_on_clickable_condition(out TextObject explanation)
    {
        if (Hero.MainHero.Gold < EducationBalance.BookVendorTradeMinGold)
        {
            explanation = new TextObject(Texts.Ids.NotEnoughGold);
            return false;
        }
        else
        {
            explanation = TextObject.GetEmpty();
            return true;
        }
    }

    private bool bookvendor_talk_bookvendor_yes_resp_on_condition()
    {
        int vendorID = GetVendorID(CharacterObject.OneToOneConversationCharacter);
        TextObject textLine = new(Texts.Ids.PleasureDoingBusinessWith);
        if (vendorID == VendorIdIngeborg) textLine = new(Texts.Ids.FoundEverythingYouNeed);
        if (vendorID == VendorIdAhsan) textLine = new(Texts.Ids.Satisfied);
        MBTextManager.SetTextVariable("VOICED_LINE", "{=education_vendor_here_you_go}", false);
        MBTextManager.SetTextVariable("TEXT_LINE", textLine, false);
        return true;
    }

    // "anything else?" line after the trade (bookvendor_help -> bookvendor)
    private bool bookvendor_talk_bookvendor_on_condition()
    {
        int vendorID = GetVendorID(CharacterObject.OneToOneConversationCharacter);
        TextObject textLine = new(Texts.Ids.CanIHelpYou);
        if (vendorID == VendorIdIngeborg) textLine = new(Texts.Ids.AnythingElseConfident);
        if (vendorID == VendorIdAhsan) textLine = new(Texts.Ids.WhatElse);
        MBTextManager.SetTextVariable("VOICED_LINE", "{=education_vendor_anything_else}", false);
        MBTextManager.SetTextVariable("TEXT_LINE", textLine, false);
        return true;
    }

    private bool bookvendor_talk_end_on_condition()
    {
        FormatVendorRandomByeText(GetVendorID(CharacterObject.OneToOneConversationCharacter));
        return true;
    }

    private bool weaponsmith_parts_on_clickable_condition(out TextObject explanation)
    {
        if (!HasWeaponPartsToTrade())
        {
            explanation = new TextObject(Texts.Ids.NotTodayComeTomorrow);
            return false;
        }
        else
        {
            explanation = TextObject.GetEmpty();
            return true;
        }
    }

    // we come here after we close trade window to finalize the sale
    private void OnInventoryScreenDone()
    {
        if (_bookList == null) return;

        Hero vendor = CharacterObject.OneToOneConversationCharacter.HeroObject;

        // party books after the trade
        List<ItemObject> partyBooks = GetPartyBooks().ToList();

        List<ItemObject> iter = partyBooks.ToList(); // for iteration

        // books present before and after the trade were neither bought nor sold
        foreach (ItemObject book in iter)
        {
            if (_tradeRoster.Contains(book))
            {
                _tradeRoster.Remove(book);
                partyBooks.Remove(book);
            }
        }

        // now partyBooks = bought books, _tradeRoster = sold books
        TextObject boughTO = new(Texts.Ids.Bought);
        TextObject soldTO = new(Texts.Ids.Sold);

        foreach (ItemObject book in partyBooks) EducationMessages.Show(boughTO.ToString() + book.Name.ToString());
        foreach (ItemObject book in _tradeRoster) EducationMessages.Show(soldTO.ToString() + book.Name.ToString());

        // remove bought books from vendor
        foreach (ItemObject book in partyBooks)
        {
            vendor.SpecialItems.Remove(book);
        }

        // add sold books to vendor
        foreach (ItemObject book in _tradeRoster)
        {
            vendor.SpecialItems.Add(book);
        }

    }

    private bool TavernKeeperOnCondition()
    {
        MBTextManager.SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">", false);

        Random rand = new();

        string[] greeting_lines = new string[]
        {
            Texts.Ids.GoodSirIWas,
            Texts.Ids.PrayKindSirHave,
            Texts.Ids.ExcuseMeGoodSir,
            Texts.Ids.MyGoodManI,
            Texts.Ids.HailSirIAm,
            Texts.Ids.GreetingsSirIAm,
            Texts.Ids.MightYouBeSo,
            Texts.Ids.GoodDaySirI,
            Texts.Ids.IHopeThisFinds,
            Texts.Ids.ExcuseMeSirI,
            Texts.Ids.GoodSirIWasHoping
        };
        MBTextManager.SetTextVariable("TAVERN_KEEPER_GREETING", greeting_lines[rand.Next(greeting_lines.Length)], false);

        MBTextManager.SetTextVariable("TAVERN_KEEPER_GREETING_SCHOLAR", Texts.Ids.DoYouKnowOf, false);

        return true;
    }

    private bool BookVendorStartTalkOnCondition()
    {
        CharacterObject co = CharacterObject.OneToOneConversationCharacter;
        if (co == null || co.OriginalCharacter == null || !co.OriginalCharacter.StringId.Contains(GameIds.BookVendorIdPart)) return false;

        FormatVendorRandomWelcomeText(GetVendorID(co));

        _pendingRelationVendor = co.HeroObject;
        _pendingRelationChange = co.HeroObject != null ? GetVendorMeetingRelationChange(co.HeroObject) : 0;

        return true;
    }

    private bool IsBookVendorInTown()
    {
        if (_vendorList == null) return false;
        if (_vendorList.Count == 0) return false;

        foreach (Hero vendor in _vendorList)
        {
            if (vendor.CurrentSettlement == Settlement.CurrentSettlement)
            {
                StringHelpers.SetCharacterProperties("VENDOR", vendor.CharacterObject, null, false);
                return true;
            }

        }
        return false;
    }

    private bool IsBookVendorNearby()
    {
        if (_vendorList == null) return false;
        if (_vendorList.Count == 0) return false;

        List<Settlement> closestSettlements = EducationHelpers.GetClosestTownsFromSettlement(Settlement.CurrentSettlement, EducationBalance.TavernVendorNearestTowns);

        foreach (Hero vendor in _vendorList)
        {
            foreach (Settlement town in closestSettlements)
            {
                if (vendor.CurrentSettlement == town)
                {
                    MBTextManager.SetTextVariable("SETTLEMENT", town.EncyclopediaLinkWithName, false);
                    return true;
                }
            }
        }
        return false;
    }

    static public void FormatVendorRandomWelcomeText(int vendorID)
    {
        Random rand = new();

        bool isFemale = Hero.MainHero.IsFemale;

        // Greeting voiced line
        string voicedLine;
        TextObject textLine = new("NOT IMPLEMENTED");
        int randLine = rand.Next(VendorVoicedLineCount) + 1;

        string[] eadric_lines_m = new string[]
        {
            Texts.Ids.GoodMorrowSirIt,
            Texts.Ids.GreetingsMyGoodMan,
            Texts.Ids.WellMetMyFriend,
            Texts.Ids.HailToTheeNoble,
            Texts.Ids.WelcomeGoodSirIt,
            Texts.Ids.GreetingsKindSirI,
            Texts.Ids.GoodDayToYou,
            Texts.Ids.SalutationsMyEsteemedPatron,
            Texts.Ids.WellMetGoodSir,
            Texts.Ids.GreetingsMyDearSir
        };

        string[] eadric_lines_f = new string[]
        {
            Texts.Ids.GoodMorrowMadamIt,
            Texts.Ids.GreetingsFairLadyWelcome,
            Texts.Ids.WellMetMyLady,
            Texts.Ids.HailToTheeNobleMadam,
            Texts.Ids.WelcomeFairMaidenIt,
            Texts.Ids.GreetingsKindLadyI,
            Texts.Ids.GoodDayToYouMy,
            Texts.Ids.SalutationsMyEsteemedPatroness,
            Texts.Ids.WellMetFairDamsel,
            Texts.Ids.GreetingsMyDearLady
        };

        string[] ingeborg_lines_m = new string[]
        {
            Texts.Ids.WelcomeGoodSirMay,
            Texts.Ids.GreetingsMyLordYour,
            Texts.Ids.MyGoodSirIt,
            Texts.Ids.BlessedBeTheDay,
            Texts.Ids.GoodDayKindSir,
            Texts.Ids.WhatAPleasureIt,
            Texts.Ids.YouMustBeA,
            Texts.Ids.ItIsSaidThat,
            Texts.Ids.IMustConfessMy,
            Texts.Ids.YouMustBeAMan
        };

        string[] ingeborg_lines_f = new string[]
        {
            Texts.Ids.WelcomeFairLadyYou,
            Texts.Ids.ItIsAnHonor,
            Texts.Ids.MyLadyICannot,
            Texts.Ids.ItIsRareTo,
            Texts.Ids.WhatADelightIt,
            Texts.Ids.MyLadyYourPresence,
            Texts.Ids.IHaveNeverSeen,
            Texts.Ids.ItIsClearThat,
            Texts.Ids.MyLadyICannotHelp,
            Texts.Ids.WhatAPleasureItIs
        };

        string[] ahsan_lines_m = new string[]
        {
            Texts.Ids.WhatDoYouWant,
            Texts.Ids.WhoDisturbsMeFrom,
            Texts.Ids.WhatBringsYouTo,
            Texts.Ids.SpeakPlainlyForI,
            Texts.Ids.WhatIsItYou,
            Texts.Ids.GreetingsStrangerWhatBusiness,
            Texts.Ids.WhoDaresDisturbMy,
            Texts.Ids.WhatBringsYouToMy,
            Texts.Ids.WellMetTravelerState,
            Texts.Ids.WhatDoYouWantPeasant
        };

        string[] ahsan_lines_f = new string[]
        {
            Texts.Ids.WhatDoYouWantWench,
            Texts.Ids.WhoAreYouTo,
            Texts.Ids.WhatBringsYouToMyDoorstep,
            Texts.Ids.SpeakPlainlyForIHave,
            Texts.Ids.WhatDoYouSeek,
            Texts.Ids.GreetingsFairLadyWhat,
            Texts.Ids.WhoDaresToInterrupt,
            Texts.Ids.WhatBringsYouHere,
            Texts.Ids.WellMetTravelerWhat,
            Texts.Ids.WhatDoYouWantHarlot
        };

        if (vendorID == VendorIdEadric)
        {
            if (!isFemale) textLine = new(eadric_lines_m[randLine - 1]); else textLine = new(eadric_lines_f[randLine - 1]);
        }

        if (vendorID == VendorIdIngeborg)
        {
            if (!isFemale) textLine = new(ingeborg_lines_m[randLine - 1]); else textLine = new(ingeborg_lines_f[randLine - 1]);
        }

        if (vendorID == VendorIdAhsan)
        {
            if (!isFemale) textLine = new(ahsan_lines_m[randLine - 1]); else textLine = new(ahsan_lines_f[randLine - 1]);
        }

        if (!isFemale)
        {
            voicedLine = "{=education_vendor_welcome_m" + randLine.ToString() + "}";
        }
        else
        {
            voicedLine = "{=education_vendor_welcome_f" + randLine.ToString() + "}";
        }

        MBTextManager.SetTextVariable("VOICED_LINE", voicedLine, false);
        MBTextManager.SetTextVariable("TEXT_LINE", textLine, false);

    }

    static public void FormatVendorRandomByeText(int vendorID)
    {
        Random rand = new();

        bool isFemale = Hero.MainHero.IsFemale;

        // Bye voiced line
        string voicedLine;
        TextObject textLine = new("NOT IMPLEMENTED");
        TextObject bodyFace = TextObject.GetEmpty();
        int randLine = rand.Next(VendorVoicedLineCount) + 1;

        string[] eadric_lines_m = new string[]
        {
            Texts.Ids.FarewellGoodSirI,
            Texts.Ids.AdieuMyFriendMay,
            Texts.Ids.FarewellMyDearSir,
            Texts.Ids.GodspeedNobleSirI,
            Texts.Ids.FarewellMyGoodMan,
            Texts.Ids.MayTheBlessingsOf,
            Texts.Ids.FareTheeWellKind,
            Texts.Ids.MayYourThirstFor,
            Texts.Ids.FarewellMyEsteemedPatron,
            Texts.Ids.GoodbyeMyDearSir
        };

        string[] eadric_lines_f = new string[]
        {
            Texts.Ids.FarewellFairLadyI,
            Texts.Ids.AdieuMyDearMadam,
            Texts.Ids.FarewellMyEsteemedPatroness,
            Texts.Ids.GodspeedNobleLadyI,
            Texts.Ids.FarewellMyKindLady,
            Texts.Ids.MayTheBlessingsOfThe,
            Texts.Ids.FareTheeWellFair,
            Texts.Ids.MayYourThirstForKnowledge,
            Texts.Ids.FarewellMyDearLady,
            Texts.Ids.GoodbyeMyEsteemedPatroness
        };

        string[] ingeborg_lines_m = new string[]
        {
            Texts.Ids.FarewellGoodSirIHope,
            Texts.Ids.UntilWeMeetAgain,
            Texts.Ids.ItHasBeenA,
            Texts.Ids.IBidYouAdieu,
            Texts.Ids.UntilNextTimeMy,
            Texts.Ids.FarewellMyLordRemember,
            Texts.Ids.ItHasBeenAn,
            Texts.Ids.UntilWeMeetAgainMy,
            Texts.Ids.IShallMissYour,
            Texts.Ids.FarewellMyLordKnow
        };

        string[] ingeborg_lines_f = new string[]
        {
            Texts.Ids.FarewellFairLadyMay,
            Texts.Ids.UntilWeMeetAgainMyLady,
            Texts.Ids.ItHasBeenAPleasure,
            Texts.Ids.IBidYouAdieuMy,
            Texts.Ids.UntilNextTimeMyDear,
            Texts.Ids.FarewellFairMaidenRemember,
            Texts.Ids.ItHasBeenAnHonor,
            Texts.Ids.UntilWeMeetAgainMyLadyMay,
            Texts.Ids.IShallMissYourCharming,
            Texts.Ids.FarewellMyLadyKnow
        };

        // Ahsan uses the same goodbye lines for both genders
        string[] ahsan_lines_m = new string[]
        {
            Texts.Ids.DepartSwiftlyFromMy,
            Texts.Ids.AwayWithYouYou,
            Texts.Ids.MayTheDevilTake,
            Texts.Ids.IBidYouFarewell,
            Texts.Ids.LeaveAtOnceAnd,
            Texts.Ids.TakeYourLeaveWithout,
            Texts.Ids.YourCompanyHasGrown,
            Texts.Ids.BeGoneFromMy,
            Texts.Ids.MayTheRoadYou,
            Texts.Ids.ICareNotWhere
        };

        if (vendorID == VendorIdEadric)
        {
            if (!isFemale) textLine = new(eadric_lines_m[randLine - 1]); else textLine = new(eadric_lines_f[randLine - 1]);
            bodyFace = new(VendorByeBodyFacePolite);
        }

        if (vendorID == VendorIdIngeborg)
        {
            if (!isFemale) textLine = new(ingeborg_lines_m[randLine - 1]); else textLine = new(ingeborg_lines_f[randLine - 1]);
            bodyFace = new(VendorByeBodyFacePolite);
        }

        if (vendorID == VendorIdAhsan)
        {
            textLine = new(ahsan_lines_m[randLine - 1]);
            bodyFace = new(VendorByeBodyFaceAngry);
        }

        if (!isFemale)
        {
            voicedLine = "{=education_vendor_bye_m" + randLine.ToString() + "}";
        }
        else
        {
            voicedLine = "{=education_vendor_bye_f" + randLine.ToString() + "}";
        }
        MBTextManager.SetTextVariable("VOICED_LINE", voicedLine, false);
        MBTextManager.SetTextVariable("TEXT_LINE", textLine, false);
        MBTextManager.SetTextVariable("BODYFACE_LINE", bodyFace, false);

    }

}
