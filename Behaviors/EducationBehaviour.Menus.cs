using System;
using System.Collections.Generic;
using Education.Core;
using Education.Diagnostics;
using Education.UI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace Education.Behaviors;

// EDU-FEATURE: Education menu: learn to read, reading and scholar training | gate: always
public partial class EducationBehaviour : CampaignBehaviorBase
{
    // Menu option ids.
    private const string LearnToReadOption = "education_learn_to_read_menu_option";
    private const string TeachOption = "teach";
    private const string LeaveMenuOption = "leave";
    private const string ManageEducationOption = "education_menu";
    private const string TestPopupOption = "test_popup";
    private const string StartReadingOption = "start_reading";
    private const string SelectBookOption = "select book";
    private const string StopReadingOption = "stop_reading";
    private const string BookStashOption = "book_stash";
    private const string ScholarsEntryOption = "scholars_entry";
    private const string ScholarProceedOption = "scholar_proceed";

    // Menu option ordering indexes.
    private const int LearnToReadOptionIndex = 9;
    private const int TownEducationOptionIndex = 4;
    private const int VillageEducationOptionIndex = 1;
    private const int CastleEducationOptionIndex = 4;
    private const int TestPopupOptionIndex = 9;
    private const int ScholarLeaveOptionIndex = 100;

    // Max heroes selectable in the scholar training inquiry.
    private const int ScholarInquiryMaxSelected = 1000;

    // _lastHourOfLearning value meaning "no hour charged yet".
    private const int LearningHourNotStarted = -10;

    private const string TestPopupWindowId = "TestPopup";

    // Menu background sprites.
    private const string LearnReadMaleSprite = "book_menu_sprite4";
    private const string LearnReadFemaleSprite = "book_menu_sprite5";
    private const string LearnReadProgressMaleSprite = "book_menu_sprite6";
    private const string LearnReadProgressFemaleSprite = "book_menu_sprite7";
    private const string LearnReadVillageSprite = "book_menu_sprite8";
    private const string LearnReadCastleSprite = "book_menu_sprite9";
    private const string EducationMenuTownSprite = "book_menu_sprite1";
    private const string EducationMenuVillageSprite = "book_menu_sprite2";
    private const string EducationMenuCastleSprite = "book_menu_sprite3";
    private const string ReadingSpritePrefix = "book_menu_sprite";

    // Reading menu sprites: first sprite number of each set, each set has ReadingSpriteVariants sprites.
    private const int ReadingSpriteMaleCastle = 10;
    private const int ReadingSpriteMaleVillage = 13;
    private const int ReadingSpriteMaleTown = 16;
    private const int ReadingSpriteFemaleTown = 19;
    private const int ReadingSpriteFemaleCastle = 22;
    private const int ReadingSpriteFemaleVillage = 25;
    private const int ReadingSpriteVariants = 3;

    // "You can read" popup images.
    private const string LearnedToReadMalePopup = "education_popup1";
    private const string LearnedToReadFemalePopup = "education_popup2";

    // Sound events.
    private const string BookStashOpenSound = "event:/ui/notification/quest_start";
    private const string TrainingNotEnoughGoldSound = "event:/ui/notification/coins_negative";
    private const string TrainingInterruptSound = "event:/ui/notification/quest_fail";
    private const string TrainingEndSound = "event:/ui/notification/peace_offer";
    private const string LearnedToReadSound = "event:/ui/notification/peace";

