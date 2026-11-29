using System;
using System.Collections.Generic;
using Education.Diagnostics;
using Education.UI;
using HarmonyLib;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map;

namespace Education.Patches;

// EDU-FEATURE: "Can read" map notification | gate: always | Postfix: registers the mod's notification type with its VM
[HarmonyPatch(typeof(MapNotificationVM), "PopulateTypeDictionary")]
internal static class MapNotificationVMPatch
{
    private static readonly AccessTools.FieldRef<MapNotificationVM, Dictionary<Type, Type>>? ItemConstructors =
        AccessTools.FieldRefAccess<MapNotificationVM, Dictionary<Type, Type>>("_itemConstructors");

    private static void Postfix(MapNotificationVM __instance)
    {
        if (ItemConstructors == null)
        {
            EduLog.Warn("MapNotificationVM._itemConstructors not found; the \"Can read\" notification cannot open the Book Stash.");
            return;
        }

        ItemConstructors(__instance)[typeof(CanReadMapNotification)] = typeof(CanReadMapNotificationVM);
    }
}