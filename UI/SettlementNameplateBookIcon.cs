using System.Xml;

namespace Education.UI;

// Scholar book icon appended to the settlement nameplates (Small / Medium / Large extensions).
internal static class SettlementNameplateBookIcon
{
    internal const string Xml = "<Widget IsVisible=\"@IsInRange\"> <Children> <Widget WidthSizePolicy=\"Fixed\" HeightSizePolicy=\"Fixed\" SuggestedWidth=\"14\" SuggestedHeight=\"9\" PositionXOffset=\"-20\" PositionYOffset=\"@BookIconYOffset\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Center\" Sprite=\"education_book_map_icon\" AlphaFactor=\"0.9\" IsEnabled=\"false\" IsVisible=\"@HasScholar\"/> </Children> </Widget>";
    internal const string EventsListPanelXPath = "descendant::ListPanel[@Id='EventsListPanel']";

    // Icon vertical offset by settlement type, pixels.
    internal const int TownBookIconYOffset = 40;
    internal const int CastleBookIconYOffset = 35;
    internal const int VillageBookIconYOffset = 30;

    internal static XmlDocument Create()
    {
        XmlDocument document = new();
        document.LoadXml(Xml);
        return document;
    }
}