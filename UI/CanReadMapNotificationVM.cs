using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapNotificationTypes;
using TaleWorlds.Engine;

namespace Education.UI;

// EDU-FEATURE: "Can read" map notification | gate: always | opens the Book Stash when clicked
public class CanReadMapNotificationVM : MapNotificationItemBaseVM
{
    // Our brush style. Kept from LT_Education: other mods' notification brushes reference it.
    private const string NotificationId = "lte_can_read";
    private const string InspectSound = "event:/ui/notification/quest_start";

    public CanReadMapNotificationVM(CanReadMapNotification data) : base(data)
    {
        NotificationIdentifier = NotificationId;
        _onInspect = OnInspect;
    }

    private static void OnInspect()
    {
        SoundEvent.PlaySound2D(InspectSound);
        UIManager.Instance.ShowWindow(UIManager.BookStashWindowId);
    }
}