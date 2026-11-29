using System.Collections.Generic;
using System.Linq;
using Education.Behaviors;
using Education.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace Education.UI;

// EDU-FEATURE: Party book stash window: choose what the hero and each companion reads, with auto-read for companions | gate: always
public class EducationBookStashVM : EducationViewModel
{
    private const string NextCharacterTextId = "str_inventory_next_char";
    private const string PreviousCharacterTextId = "str_inventory_prev_char";

    // GetUniquePartyBooks filter: books only / scrolls only.
    private const int BookTypeBooks = 1;
    private const int BookTypeScrolls = 2;

    private Hero _hero;
    private List<Hero> _heroList;
    private int _heroIndex;
    private float _heroCanRead;
    private int _heroINT;

    private CharacterImageIdentifierVM _imageIdentifier;
    private BannerImageIdentifierVM _banner;
    private string _heroName;
    private string _INTText;
    private string _statusLineText;
    private string _statusLineText2;
    private bool _readingBook;

    private bool _noBooks;
    private bool _noScrolls;

    private bool _hasSingleItem;

    private int _bookScrollsCount;

    // Books
    private MBBindingList<EducationBookVM> _booksInfo;
    // Scrolls
    private MBBindingList<EducationBookVM> _scrollsInfo;

    public string WindowTitle => new TextObject(Texts.Ids.PartysBookStash).ToString();
    public string ReadingText => new TextObject(Texts.Ids.ReadingLabel).ToString() + ":";

    public string BooksText => new TextObject(Texts.Ids.Books).ToString();
    public string ScrollsText => new TextObject(Texts.Ids.Scrolls).ToString();

    public string PartyHasNoBooksText => new TextObject(Texts.Ids.PartyHasNoBooks).ToString();
    public string PartyHasNoScrollsText => new TextObject(Texts.Ids.PartyHasNoScrolls).ToString();
    public string CloseText => new TextObject(Texts.Ids.Close).ToString();

    public HintViewModel StopReadingBookHint => new(new TextObject(Texts.Ids.StopReading));
    public HintViewModel NextCharacterHint => new(GameTexts.FindText(NextCharacterTextId, null));
    public HintViewModel PreviousCharacterHint => new(GameTexts.FindText(PreviousCharacterTextId, null));

    public DecisionElement ToggleAutoReadCheckbox { get; set; }

    public EducationBookStashVM(Hero hero) : base(true)
    {

        _imageIdentifier = new CharacterImageIdentifierVM(null);

        _hero = hero;
        _heroIndex = 0;

        // no party while captured: show only the main hero
        if (Hero.MainHero.PartyBelongedTo?.MemberRoster == null)
        {
            _heroList = [Hero.MainHero];
        }
        else
        {
            _heroList = (from characterObject in Hero.MainHero.PartyBelongedTo.MemberRoster.GetTroopRoster()
                         where characterObject.Character.HeroObject != null
                         select characterObject.Character.HeroObject).ToList<Hero>();
        }

        _heroCanRead = 0;
        _heroINT = 0;

        _heroName = "";
        _INTText = "";
        _statusLineText = "";
        _statusLineText2 = "";
        _readingBook = false;
        _noBooks = true;
        _noScrolls = true;
        _hasSingleItem= true;

        _bookScrollsCount = 0;

        ToggleAutoReadCheckbox = new DecisionElement();
        ToggleAutoReadCheckbox.SetAsBooleanOption(new TextObject(Texts.Ids.SelectTheNextBook).ToString(), true,
              delegate (bool x) {
                  ToggleAutoReadCheckboxAction(_hero, x);
              },
              new TextObject(Texts.Ids.TheCompanionWillSelect));
    }

