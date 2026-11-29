namespace Education.Core;

internal static partial class EducationBalance
{
    #region Scholars

    // Scholar levels per skill (Novice, Intermediate, Advanced, Expert); scholar index % this = level, / this = skill.
    internal const int ScholarLevelCount = 4;

    // Scholar training price per hour, gold, by level.
    internal const int ScholarPriceNovice = 250;
    internal const int ScholarPriceIntermediate = 500;
    internal const int ScholarPriceAdvanced = 1000;
    internal const int ScholarPriceExpert = 2000;

    // Fallback scholar training price per hour, gold (unknown level).
    internal const int ScholarPriceDefault = 500;

    // Every day, total scholars / this many scholar moves are attempted.
    internal const int ScholarDailyMoveDivisor = 7;

    // How many nearest settlements are searched when asking where scholars are.
    internal const int ScholarNearbySettlementsSearched = 20;

    #endregion

    #region Tutelage

    // Tutelage needs at least this many heroes in the party (tutor + student).
    internal const int TutelageMinPartyHeroes = 2;

    // Base daily tutelage XP = tutor skill / this.
    internal const int TutelageSkillToXpDivisor = 10;

    // Tutor charm at this value doubles the base XP (charm adds charm / this of the base XP).
    internal const int TutelageCharmForDoubleXp = 300;

    // No tutelage below this relation; between this and 0 the XP drops linearly to nothing.
    internal const int TutelageMinRelation = -50;

    // Student XP = XP * (Social + Intelligence) / Divisor * Multiplier.
    internal const int TutelageAttributeDivisor = 20;
    internal const float TutelageXpMultiplier = 0.75f;

    #endregion

    #region Weapon parts

    // How many weapon parts a smith offers at most (refreshed daily).
    internal const int WeaponPartsMaxOffers = 10;

    // Weapon part names longer than this are shortened in the trade list, characters.
    internal const int WeaponPartNameMaxLength = 30;

    // Base unlock price per weapon part tier, gold.
    internal const int WeaponPartPriceTier1 = 2000;
    internal const int WeaponPartPriceTier2 = 20000;
    internal const int WeaponPartPriceTier3 = 50000;
    internal const int WeaponPartPriceTier4 = 130000;
    internal const int WeaponPartPriceTier5 = 300000;

    // Base unlock price for any other tier, gold.
    internal const int WeaponPartPriceDefault = 1000000;

    // Trade, Smithing and Charm above this give no extra discount.
    internal const int WeaponPartDiscountSkillCap = 300;

    // Each skill (Trade, Smithing, Charm) gives 1% discount per this many points.
    internal const float WeaponPartDiscountSkillPerPercent = 15f;

    // Full price, percent.
    internal const float WeaponPartFullPricePercent = 100f;

    // Without Banner Kings the unlock price is divided by this.
    internal const int WeaponPartPriceDivisorWithoutBannerKings = 2;

    #endregion
}
