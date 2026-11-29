// This code is used from the Banner Kings mod [https://www.nexusmods.com/mountandblade2bannerlord/mods/3826] with the permission from the mod author βασιλεύςඞ

using System;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;

namespace Education.UI;

public class EducationMapView : MapView
{
    private const string CharacterDeveloperSpriteCategory = "ui_characterdeveloper";
    private const string EncyclopediaSpriteCategory = "ui_encyclopedia";
    private const string LayerName = "GauntletLayer";
    private const int LayerOrder = 1000;
    private const string BookStashMovie = "EducationBookStash";
    private const string TestPopupWindowId = "TestPopup";
    private const string TestPopupMovie = "EducationTestPopup";

    public string id;
    private SpriteCategory? _categoryDeveloper;
    private SpriteCategory? _categoryEncyclopedia;

    private new GauntletLayer? Layer { get; set; }

    private EducationViewModel? VM { get; set; }

    private GauntletMovieIdentifier? _gauntletMovie;

    public EducationMapView(string id)
    {
        this.id = id;
        this.CreateLayout();
    }

    protected override void CreateLayout()
    {
        base.CreateLayout();
        SpriteData spriteData = UIResourceManager.SpriteData;
        TwoDimensionEngineResourceContext resourceContext = UIResourceManager.ResourceContext;
        ResourceDepot resourceDepot = UIResourceManager.ResourceDepot;
        _categoryDeveloper = spriteData.SpriteCategories[CharacterDeveloperSpriteCategory];
        _categoryDeveloper.Load(resourceContext, resourceDepot);
        _categoryEncyclopedia = spriteData.SpriteCategories[EncyclopediaSpriteCategory];
        _categoryEncyclopedia.Load(resourceContext, resourceDepot);
        ValueTuple<EducationViewModel, string> tuple = GetVM(this.id);
        this.Layer = new GauntletLayer(LayerName, LayerOrder, false);
        this.VM = tuple.Item1;
        _gauntletMovie = this.Layer.LoadMovie(tuple.Item2, tuple.Item1);

        this.Layer.InputRestrictions.SetInputRestrictions(false, InputUsageMask.All);
        MapScreen.Instance.AddLayer(this.Layer);
        ScreenManager.TrySetFocus(this.Layer);
    }

    private (EducationViewModel, string) GetVM(string id)
    {

        string movieXML = "";

        if (id == UIManager.BookStashWindowId) movieXML = BookStashMovie;
        if (id == TestPopupWindowId) movieXML = TestPopupMovie;

        return new ValueTuple<EducationViewModel, string>(new EducationBookStashVM(Hero.MainHero), movieXML);

    }

    public void Close()
    {
        if (this.Layer == null) return;
        this.Layer.InputRestrictions.ResetInputRestrictions();
        this.Layer.IsFocusLayer = false;
        if (_gauntletMovie != null) this.Layer.ReleaseMovie(_gauntletMovie);
        
        MapScreen.Instance.RemoveLayer(this.Layer);

        this.Layer = null;
        _gauntletMovie = null;
        this.VM = null;
    }

    public void Refresh()
    {
        this.VM?.RefreshValues();
    }

}
