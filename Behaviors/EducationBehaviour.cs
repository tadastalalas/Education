using System;
using System.Collections.Generic;
using Education.Core;
using Education.Data;
using Education.UI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace Education.Behaviors;

// EDU-FEATURE: Education: reading, book vendors, scholars and weapon parts | gate: always
public partial class EducationBehaviour : CampaignBehaviorBase
{

    public static EducationBehaviour Instance { get; set; }

    private bool _debug = false;

    private static GauntletLayer? _gauntletLayer;
    private static GauntletMovieIdentifier? _gauntletMovie;
    private static EducationPopupVM? _popupVM;
    private static ScreenBase? _popupScreen;
    
    readonly int _booksInMod = EducationBalance.BooksInMod;    // how many books are actually implemented into the mod
    List<ItemObject>? _bookList;                // all education books in the game
    List<Hero>? _vendorList;                    // all book vendors in the game
    private Hero? _pendingRelationVendor;       // vendor greeting relation change, applied in the greeting consequence
    private int _pendingRelationChange;

    List<ItemObject> _tradeRoster = new();      // Item Roster for book trade

    public readonly int ScoutingLevelToSeeScholarIcons = EducationBalance.ScholarIconsScoutingLevel;    // how advanced party scout should be to see scholar icons?

    private float _canRead;
    private int _minINTToRead = EducationBalance.MinIntelligenceToRead;
    private readonly int _readPrice = EducationBalance.LearnToReadPricePerHour;       // price to learn to read /h
    private int _lastHourOfLearning;            // to keep track for paid hours

    bool _readingInMenu = false;                // mark that we are reading in menu to handle special village case

    private int _bookInProgress;
    private float[] _bookProgress;

    // Companion Education
    private List<CompanionEducationData> _companionEducationData;
    public Companions _companions;

    // Scholars
    readonly int _totalScholars = EducationBalance.TotalScholars;
    Settlement[] _scholarSettlements = new Settlement[EducationBalance.TotalScholars];
    private CampaignTime _startTimeOfTraining;
    private int _trainingInterrupted = 0;
    private bool _inTraining = false;
    private readonly int _trainingDuration = EducationBalance.ScholarTrainingDurationHours;
    private int _trainingRest = EducationBalance.DefaultScholarTrainingRestHours;
    private int _trainingScholarIndex = -1;
    private List<Hero> _trainingHeroList = new();

    // Smithing Parts
    private List<CraftingPiece> _currentWeaponPartsInventory;
    private List<CraftingPiece> _lockedWeaponParts;
    
    public bool _bannerKingsActive = false;

