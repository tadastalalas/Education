# Education – Features & Agent Reference

Single campaign behaviour (`EducationBehaviour`, partial over `Behaviors\EducationBehaviour*.cs`) plus UI. Gameplay numbers are consts in `Core\EducationBalance*.cs` (one partial per area); shared menu/item/character ids in `Core\GameIds.cs`.
Target: netstandard2.0, C# 12, x64, Nullable enabled. One DLL per game version (1.5.7, 1.4.8, 1.4.7) loaded by Bannerlord.ModuleLoader. Version in `Education.csproj` `<Version>`.
Settings: `Core\ModSettings.cs` (MCM via `Data\MCMSettings.cs`, else `Data\ModConfiguration.cs` → `Modules\Education\ModConfiguration.xml`). Only setting: `LoggingEnabled`.

## Features

```
| Feature | Gate | Files |
|---|---|---|
| Learn to read (town scholar, 10 gold/h, progress/h = (INT-4)*0.2+1, INT capped at 10) | INT >= 3 (`_minINTToRead`), only in towns; villages/castles show a "go to town" menu | `Behaviors\EducationBehaviour.Menus.cs`, `Behaviors\EducationBehaviour.Books.cs`, `Core\EducationBalance.Books.cs` |
| Books (18, one per skill, ~+30 skill, less at high skill, 0 above 300) and scrolls (18, x3 faster, ~+10) | player `_canRead >= 100` | `Behaviors\EducationBehaviour.Books.cs`, `Core\EducationBalance.Books.cs`, `_Module\ModuleData\book_items.xml` |
| Active reading in "Manage your education" > Start reading (wait menu, hourly) | town/castle, or within 1.05 of last visited village; not prisoner, not besieging, not in army | `Behaviors\EducationBehaviour.Books.cs` (`ReadPlayerBookActive`), `Behaviors\EducationBehaviour.Menus.cs` |
| Passive reading +0.5%/day | book selected, book still held, not prisoner | `Behaviors\EducationBehaviour.Books.cs` (`ReadPlayerBookPassive`) |
| Read books get " [Read]" name suffix (EDU0000075), applied on load and on finish | book progress 100 | `Behaviors\EducationBehaviour.Books.cs` (`MarkBookItemAsRead`) |
| Companion literacy: learn per day (INT-4)*0.333+1 (INT capped at 10); read per day (100/(80-INT*5))*0.75 %, scrolls x3; optional auto-select next book | companion in main party; INT >= `_minINTToRead` | `Behaviors\Companions.cs`, `Data\CompanionEducationData.cs`, `Core\EducationBalance.cs` |
| Books held by readers who died/left the clan return to the main party | daily | `Behaviors\Companions.cs` (`ReturnBooksFromHeroesWhoLeftClan`) |
| Child coming of age in player clan can read immediately | INT >= `_minINTToRead` | `Behaviors\Companions.cs` (`CompanionComesOfAge`) |
| "Can read!" map notification (opens Book Stash) | companion finishes learning to read | `UI\CanReadMapNotification.cs`, `UI\CanReadMapNotificationVM.cs`, `Patches\MapNotificationVMPatch.cs` |
| Book Stash window (`EducationBookStashVM`: prev/next hero, party books with Read button via `EducationBookVM`, stop reading, auto-read checkbox) | education menu "Book Stash", map notification, Alt+F12 on campaign map (not in menus) | `UI\EducationBookStashVM.cs`, `UI\EducationBookVM.cs`, `UI\EducationMapView.cs`, `UI\UIManager.cs`, `SubModule.cs` |
| Book vendors Eadric/Ingeborg/Ahsan: special heroes, 8-12 books, trade needs >= 1000 gold; never die of old age (`CanHeroDieEvent`) | always; weekly: dead vendors replaced (also on load), living vendors move to 1 of 4 nearest towns + restock | `Behaviors\EducationBehaviour.Vendors.cs`, `Behaviors\EducationBehaviour.Dialogs.cs`, `Behaviors\EducationBehaviour.Books.cs` (`GiveBooksToVendors`), `Core\EducationBalance.Vendors.cs`, `_Module\ModuleData\characters.xml` |
| Vendor spot in town by hour: >15 tavern, >7 center, else lordshall | on every game menu open, player in a town | `Behaviors\EducationBehaviour.Vendors.cs` (`RelocateVendorInTownLocation`) |
| Vendor greeting relation: Eadric +4..5, Ingeborg +9..10 (if last meeting > 7 days), Ahsan -3 each time | applied in greeting consequence | `Behaviors\EducationBehaviour.Vendors.cs`, `Behaviors\EducationBehaviour.Dialogs.cs` |
| Tavern keeper: vendor whereabouts (5 gold; same town or 10 nearest towns) | gold >= 5 | `Behaviors\EducationBehaviour.Dialogs.cs` |
| Tavern keeper: scholars in 20 nearest settlements (15 gold), optional map tracking | gold >= 15 | `Behaviors\EducationBehaviour.Dialogs.cs`, `Behaviors\EducationBehaviour.Scholars.cs` |
| 72 scholars (18 skills x 4 levels), 250/500/1000/2000 gold/h, 8h training, 10h rest; XP each = price/5*8*(1-0.2*interrupts) | scholar in current settlement; enough gold; rest elapsed | `Behaviors\EducationBehaviour.Scholars.cs`, `Behaviors\EducationBehaviour.Menus.cs`, `Core\EducationBalance.Scholars.cs`, `Core\EducationBalance.Menus.cs` |
| Scholar migration: 72/7 = 10 scholars move daily | daily | `Behaviors\EducationBehaviour.Scholars.cs` (`MoveScholars`) |
| Map nameplate book icon for settlements with a scholar or vendor | party scout Scouting >= 200 | `UI\SettlementNameplateVMMixin.cs`, `UI\SettlementNameplateBookIcon.cs`, `UI\SettlementNameplateItemSmallExtension.cs`, `UI\SettlementNameplateItemMediumExtension.cs`, `UI\SettlementNameplateItemLargeExtension.cs` |
| Tutelage: daily, best party member per skill trains others; charm boosts, relation < -50 blocks, trainee SOC+INT scale | >= 2 unwounded heroes in main party | `Behaviors\EducationTutelage.cs`, `Core\EducationBalance.Scholars.cs` |
| Weapon part teaching (blacksmith/armorer/weaponsmith dialog), up to 10 daily offers; tier prices 2k/20k/50k/130k/300k, minus trade/smithing/charm (skill/15 % each, cap 300), halved unless BannerKings | conversation with smith occupations; offers refreshed daily and on first smith talk after load | `Behaviors\EducationBehaviour.WeaponParts.cs`, `Behaviors\EducationBehaviour.Dialogs.cs`, `Core\EducationBalance.Scholars.cs` |
| Learning rate floor 0.05 | always (Harmony Postfix) | `Patches\DefaultCharacterDevelopmentModelPatch.cs` |
| Console: `education.debug 1` (cheats, min INT 2, no rest), `2` (kill vendors), other (cheats off, restore 3 / 10h) | console | `Behaviors\EducationBehaviour.cs` (`ConsoleDebug`) |
| Popup (`EducationPopupVM`) when the player finishes a book/scroll or learns to read | player only | `Behaviors\EducationBehaviour.Popup.cs`, `UI\EducationPopupVM.cs` |
| Logging for debugging: file log, vendor locations daily, price per hour in menus | setting:LoggingEnabled | `Diagnostics\EduLog.cs`, `Core\ModSettings.cs`, `Data\MCMSettings.cs`, `Data\ModConfiguration.cs` |
```

