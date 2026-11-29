using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Education.Core;
using Education.Diagnostics;
using Education.UI;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Localization;

namespace Education.Behaviors;

// EDU-FEATURE: Reading books and scrolls raises skills; book vendors restock every week | gate: always
public partial class EducationBehaviour : CampaignBehaviorBase
{
    // Popup sprite of a finished book is this + book index.
    private const string BookSpritePrefix = "education_book";
    private const string BookFinishedSound = "event:/ui/notification/peace";

    // Item string ids of books and scrolls; book index N is entry N - 1.
    private static readonly string[] BookStringIds =
    {
        "education_book_onehanded1",
        "education_book_twohanded1",
        "education_book_polearm1",
        "education_book_bow1",
        "education_book_crossbow1",
        "education_book_throwing1",
        "education_book_riding1",
        "education_book_ahthletics1",
        "education_book_smithing1",
        "education_book_scouting1",
        "education_book_tactics1",
        "education_book_roguery1",
        "education_book_charm1",
        "education_book_leadership1",
        "education_book_trade1",
        "education_book_steward1",
        "education_book_medicine1",
        "education_book_engineering1",

        "education_book_onehanded2",
        "education_book_twohanded2",
        "education_book_polearm2",
        "education_book_bow2",
        "education_book_crossbow2",
        "education_book_throwing2",
        "education_book_riding2",
        "education_book_ahthletics2",
        "education_book_smithing2",
        "education_book_scouting2",
        "education_book_tactics2",
        "education_book_roguery2",
        "education_book_charm2",
        "education_book_leadership2",
        "education_book_trade2",
        "education_book_steward2",
        "education_book_medicine2",
        "education_book_engineering2",
    };

    private void MarkReadBooks()
    {
        for (int i = 1; i <= _booksInMod; i++)
        {
            MarkBookItemAsRead(i);
        }
    }

    private void MarkBookItemAsRead(int bookIndex)
    {
        if (bookIndex < 1 || bookIndex > _booksInMod) return;   // wrong book
        if (_bookProgress[bookIndex] < EducationBalance.MaxProgress) return;     // book is not finished yet

        ItemObject bookItem = GetBookItem(bookIndex);

        if (bookItem == null) return; // can't find our book

        TextObject readTO = new(Texts.Ids.ReadMarker);
        string readSuffix = readTO.ToString();
        if (!bookItem.Name.ToString().EndsWith(readSuffix)) {
            // ItemObject.Name has a private setter
            PropertyInfo propertyInfo = AccessTools.Property(typeof(ItemObject), "Name");
            MethodInfo setter = propertyInfo.GetSetMethod(true);
            TextObject newItemName = new(bookItem.Name + readSuffix);
            setter.Invoke(bookItem, new object[] { newItemName });
        }
    }

    public ItemObject GetBookItem(int bookIndex)
    {
        return TaleWorlds.ObjectSystem.MBObjectManager.Instance.GetObject<ItemObject>(GetBookStringId(bookIndex));
    }

    private void InitBookList()
    {
        // TODO: rewrite to be ordered by bookIndex
        _bookList = (from x in Items.All where x.StringId.Contains(GameIds.BookItemIdPart) select x).ToList();
    }

