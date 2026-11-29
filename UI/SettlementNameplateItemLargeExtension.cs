using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace Education.UI;

// EDU-FEATURE: Scholar icon on settlement nameplates | gate: always | Append: book icon in the Large nameplate events list
[PrefabExtension("SettlementNameplateItemLarge", SettlementNameplateBookIcon.EventsListPanelXPath)]
internal class SettlementNameplateItemLargeExtension : PrefabExtensionInsertPatch
{
    private readonly XmlDocument _document = SettlementNameplateBookIcon.Create();

    public override InsertType Type => InsertType.Append;

    [PrefabExtensionXmlDocument]
    public XmlDocument GetPrefabExtension() => _document;
}