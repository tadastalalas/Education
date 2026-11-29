using System;
using Education.Diagnostics;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace Education.Core;

// Player-visible messages only (chat log and top-center notifications). Diagnostics go to EduLog, never here.
// Based on Kaoses Common: https://github.com/lazeras/KaosesCommon/blob/e16484b8396d93ca478d201cc7cbda66fec4b1a5/KaosesCommon/Utils/IM.cs#L218
internal static class EducationMessages
{
    private const string White = "#FFFFFFFF";
    private const string Green = "#42FF00FF";
    private const string Red = "#FF0042FF";
    private const string Blue = "#4242FFFF";
    private const string Grey = "#AAAAAAFF";
    private const string AlertRed = "#ED4337FF";

    // message may be a "{=id}text" string: it is localized here.
    internal static void Show(string message, string color = White)
    {
        string text = new TextObject(message).ToString();
        try
        {
            InformationManager.DisplayMessage(new InformationMessage(text, Color.ConvertStringToColor(color)));
        }
        catch (Exception ex)
        {
            EduLog.Error("Could not show the message (length " + text.Length + "): " + text, ex);
        }
    }

    internal static void ShowGreen(string message) => Show(message, Green);

    internal static void ShowRed(string message) => Show(message, Red);

    internal static void ShowBlue(string message) => Show(message, Blue);

    internal static void ShowGrey(string message) => Show(message, Grey);

    internal static void ShowAlert(string message) => Show(message, AlertRed);

    // Yellow notification at the top-center, like a relation change.
    internal static void AddQuickNotificationWithSound(TextObject content, BasicCharacterObject? announcer = null, string? soundEventPath = null) =>
        MBInformationManager.AddQuickInformation(content, 0, announcer, null, soundEventPath ?? string.Empty);
}