    private void AddGameMenus(CampaignGameStarter starter)
    {

        if (_bookList == null) return;

        // ------- Learn to read menu town --------

        starter.AddGameMenuOption(GameIds.EducationMenu, LearnToReadOption, Texts.Ids.LearnToRead,
            education_learn_to_read_menu_option_on_condition,
            education_learn_to_read_menu_option_on_consequence, false, LearnToReadOptionIndex, false);

        starter.AddGameMenu(GameIds.LearnReadTownMenu, "{MENU_TEXT}",
            education_learn_read_menu_town_on_init, GameMenu.MenuOverlayType.SettlementWithBoth);

        starter.AddGameMenuOption(GameIds.LearnReadTownMenu, TeachOption, Texts.Ids.LetsDoThis,
            education_learn_read_menu_town_teach_on_condition,
            education_learn_read_menu_town_teach_on_consequence, true);

        starter.AddGameMenuOption(GameIds.LearnReadTownMenu, LeaveMenuOption, "{LEAVE_MENU_TEXT}",
            education_learn_read_menu_town_leave_on_condition,
            args => GameMenu.SwitchToMenu(GameIds.EducationMenu), true);

        // ------ learn to read -------

        starter.AddWaitGameMenu(GameIds.LearnReadTownProgressMenu, Texts.Ids.TheScholarBeginsBy,
            education_learn_read_menu_town_progress_on_init,
            education_learn_read_menu_town_progress_on_condition,
            args => this.OnLearningEnd(),
            education_learn_read_menu_town_progress_on_tick,
            GameMenu.MenuAndOptionType.WaitMenuShowOnlyProgressOption, GameMenu.MenuOverlayType.None, 0f, GameMenu.MenuFlags.None, null);

        starter.AddGameMenuOption(GameIds.LearnReadTownProgressMenu, LeaveMenuOption, Texts.Ids.StopForNow,
            education_learn_read_menu_town_progress_leave_on_condition,
            args => GameMenu.SwitchToMenu(GameIds.EducationMenu), false, -1, false);

        // -- learn to read village --

        starter.AddGameMenu(GameIds.LearnReadVillageMenu, Texts.Ids.LocalVillagersLookConfused,
            args => args.MenuContext.SetBackgroundMeshName(LearnReadVillageSprite), GameMenu.MenuOverlayType.SettlementWithBoth);

        starter.AddGameMenuOption(GameIds.LearnReadVillageMenu, LeaveMenuOption, Texts.Ids.Leave,
            education_learn_read_menu_village_leave_on_condition,
            args => GameMenu.SwitchToMenu(GameIds.EducationMenu), true);

        // -- learn to read castle --

        starter.AddGameMenu(GameIds.LearnReadCastleMenu, Texts.Ids.LocalsLookPuzzledAfter,
            args => args.MenuContext.SetBackgroundMeshName(LearnReadCastleSprite), GameMenu.MenuOverlayType.SettlementWithBoth);

        starter.AddGameMenuOption(GameIds.LearnReadCastleMenu, LeaveMenuOption, Texts.Ids.Leave,
            education_learn_read_menu_castle_leave_on_condition,
            args => GameMenu.SwitchToMenu(GameIds.EducationMenu), true);

        // --------- Manage your education menu -----------

        starter.AddGameMenuOption(GameIds.TownMenu, ManageEducationOption, Texts.Ids.ManageYourEducation,
            town_education_menu_on_condition,
            args => GameMenu.SwitchToMenu(GameIds.EducationMenu), false, TownEducationOptionIndex, false, null);

        // ----------------- test popup menu ------------------
        if (_debug)
        {
            starter.AddGameMenuOption(GameIds.TownMenu, TestPopupOption, "Test popup",
                town_test_popup_on_condition,
                args => UIManager.Instance.ShowWindow(TestPopupWindowId), false, TestPopupOptionIndex, false);
        }

        // ---------------------------------------------------------------------------------

        starter.AddGameMenuOption(GameIds.VillageMenu, ManageEducationOption, Texts.Ids.ManageYourEducation,
            village_education_menu_on_condition,
            args => GameMenu.SwitchToMenu(GameIds.EducationMenu), false, VillageEducationOptionIndex, false);

        starter.AddGameMenuOption(GameIds.CastleMenu, ManageEducationOption, Texts.Ids.ManageYourEducation,
            castle_education_menu_on_condition,
            args => GameMenu.SwitchToMenu(GameIds.EducationMenu), false, CastleEducationOptionIndex, false);

        starter.AddGameMenu(GameIds.EducationMenu, "{CURRENTLY_READING}",
            education_menu_on_init, GameMenu.MenuOverlayType.SettlementWithBoth);

        starter.AddGameMenuOption(GameIds.EducationMenu, StartReadingOption, Texts.Ids.StartReading,
            education_menu_start_reading_on_condition,
            args => GameMenu.SwitchToMenu(GameIds.ReadingMenu), false, -1, false);

        starter.AddGameMenuOption(GameIds.EducationMenu, SelectBookOption, Texts.Ids.SelectWhatToRead,
            education_menu_select_book_on_condition,
            education_menu_select_book_on_consequence, false, -1, false);

        starter.AddGameMenuOption(GameIds.EducationMenu, StopReadingOption, Texts.Ids.DecideNotToRead,
            education_menu_stop_reading_on_condition,
            education_menu_stop_reading_on_consequence, false, -1, false);

        starter.AddGameMenuOption(GameIds.EducationMenu, BookStashOption, Texts.Ids.BookStash,
            education_menu_book_stash_on_condition,
            education_menu_book_stash_on_consequence, false, -1, false);

        starter.AddGameMenuOption(GameIds.EducationMenu, ScholarsEntryOption, "{SCHOLARS_MENU_ENTRY_TEXT}",
            education_menu_scholars_entry_on_condition,
            args => GameMenu.SwitchToMenu(GameIds.ScholarMenu), false, -1, false);

        starter.AddGameMenuOption(GameIds.EducationMenu, LeaveMenuOption, Texts.Ids.Leave,
            education_menu_leave_on_condition,
            education_menu_leave_on_consequence, true);

        // ----- read book menu --------

        starter.AddWaitGameMenu(GameIds.ReadingMenu, "{CURRENTLY_READING}",
            education_reading_menu_on_init,
            education_reading_menu_on_condition,
            args => GameMenu.ExitToLast(),
            education_reading_menu_on_tick,
            GameMenu.MenuAndOptionType.WaitMenuShowOnlyProgressOption, GameMenu.MenuOverlayType.None, 0f, GameMenu.MenuFlags.None, null);

        starter.AddGameMenuOption(GameIds.ReadingMenu, StopReadingOption, Texts.Ids.StopForNow,
            education_reading_menu_stop_reading_on_condition,
            args => GameMenu.SwitchToMenu(GameIds.EducationMenu), true);

        // ---------------- scholar menu --------------

        starter.AddGameMenu(GameIds.ScholarMenu, Texts.Ids.ScholarOffersTraining,
            scholar_menu_on_init, GameMenu.MenuOverlayType.SettlementWithBoth);

        starter.AddGameMenuOption(GameIds.ScholarMenu, ScholarProceedOption, Texts.Ids.WhoWillParticipate,
            scholar_menu_scholar_proceed_on_condition,
            scholar_menu_scholar_proceed_on_consequence, false, -1, false);

        starter.AddGameMenuOption(GameIds.ScholarMenu, LeaveMenuOption, new TextObject(Texts.Ids.MaybeNextTime).ToString(),
            scholar_menu_leave_on_condition,
            args => GameMenu.SwitchToMenu(GameIds.EducationMenu), true, ScholarLeaveOptionIndex);

        starter.AddWaitGameMenu(GameIds.ScholarTrainingWaitMenu, "{TRAINING_INFO}",
            scholar_training_wait_on_init,
            args => true,
            args => OnTrainingEnd(),
            scholar_training_wait_on_tick,
            GameMenu.MenuAndOptionType.WaitMenuShowOnlyProgressOption, GameMenu.MenuOverlayType.None, 0f, GameMenu.MenuFlags.None, null);

        starter.AddGameMenuOption(GameIds.ScholarTrainingWaitMenu, LeaveMenuOption, new TextObject(Texts.Ids.Interrupt).ToString(),
            args => true,
            scholar_training_wait_leave_on_consequence, false, -1, false);

    }