    public override void RefreshValues()
    {
        base.RefreshValues();

        _heroCanRead = EducationBehaviour.Instance.HeroCanRead(_hero);
        _heroINT = _hero.GetAttributeValue(DefaultCharacterAttributes.Intelligence);

        ImageIdentifier = new CharacterImageIdentifierVM(CampaignUIHelper.GetCharacterCode(_hero.CharacterObject));
        Banner = new BannerImageIdentifierVM(_hero.Clan?.Banner ?? Clan.PlayerClan.Banner, true);
        HeroName =_hero.Name.ToString();
        INTText = new TextObject(Texts.Ids.IntValue).SetTextVariable("INT_VALUE", _heroINT).ToString();

        BooksInfo = new MBBindingList<EducationBookVM>();
        List<ItemObject> booksList = EducationBehaviour.Instance.GetUniquePartyBooks(BookTypeBooks);
        if (booksList.Count == 0) NoBooks = true; else NoBooks = false;
        for (int i = 0; i < booksList.Count; i++)
        {
            ItemObject item = booksList[i];
            int bookIndex = EducationBehaviour.Instance.GetBookIndex(item.StringId);
            int progress = (int)EducationBehaviour.Instance.GetHeroesBookProgress(_hero, bookIndex);
            SkillObject skill = EducationBehaviour.Instance.GetSkillByBookIndex(bookIndex);

            BooksInfo.Add(new EducationBookVM(item, progress, skill.Name.ToString(), bookIndex, _hero, skill, _heroCanRead == EducationBalance.MaxProgress));
        }

        ScrollsInfo = new MBBindingList<EducationBookVM>();
        List<ItemObject> scrollList = EducationBehaviour.Instance.GetUniquePartyBooks(BookTypeScrolls);
        if (scrollList.Count == 0) NoScrolls = true; else NoScrolls = false;
        for (int i = 0; i < scrollList.Count; i++)
        {
            ItemObject item = scrollList[i];
            int bookIndex = EducationBehaviour.Instance.GetBookIndex(item.StringId);
            int progress = (int)EducationBehaviour.Instance.GetHeroesBookProgress(_hero, bookIndex);
            SkillObject skill = EducationBehaviour.Instance.GetSkillByBookIndex(bookIndex);

            ScrollsInfo.Add(new EducationBookVM(item, progress, skill.Name.ToString(), bookIndex, _hero, skill, _heroCanRead == EducationBalance.MaxProgress));
        }

        _bookScrollsCount = booksList.Count + scrollList.Count;

        SetStatusLinesTexts();

        ReadingBook = _readingBook;
        NotReadingBook = !_readingBook;

        List<Hero> heroList = EducationHelpers.GetPartyCompanionsList();
        if (heroList.Count > 0) HasSingleItem = false; else HasSingleItem = true;

        if (_hero == Hero.MainHero)
        {
            ToggleAutoReadCheckbox.Show = false;
        }
        else
        {
            ToggleAutoReadCheckbox.Show = _readingBook;
            ToggleAutoReadCheckbox.OptionValueAsBoolean = EducationBehaviour.Instance._companions.GetCompanionAutoRead(_hero) > 0;
        }
    }

    private void ToggleAutoReadCheckboxAction(Hero hero, bool enable)
    {
        if (hero == Hero.MainHero) return;

        int val = 0;
        if (enable) val = 1;
        EducationBehaviour.Instance._companions.SetCompanionAutoRead(_hero, val);
    }

    private void SetStatusLinesTexts()
    {
        float canRead = _heroCanRead;

        _readingBook = false;

        string statusLineText;

        TextObject statusLineText2TO = new("");

        if (canRead == 0)
        {
            statusLineText = new TextObject(Texts.Ids.CantRead).ToString();

            int minINTTORead = EducationBehaviour.Instance.GetMinINTToRead();

            if (_heroINT < minINTTORead)
            {
                statusLineText2TO = new TextObject(Texts.Ids.NeedIntToLearn);
                statusLineText2TO.SetTextVariable("MIN_INT", minINTTORead.ToString());
            } else
            {
                statusLineText2TO = new TextObject(Texts.Ids.WillStartToLearn);
            }
            
        }
        else if (canRead < EducationBalance.MaxProgress)
        {
            statusLineText = new TextObject(Texts.Ids.LearningToRead).ToString() + " [" + ((int)canRead).ToString() + "%]";

            if (_hero == Hero.MainHero) statusLineText2TO = new TextObject(Texts.Ids.SeekScholarsInThe);
                                   else statusLineText2TO = new TextObject(Texts.Ids.ItsNotEasyAnd);

        }
        else    // can read
        {
            int bookInProgress = EducationBehaviour.Instance.GetHeroesBookInProgress(_hero);

            if (bookInProgress > -1)
            {
                int progress = (int)EducationBehaviour.Instance.GetHeroesBookProgress(_hero, bookInProgress);
                statusLineText = EducationBehaviour.Instance.GetBookNameByIndex(bookInProgress) + " [" + progress.ToString() + "%]";
                _readingBook = true;
            }
            else
            {
                statusLineText = new TextObject(Texts.Ids.CurrentlyNotReadingAnything).ToString();

                if (_bookScrollsCount > 0) statusLineText2TO = new TextObject(Texts.Ids.SelectBookOrScroll);
                                      else statusLineText2TO = new TextObject(Texts.Ids.BuyBooksOrScrolls);
            }

        }

        StatusLineText = statusLineText;
        StatusLineText2 = statusLineText2TO.ToString();

    }

