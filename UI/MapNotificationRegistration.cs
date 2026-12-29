using SandBox.View.Map;
using TaleWorlds.ScreenSystem;

namespace Education.UI;

// EDU-FEATURE: "Can read" map notification | gate: always | Event: ScreenManager.OnPushScreen, tells the game's map notification list about the mod's notification
// The game adds the pending notifications of a save only after the map screen was pushed (SandBoxGameManager.OnLoadFinished), so the type is known in time.
// Every campaign and every loaded save has a new map screen with a new type list: never register only once.
internal static class MapNotificationRegistration
{
    internal static void Enable()
    {
        ScreenManager.OnPushScreen += OnPushScreen;
    }

    internal static void Disable()
    {
        ScreenManager.OnPushScreen -= OnPushScreen;
    }

    private static void OnPushScreen(ScreenBase pushedScreen)
    {
        if (pushedScreen is not MapScreen { MapNotificationView: { } view }) return;
        view.RegisterMapNotificationType(typeof(CanReadMapNotification), typeof(CanReadMapNotificationVM));
    }
}
