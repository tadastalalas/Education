using Education.Behaviors;
using Education.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace Education.UI;

// EDU-FEATURE: Party book stash window: one book or scroll with its progress, skill and Read button | gate: always
public class EducationBookVM : ViewModel
{
    private const string SkillSpritePrefix = "SPGeneral\\Skills\\gui_skills_icon_";
    private const string SkillSpriteSuffix = "_tiny";

    private ItemImageIdentifierVM _visual;
    private string _name;
    private string _readProgress;
    private string _skillSprite;
    private string _skillValue;
    private HintViewModel _skillHint;
    private HintViewModel _bookHint;
    private DecisionElement _readButton;

    public EducationBookVM(ItemObject book, int readProgress, string skillHint, int bookIndex, Hero hero, SkillObject skill, bool enabled)
    {

        if (skill == null) return;

        int skillValue = hero.GetSkillValue(skill);
        string skillSprite= SkillSpritePrefix + skill.StringId.ToString().ToLower() + SkillSpriteSuffix;

        this.Visual = new ItemImageIdentifierVM(book);
        this.Name = book.Name.ToString();
        this.ReadProgress = readProgress.ToString()+"%";
        this.SkillSprite = skillSprite;
        this.SkillValue = skillValue.ToString();
        this.SkillHint = new HintViewModel(new TextObject(skillHint), null);

        TextObject hint = new(Texts.Ids.ReadingWillIncreaseSkill);
        hint.SetTextVariable("BOOK_NAME", this.Name);
        hint.SetTextVariable("SKILL_NAME", skill.Name);

        this.BookHint = new HintViewModel(new TextObject(hint.ToString()), null);

        DecisionElement readButton = new DecisionElement().SetAsButtonOption(new TextObject(Texts.Ids.ReadLabel).ToString(),
            () => EducationBehaviour.Instance.HeroStartReadBookFromUI(hero, bookIndex),
            new TextObject(""));

        readButton.Enabled = enabled;

        if (readProgress < EducationBalance.MaxProgress) readButton.Show = true; else readButton.Show = false;

        ReadButton = readButton;

    }

    [DataSourceProperty]
    public DecisionElement ReadButton
    {
        get => _readButton;
        set
        {
            if (value != _readButton)
            {
                _readButton = value;
                OnPropertyChangedWithValue(value);
            }
        }
    }

    [DataSourceProperty]
    public ItemImageIdentifierVM Visual
    {
        get => this._visual;
        set
        {
            if (value != this._visual)
            {
                this._visual = value;
                base.OnPropertyChangedWithValue<ImageIdentifierVM>(value, "Visual");
            }
        }
    }

    [DataSourceProperty]
    public string Name
    {
        get => this._name;
        set
        {
            if (value != this._name)
            {
                this._name = value;
                base.OnPropertyChangedWithValue(value, "Name");
            }
        }
    }

    [DataSourceProperty]
    public string ReadProgress
    {
        get => this._readProgress;
        set
        {
            if (value != this._readProgress)
            {
                this._readProgress = value;
                base.OnPropertyChangedWithValue(value, "ReadProgress");
            }
        }
    }

    [DataSourceProperty]
    public string SkillSprite
    {
        get => this._skillSprite;
        set
        {
            if (value != this._skillSprite)
            {
                this._skillSprite = value;
                base.OnPropertyChangedWithValue(value, "SkillSprite");
            }
        }
    }

    [DataSourceProperty]
    public string SkillValue
    {
        get => this._skillValue;
        set
        {
            if (value != this._skillValue)
            {
                this._skillValue = value;
                base.OnPropertyChangedWithValue(value, "SkillValue");
            }
        }
    }

    [DataSourceProperty]
    public HintViewModel SkillHint
    {
        get
        {
            return this._skillHint;
        }
        set
        {
            if (value != this._skillHint)
            {
                this._skillHint = value;
                base.OnPropertyChangedWithValue<HintViewModel>(value, "SkillHint");
            }
        }
    }

    [DataSourceProperty]
    public HintViewModel BookHint
    {
        get
        {
            return this._bookHint;
        }
        set
        {
            if (value != this._bookHint)
            {
                this._bookHint = value;
                base.OnPropertyChangedWithValue<HintViewModel>(value, "BookHint");
            }
        }
    }

}