    [DataSourceProperty]
    public BannerImageIdentifierVM Banner
    {
        get => _banner;
        set
        {
            if (value != _banner)
            {
                _banner = value;
                OnPropertyChangedWithValue<ImageIdentifierVM>(value, "Banner");
            }
        }
    }

    [DataSourceProperty]
    public CharacterImageIdentifierVM ImageIdentifier
    {
        get => _imageIdentifier;
        set
        {
            _imageIdentifier = value;
            OnPropertyChanged("ImageIdentifier");
        }
    }

    [DataSourceProperty]
    public string HeroName
    {
        get => _heroName;
        set
        {
            _heroName = value;
            OnPropertyChangedWithValue(value, "HeroName");
        }
    }

    [DataSourceProperty]
    public string INTText
    {
        get => _INTText;
        set
        {
            _INTText = value;
            OnPropertyChangedWithValue(value, "INTText");
        }
    }

    [DataSourceProperty]
    public string StatusLineText
    {
        get => _statusLineText;
        set
        {
            _statusLineText = value;
            OnPropertyChangedWithValue(value, "StatusLineText");
        }
    }

    [DataSourceProperty]
    public string StatusLineText2
    {
        get => _statusLineText2;
        set
        {
            _statusLineText2 = value;
            OnPropertyChangedWithValue(value, "StatusLineText2");
        }
    }

    [DataSourceProperty]
    public bool ReadingBook
    {
        get => _readingBook;
        set
        {
            _readingBook = value;
            OnPropertyChangedWithValue(value, "ReadingBook");
        }
    }

    [DataSourceProperty]
    public bool NotReadingBook
    {
        get => !_readingBook;
        set
        {
            _readingBook = !value;
            OnPropertyChangedWithValue(value, "NotReadingBook");
        }
    }

    [DataSourceProperty]
    public bool NoBooks
    {
        get => _noBooks;
        set
        {
            _noBooks = value;
            OnPropertyChangedWithValue(value, "NoBooks");
        }
    }

    [DataSourceProperty]
    public bool NoScrolls
    {
        get => _noScrolls;
        set
        {
            _noScrolls = value;
            OnPropertyChangedWithValue(value, "NoScrolls");
        }
    }

    [DataSourceProperty]
    public bool HasSingleItem
    {
        get => _hasSingleItem;
        set
        {
            _hasSingleItem = value;
            OnPropertyChangedWithValue(value, "HasSingleItem");
        }
    }

    [DataSourceProperty]
    public MBBindingList<EducationBookVM> BooksInfo
    {
        get
        {
            return this._booksInfo;
        }
        set
        {
            if (value != this._booksInfo)
            {
                this._booksInfo = value;
                base.OnPropertyChangedWithValue<MBBindingList<EducationBookVM>>(value, "BooksInfo");
            }
        }
    }

    [DataSourceProperty]
    public MBBindingList<EducationBookVM> ScrollsInfo
    {
        get
        {
            return this._scrollsInfo;
        }
        set
        {
            if (value != this._scrollsInfo)
            {
                this._scrollsInfo = value;
                base.OnPropertyChangedWithValue<MBBindingList<EducationBookVM>>(value, "ScrollsInfo");
            }
        }
    }

    public void ExecuteStopReadingBook()
    {
        _readingBook = false;
        EducationBehaviour.Instance.HeroStopReadingAndReturnBookToParty(_hero);
        RefreshValues();
    }

    public void ExecuteSelectNextHero()
    {
        if (_heroList.Count < 2) return;
        _heroIndex = (_heroIndex + 1) % _heroList.Count;
        _hero = _heroList[_heroIndex];
        RefreshValues();

    }

    public void ExecuteSelectPreviousHero()
    {
        if (_heroList.Count < 2) return;
        _heroIndex = (_heroIndex == 0) ? _heroList.Count - 1 : _heroIndex - 1;
        _hero = _heroList[_heroIndex];
        RefreshValues();

    }

}