    private void GiveBooksToVendors()
    {

        if (_vendorList == null || _bookList == null) return;

        int bookCount = _bookList.Count - 1; // remove testing book

        if (bookCount < 1)
        {
            EducationMessages.ShowRed(Texts.Ids.EducationErrorNoBooks);
            return;
        }

        Random rand = new();
        List<ItemObject> vendorBooks = new();
        for (int v = 0; v < _vendorList.Count; v++)
        {
            Hero vendor = _vendorList[v];

            vendorBooks.Clear();
            FillVendorBooks(vendor, vendorBooks);

            int count = vendorBooks.Count;
            if (ModSettings.LoggingEnabled) EduLog.Debug(vendor.FirstName.ToString() + " has books: " + count);

            // if vendor somehow got too many books, keep it manageable, it is hard to carry so many books :)
            if (count > EducationBalance.BookVendorMaxBooks)
            {
                int removeCount = count - EducationBalance.BookVendorMaxBooks;
                if (removeCount > 0)
                {
                    vendorBooks.RemoveRange(EducationBalance.BookVendorMaxBooks, removeCount);
                }
                count = vendorBooks.Count;
                if (ModSettings.LoggingEnabled) EduLog.Debug("Removed " + removeCount + " from " + vendor.FirstName.ToString() + " books left: " + count);
            }

            // remove random books from the vendor, let's say they were 'sold' to somebody else
            if (count > EducationBalance.BookVendorBooksSoldPerRestock)
            {
                for (int i = 0; i < EducationBalance.BookVendorBooksSoldPerRestock; i++)
                {
                    vendorBooks.RemoveAt(rand.Next(vendorBooks.Count));
                }
                count = vendorBooks.Count;
                if (ModSettings.LoggingEnabled) EduLog.Debug("Removed " + EducationBalance.BookVendorBooksSoldPerRestock + " books from " + vendor.FirstName.ToString() + ", books left: " + count);
            }

            // if vendor has too few books, refresh his inventory
            if (count < EducationBalance.BookVendorMinBooks)
            {

                // final count lands in [BookVendorMinBooks..BookVendorMaxBooks]
                int booksToAdd = (EducationBalance.BookVendorMinBooks - count) + rand.Next(EducationBalance.BookVendorMaxBooks - EducationBalance.BookVendorMinBooks + 1);

                string addedBooks = "";
                for (int i = 0; i < booksToAdd; i++)
                {
                    int rndBook = rand.Next(_booksInMod) + 1;
                    ItemObject rndBookItem = GetBookItem(rndBook);
                    if (rndBookItem == null) continue;
                    vendorBooks.Add(rndBookItem);
                    if (ModSettings.LoggingEnabled) addedBooks = addedBooks + " " + rndBook;
                }
                if (ModSettings.LoggingEnabled) EduLog.Debug("Added books to " + vendor.FirstName.ToString() + ": " + addedBooks);

            }

            // update vendor's special items
            vendor.SpecialItems.RemoveAll((ItemObject x) => x.StringId.Contains(GameIds.BookItemIdPart));
            for (int i = 0; i < vendorBooks.Count; i++)
            {
                vendor.SpecialItems.Add(vendorBooks[i]);
            }

            if (ModSettings.LoggingEnabled) EduLog.Debug(vendor.FirstName.ToString() + " has " + GetVendorBooksCount(vendor).ToString() + " books");
        }
    }

    // Adds the vendor's books to target, in the vendor's item order.
    private static void FillVendorBooks(Hero vendor, List<ItemObject> target)
    {
        for (int i = 0; i < vendor.SpecialItems.Count; i++)
        {
            ItemObject item = vendor.SpecialItems[i];
            if (item.StringId.Contains(GameIds.BookItemIdPart)) target.Add(item);
        }
    }

    private List<ItemObject> GetPartyBooks()
    {
        List<ItemObject> bookList = new();

        if (_bookList == null) return bookList;

        for (int b = 0; b < _bookList.Count; b++)
        {
            ItemObject item = _bookList[b];
            int bookCount = MobileParty.MainParty.ItemRoster.GetItemNumber(item);
            if (bookCount > 0)
            {
                for (int i = 0; i < bookCount; i++)
                {
                    bookList.Add(item);
                }
            }
        }
        return bookList;
    }

    // bookType 0 - books+scrolls, 1 - books, 2 - scrolls
    public List<ItemObject> GetUniquePartyBooks(int bookType = 0)
    {
        List<ItemObject> bookList = new();

        if (_bookList == null) return bookList;

        // exclusive index range
        int range1 = 0, range2 = _booksInMod + 1;
        if (bookType == 1) { range1 = 0; range2 = EducationBalance.FirstScrollIndex; }
        else if (bookType == 2) { range1 = EducationBalance.FirstScrollIndex - 1; range2 = _booksInMod + 1; }

        for (int b = 0; b < _bookList.Count; b++)
        {
            ItemObject item = _bookList[b];
            int bookIndex = GetBookIndex(item.StringId);
            if (bookIndex > range1 && bookIndex < range2)
            {
                int bookCount = MobileParty.MainParty.ItemRoster.GetItemNumber(item);
                if (bookCount > 0)
                {
                    bookList.Add(item);
                }
            }

        }
        return bookList;
    }

