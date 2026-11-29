Education: workspace instructions. They override the global file.

- <Prefix>: EDU (Edu in type names). <Root> namespace and ModuleId: Education.
- Logger: `Diagnostics\EduLog.cs` (Debug / Warn / Error). Player messages: `Core\EducationMessages.cs`.
- PatchAll and UIExtender registration run in `SubModule.OnSubModuleLoad`.
- `Core\ModInfo.cs` holds the ModuleId, file and folder names and the module root path.
- Gameplay numbers: `Core\EducationBalance*.cs` (partial, one file per area). Shared menu/item/character ids: `Core\GameIds.cs`.
- Kept exception: the campaign behavior class stays `EducationBehaviour` (British spelling). Renaming it breaks saves.
- Kept exception: SyncData keys stay unprefixed (`bookProgress`, `canRead`, ...). They are released; renaming them breaks saves.
- Kept exception: save definer base id 1885468684 (`CompanionEducationData` = 1, `CanReadMapNotification` = 10). Append only.
- Kept exception: existing text ids are `EDU0000000`..`EDU0000350`. Never rename them. New ids use EDU_ + 7 random characters.
- Kept exception: Harmony and UIExtender id "education"; console command `education.debug`.
- Kept exception: sprite categories `ui_lt_books`, `ui_lte_scholars`, `ui_lt_education_menu_bg`, `ui_lt_education_popups`
  and mesh `lt_book_mesh` are baked into `_Module\AssetPackages\pack0.tpac`. Renaming needs a Modding Kit rebuild.
- Kept exception: map notification brush/style `lte_can_read` and sprite `lte_can_read_notification`. Other mods'
  `Map.Notification.Type.Circle.Image` brushes reference them; never rename.
- `_debug` (console `education.debug 1`) is a cheat switch only. Diagnostics go to EduLog behind ModSettings.LoggingEnabled.