## Entry points

- `SubModule.OnSubModuleLoad`: `new Harmony(ModInfo.HarmonyId).PatchAll()`, UIExtender `ModInfo.UIExtenderId` register + enable.
- `SubModule.OnGameStart`: `ModSettings.Reload()`, adds `EducationBehaviour` (campaign game type only).
- `SubModule.OnGameInitializationFinished`: sets `_bannerKingsActive` if module `BannerKings` is loaded.
- `SubModule.OnApplicationTick`: Alt (held) + F12 (pressed) on `MapState`, not a menu state → Book Stash.
- Behaviour events: `OnGameLoaded`, `OnSessionLaunched` (init books, vendors, scholars, dialogs, menus), hourly (`ReadPlayerBookActive`), daily (scholars move, tutelage, companions, passive reading, weapon part offers), weekly (vendors move + restock), `GameMenuOpened` (vendor spot), `HeroComesOfAge`, `CanHeroDieEvent` (vendors immune to old age).
- Behaviour constructor resets static popup state and `UIManager.Instance.Reset()` (new/loaded game).

## Save data (`EducationBehaviour.SyncData`)

| Key | Type | Notes |
|---|---|---|
| `bookInProgress` | int | -1 = none |
| `bookProgress` | float[100] | resized to 100 on load for old saves |
| `canRead` | float | 0..100 |
| `scholarSettlements` | Settlement[72] | |
| `companionEducationData` | List<CompanionEducationData> | null-guarded on load |
| `inTraining` | bool | added 1.11.4 |
| `startTimeOfTraining` | CampaignTime | added 1.11.4 |
| `trainingInterrupted` | int | added 1.11.4 |
| `trainingScholarIndex` | int | added 1.11.4 |
| `trainingHeroList` | List<Hero> | added 1.11.4, null-guarded on load |

