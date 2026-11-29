using System;
using System.Collections.Generic;
using Education.Core;
using Education.Data;
using Education.Diagnostics;
using Education.UI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace Education.Behaviors;

// EDU-FEATURE: Companions learn to read and read books from the party stash on their own | gate: always
public class Companions
{

    private List<CompanionEducationData> _companionEducationData;

    public Companions(List<CompanionEducationData> companionEducationData) 
    {
        _companionEducationData = companionEducationData;
    }

    // Runs daily: no LINQ, no allocations in loops.
    public void ProcessCompanionsEducation()
    {

        if (ModSettings.LoggingEnabled) EduLog.Debug("ProcessCompanionsEducation");

        List<Hero> heroList = EducationHelpers.GetPartyCompanionsList();

        ReturnBooksFromHeroesWhoLeftClan(heroList);

        if (heroList.Count == 0) return;

        for (int h = 0; h < heroList.Count; h++)
        {
            Hero hero = heroList[h];
            CompanionEducationData heroData = GetCompanionEducationData(hero);

            int heroINT = hero.GetAttributeValue(DefaultCharacterAttributes.Intelligence);
            if (heroINT > EducationBalance.ReadingIntelligenceCap) heroINT = EducationBalance.ReadingIntelligenceCap;

            if (heroData.CanRead < EducationBalance.MaxProgress)
            {

                if (heroINT < EducationBehaviour.Instance.GetMinINTToRead())
                {
                    if (ModSettings.LoggingEnabled) EduLog.Debug(hero.Name.ToString() + " too stupid to learn to read, INT: " + heroINT.ToString());
                    continue;
                }

                // companion learning to read
                float progress = (heroINT - EducationBalance.CompanionLearnToReadIntelligenceBase) * EducationBalance.CompanionLearnToReadPerIntelligence + EducationBalance.CompanionLearnToReadFlat;
                heroData.CanRead += progress;
                if (heroData.CanRead >= EducationBalance.MaxProgress)
                {
                    heroData.CanRead = EducationBalance.MaxProgress;

                    TextObject msg = new(Texts.Ids.LearnedHowToRead);
                    msg.SetTextVariable("HERO_NAME", hero.Name.ToString());
                    EducationMessages.ShowGreen(msg.ToString());
                   
                    Campaign.Current.CampaignInformationManager.NewMapNoticeAdded(new CanReadMapNotification(msg));
                }
                else
                {
                    if (ModSettings.LoggingEnabled) EduLog.Debug(hero.Name.ToString() + " learning to read, progress: " + heroData.CanRead.ToString());
                }

            }
            else
            {

                int bookIndex = heroData.BookInProgress;

                // not reading anything - continue
                if (bookIndex == -1)
                {
                    if (ModSettings.LoggingEnabled) EduLog.Debug(hero.Name.ToString() + " is not reading anything");
                    continue;
                }

                if (bookIndex < 0 || bookIndex >= EducationBalance.BookProgressSlots)
                {
                    EducationBehaviour.Instance.HeroStopReadingAndReturnBookToParty(hero);
                    continue;
                }

                // does companion have this book that he is reading?
                if (!EducationBehaviour.Instance.HeroHasBook(hero, bookIndex))
                {
                    if (ModSettings.LoggingEnabled) EduLog.Debug(hero.Name.ToString() + " lost the book");
                    heroData.BookInProgress = -1;
                    continue;
                }

                if (heroData.BookProgress[bookIndex] < EducationBalance.MaxProgress)
                { 
                    // actual reading process
                    float progress = (EducationBalance.CompanionReadingNumerator / (EducationBalance.CompanionReadingBase - (heroINT * EducationBalance.CompanionReadingPerIntelligence))) * EducationBalance.CompanionReadingMultiplier;

                    if (bookIndex >= EducationBalance.FirstScrollIndex) progress *= EducationBalance.ScrollReadingSpeedMultiplier;

                    heroData.BookProgress[bookIndex] += progress;

                    if (ModSettings.LoggingEnabled) EduLog.Debug(hero.Name.ToString() + " reading book [" + bookIndex.ToString() + "], progress: " + heroData.BookProgress[bookIndex].ToString());
                }

                // finish book/scroll
                if (heroData.BookProgress[bookIndex] >= EducationBalance.MaxProgress)
                {
                    heroData.BookProgress[bookIndex] = EducationBalance.MaxProgress;

                    if (bookIndex < EducationBalance.FirstScrollIndex)
                    {
                        EducationBehaviour.Instance.FinishBook(hero, bookIndex);
                    }
                    else
                    {
                        EducationBehaviour.Instance.FinishScroll(hero, bookIndex);
                    }

                    // return book on finish
                    EducationBehaviour.Instance.HeroStopReadingAndReturnBookToParty(hero);

                    // if Auto-Read enabled
                    CompanionSelectNextBook(hero);
                }

            }

        }

    }

    // A reader who died or left the player's clan would keep the party's book forever - give it back.
    // Readers temporarily away (governor, own party) keep it; their reading just pauses.
    private void ReturnBooksFromHeroesWhoLeftClan(List<Hero> partyCompanions)
    {
        for (int i = 0; i < _companionEducationData.Count; i++)
        {
            CompanionEducationData data = _companionEducationData[i];
            if (data.BookInProgress == -1) continue;
            if (IsHeroInList(partyCompanions, data.Id)) continue;

            Hero? hero = FindHeroById(data.Id);
            if (hero == null)
            {
                data.BookInProgress = -1;
                continue;
            }
            if (hero == Hero.MainHero) continue;
            if (hero.IsAlive && hero.Clan == Clan.PlayerClan) continue;

            if (ModSettings.LoggingEnabled) EduLog.Debug(hero.Name.ToString() + " left the clan, book returned");
            EducationBehaviour.Instance.HeroStopReadingAndReturnBookToParty(hero);
        }
    }