    static public IEnumerable<ItemObject> GetVendorBooks(Hero vendor)
    {
        IEnumerable<ItemObject> bookList = from x in vendor.SpecialItems where x.StringId.Contains(GameIds.BookItemIdPart) select x;
        return bookList;
    }

    static public int GetVendorBooksCount(Hero vendor)
    {
        if (vendor == null) return 0;
        int count = 0;
        for (int i = 0; i < vendor.SpecialItems.Count; i++)
        {
            if (vendor.SpecialItems[i].StringId.Contains(GameIds.BookItemIdPart)) count++;
        }
        return count;
    }

    //returns amount/count of all books Player's party has
    static public int GetPartyBookAmount(IEnumerable<ItemObject> bookList)
    {
        int partyBookCount = 0;
        foreach (ItemObject item in bookList)
        {
            partyBookCount += MobileParty.MainParty.ItemRoster.GetItemNumber(item);
        }
        return partyBookCount;
    }

    private float LearningToReadPerHourProgress()
    {
        float intelligence = Hero.MainHero.GetAttributeValue(DefaultCharacterAttributes.Intelligence);
        if (intelligence > EducationBalance.ReadingIntelligenceCap) intelligence = EducationBalance.ReadingIntelligenceCap;
        float progress = (intelligence - EducationBalance.PlayerLearnToReadIntelligenceBase) * EducationBalance.PlayerLearnToReadPerIntelligence + EducationBalance.PlayerLearnToReadFlat;
        return progress;
    }

    private void ReadPlayerBookPassive()
    {
        if (_canRead < EducationBalance.MaxProgress) return;
        if (_bookInProgress < 1 || _bookInProgress > _booksInMod) return;
        if (Hero.MainHero.IsPrisoner) return;

        if (!HeroHasBook(Hero.MainHero, _bookInProgress))
        {
            HeroStopReadingAndReturnBookToParty(Hero.MainHero);
            EducationMessages.ShowRed(Texts.Ids.YouDontHaveA);
            return;
        }

        _bookProgress[_bookInProgress] += EducationBalance.PassiveReadingProgressPerDay;

        if (_bookProgress[_bookInProgress] >= EducationBalance.MaxProgress)
        {
            MainHeroFinishReading();
        }

    }

