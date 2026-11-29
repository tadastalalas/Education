using Education.Core;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace Education.Data;

// Used only when MCM is loaded. The only file that may use MCM types.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Changing it resets every player's saved settings.
    private const string SettingsId = "Education";
    private const string SaveFormat = "json2";

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    // "Technical settings" is always the last group and "Logging for debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 0, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 0)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;
}