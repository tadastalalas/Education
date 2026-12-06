using System;
using Bannerlord.UIExtenderEx;
using Education.Behaviors;
using Education.Core;
using Education.Diagnostics;
using Education.Models;
using Education.UI;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;

namespace Education;

public class SubModule : MBSubModuleBase
{
    private const string BannerKingsModuleId = "BannerKings";
    private const string BookStashOpenSound = "event:/ui/notification/quest_start";

    private Harmony? _harmony;
    private UIExtender? _uiExtender;

    // PatchAll runs here: attribute patches are active from module load on.
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        try
        {
            _harmony = new Harmony(ModInfo.HarmonyId);
            // Assembly passed explicitly: the no-argument PatchAll() takes it from the call stack, which under the
            // module loader can be the loader's assembly, so no patch would be applied.
            _harmony.PatchAll(typeof(SubModule).Assembly);
            _uiExtender = UIExtender.Create(ModInfo.UIExtenderId);
            _uiExtender.Register(typeof(SubModule).Assembly);
            _uiExtender.Enable();
            EduLog.Debug("Patches and UI extensions applied.");
        }
        catch (Exception ex)
        {
            EduLog.Error("PatchAll failed.", ex);
            throw;
        }
    }

    protected override void OnSubModuleUnloaded()
    {
        base.OnSubModuleUnloaded();
        _harmony?.UnpatchAll(ModInfo.HarmonyId);
    }

    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        try
        {
            if (gameStarterObject is not CampaignGameStarter campaignStarter) return;
            if (game.GameType is not Campaign) return;

            ModSettings.Reload();
            EduLog.Debug(ModInfo.ModuleId + " v" + ModInfo.Version + " loaded.");
            campaignStarter.AddBehavior(new EducationBehaviour());
            campaignStarter.AddModel(new EduCharacterDevelopmentModel());
        }
        catch (Exception ex)
        {
            EducationMessages.ShowRed(Texts.Ids.EducationAnErrorOccurred);
            EduLog.Error("Could not add the Education behavior to the game.", ex);
        }
    }

    // Alt+F12 on the campaign map opens the Book Stash.
    protected override void OnApplicationTick(float dt)
    {
        if (Game.Current == null) return;

        // F12 must be a fresh press, otherwise holding the keys reopens the window every frame
        if (Input.IsKeyDown(InputKey.LeftAlt) && Input.IsKeyPressed(InputKey.F12) &&
            Game.Current.GameStateManager.ActiveState.GetType() == typeof(MapState) && !Game.Current.GameStateManager.ActiveState.IsMenuState)
        {
            SoundEvent.PlaySound2D(BookStashOpenSound);
            UIManager.Instance.ShowWindow(UIManager.BookStashWindowId);
        }
    }

    public override void OnGameInitializationFinished(Game game)
    {
        base.OnGameInitializationFinished(game);

        try
        {
            string[] modulesNames = Utilities.GetModulesNames();
            for (int i = 0; i < modulesNames.Length; i++)
            {
                if (modulesNames[i] == BannerKingsModuleId && EducationBehaviour.Instance != null)
                {
                    EducationBehaviour.Instance._bannerKingsActive = true;
                    EduLog.Debug("Banner Kings detected.");
                }
            }
        }
        catch (Exception ex)
        {
            EduLog.Error("Could not check for Banner Kings.", ex);
        }
    }
}