    private void ReadPlayerBookActive()
    {

        if (_canRead < EducationBalance.MaxProgress) return;

        if (!_readingInMenu) return;    // read only from menu

        if (this._inTraining) return;

        Hero hero = Hero.MainHero;
        MobileParty party = hero.PartyBelongedTo;

        if (party == null) return;  // when we are captured

        bool computeIsWaiting = party.ComputeIsWaiting();

        // special case: the party is not "waiting" when reading in the village menu
        if (_readingInMenu && !computeIsWaiting && hero.CurrentSettlement != null && hero.CurrentSettlement.IsVillage) computeIsWaiting = true;

        if (_bookInProgress > -1 && _bookInProgress < _booksInMod + 1 && _bookProgress[_bookInProgress] < EducationBalance.MaxProgress &&
           !hero.IsPrisoner && computeIsWaiting && party.BesiegedSettlement == null && party.AttachedTo == null)
        {
            if (hero.CurrentSettlement == null)     // we are not in town/castle
            {
                // maybe we are in/near the village?
                //hero.CurrentSettlement == null in villages, !null in towns/castles when "waiting"
                if (party.LastVisitedSettlement != null && party.LastVisitedSettlement.IsVillage)
                {
                    float distance = Campaign.Current.Models.MapDistanceModel.GetDistance(MobileParty.MainParty, party.LastVisitedSettlement, false, MobileParty.NavigationType.Default, out _);
                    // decide if we are "inside" the village
                    if (!(distance < EducationBalance.VillageReadingMaxDistance))
                    {
                        return; // last visited village is too far
                    }
                }
                else
                {
                    return;     // last visited Settlement is not village
                }
            }
            // all good, we are in the town/castle, or using read menu in the village
        }
        else
        {
            return;
        }

        if (!HeroHasBook(Hero.MainHero, _bookInProgress))
        {
            // mark that we are not reading anything if we lost/sold the book we were reading
            HeroStopReadingAndReturnBookToParty(Hero.MainHero);
            EducationMessages.ShowRed(Texts.Ids.YouDontHaveA);
            return;
        }

        float intelligence = Hero.MainHero.GetAttributeValue(DefaultCharacterAttributes.Intelligence);
        if (intelligence < EducationBalance.ReadingIntelligenceFloor) intelligence = EducationBalance.ReadingIntelligenceFloor;
        if (intelligence > EducationBalance.ReadingIntelligenceCap) intelligence = EducationBalance.ReadingIntelligenceCap;

        // days to read go linearly from ReadingDaysAtMinIntelligence (INT floor) to ReadingDaysAtMaxIntelligence (INT cap)
        float progressPerHour = EducationBalance.MaxProgress / EducationBalance.ReadingHoursPerDay /
            (EducationBalance.ReadingDaysAtMinIntelligence
             - (EducationBalance.ReadingDaysAtMinIntelligence - EducationBalance.ReadingDaysAtMaxIntelligence) / (EducationBalance.ReadingIntelligenceCap - EducationBalance.ReadingIntelligenceFloor)
             * (intelligence - EducationBalance.ReadingIntelligenceFloor));

        if (_bookInProgress >= EducationBalance.FirstScrollIndex && _bookInProgress <= _booksInMod) progressPerHour *= EducationBalance.ScrollReadingSpeedMultiplier;

        _bookProgress[_bookInProgress] += progressPerHour;

        if (_debug) _bookProgress[_bookInProgress] += EducationBalance.DebugReadingProgressPerHour;

        float progress = (float)_bookProgress[_bookInProgress];

        if (progress < EducationBalance.MaxProgress)
        {
            // show progress only every few hours to avoid message spamming
            int hour = (int)CampaignTime.Now.CurrentHourInDay;
            if (hour % EducationBalance.ReadingLogIntervalHours == 0 && _bookList != null)
            {
                MBTextManager.SetTextVariable("READING_DATA", GetBookNameByIndex(_bookInProgress) + " [" + progress.ToString("0") + "%]", false);
                EducationMessages.Show(Texts.Ids.ReadingData);
            }

        }
        else
        {
            MainHeroFinishReading();

            GameMenu.SwitchToMenu(GameIds.EducationMenu);
        }

    }

    private void MainHeroFinishReading()
    {
        _bookProgress[_bookInProgress] = EducationBalance.MaxProgress;
        if (_bookInProgress < EducationBalance.FirstScrollIndex)
        {
            FinishBook(Hero.MainHero, _bookInProgress);
        }
        else
        {
            FinishScroll(Hero.MainHero, _bookInProgress);
        }

        MarkBookItemAsRead(_bookInProgress);

        HeroStopReadingAndReturnBookToParty(Hero.MainHero);
    }

    // center +- spread, uniform
    private static int RandomSkillIncrease(Random rand, int center, int spread)
    {
        return center + rand.Next(spread + spread + 1) - spread;
    }

