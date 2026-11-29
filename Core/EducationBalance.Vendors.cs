namespace Education.Core;

internal static partial class EducationBalance
{
    #region Book vendors

    // Number of book vendor heroes (Eadric, Ingeborg, Ahsan).
    internal const int BookVendorCount = 3;

    // Vendor ages at creation, years.
    internal const int EadricAge = 45;
    internal const int IngeborgAge = 25;
    internal const int AhsanAge = 61;

    // Gold each vendor gets when first spawned.
    internal const int BookVendorStartingGold = 10000;

    // Hour of day: after TavernFromHour vendors stand in the tavern, after CenterFromHour in the town center, else in the lord's hall.
    internal const int BookVendorTavernFromHour = 15;
    internal const int BookVendorCenterFromHour = 7;

    // Each week a vendor moves to a random town among this many nearest towns.
    internal const int BookVendorRelocateNearestTowns = 4;

    // Weekly restock (GiveBooksToVendors): stock is kept in [Min..Max] books, and this many books are "sold" to others each week.
    internal const int BookVendorMinBooks = 8;
    internal const int BookVendorMaxBooks = 12;
    internal const int BookVendorBooksSoldPerRestock = 3;

    // Player needs at least this much gold to open the book trade.
    internal const int BookVendorTradeMinGold = 1000;

    // Days since the last meeting before Eadric/Ingeborg give their relation bonus again.
    internal const int BookVendorRelationCooldownDays = 7;

    // Relation change on meeting: Min + random [0..Spread-1]. Ahsan loses relation on every meeting.
    internal const int EadricMeetingRelationMin = 4;
    internal const int EadricMeetingRelationSpread = 2;
    internal const int IngeborgMeetingRelationMin = 9;
    internal const int IngeborgMeetingRelationSpread = 2;
    internal const int AhsanMeetingRelation = -3;

    // Eadric skill levels.
    internal const int EadricSkillThrowing = 262;
    internal const int EadricSkillCrossbow = 211;
    internal const int EadricSkillAthletics = 226;
    internal const int EadricSkillRoguery = 249;
    internal const int EadricSkillTrade = 211;
    internal const int EadricSkillEngineering = 197;
    internal const int EadricSkillCharm = 31;
    internal const int EadricSkillSteward = 15;
    internal const int EadricSkillLeadership = 22;

    // Ingeborg skill levels.
    internal const int IngeborgSkillTwoHanded = 255;
    internal const int IngeborgSkillAthletics = 276;
    internal const int IngeborgSkillScouting = 189;
    internal const int IngeborgSkillCharm = 231;
    internal const int IngeborgSkillTrade = 171;
    internal const int IngeborgSkillMedicine = 183;
    internal const int IngeborgSkillSteward = 17;
    internal const int IngeborgSkillLeadership = 25;

    // Ahsan skill levels.
    internal const int AhsanSkillOneHanded = 265;
    internal const int AhsanSkillAthletics = 251;
    internal const int AhsanSkillRiding = 177;
    internal const int AhsanSkillTactics = 254;
    internal const int AhsanSkillTrade = 224;
    internal const int AhsanSkillLeadership = 163;
    internal const int AhsanSkillCharm = 11;
    internal const int AhsanSkillSteward = 18;

    #endregion

    #region Taverns

    // Gold the tavern keeper asks for a book vendor's location. Keep in sync with the "5 {GOLD_ICON}" explanation in EducationBehaviour.Dialogs.cs.
    internal const int TavernVendorLocationPrice = 5;

    // Gold the tavern keeper asks for scholars' locations. Keep in sync with the "15 {GOLD_ICON}" explanation in EducationBehaviour.Dialogs.cs.
    internal const int TavernScholarLocationPrice = 15;

    // Tavern keeper knows about book vendors in this many nearest towns.
    internal const int TavernVendorNearestTowns = 10;

    // Scholars in this many nearest settlements get marked on the map.
    internal const int TavernScholarMarkNearestSettlements = 20;

    #endregion
}
