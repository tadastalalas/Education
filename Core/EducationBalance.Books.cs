namespace Education.Core;

internal static partial class EducationBalance
{
    #region General

    // Number of books and scrolls in the mod (indexes 1..this).
    internal const int BooksInMod = 36;

    // Number of scholars on the map.
    internal const int TotalScholars = 72;

    // Party scout skill needed to see scholar icons on settlement nameplates.
    internal const int ScholarIconsScoutingLevel = 200;

    // Length of one scholar training, hours.
    internal const int ScholarTrainingDurationHours = 8;

    // Rest needed between two scholar trainings, hours.
    internal const int DefaultScholarTrainingRestHours = 10;

    // Rest between scholar trainings while console debug is on, hours.
    internal const int DebugScholarTrainingRestHours = 0;

    // Price to learn to read, gold per hour.
    internal const int LearnToReadPricePerHour = 10;

    // Minimum intelligence to be able to learn to read.
    internal const int MinIntelligenceToRead = 3;

    // Minimum intelligence to learn to read while console debug is on.
    internal const int DebugMinIntelligenceToRead = 2;

    #endregion

    #region Books and reading

    // Player learning to read, progress per hour: (INT - Base) * PerIntelligence + Flat.
    internal const float PlayerLearnToReadIntelligenceBase = 4f;
    internal const float PlayerLearnToReadPerIntelligence = 0.2f;
    internal const float PlayerLearnToReadFlat = 1f;

    // Player reading progress per day while travelling (not reading in the menu).
    internal const float PassiveReadingProgressPerDay = 0.5f;

    // Max distance to the last visited village to still count as reading inside it (usually < 1, plus a margin).
    internal const float VillageReadingMaxDistance = 1.05f;

    // Intelligence below this reads at the same (slowest) speed.
    internal const int ReadingIntelligenceFloor = 2;

    // Days to read a book with intelligence at the floor / at the cap.
    internal const float ReadingDaysAtMinIntelligence = 15f;
    internal const float ReadingDaysAtMaxIntelligence = 3f;

    // Hours in a day, to turn reading days into progress per hour.
    internal const int ReadingHoursPerDay = 24;

    // Extra reading progress per hour while console debug is on.
    internal const float DebugReadingProgressPerHour = 10f;

    // Reading progress is shown every this many hours.
    internal const int ReadingLogIntervalHours = 6;

    // Skill thresholds for the skill gain of a finished book or scroll (skill value above).
    internal const int ReadingSkillNoGainAbove = 300;
    internal const int ReadingSkillTier4Above = 250;
    internal const int ReadingSkillTier3Above = 200;
    internal const int ReadingSkillTier2Above = 150;
    internal const int ReadingSkillTier1Above = 100;

    // Skill gain of a finished book: value +- spread, per skill tier.
    internal const int BookSkillGainBase = 30;
    internal const int BookSkillGainBaseSpread = 3;
    internal const int BookSkillGainTier1 = 20;
    internal const int BookSkillGainTier1Spread = 2;
    internal const int BookSkillGainTier2 = 15;
    internal const int BookSkillGainTier2Spread = 1;
    internal const int BookSkillGainTier3 = 10;
    internal const int BookSkillGainTier3Spread = 1;
    internal const int BookSkillGainTier4 = 5;
    internal const int BookSkillGainTier4Spread = 1;

    // Skill gain of a finished scroll: value +- spread, per skill tier (tier 4 has no spread).
    internal const int ScrollSkillGainBase = 10;
    internal const int ScrollSkillGainBaseSpread = 2;
    internal const int ScrollSkillGainTier1 = 8;
    internal const int ScrollSkillGainTier1Spread = 1;
    internal const int ScrollSkillGainTier2 = 5;
    internal const int ScrollSkillGainTier2Spread = 1;
    internal const int ScrollSkillGainTier3 = 3;
    internal const int ScrollSkillGainTier3Spread = 1;
    internal const int ScrollSkillGainTier4 = 1;

    #endregion
}