    public void FinishBook(Hero hero, int bookIndex)
    {
        if (hero == null) return;
        if (bookIndex < 0 || bookIndex >= EducationBalance.FirstScrollIndex || _bookList == null) return;

        if (bookIndex == 0) bookIndex = 1;  // to avoid problems with testing book

        string bookName = GetBookNameByIndex(bookIndex);

        // Increase skills
        SkillObject skill = GetSkillByBookIndex(bookIndex);

        int skillValue = hero.GetSkillValue(skill);

        Random rand = new();

        // with slight variation to be not so boring
        int increase = RandomSkillIncrease(rand, EducationBalance.BookSkillGainBase, EducationBalance.BookSkillGainBaseSpread);
        if (skillValue > EducationBalance.ReadingSkillNoGainAbove)
        {
            increase = 0;
        }
        else if (skillValue > EducationBalance.ReadingSkillTier4Above)
        {
            increase = RandomSkillIncrease(rand, EducationBalance.BookSkillGainTier4, EducationBalance.BookSkillGainTier4Spread);
        }
        else if (skillValue > EducationBalance.ReadingSkillTier3Above)
        {
            increase = RandomSkillIncrease(rand, EducationBalance.BookSkillGainTier3, EducationBalance.BookSkillGainTier3Spread);
        }
        else if (skillValue > EducationBalance.ReadingSkillTier2Above)
        {
            increase = RandomSkillIncrease(rand, EducationBalance.BookSkillGainTier2, EducationBalance.BookSkillGainTier2Spread);
        }
        else if (skillValue > EducationBalance.ReadingSkillTier1Above)
        {
            increase = RandomSkillIncrease(rand, EducationBalance.BookSkillGainTier1, EducationBalance.BookSkillGainTier1Spread);
        }

        hero.HeroDeveloper.ChangeSkillLevel(skill, increase, true);

        if (hero == Hero.MainHero)
        {
            // stop waiting in settlement
            if (PlayerEncounter.Current != null)
            {
                PlayerEncounter.Current.IsPlayerWaiting = false;
            }

            MBTextManager.SetTextVariable("FINISHED_BOOK", bookName, false);
            EducationMessages.ShowGreen(Texts.Ids.FinishedReading);

            // show popup
            MBTextManager.SetTextVariable("BOOK_SKILL", skill.ToString(), false);
            MBTextManager.SetTextVariable("BOOK_SKILL_INC", increase.ToString(), false);
            TextObject popupText;
            if (increase > 0) popupText = new(Texts.Ids.ThatIncreasedYourSkill);
            else popupText = new(Texts.Ids.YouAreTooSkilled);
            string spriteName = BookSpritePrefix + bookIndex.ToString();
            SoundEvent.PlaySound2D(BookFinishedSound);
            EducationBehaviour.CreatePopupVMLayer(Texts.Ids.FinishedReadingLabel, "", bookName, popupText.ToString(), spriteName, Texts.Ids.Continue);
        } else
        {
            TextObject msg = new(Texts.Ids.HeroFinishedReadingBook);
            msg.SetTextVariable("HERO_NAME", hero.Name.ToString());
            msg.SetTextVariable("BOOK_NAME", bookName);
            EducationMessages.ShowGreen(msg.ToString());
        }

    }

    public void FinishScroll(Hero hero, int bookIndex)
    {

        if (hero == null) return;
        if (bookIndex < EducationBalance.FirstScrollIndex || bookIndex > _booksInMod || _bookList == null) return;

        string bookName = GetBookNameByIndex(bookIndex);

        // Increase skills
        SkillObject skill = GetSkillByBookIndex(bookIndex);

        int skillValue = hero.GetSkillValue(skill);

        Random rand = new();

        // with slight variation to be not so boring
        int increase = RandomSkillIncrease(rand, EducationBalance.ScrollSkillGainBase, EducationBalance.ScrollSkillGainBaseSpread);
        if (skillValue > EducationBalance.ReadingSkillNoGainAbove)
        {
            increase = 0;
        }
        else if (skillValue > EducationBalance.ReadingSkillTier4Above)
        {
            increase = EducationBalance.ScrollSkillGainTier4;
        }
        else if (skillValue > EducationBalance.ReadingSkillTier3Above)
        {
            increase = RandomSkillIncrease(rand, EducationBalance.ScrollSkillGainTier3, EducationBalance.ScrollSkillGainTier3Spread);
        }
        else if (skillValue > EducationBalance.ReadingSkillTier2Above)
        {
            increase = RandomSkillIncrease(rand, EducationBalance.ScrollSkillGainTier2, EducationBalance.ScrollSkillGainTier2Spread);
        }
        else if (skillValue > EducationBalance.ReadingSkillTier1Above)
        {
            increase = RandomSkillIncrease(rand, EducationBalance.ScrollSkillGainTier1, EducationBalance.ScrollSkillGainTier1Spread);
        }

        hero.HeroDeveloper.ChangeSkillLevel(skill, increase, true);

        if (hero == Hero.MainHero)
        {
            // stop waiting in settlement (if waiting)
            if (PlayerEncounter.Current != null) PlayerEncounter.Current.IsPlayerWaiting = false;

            MBTextManager.SetTextVariable("FINISHED_BOOK", bookName, false);
            EducationMessages.ShowGreen(Texts.Ids.FinishedReading);

            // show popup
            MBTextManager.SetTextVariable("BOOK_SKILL", skill.ToString(), false);
            MBTextManager.SetTextVariable("BOOK_SKILL_INC", increase.ToString(), false);
            TextObject popupText;
            if (increase > 0) popupText = new(Texts.Ids.ThatIncreasedYourSkill);
            else popupText = new(Texts.Ids.YouAreTooSkilled);
            string spriteName = BookSpritePrefix + bookIndex.ToString();
            SoundEvent.PlaySound2D(BookFinishedSound);
            EducationBehaviour.CreatePopupVMLayer(Texts.Ids.FinishedReadingLabel, "", bookName, popupText.ToString(), spriteName, Texts.Ids.Continue);
        } else
        {
            TextObject msg = new(Texts.Ids.HeroFinishedReadingBook);
            msg.SetTextVariable("HERO_NAME", hero.Name.ToString());
            msg.SetTextVariable("BOOK_NAME", bookName);
            EducationMessages.ShowGreen(msg.ToString());
        }

    }

