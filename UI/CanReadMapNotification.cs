using Education.Core;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace Education.UI;

// Saved type (Data\EducationSaveDefiner, id 10).
public class CanReadMapNotification : InformationData
{
    private const string PopupSound = "event:/ui/notification/kingdom_decision";

    public CanReadMapNotification(TextObject description) : base(description) { }

    public override TextObject TitleText => new(Texts.Ids.CanRead);

    public override string SoundEventPath => PopupSound;
}