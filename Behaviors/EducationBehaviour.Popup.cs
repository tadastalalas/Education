using System;
using Education.Diagnostics;
using Education.UI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ScreenSystem;

namespace Education.Behaviors;

// EDU-FEATURE: Popup shown when a book or scroll is finished | gate: always
public partial class EducationBehaviour : CampaignBehaviorBase
{
    private const string PopupLayerName = "GauntletLayer";
    private const int PopupLayerOrder = 1000;
    private const string PopupMovieName = "EducationBookPopup";

    public static void CreatePopupVMLayer(string title, string smallText, string bigText, string textOverImage, string spriteName, string closeButtonText)
    {
        try
        {
            if (_gauntletLayer == null)
            {
                _gauntletLayer = new GauntletLayer(PopupLayerName, PopupLayerOrder, false);

                if (_popupVM == null)
                {
                    // Localization
                    TextObject titleTO = new(title);
                    TextObject smallTextTO = new(smallText);
                    TextObject bigTextTO = new(bigText);
                    TextObject textOverImageTO = new(textOverImage);
                    TextObject closeButtonTextTO = new(closeButtonText);

                    _popupVM = new EducationPopupVM(titleTO.ToString(), smallTextTO.ToString(), bigTextTO.ToString(), textOverImageTO.ToString(), spriteName, closeButtonTextTO.ToString());
                }
                _gauntletMovie = _gauntletLayer.LoadMovie(PopupMovieName, _popupVM);
                _gauntletLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
                _popupScreen = ScreenManager.TopScreen;
                _popupScreen.AddLayer(_gauntletLayer);
                _gauntletLayer.IsFocusLayer = true;
                ScreenManager.TrySetFocus(_gauntletLayer);
                if (_popupVM != null) _popupVM.Refresh();
            }
        }
        catch (Exception ex)
        {
            EduLog.Error("Could not create the popup.", ex);
        }
    }

    public static void DeletePopupVMLayer()
    {
        if (_gauntletLayer != null)
        {
            _gauntletLayer.InputRestrictions.ResetInputRestrictions();
            _gauntletLayer.IsFocusLayer = false;
            if (_gauntletMovie != null)
            {
                _gauntletLayer.ReleaseMovie(_gauntletMovie);
            }
            // remove from the screen the layer was added to, which may no longer be the top screen
            _popupScreen?.RemoveLayer(_gauntletLayer);
        }

        ResetPopupState();
    }

    private static void ResetPopupState()
    {
        _gauntletLayer = null;
        _gauntletMovie = null;
        _popupVM = null;
        _popupScreen = null;
    }

}