    public bool HeroHasBook(Hero hero, int bookIndex)
    {
        if (hero == null) return false;
        if (hero.SpecialItems == null) return false;
        if (hero.SpecialItems.Count == 0) return false;

        ItemObject book = GetBookItem(bookIndex);
        if (book == null) return false;

        if (hero.SpecialItems.Contains(book)) return true;

        return false;
    }

    public void HeroStopReadingAndReturnBookToParty(Hero hero)
    {
        if (hero == null) return;

        // the reading state is always cleared, even when the book is already gone
        if (hero.SpecialItems != null && hero.SpecialItems.Count > 0 && _bookList != null)
        {
            for (int i = 0; i < _bookList.Count; i++)
            {
                ItemObject book = _bookList[i];
                if (hero.SpecialItems.Contains(book))
                {
                    hero.SpecialItems.Remove(book);

                    ItemRosterElement itemRoster = new ItemRosterElement(book, 1, null);
                    MobileParty.MainParty.ItemRoster.Add(itemRoster);
                }
            }
        }

        if (hero == Hero.MainHero)
        {
            _bookInProgress = -1;
        } else
        {
            this._companions.CompanionStopReadBook(hero);
        }
    }

    public void HeroSelectBookToRead(Hero hero, ItemObject book)
    {
        if (hero == null) return;
        if (book == null) return;
        if (MobileParty.MainParty.ItemRoster == null) return;

        // return the book already reading
        HeroStopReadingAndReturnBookToParty(hero);

        // remove book from MainParty
        ItemRosterElement itemRoster = new ItemRosterElement(book, 1, null);
        MobileParty.MainParty.ItemRoster.Remove(itemRoster);

        // add book to heroe's 'Special Items'
        hero.SpecialItems.Add(book);

        int bookIndex = GetBookIndex(book.StringId);
        if (hero == Hero.MainHero)
        {
            _bookInProgress = bookIndex;
        } else
        {
            this._companions.CompanionStartReadBook(hero, bookIndex);
        }

        TextObject willReadTO = new(Texts.Ids.WillRead);
        EducationMessages.Show(hero.FirstName.ToString() + " " + willReadTO.ToString() + " " + book.Name.ToString());

    }

    public void HeroStartReadBookFromUI(Hero hero, int bookIndex)
    {
        if (hero == null) return;
        if (bookIndex < 1 || bookIndex > _booksInMod) return;

        ItemObject book = GetBookItem(bookIndex);

        if (book == null) return;

        HeroSelectBookToRead(hero, book);
        UIManager.Instance.Refresh();
    }

    private string GetBookName(string StringId)
    {

        if (_bookList == null) return "ERROR: No book found";

        for (int i = 0; i < _bookList.Count; i++)
        {
            ItemObject book = _bookList[i];
            if (book != null && book.StringId == StringId)
            {
                return book.Name.ToString();
            }

        }
        return "ERROR: No book found";
    }

