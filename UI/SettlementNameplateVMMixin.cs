using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using Education.Behaviors;
using Education.Core;
using SandBox.ViewModelCollection.Nameplate;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace Education.UI;

// EDU-FEATURE: Book icon on nameplates of settlements with a scholar or book vendor (needs a good party scout) | gate: always
[ViewModelMixin("RefreshBindValues")]
internal class SettlementNameplateVMMixin : BaseViewModelMixin<SettlementNameplateVM>
{
    // More than a day ago, so the first refresh always runs.
    private const int FirstRefreshHoursAgo = 25;

    private readonly SettlementNameplateVM settlementNameplateVM;

    private bool _hasScholar;
    private int _bookIconYOffset;

    private CampaignTime _lastUpdateTime;

    public SettlementNameplateVMMixin(SettlementNameplateVM vm) : base(vm)
    {
        settlementNameplateVM = vm;

        HasScholar = false;
        _lastUpdateTime = CampaignTime.HoursFromNow(-FirstRefreshHoursAgo); // refresh on the first visible hour (also on new game start)

        Settlement? settlement = settlementNameplateVM.Settlement as Settlement;
        if (settlement == null) return;

        if (settlement.IsTown) BookIconYOffset = SettlementNameplateBookIcon.TownBookIconYOffset;
        else if (settlement.IsCastle) BookIconYOffset = SettlementNameplateBookIcon.CastleBookIconYOffset;
        else BookIconYOffset = SettlementNameplateBookIcon.VillageBookIconYOffset;
    }

    [DataSourceProperty]
    public int BookIconYOffset
    {
        get => _bookIconYOffset;
        set
        {
            if (value != _bookIconYOffset)
            {
                _bookIconYOffset = value;
                ViewModel!.OnPropertyChangedWithValue(value);
            }
        }
    }

    [DataSourceProperty]
    public bool HasScholar
    {
        get => _hasScholar;
        set
        {
            if (value != _hasScholar)
            {
                _hasScholar = value;
                ViewModel!.OnPropertyChangedWithValue(value);
            }
        }
    }

    public override void OnRefresh()
    {
        bool isInRange = settlementNameplateVM.IsInRange;
        if (!isInRange) return; // no need to update if not visible

        int hour = (int)CampaignTime.Now.CurrentHourInDay;
        if (hour == 0) return; // no update on the hour of scholar migration
        int elapsedHours = (int)_lastUpdateTime.ElapsedHoursUntilNow;
        if (elapsedHours == 0) return; // updated this hour
        if (elapsedHours < hour) return; // today already updated

        if (settlementNameplateVM.Settlement is not Settlement settlement) return;

        if (EducationHelpers.GetPartyScoutingLevel(MobileParty.MainParty) < EducationBehaviour.Instance.ScoutingLevelToSeeScholarIcons)
        {
            // hide, and don't mark as updated, so icons come back as soon as scouting is high enough
            HasScholar = false;
            return;
        }

        HasScholar = false;

        if (EducationBehaviour.Instance.GetScholarIndexbySettlement(settlement) > -1) HasScholar = true;  // scholars
     
        if (EducationBehaviour.Instance.IsAnyVendorInTown(settlement)) HasScholar = true;    // vendors

        // save time when updated
        _lastUpdateTime = CampaignTime.Now;
    }
}