    public EducationBehaviour()
    {

        Instance = this;

        // drop UI state left over from a previous game in this session
        ResetPopupState();
        Education.UI.UIManager.Instance.Reset();

        this._canRead = 0;
        this._bookInProgress = -1;
        this._bookProgress = new float[EducationBalance.BookProgressSlots];

        for (int i = 0; i < EducationBalance.BookProgressSlots; i++)
        {
            this._bookProgress[i] = 0f;
        }

        this._vendorList = new List<Hero>{};

        this._companionEducationData = new List<CompanionEducationData>();

        this._companions = new Companions(this._companionEducationData);
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));

        CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, HourlyTickEvent);
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, DailyTickEvent);
        CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, WeeklyTickEvent);

        CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));

        CampaignEvents.HeroComesOfAgeEvent.AddNonSerializedListener(this, new Action<Hero>(this.OnHeroComesOfAge));

        CampaignEvents.CanHeroDieEvent.AddNonSerializedListener(this, CanVendorDie);
    }

    [CommandLineFunctionality.CommandLineArgumentFunction("debug", "education")]
    public static string ConsoleDebug(List<string> args)
    {
        if (args.Count < 1)
        {
            return "You must provide an argument";
        }

        if (args[0] == "1")
        {
            if (Instance == null) return $"Debug failed";

            Instance._debug = true;
            Instance._minINTToRead = EducationBalance.DebugMinIntelligenceToRead;
            Instance._trainingRest = EducationBalance.DebugScholarTrainingRestHours;

            return $"Debug enabled";
        }
        else if (args[0] == "2")
        {

            if (Instance == null || Instance._vendorList == null) return $"Debug failed";

            foreach (Hero vendor in Instance._vendorList)
            {
                KillCharacterAction.ApplyByDeathMarkForced(vendor, true);
            }               

            return $"Vendors are dead :(";
        }
        else 
        {
            if (Instance == null) return $"Debug failed";

            Instance._debug = false;
            Instance._minINTToRead = EducationBalance.MinIntelligenceToRead;
            Instance._trainingRest = EducationBalance.DefaultScholarTrainingRestHours;
            return $"Debug disabled";
        }
    }

    private void OnGameLoaded(CampaignGameStarter starter)
    {
        int size = _bookProgress.Length;
        // array length fix from previous versions to fit more books/scrolls
        if (size < EducationBalance.BookProgressSlots)
        {
            Array.Resize(ref _bookProgress, EducationBalance.BookProgressSlots);
        }

        // add [Read] to the read books
        MarkReadBooks();

        this._companionEducationData ??= new List<CompanionEducationData>();
        this._trainingHeroList ??= new List<Hero>();

        this._companions = new Companions(this._companionEducationData);
    }

    private void OnSessionLaunched(CampaignGameStarter starter)
    {

        InitBookList();
        if (_bookList == null) return;

        InitVendors();
        if (_vendorList == null) return;

        InitScholars();

        AddDialogs(starter);
        AddGameMenus(starter);

    }

    private void OnGameMenuOpened(MenuCallbackArgs obj)
    {
        RelocateVendorInTownLocation();
    }

    private void WeeklyTickEvent()
    {                     
        if (_vendorList == null || _bookList == null) return;
        
        // CreateVendors already restocked everyone; a second restock would remove 3 more books
        bool replaced = ReplaceDeadVendors();

        RelocateVendorsToOtherTowns();

        if (!replaced) GiveBooksToVendors();
    }

    private void DailyTickEvent()
    {
        MoveScholars();

        EducationTutelage.TutelageRun();

        this._companions.ProcessCompanionsEducation();

        ReadPlayerBookPassive();

        if (ModSettings.LoggingEnabled) ShowVendorLocations();

        RefreshWeaponPartsCurrentInventory();
    }

    private void HourlyTickEvent()
    {
        ReadPlayerBookActive();
    }

    private void OnHeroComesOfAge(Hero hero)
    {
        if (hero.Clan != Clan.PlayerClan) return;
        this._companions.CompanionComesOfAge(hero);
    }

    // Save keys:
    // bookInProgress, bookProgress, canRead, scholarSettlements,
    // companionEducationData, inTraining, startTimeOfTraining,
    // trainingInterrupted, trainingScholarIndex, trainingHeroList
    public override void SyncData(IDataStore dataStore)
    {          
        dataStore.SyncData<int>("bookInProgress", ref this._bookInProgress);
        dataStore.SyncData<float[]>("bookProgress", ref this._bookProgress);
        dataStore.SyncData<float>("canRead", ref this._canRead);

        dataStore.SyncData<Settlement[]>("scholarSettlements", ref this._scholarSettlements);

        dataStore.SyncData<List<CompanionEducationData>>("companionEducationData", ref this._companionEducationData);

        // scholar training in progress (so a save made during training resumes it correctly)
        dataStore.SyncData<bool>("inTraining", ref this._inTraining);
        dataStore.SyncData<CampaignTime>("startTimeOfTraining", ref this._startTimeOfTraining);
        dataStore.SyncData<int>("trainingInterrupted", ref this._trainingInterrupted);
        dataStore.SyncData<int>("trainingScholarIndex", ref this._trainingScholarIndex);
        dataStore.SyncData<List<Hero>>("trainingHeroList", ref this._trainingHeroList);
    }

}