    public string GetBookNameByIndex(int index)
    {
        return GetBookName(GetBookStringId(index));
    }

    // unknown index -> the first book
    private string GetBookStringId(int index)
    {
        if (index < 1 || index > BookStringIds.Length) return BookStringIds[0];
        return BookStringIds[index - 1];
    }

    // unknown string id -> 1 (the first book)
    public int GetBookIndex(string stringId)
    {
        for (int i = 0; i < BookStringIds.Length; i++)
        {
            if (BookStringIds[i] == stringId) return i + 1;
        }
        return 1;
    }

    public int GetMinINTToRead()
    {
        return _minINTToRead;
    }

    public float HeroCanRead(Hero hero)
    {
        if (hero == null) return 0;

        if (hero == Hero.MainHero)
        {
            return _canRead;
        } else
        {
            return this._companions.GetCompanionCanRead(hero);
        }

    }

    public int GetHeroesBookInProgress(Hero hero)
    {
        if (hero == null) return -1;

        if (hero == Hero.MainHero)
        {
            return _bookInProgress;
        } else
        {
            return this._companions.GetCompanionBookInProgress(hero);
        }

    }

    public float GetHeroesBookProgress(Hero hero, int bookIndex)
    {
        if (hero == null) return 0;
        if (bookIndex < 0 || bookIndex > _booksInMod) return 0;

        if (hero == Hero.MainHero)
        {
            return _bookProgress[bookIndex];
        } else
        {
            return this._companions.GetCompanionBookProgress(hero, bookIndex);
        }

    }

    public List<ItemObject> GetAllBooks()
    {
        List<ItemObject> bookList = new();

        for (int i = 1; i < EducationBalance.FirstScrollIndex; i++)
        {
            ItemObject item = GetBookItem(i);
            if (item != null) bookList.Add(item);
        }
        return bookList;
    }

    public List<ItemObject> GetAllScrolls()
    {
        List<ItemObject> scrollList = new();

        for (int i = EducationBalance.FirstScrollIndex; i <= _booksInMod; i++)
        {
            ItemObject item = GetBookItem(i);
            if (item != null) scrollList.Add(item);
        }
        return scrollList;
    }

    public SkillObject GetSkillByBookIndex(int bookIndex)
    {
        SkillObject skill = bookIndex switch
        {
            1 => DefaultSkills.OneHanded,
            2 => DefaultSkills.TwoHanded,
            3 => DefaultSkills.Polearm,
            4 => DefaultSkills.Bow,
            5 => DefaultSkills.Crossbow,
            6 => DefaultSkills.Throwing,
            7 => DefaultSkills.Riding,
            8 => DefaultSkills.Athletics,
            9 => DefaultSkills.Crafting,
            10 => DefaultSkills.Scouting,
            11 => DefaultSkills.Tactics,
            12 => DefaultSkills.Roguery,
            13 => DefaultSkills.Charm,
            14 => DefaultSkills.Leadership,
            15 => DefaultSkills.Trade,
            16 => DefaultSkills.Steward,
            17 => DefaultSkills.Medicine,
            18 => DefaultSkills.Engineering,
            19 => DefaultSkills.OneHanded,
            20 => DefaultSkills.TwoHanded,
            21 => DefaultSkills.Polearm,
            22 => DefaultSkills.Bow,
            23 => DefaultSkills.Crossbow,
            24 => DefaultSkills.Throwing,
            25 => DefaultSkills.Riding,
            26 => DefaultSkills.Athletics,
            27 => DefaultSkills.Crafting,
            28 => DefaultSkills.Scouting,
            29 => DefaultSkills.Tactics,
            30 => DefaultSkills.Roguery,
            31 => DefaultSkills.Charm,
            32 => DefaultSkills.Leadership,
            33 => DefaultSkills.Trade,
            34 => DefaultSkills.Steward,
            35 => DefaultSkills.Medicine,
            36 => DefaultSkills.Engineering,
            _ => DefaultSkills.OneHanded,
        };
        return skill;
    }
}
