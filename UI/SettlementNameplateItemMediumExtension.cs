using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace Education.UI;

// EDU-FEATURE: Scholar icon on settlement nameplates | gate: always | Append: book icon in the Medium nameplate events list
[PrefabExtension("SettlementNameplateItemMedium", SettlementNameplateBookIcon.EventsListPanelXPath)]
internal class SettlementNameplateItemMediumExtension : PrefabExtensionInsertPatch
{
    private readonly XmlDocument _document = SettlementNameplateBookIcon.Create();

    public override InsertType Type => InsertType.Append;

    [PrefabExtensionXmlDocument]
    public XmlDocument GetPrefabExtension() => _document;
}