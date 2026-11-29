namespace Education.Core;

// Ids shared by several files: game menus, item and character string ids.
// Dialog tokens and menu option ids stay private in the file that registers them.
internal static class GameIds
{
    #region Vanilla menus

    internal const string TownMenu = "town";
    internal const string CastleMenu = "castle";
    internal const string VillageMenu = "village";

    #endregion

    #region Mod menus

    internal const string EducationMenu = "education_menu";
    internal const string LearnReadMenuPrefix = "education_learn_read_menu_";
    internal const string LearnReadTownMenu = "education_learn_read_menu_town";
    internal const string LearnReadTownProgressMenu = "education_learn_read_menu_town_progress";
    internal const string LearnReadVillageMenu = "education_learn_read_menu_village";
    internal const string LearnReadCastleMenu = "education_learn_read_menu_castle";
    internal const string ReadingMenu = "education_reading_menu";
    internal const string ScholarMenu = "scholar_menu";
    internal const string ScholarTrainingWaitMenu = "scholar_training_wait";

    #endregion

    #region Items and characters

    // All mod books and scrolls have string ids containing this.
    internal const string BookItemIdPart = "education_book";

    // All three book vendor templates have string ids containing this.
    internal const string BookVendorIdPart = "education_book_vendor";
    internal const string BookVendor1 = "education_book_vendor1";
    internal const string BookVendor2 = "education_book_vendor2";
    internal const string BookVendor3 = "education_book_vendor3";

    #endregion
}