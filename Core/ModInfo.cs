using System;
using System.IO;

namespace Education.Core;

internal static class ModInfo
{
    internal const string ModuleId = "Education";
    // Never equal to ModuleId: Bannerlord.ModuleLoader patches under the ModuleId, and UnpatchAll(HarmonyId) must not remove those patches.
    // Kept exception: released id "education" differs from "Education" by case only (Harmony ids compare case-sensitively). Do not change the case.
    internal const string HarmonyId = "education";
    internal const string UIExtenderId = "education";
    internal const string ConfigurationFileName = "ModConfiguration.xml";
    internal const string LogFolderName = "logs";

    private static string? _moduleRoot;

    internal static string ModuleRoot => _moduleRoot ??= ResolveModuleRoot();

    internal static string Version => typeof(ModInfo).Assembly.GetName().Version?.ToString() ?? string.Empty;

    private static string ResolveModuleRoot()
    {
        // <Module>\bin\<Platform>\*.dll -> <Module>
        string location = typeof(ModInfo).Assembly.Location;
        string? binFolder = string.IsNullOrEmpty(location) ? null : Path.GetDirectoryName(location);
        if (binFolder is { Length: > 0 }) return Path.GetFullPath(Path.Combine(binFolder, "..", ".."));

        // The DLL was loaded without a file path: <game>\bin\<Platform>\ -> <game>\Modules\<ModuleId>
        return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Modules", ModuleId));
    }
}