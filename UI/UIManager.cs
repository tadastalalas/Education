// This code is used from the Banner Kings mod [https://www.nexusmods.com/mountandblade2bannerlord/mods/3826] with the permission from the mod author βασιλεύςඞ

using System;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem.GameMenus;

namespace Education.UI;

internal class UIManager
{
    internal const string BookStashWindowId = "BookStash";

    private static UIManager? _instance;
    private EducationMapView? _mapView;

    private string _menuOnClose = "";

    public static UIManager Instance
    {
        get
        {
            if (_instance == null) _instance = new UIManager();
            return _instance;
        }
        set
        {
            _instance = value;
        }
    }

    public void ShowWindow(string id, string menuOnClose = "")
    {
        _menuOnClose = menuOnClose;
        if (_mapView != null) _mapView.Close();
        _mapView = new EducationMapView(id);
        _mapView.Refresh();
    }

    public void CloseUI()
    {
        if (_mapView != null)
        {
            _mapView.Close();
            _mapView = null;
        }
        if (_menuOnClose != "") GameMenu.SwitchToMenu(_menuOnClose);
    }

    public void Refresh()
    {
        _mapView?.Refresh();
    }

    // forget views from a previous game; their screens are already gone, so don't touch them
    public void Reset()
    {
        _mapView = null;
        _menuOnClose = "";
    }

}