- `EducationSaveDefiner` (`Data\EducationSaveDefiner.cs`), base id 1885468684: class `CompanionEducationData` = 1, `CanReadMapNotification` = 10, container `List<CompanionEducationData>`. Append only.
- `CompanionEducationData` saveable fields 1-5: Id (MBGUID), CanRead, BookProgress (float[100]), BookInProgress, AutoRead.
- Do not rename `EducationBehaviour` (save data-store id). SyncData keys stay unprefixed (kept exception).
- Module renamed `LT_Education` → `Education` in EDU v1.5.7.0; all LT/LTE prefixes dropped. Saves from LT_Education v1.12.0 and older are not compatible.
- Only `LT` names left: sprite categories `ui_lt_books`, `ui_lte_scholars`, `ui_lt_education_menu_bg`, `ui_lt_education_popups` and mesh `lt_book_mesh` (baked into `_Module\AssetPackages\pack0.tpac`; renaming needs a Modding Kit rebuild); map notification brush `lte_can_read` and sprite `lte_can_read_notification` (other mods' brushes reference them).

## Book indexing

- Index 1-18 books, 19-36 scrolls (`EducationBalance.FirstScrollIndex`), skill order: OneHanded, TwoHanded, Polearm, Bow, Crossbow, Throwing, Riding, Athletics, Smithing, Scouting, Tactics, Roguery, Charm, Leadership, Trade, Steward, Medicine, Engineering.
- `_booksInMod = EducationBalance.BooksInMod` (36). `GetBookIndex` / `GetBookStringId` map index ↔ `education_book_<skill><1|2>` (`ahthletics` typo is the real item id). Unknown → 1.
- `education_book_test` (not merchandise) is the first item in `book_items.xml`; never index books by list position — use `GetBookItem(index)`.
- A reader's current book is moved from the party roster into `Hero.SpecialItems`; `HeroStopReadingAndReturnBookToParty` returns it and always clears the reading state.

## Scholars

- `_scholarSettlements[i]`: skill = i / 4, level/price = i % 4. Index 0 (`EDU0000273`, "Lady Pokesalot") is a valid scholar; "no scholar" is -1.
- Names `EDU0000273..EDU0000344`, images `education_scholar<i>`.

## Menus / dialogs

- Menu ids in `Core\GameIds.cs`: `education_menu`, `education_reading_menu` (wait), `education_learn_read_menu_town|village|castle`, `education_learn_read_menu_town_progress` (wait), `scholar_menu`, `scholar_training_wait` (wait). Entry option `education_menu` on `town`, `castle`, `village`. `test_popup` only if `_debug` at session launch.
- Multi-statement callbacks are named `<id>_on_condition` / `_on_consequence` / `_on_init` / `_on_tick` methods in the same partial.
- Dialog ids: `tavernkeeper_book*`, `tavernkeeper_scholars*`, `bookvendor_talk`, `weaponsmith_parts`, `weapon_parts_ok`.

## UI

- `EducationMapView` ids: `UIManager.BookStashWindowId` (`BookStash`) → prefab `EducationBookStash`; `TestPopup` → `EducationTestPopup`. Both use `EducationBookStashVM`. Layer added to `MapScreen.Instance`.
- Popup prefab `EducationBookPopup` (`EducationPopupVM`), layer stored with the screen it was added to.
- Prefab extensions append the book icon to `SettlementNameplateItemSmall|Medium|Large` at `descendant::ListPanel[@Id='EventsListPanel']`, bound to `HasScholar`, `BookIconYOffset` (`SettlementNameplateVMMixin`, mixin on `SettlementNameplateVM`, refresh method `RefreshBindValues`).
- Map notification brush id `lte_can_read`, sprite `lte_can_read_notification` (old LT names kept: other mods' notification brushes reference them) (`_Module\GUI\Brushes\CustomMapNotification.xml`). Sprites: `_Module\GUI\EducationSpriteData.xml`.

## Harmony

- `DefaultCharacterDevelopmentModelPatch` → `DefaultCharacterDevelopmentModel.CalculateLearningRate(IReadOnlyPropertyOwner<CharacterAttribute>, int, int, SkillObject, bool)` Postfix, `LimitMin(EducationBalance.MinimumLearningRate)`.
- `MapNotificationVMPatch` → `MapNotificationVM.PopulateTypeDictionary` Postfix, registers the "Can read!" notification VM.

## Version-fragile spots (re-check on game updates)

- Reflection field `MapNotificationVM._itemConstructors` (`Patches\MapNotificationVMPatch.cs`).
- Private `ICraftingCampaignBehavior` impl method `OpenPart` with 3 params (piece, template, bool) (`Behaviors\EducationBehaviour.WeaponParts.cs`); null-checked, logs on mismatch.
- `ItemObject.Name` private setter via `AccessTools.Property` (`Behaviors\EducationBehaviour.Books.cs`).
- `LocationComplex.GetLocationOfCharacter(Hero)`, `Location.RemoveCharacter(Hero)`, `AgentData`/`LocationCharacter` ctors (`Behaviors\EducationBehaviour.Vendors.cs`).
- Harmony attribute targets above (BUTR.Harmony.Analyzer checks them at build).

## Localization

- All texts in `Core\Texts.cs`. Old ids `EDU` + 7 digits (`EDU0000000`..`EDU0000350`, kept); new ids `EDU_` + 7 random characters. Known blocks: 0001-0003 vendor names, 0248-0266 tavern keeper, 0267-0272 weapon parts, 0273-0344 scholar names.
- `_Module\ModuleData\Languages\std_module_strings_xml.xml` is the English table / translator template (not loaded: root `language_data.xml` only adds the English voice file).
- Translations (13): BR, CNs, CNt, DE, FR, IT, JP, KO, PL, RU, SP, TR per the Localization.md table, plus UA (`UA\std_module_strings_xml_ukr.xml`). Same ids, same order as English. PL/RU/UA `language_data.xml` also reference `VoicedLines/voiced_lines_en.xml`.
- Concatenated strings (keep leading/trailing space): `EDU0000004`, `EDU0000075`, `EDU0000246`, `EDU0000247`, `EDU0000265`; `EDU0000000` ("and") must not be empty.
- Use `{=ID}` with `SetTextVariable` for variables; never concatenate values into the TextObject source string.

## Build / deploy

- One version: `dotnet build Education.csproj -c Release "-p:OverrideGameVersion=v1.5.7"`. All versions: `powershell -ExecutionPolicy Bypass -File ..\Build-AllVersions.ps1`.
- Bannerlord.BuildResourcesLite deploys `_Module\**` + DLLs to the game `Modules\Education\` folder and substitutes `$modulename$`, `$version$`.
- Player changelog: `_Module\Changelog.txt`. Developer changelog: `DevChangelog.md`.
- Logging: `Diagnostics\EduLog.cs` → `Modules\Education\logs`; `Debug` only when `LoggingEnabled`, `Warn`/`Error` always. Player messages: `Core\EducationMessages.cs`.