    // ------- Learn to read --------

    private bool education_learn_to_read_menu_option_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
        if (_canRead < EducationBalance.MaxProgress) return true;
        return false;
    }

    private void education_learn_to_read_menu_option_on_consequence(MenuCallbackArgs args)
    {
        string menuId = GameIds.LearnReadVillageMenu;
        if (Settlement.CurrentSettlement.IsTown)
        {
            menuId = GameIds.LearnReadTownMenu;
        }
        else if (Settlement.CurrentSettlement.IsCastle)
        {
            menuId = GameIds.LearnReadCastleMenu;
        }

        GameMenu.SwitchToMenu(menuId);
    }

    private void education_learn_read_menu_town_on_init(MenuCallbackArgs args)
    {
        if (Hero.MainHero.IsFemale || _debug) { args.MenuContext.SetBackgroundMeshName(LearnReadFemaleSprite); }
        else { args.MenuContext.SetBackgroundMeshName(LearnReadMaleSprite); }

        int intelect = Hero.MainHero.GetAttributeValue(DefaultCharacterAttributes.Intelligence);
        if (intelect < _minINTToRead)
        {
            MBTextManager.SetTextVariable("MIN_INT", _minINTToRead.ToString(), false);
            MBTextManager.SetTextVariable("MENU_TEXT", Texts.Ids.NobodyWantsToTeach, false);
        }
        else
        {
            MBTextManager.SetTextVariable("READ_PRICE", _readPrice.ToString(), false);
            MBTextManager.SetTextVariable("MENU_TEXT", Texts.Ids.YouFoundAScholar, false);
        }
    }

    private bool education_learn_read_menu_town_teach_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.WaitQuest;
        if (Hero.MainHero.GetAttributeValue(DefaultCharacterAttributes.Intelligence) < _minINTToRead) return false;

        if (Hero.MainHero.Gold < _readPrice)
        {
            args.IsEnabled = false;
            args.Tooltip = new TextObject(Texts.Ids.NotEnoughGold, null);
        }

        return true;
    }

    private void education_learn_read_menu_town_teach_on_consequence(MenuCallbackArgs args)
    {
        _lastHourOfLearning = LearningHourNotStarted; // reset
        GameMenu.SwitchToMenu(GameIds.LearnReadTownProgressMenu);
    }

    private bool education_learn_read_menu_town_leave_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Leave;

        int intelect = Hero.MainHero.GetAttributeValue(DefaultCharacterAttributes.Intelligence);
        if (intelect < _minINTToRead) { MBTextManager.SetTextVariable("LEAVE_MENU_TEXT", Texts.Ids.Leave, false); }
        else { MBTextManager.SetTextVariable("LEAVE_MENU_TEXT", Texts.Ids.MaybeNextTime, false); }

        return true;
    }

    private void education_learn_read_menu_town_progress_on_init(MenuCallbackArgs args)
    {
        if (Hero.MainHero.IsFemale || _debug) { args.MenuContext.SetBackgroundMeshName(LearnReadProgressFemaleSprite); }
        else { args.MenuContext.SetBackgroundMeshName(LearnReadProgressMaleSprite); }

        args.MenuContext.GameMenu.SetTargetedWaitingTimeAndInitialProgress(EducationBalance.MaxProgress / LearningToReadPerHourProgress(), _canRead / EducationBalance.MaxProgress);
    }

    private bool education_learn_read_menu_town_progress_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Wait;
        return true;
    }

    private void education_learn_read_menu_town_progress_on_tick(MenuCallbackArgs args, CampaignTime dt)
    {
        int hour = (int)CampaignTime.Now.CurrentHourInDay;
        if (_lastHourOfLearning != LearningHourNotStarted && _lastHourOfLearning != hour)
        {
            Hero.MainHero.ChangeHeroGold(_readPrice * -1); // without sound

            GameTexts.SetVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">");

            MBTextManager.SetTextVariable("READ_PAID", _readPrice.ToString(), false);
            TextObject msg = new(Texts.Ids.Paid);
            EducationMessages.ShowGrey(msg.ToString());

            // learn to read
            _canRead += LearningToReadPerHourProgress();
            if (_debug) _canRead += EducationBalance.LearnToReadDebugBonusPerHour;
        }
        _lastHourOfLearning = hour;     // remember last hour the hero was charged

        args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(_canRead / EducationBalance.MaxProgress);

        // control if we can pay for another hour
        if (Hero.MainHero.Gold < _readPrice)
        {
            EducationMessages.ShowRed(Texts.Ids.NotEnoughGoldTo);
            args.MenuContext.GameMenu.EndWait();
            GameMenu.ExitToLast();
        }
    }

    private bool education_learn_read_menu_town_progress_leave_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Leave;
        return true;
    }

    private bool education_learn_read_menu_village_leave_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Leave;
        return true;
    }

    private bool education_learn_read_menu_castle_leave_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Leave;
        return true;
    }

    // ------- Settlement menu entries --------

    private bool town_education_menu_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
        return true;
    }

    private bool town_test_popup_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Default;
        return true;
    }

    private bool village_education_menu_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
        return true;
    }

    private bool castle_education_menu_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
        return true;
    }

    // ------- Education menu --------

    private void education_menu_on_init(MenuCallbackArgs args)
    {
        this._readingInMenu = false;
        this._inTraining = false;

        if (Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.IsCastle)
        {
            args.MenuContext.SetBackgroundMeshName(EducationMenuCastleSprite);
        }
        else if (Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.IsTown)
        {
            args.MenuContext.SetBackgroundMeshName(EducationMenuTownSprite);
        }
        else
        {
            args.MenuContext.SetBackgroundMeshName(EducationMenuVillageSprite);
        }

        // let's check if player still has the book he was reading, maybe he dropped it or sold it?
        if (!HeroHasBook(Hero.MainHero, _bookInProgress)) _bookInProgress = -1;

        if (_canRead < EducationBalance.MaxProgress)
        {
            MBTextManager.SetTextVariable("CURRENTLY_READING", Texts.Ids.YouCantRead, false);
        }
        else
        {
            if (_bookInProgress != -1)
            {
                int progress = (int)_bookProgress[_bookInProgress];
                MBTextManager.SetTextVariable("READING_DATA", GetBookNameByIndex(_bookInProgress) + " [" + progress + "%]", false);
                MBTextManager.SetTextVariable("CURRENTLY_READING", Texts.Ids.CurrentlyReading, false);
            }
            else
            {
                MBTextManager.SetTextVariable("CURRENTLY_READING", Texts.Ids.YouAreNotReading, false);
            }
        }
    }

    private bool education_menu_start_reading_on_condition(MenuCallbackArgs args)
    {
        if (_bookInProgress < 0) return false;
        args.optionLeaveType = GameMenuOption.LeaveType.WaitQuest;
        return true;
    }

    private bool education_menu_select_book_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
        return GetPartyBookAmount(_bookList) > 0;
    }

    private void education_menu_select_book_on_consequence(MenuCallbackArgs args)
    {
        List<InquiryElement> list = new();

        foreach (ItemObject book in GetPartyBooks())
        {
            string hint = new TextObject(Texts.Ids.ThisLooksLikeA, null).ToString();
            bool activeItem = true;
            string itemName = book.Name.ToString();
            int bookProgress = (int)_bookProgress[GetBookIndex(book.StringId)];
            if (bookProgress > 0)
            {
                if (bookProgress < EducationBalance.MaxProgress)
                {
                    itemName += " [" + bookProgress + "%]";
                }
                else
                {
                    activeItem = false;
                    hint = new TextObject(Texts.Ids.YouHaveAlreadyRead).ToString();
                }
            }
            list.Add(new InquiryElement(book, itemName, new ItemImageIdentifier(book), activeItem, hint));
        }

        MultiSelectionInquiryData data = new(new TextObject(Texts.Ids.FromNowOnYou).ToString(), "",
        list, true, 0, 1, new TextObject(Texts.Ids.Select).ToString(), new TextObject(Texts.Ids.Leave).ToString(), (List<InquiryElement> list) => {
            // what we do with selected book?
            foreach (InquiryElement inquiryElement in list)
            {
                if (inquiryElement != null && inquiryElement.Identifier != null)
                {
                    ItemObject? book = inquiryElement.Identifier as ItemObject;
                    if (book != null)
                    {
                        HeroSelectBookToRead(Hero.MainHero, book);
                        GameMenu.SwitchToMenu(GameIds.EducationMenu);
                    }
                }
            }

        }, (List<InquiryElement> list) => { }, "");
        MBInformationManager.ShowMultiSelectionInquiry(data);
    }

    private bool education_menu_stop_reading_on_condition(MenuCallbackArgs args)
    {
        if (_bookInProgress < 0) return false;
        args.optionLeaveType = GameMenuOption.LeaveType.Surrender;
        return true;
    }

    private void education_menu_stop_reading_on_consequence(MenuCallbackArgs args)
    {
        HeroStopReadingAndReturnBookToParty(Hero.MainHero);

        GameMenu.SwitchToMenu(GameIds.EducationMenu);
    }

    private bool education_menu_book_stash_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
        return true;
    }

    private void education_menu_book_stash_on_consequence(MenuCallbackArgs args)
    {
        SoundEvent.PlaySound2D(BookStashOpenSound);
        UIManager.Instance.ShowWindow(UIManager.BookStashWindowId, GameIds.EducationMenu);
    }

    private bool education_menu_scholars_entry_on_condition(MenuCallbackArgs args)
    {
        int i = GetScholarIndexbySettlement(Settlement.CurrentSettlement);
        if (i > -1)
        {
            MBTextManager.SetTextVariable("SCHOLARS_MENU_ENTRY_TEXT", Texts.Ids.MeetTheScholar, false);
        }
        else
        {
            MBTextManager.SetTextVariable("SCHOLARS_MENU_ENTRY_TEXT", Texts.Ids.NoScholarsHere, false);
            args.Tooltip = new TextObject(Texts.Ids.ProbablyTavernKeeperCould, null);
            args.IsEnabled = false;
        }
        args.optionLeaveType = GameMenuOption.LeaveType.ManageGarrison;
        return true;
    }

    private bool education_menu_leave_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Leave;
        return true;
    }

    private void education_menu_leave_on_consequence(MenuCallbackArgs args)
    {
        if (PlayerEncounter.EncounterSettlement.IsCastle)
        {
            GameMenu.SwitchToMenu(GameIds.CastleMenu);
            return;
        }
        if (PlayerEncounter.EncounterSettlement.IsTown)
        {
            GameMenu.SwitchToMenu(GameIds.TownMenu);
            return;
        }
        GameMenu.SwitchToMenu(GameIds.VillageMenu);
    }

    // ------- Reading menu --------

    private void education_reading_menu_on_init(MenuCallbackArgs args)
    {
        MBTextManager.SetTextVariable("READING_DATA", GetBookNameByIndex(_bookInProgress), false);
        MBTextManager.SetTextVariable("CURRENTLY_READING", Texts.Ids.ReadingData, false);

        _readingInMenu = true;

        // menu sprites:
        // 10-11-12 male castle
        // 13-14-15 male village
        // 16-17-18 male town
        // 19-20-21 female town
        // 22-23-24 female castle
        // 25-26-27 female village
        // CurrentSettlement can be null while waiting at a village; LastVisitedSettlement keeps the village
        Settlement? readingSettlement = MobileParty.MainParty.CurrentSettlement ?? MobileParty.MainParty.LastVisitedSettlement;
        bool inTown = readingSettlement != null && readingSettlement.IsTown;
        bool inCastle = readingSettlement != null && readingSettlement.IsCastle;
        int menuIndex;
        if (Hero.MainHero.IsFemale || _debug)
        {
            if (inTown) { menuIndex = ReadingSpriteFemaleTown; }
            else if (inCastle) { menuIndex = ReadingSpriteFemaleCastle; }
            else { menuIndex = ReadingSpriteFemaleVillage; }
        }
        else
        {
            if (inTown) { menuIndex = ReadingSpriteMaleTown; }
            else if (inCastle) { menuIndex = ReadingSpriteMaleCastle; }
            else { menuIndex = ReadingSpriteMaleVillage; }
        }
        Random rand = new();
        menuIndex += rand.Next(ReadingSpriteVariants);

        args.MenuContext.SetBackgroundMeshName(ReadingSpritePrefix + menuIndex.ToString());

        args.MenuContext.GameMenu.SetTargetedWaitingTimeAndInitialProgress(EducationBalance.ReadingMenuWaitHours, _bookProgress[_bookInProgress] / EducationBalance.MaxProgress);
    }

    private bool education_reading_menu_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Wait;
        return true;
    }

    private void education_reading_menu_on_tick(MenuCallbackArgs args, CampaignTime dt)
    {
        float progress = 1;
        if (_bookInProgress > 0 && _bookInProgress < _booksInMod + 1) progress = _bookProgress[_bookInProgress] / EducationBalance.MaxProgress;
        args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(progress);
    }

    private bool education_reading_menu_stop_reading_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Leave;
        return true;
    }

    // ------- Scholar menu --------

    private void scholar_menu_on_init(MenuCallbackArgs args)
    {
        int scholarIndex = GetScholarIndexbySettlement(Settlement.CurrentSettlement);
        MBTextManager.SetTextVariable("SCHOLAR_NAME", GetScholarName(scholarIndex).ToString(), false);
        MBTextManager.SetTextVariable("SKILL_NAME", GetScholarSkill(scholarIndex).ToString(), false);
        MBTextManager.SetTextVariable("SCHOLAR_LEVEL", GetScholarLevel(scholarIndex).ToString(), false);
        MBTextManager.SetTextVariable("SCHOLAR_PRICE", GetScholarPrice(scholarIndex).ToString(), false);
        MBTextManager.SetTextVariable("TRAINING_DURATION", _trainingDuration.ToString(), false);

        this._trainingScholarIndex = scholarIndex;

        args.MenuContext.SetBackgroundMeshName(GetScholarImage(scholarIndex));
    }

    private bool scholar_menu_scholar_proceed_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;

        int scholarIndex = GetScholarIndexbySettlement(Settlement.CurrentSettlement);

        if (Hero.MainHero.Gold < GetScholarPrice(scholarIndex) * this._trainingDuration)
        {
            args.IsEnabled = false;
            args.Tooltip = new TextObject(Texts.Ids.NotEnoughGold, null);
        }

        if (this._startTimeOfTraining.ElapsedHoursUntilNow < this._trainingRest + this._trainingDuration)
        {
            args.IsEnabled = false;
            args.Tooltip = new TextObject(Texts.Ids.RecentlyTrainedNeedTo, null);
        }

        return true;
    }

    private void scholar_menu_scholar_proceed_on_consequence(MenuCallbackArgs args)
    {
        List<InquiryElement> list = FormatHeroInquiryList(true);

        MultiSelectionInquiryData data = new(new TextObject(Texts.Ids.SelectWhoWillTrain).ToString(), "",
        list, true, 0, ScholarInquiryMaxSelected, new TextObject(Texts.Ids.Select).ToString(), new TextObject(Texts.Ids.Leave).ToString(), (List<InquiryElement> list) => {

            List<Hero> heroList = new();

            foreach (InquiryElement inquiryElement in list)
            {
                if (inquiryElement != null)
                {
                    if (inquiryElement.Identifier == null)
                    {
                        // "All capable party members"
                        heroList = FormatHeroList();
                        break;
                    }
                    else
                    {
                        if (inquiryElement.Identifier is Hero hero)
                        {
                            heroList.Add(hero);
                        }
                    }
                }
            }

            // nobody selected (or "All" with everyone wounded): don't start an empty training
            if (heroList.Count == 0) return;

            int scholarIndex = GetScholarIndexbySettlement(Settlement.CurrentSettlement);
            int pricePerHour = GetScholarPrice(scholarIndex);

            int totalPrice = pricePerHour * this._trainingDuration * heroList.Count;
            TextObject totalPriceTO = new(totalPrice.ToString() + "{GOLD_ICON}");

            if (ModSettings.LoggingEnabled)
            {
                EduLog.Debug("Price/h: " + pricePerHour + "  Total price: " + totalPrice + "  Final heroes [" + heroList.Count + "]: ");
                foreach (Hero hero in heroList)
                {
                    EduLog.Debug(hero.Name.ToString());
                }
            }

            this._trainingHeroList = heroList;

            TextObject scholarName = GetScholarName(scholarIndex);
            SkillObject scholarSkill = GetScholarSkill(scholarIndex);
            MBTextManager.SetTextVariable("SCHOLAR_NAME", scholarName, false);
            MBTextManager.SetTextVariable("SKILL_NAME", scholarSkill.ToString(), false);
            MBTextManager.SetTextVariable("PERSON_PRICE", (pricePerHour * this._trainingDuration).ToString(), false);
            MBTextManager.SetTextVariable("TOTAL_PRICE", totalPriceTO.ToString(), false);
            MBTextManager.SetTextVariable("PARTICIPANT_NUMBER", heroList.Count.ToString(), false);

            if (totalPrice > Hero.MainHero.Gold)
            {
                TextObject title = new(Texts.Ids.NotEnoughGold);
                TextObject text = new(Texts.Ids.PricePerPersonWith);
                TextObject aText = new(Texts.Ids.IllBeBack);
                InformationManager.ShowInquiry(new InquiryData(title.ToString(), text.ToString(), true, false, aText.ToString(), "",
                null, null, TrainingNotEnoughGoldSound), false);
            }
            else
            {
                // confirmation popup
                TextObject title = new(Texts.Ids.StartTraining);
                TextObject text = new(Texts.Ids.IsReadyToStart);
                TextObject aText = new(Texts.Ids.LetsDoThis);
                TextObject nText = new(Texts.Ids.IChangedMyMind);
                InformationManager.ShowInquiry(new InquiryData(title.ToString(), text.ToString(), true, true, aText.ToString(), nText.ToString(), delegate ()
                {
                    this._startTimeOfTraining = CampaignTime.Now;
                    this._inTraining = true;
                    this._trainingInterrupted = 0;
                    GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, -1 * totalPrice, false);
                    GameMenu.SwitchToMenu(GameIds.ScholarTrainingWaitMenu);
                }, delegate ()
                {
                }, ""), false);
            }

        }, (List<InquiryElement> list) => { }, "");

        MBInformationManager.ShowMultiSelectionInquiry(data);
    }

    private bool scholar_menu_leave_on_condition(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Leave;
        return true;
    }

    private void scholar_training_wait_on_init(MenuCallbackArgs args)
    {
        // the scholar may move to another settlement during training (daily migration), so use the saved index
        int scholarIndex = this._trainingScholarIndex >= 0 ? this._trainingScholarIndex : GetScholarIndexbySettlement(Settlement.CurrentSettlement);
        MBTextManager.SetTextVariable("SCHOLAR_NAME", GetScholarName(scholarIndex).ToString(), false);
        MBTextManager.SetTextVariable("SKILL_NAME", GetScholarSkill(scholarIndex).ToString(), false);
        MBTextManager.SetTextVariable("SCHOLAR_LEVEL", GetScholarLevel(scholarIndex).ToString(), false);
        MBTextManager.SetTextVariable("TRAINING_INFO", new TextObject(Texts.Ids.TrainingBy), false);

        args.MenuContext.SetBackgroundMeshName(GetScholarImage(scholarIndex));

        // resume from the elapsed time when the menu is re-opened (e.g. after loading a save)
        float initialProgress = (float)this._startTimeOfTraining.ElapsedHoursUntilNow / (float)this._trainingDuration;
        if (initialProgress < 0f) initialProgress = 0f;
        if (initialProgress > 1f) initialProgress = 1f;
        args.MenuContext.GameMenu.SetTargetedWaitingTimeAndInitialProgress((float)this._trainingDuration, initialProgress);
    }

    private void scholar_training_wait_on_tick(MenuCallbackArgs args, CampaignTime dt)
    {
        args.MenuContext.GameMenu.SetProgressOfWaitingInMenu((float)this._startTimeOfTraining.ElapsedHoursUntilNow / (float)this._trainingDuration);
    }

    private void scholar_training_wait_leave_on_consequence(MenuCallbackArgs args)
    {
        this._trainingInterrupted++;
        EducationMessages.ShowRed(new TextObject(Texts.Ids.TheQualityOfTraining).ToString());
        SoundEvent.PlaySound2D(TrainingInterruptSound);
    }

    private void OnTrainingEnd()
    {
        this._inTraining = false;

        TextObject msg = new(Texts.Ids.TrainingFinished);
        EducationMessages.ShowGreen(msg.ToString());

        SoundEvent.PlaySound2D(TrainingEndSound);

        int scholarIndex = this._trainingScholarIndex;
        if (scholarIndex < 0) scholarIndex = GetScholarIndexbySettlement(Settlement.CurrentSettlement);
        int trainingPrice = GetScholarPrice(scholarIndex);
        SkillObject scholarSkill = GetScholarSkill(scholarIndex);

        int totalExp = (int)((trainingPrice / EducationBalance.ScholarTrainingXpPriceDivisor * this._trainingDuration) * (1 - EducationBalance.ScholarTrainingInterruptPenalty * this._trainingInterrupted));
        if (totalExp < 0) totalExp = 0;

        if (this._trainingHeroList.Count > 0)
        {
            foreach (Hero hero in this._trainingHeroList)
            {
                hero?.HeroDeveloper?.AddSkillXp(scholarSkill, totalExp, false, true);
            }
        }

        GameMenu.SwitchToMenu(GameIds.EducationMenu);
    }

    private void OnLearningEnd()
    {
        if (_canRead > EducationBalance.MaxProgress) _canRead = EducationBalance.MaxProgress;
        SoundEvent.PlaySound2D(LearnedToReadSound);

        string popup;
        if (Hero.MainHero.IsFemale || _debug) { popup = LearnedToReadFemalePopup; }
        else { popup = LearnedToReadMalePopup; }

        CreatePopupVMLayer(Texts.Ids.YouCanRead, "", Texts.Ids.LetItBeKnown, "", popup, Texts.Ids.Continue);
        GameMenu.SwitchToMenu(GameIds.EducationMenu);
    }

    private List<Hero> FormatHeroList()
    {
        List<Hero> list = new();
        for (int i = 0; i < Hero.MainHero.PartyBelongedTo.MemberRoster.Count; i++)
        {
            CharacterObject characterAtIndex = Hero.MainHero.PartyBelongedTo.MemberRoster.GetCharacterAtIndex(i);
            if (characterAtIndex.HeroObject != null)
            {
                Hero hero = characterAtIndex.HeroObject;
                if (hero.HitPoints >= hero.MaxHitPoints / EducationBalance.ScholarTrainingMinHealthDivisor)     // >= 50% health
                {
                    list.Add(hero);
                }
            }
        }
        return list;
    }

    private List<InquiryElement> FormatHeroInquiryList(bool includeAll = false)
    {

        List<InquiryElement> list = new();

        if (includeAll)
        {
            list.Add(new InquiryElement(null, new TextObject(Texts.Ids.AllCapablePartyMembers).ToString(), null, true, ""));
        }

        for (int i = 0; i < Hero.MainHero.PartyBelongedTo.MemberRoster.Count; i++)
        {
            CharacterObject characterAtIndex = Hero.MainHero.PartyBelongedTo.MemberRoster.GetCharacterAtIndex(i);
            if (characterAtIndex.HeroObject != null)
            {
                Hero hero = characterAtIndex.HeroObject;

                bool activeItem = true;
                TextObject hint = new("");

                if (hero.MaxHitPoints / EducationBalance.ScholarTrainingMinHealthDivisor > hero.HitPoints)     // < 50% health
                {
                    activeItem = false;
                    hint = new TextObject(Texts.Ids.CantAttendWounded, null);
                }

                list.Add(new InquiryElement(hero, hero.Name.ToString(), new CharacterImageIdentifier(CharacterCode.CreateFrom(characterAtIndex)), activeItem, hint.ToString()));
            }
        }
        return list;
    }

}
