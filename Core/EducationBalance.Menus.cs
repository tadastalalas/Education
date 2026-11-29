namespace Education.Core;

internal static partial class EducationBalance
{
    #region Menus

    // Debug cheat (education.debug): extra learn-to-read progress per paid hour, in progress points.
    internal const float LearnToReadDebugBonusPerHour = 10f;

    // Target waiting time of the reading wait menu, in hours (the bar follows the book progress).
    internal const float ReadingMenuWaitHours = 100f;

    // Scholar training XP per hero: price / Divisor * duration * (1 - Penalty * interruptions). Integer division.
    internal const int ScholarTrainingXpPriceDivisor = 5;

    // Scholar training XP lost per interruption, as a fraction of the full XP.
    internal const double ScholarTrainingInterruptPenalty = 0.2;

    // A hero can attend scholar training only with HitPoints >= MaxHitPoints / this (integer division).
    internal const int ScholarTrainingMinHealthDivisor = 2;

    #endregion
}