    private static bool IsHeroInList(List<Hero> heroList, MBGUID id)
    {
        for (int i = 0; i < heroList.Count; i++)
        {
            if (heroList[i].Id == id) return true;
        }
        return false;
    }

    private static Hero? FindHeroById(MBGUID id)
    {
        MBReadOnlyList<Hero> aliveHeroes = Hero.AllAliveHeroes;
        for (int i = 0; i < aliveHeroes.Count; i++)
        {
            if (aliveHeroes[i].Id == id) return aliveHeroes[i];
        }
        MBReadOnlyList<Hero> deadOrDisabledHeroes = Hero.DeadOrDisabledHeroes;
        for (int i = 0; i < deadOrDisabledHeroes.Count; i++)
        {
            if (deadOrDisabledHeroes[i].Id == id) return deadOrDisabledHeroes[i];
        }
        return null;
    }

    public void CompanionComesOfAge(Hero hero)
    {
        if (ModSettings.LoggingEnabled) EduLog.Debug("CompanionComesOfAge: " + hero.Name.ToString());

        CompanionEducationData heroData = GetCompanionEducationData(hero);

        int heroINT = hero.GetAttributeValue(DefaultCharacterAttributes.Intelligence);

        if (heroINT >= EducationBehaviour.Instance.GetMinINTToRead())
        {
            heroData.CanRead = EducationBalance.MaxProgress;
            if (ModSettings.LoggingEnabled) EduLog.Debug(hero.Name.ToString() + " INT: " + heroINT.ToString() + " - can read!");
        }
    }

    public void CompanionSelectNextBook(Hero hero)
    {
        if (hero == Hero.MainHero) return;  // only manual for main hero
        if (GetCompanionAutoRead(hero) == 0) return;    // no auto-read enabled

        // get all the books the party has
        List<ItemObject> partyBooks = EducationBehaviour.Instance.GetUniquePartyBooks(0);
        if (partyBooks.Count == 0) return;  // party has no books

        CompanionEducationData heroData = GetCompanionEducationData(hero);
        if (heroData.BookInProgress != -1) return;  // still reading other book

        List<ItemObject> notReadBooks = new();

        // remove the books companion already completed
        for (int i = 0; i < partyBooks.Count; i++)
        {
            ItemObject book = partyBooks[i];
            int bookIndex = EducationBehaviour.Instance.GetBookIndex(book.StringId);
            if (heroData.BookProgress[bookIndex] < EducationBalance.MaxProgress)
            {
                notReadBooks.Add(book);
            }
        }
        if (notReadBooks.Count == 0) return;    // all books the party has are completed

        // select random from the remaining ones
        Random rand = new();
        ItemObject selectedBook = notReadBooks[rand.Next(notReadBooks.Count)];
        if (selectedBook == null) return;   // just in case

        EducationBehaviour.Instance.HeroSelectBookToRead(hero, selectedBook);

    }

    private CompanionEducationData GetCompanionEducationData(Hero hero)
    {
        // runs from the daily companion loop: no lambda/LINQ
        CompanionEducationData? heroData = null;
        if (hero != Hero.MainHero)
        {
            for (int i = 0; i < _companionEducationData.Count; i++)
            {
                if (_companionEducationData[i].Id == hero.Id)
                {
                    heroData = _companionEducationData[i];
                    break;
                }
            }
        }

        if (heroData == null)
        {
            heroData = new CompanionEducationData(hero.Id);
            _companionEducationData.Add(heroData);
            if (ModSettings.LoggingEnabled) EduLog.Debug(hero.Name.ToString() + " created");
        }

        return heroData;
    }

    public int GetCompanionAutoRead(Hero hero)
    {
        CompanionEducationData heroData = GetCompanionEducationData(hero);
        return heroData.AutoRead;
    }

    public void SetCompanionAutoRead(Hero hero, int val)
    {
        CompanionEducationData heroData = GetCompanionEducationData(hero);
        heroData.AutoRead = val;
    }

    public float GetCompanionCanRead(Hero hero)
    {
        CompanionEducationData heroData = GetCompanionEducationData(hero);
        return heroData.CanRead;
    }

    public int GetCompanionBookInProgress(Hero hero)
    {
        CompanionEducationData heroData = GetCompanionEducationData(hero);
        return heroData.BookInProgress;
    }

    public float GetCompanionBookProgress(Hero hero, int bookIndex)
    {
        CompanionEducationData heroData = GetCompanionEducationData(hero);
        return heroData.BookProgress[bookIndex];
    }

    public void CompanionStartReadBook(Hero hero, int bookIndex)
    {
        CompanionEducationData heroData = GetCompanionEducationData(hero);
        heroData.BookInProgress = bookIndex;
    }

    public void CompanionStopReadBook(Hero hero)
    {
        CompanionEducationData heroData = GetCompanionEducationData(hero);
        heroData.BookInProgress = -1;
    }

}
