namespace Education.Core;

// Gameplay numbers. Change balance here, not in the logic.
internal static partial class EducationBalance
{
    #region Shared

    // Size of the per-hero book progress arrays (books and scrolls, with room for more).
    internal const int BookProgressSlots = 100;

    // A finished book, scroll or "learn to read" is at 100 progress.
    internal const float MaxProgress = 100f;

    // Book indexes below this are books; this and above are scrolls.
    internal const int FirstScrollIndex = 19;

    // Intelligence above this does not speed up reading.
    internal const int ReadingIntelligenceCap = 10;

    // Scrolls are read this many times faster than books.
    internal const float ScrollReadingSpeedMultiplier = 3f;

    #endregion

    #region Learning rate

    // The learning rate never drops below this, so skills can still grow past the learning limit.
    internal const float MinimumLearningRate = 0.05f;

    #endregion

    #region Companions

    // Companion learning to read, per day: (INT - Base) * PerIntelligence + Flat.
    internal const float CompanionLearnToReadIntelligenceBase = 4f;
    internal const float CompanionLearnToReadPerIntelligence = 0.333f;
    internal const float CompanionLearnToReadFlat = 1f;

    // Companion reading progress, per day: (Numerator / (Base - INT * PerIntelligence)) * Multiplier.
    internal const float CompanionReadingNumerator = 100f;
    internal const float CompanionReadingBase = 80f;
    internal const float CompanionReadingPerIntelligence = 5f;
    internal const float CompanionReadingMultiplier = 0.75f;

    #endregion
}