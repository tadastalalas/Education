using TaleWorlds.Localization;

namespace Education.Core;

// All user-facing strings of the mod. English rows: _Module\ModuleData\Languages\std_module_strings_xml.xml (same ids).
// Texts.X: shared TextObject, only for text without {VARS}. Text with {VARS}: new TextObject(Texts.Ids.X), never SetTextVariable on a shared Texts.X.
// Released ids EDU0000000..EDU0000350 are kept; new ids use EDU_ + 7 random characters.
internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=EDU_28bRgPh}Education";
        public const string GroupTechnical = "{=EDU_m95llya}Technical settings";
        public const string LoggingEnabled = "{=EDU_tqoURIB}Logging for debugging";
        public const string LoggingEnabledHint = "{=EDU_DilHauA}Logging for debugging (English only). [Default: disabled]";
        #endregion

        #region Mod
        public const string EducationAnErrorOccurred = "{=EDU0000350}Education: An Error occurred, when trying to load the mod into your current game.";
        #endregion

        #region Books and reading
        public const string YouDontHaveA = "{=EDU0000068}You don't have a book you were reading before...";
        public const string ReadingData = "{=EDU0000069}Reading {READING_DATA}";
        public const string FinishedReading = "{=EDU0000070}Finished reading {FINISHED_BOOK}!";
        public const string ThatIncreasedYourSkill = "{=EDU0000071}That increased your {BOOK_SKILL} skill by {BOOK_SKILL_INC}!";
        public const string YouAreTooSkilled = "{=EDU0000072}You are too skilled in {BOOK_SKILL},{newline} so the book was a waste of time...";
        public const string FinishedReadingLabel = "{=EDU0000073}Finished reading";
        public const string Continue = "{=EDU0000074}Continue";
        public const string ReadMarker = "{=EDU0000075} [Read]";
        public const string WillRead = "{=EDU0000100}will read";
        public const string HeroFinishedReadingBook = "{=EDU0000121}{HERO_NAME} finished reading {BOOK_NAME}";
        public const string EducationErrorNoBooks = "{=EDU0000347}Education ERROR: NO BOOKS! Reinstall the mod. Use 7-Zip to extract the archive.";
        #endregion

        #region Dialogs
        public const string GoodMorrowSirIt = "{=EDU0000126}Good morrow, sir! It is my pleasure to welcome you to my humble stall.";
        public const string GreetingsMyGoodMan = "{=EDU0000127}Greetings, my good man! Welcome to peruse the literary treasures I have to offer.";
        public const string WellMetMyFriend = "{=EDU0000128}Well met, my friend! I am delighted to welcome you to the finest collection of books in all the land.";
        public const string HailToTheeNoble = "{=EDU0000129}Hail to thee, noble sir! You are most welcome to explore the riches of my books.";
        public const string WelcomeGoodSirIt = "{=EDU0000130}Welcome, good sir! It is an honor to have you peruse my selection of tomes.";
        public const string GreetingsKindSirI = "{=EDU0000131}Greetings, kind sir! I bid you welcome to my humble stall, where knowledge and wonder await.";
        public const string GoodDayToYou = "{=EDU0000132}Good day to you, my good fellow! Welcome to indulge in the knowledge and entertainment my books provide.";
        public const string SalutationsMyEsteemedPatron = "{=EDU0000133}Salutations, my esteemed patron! It is my pleasure to welcome you to my collection of fine literature.";
        public const string WellMetGoodSir = "{=EDU0000134}Well met, good sir! Welcome to explore the literary delights that await you.";
        public const string GreetingsMyDearSir = "{=EDU0000135}Greetings, my dear sir! I am honored to welcome you to my stall, where you'll find a wealth of knowledge and wisdom.";
        public const string GoodMorrowMadamIt = "{=EDU0000136}Good morrow, madam! It is my pleasure to welcome you to my humble stall.";
        public const string GreetingsFairLadyWelcome = "{=EDU0000137}Greetings, fair lady! Welcome to peruse the literary treasures I have to offer.";
        public const string WellMetMyLady = "{=EDU0000138}Well met, my lady! I am delighted to welcome you to the finest collection of books in all the land.";
        public const string HailToTheeNobleMadam = "{=EDU0000139}Hail to thee, noble madam! You are most welcome to explore the riches of my books.";
        public const string WelcomeFairMaidenIt = "{=EDU0000140}Welcome, fair maiden! It is an honor to have you peruse my selection of tomes.";
        public const string GreetingsKindLadyI = "{=EDU0000141}Greetings, kind lady! I bid you welcome to my humble stall, where knowledge and wonder await.";
        public const string GoodDayToYouMy = "{=EDU0000142}Good day to you, my dear lady! Welcome to indulge in the knowledge and entertainment my books provide.";
        public const string SalutationsMyEsteemedPatroness = "{=EDU0000143}Salutations, my esteemed patroness! It is my pleasure to welcome you to my collection of fine literature.";
        public const string WellMetFairDamsel = "{=EDU0000144}Well met, fair damsel! Welcome to explore the literary delights that await you.";
        public const string GreetingsMyDearLady = "{=EDU0000145}Greetings, my dear lady! I am honored to welcome you to my stall, where you'll find a wealth of knowledge and wisdom.";
        public const string WelcomeGoodSirMay = "{=EDU0000146}Welcome, good sir! May I interest you in a book on chivalry? I believe it would be a perfect match for a knight as handsome as yourself.";
        public const string GreetingsMyLordYour = "{=EDU0000147}Greetings, my lord! Your presence here has made my day brighter than the sun itself.";
        public const string MyGoodSirIt = "{=EDU0000148}My good sir, it seems as though the stars have aligned today, for I have the pleasure of meeting a man as gallant as yourself.";
        public const string BlessedBeTheDay = "{=EDU0000149}Blessed be the day I set eyes upon you, my lord. How may I be of service to you today?";
        public const string GoodDayKindSir = "{=EDU0000150}Good day, kind sir! If only the pages of my books could be as charming as your smile.";
        public const string WhatAPleasureIt = "{=EDU0000151}What a pleasure it is to see a man of such taste and refinement browsing my humble collection of literature.";
        public const string YouMustBeA = "{=EDU0000152}You must be a scholar, my lord, for only a man of great intellect could appreciate the beauty of my books as much as you do.";
        public const string ItIsSaidThat = "{=EDU0000153}It is said that knowledge is power, but I would argue that the real power lies in the company of a handsome gentleman such as yourself.";
        public const string IMustConfessMy = "{=EDU0000154}I must confess, my lord, that I have been waiting for a man of your caliber to visit my humble bookshop for some time now.";
        public const string YouMustBeAMan = "{=EDU0000155}You must be a man of great discernment to have found your way to my little corner of the world. Might I suggest a volume on the art of courtly love to match your own romantic nature?";
        public const string WelcomeFairLadyYou = "{=EDU0000156}Welcome, fair lady! You grace my humble bookshop with your beauty and charm.";
        public const string ItIsAnHonor = "{=EDU0000157}It is an honor to serve a woman of such refinement and grace. Might I recommend a volume on the art of courtly love to match your own romantic nature?";
        public const string MyLadyICannot = "{=EDU0000158}My lady, I cannot help but be struck by your radiance. Please allow me to assist you in finding the perfect book to match your brilliance.";
        public const string ItIsRareTo = "{=EDU0000159}It is rare to find a woman with such discerning taste as yourself. I am eager to show you the treasures within my collection.";
        public const string WhatADelightIt = "{=EDU0000160}What a delight it is to see a woman of your stature in my bookshop! Allow me to introduce you to some of the finest literature in the land.";
        public const string MyLadyYourPresence = "{=EDU0000161}My lady, your presence here is like a breath of fresh air. Might I interest you in a book on poetry to match your own lyrical beauty?";
        public const string IHaveNeverSeen = "{=EDU0000162}I have never seen a woman with such elegance and grace as yourself. I would be honored to assist you in finding the perfect volume to match your sophistication.";
        public const string ItIsClearThat = "{=EDU0000163}It is clear that you are a woman of great intellect and wisdom. Might I suggest a tome on philosophy or theology to match your own sharp mind?";
        public const string MyLadyICannotHelp = "{=EDU0000164}My lady, I cannot help but be captivated by your charm and charisma. Please allow me to be your guide in this literary journey.";
        public const string WhatAPleasureItIs = "{=EDU0000165}What a pleasure it is to see a woman of your beauty and intelligence in my humble bookshop. Might I suggest a volume on history to match your own knowledge and wisdom?";
        public const string WhatDoYouWant = "{=EDU0000166}What do you want, knave? Speak quickly, for I have better things to do than listen to your prattle.";
        public const string WhoDisturbsMeFrom = "{=EDU0000167}Who disturbs me from my rest? State your business or be gone, lest I set my dogs upon you.";
        public const string WhatBringsYouTo = "{=EDU0000168}What brings you to my humble establishment, wretch? If it is coin you seek, know that I demand payment up front.";
        public const string SpeakPlainlyForI = "{=EDU0000169}Speak plainly, for I have no patience for those who waste my time with idle chatter. What do you desire?";
        public const string WhatIsItYou = "{=EDU0000170}What is it you seek, traveler? Speak quickly, for my temper grows short with every passing moment.";
        public const string GreetingsStrangerWhatBusiness = "{=EDU0000171}Greetings, stranger. What business have you with me? Make it brief, for I am not in the mood for company.";
        public const string WhoDaresDisturbMy = "{=EDU0000172}Who dares disturb my peace? Speak your mind or leave me to my thoughts.";
        public const string WhatBringsYouToMy = "{=EDU0000173}What brings you to my doorstep, fool? State your business, or I shall have my guards remove you.";
        public const string WellMetTravelerState = "{=EDU0000174}Well met, traveler. State your purpose or be on your way. I have no patience for aimless wanderers.";
        public const string WhatDoYouWantPeasant = "{=EDU0000175}What do you want, peasant? I am not in the mood for pleasantries. Speak quickly and be on your way.";
        public const string WhatDoYouWantWench = "{=EDU0000176}What do you want, wench? Speak quickly, for I have no time for idle chatter.";
        public const string WhoAreYouTo = "{=EDU0000177}Who are you to disturb me? State your business or face the consequences.";
        public const string WhatBringsYouToMyDoorstep = "{=EDU0000178}What brings you to my doorstep, maiden? If it is coin you seek, be prepared to pay a fair price.";
        public const string SpeakPlainlyForIHave = "{=EDU0000179}Speak plainly, for I have no patience for those who prattle on. What is it you desire?";
        public const string WhatDoYouSeek = "{=EDU0000180}What do you seek, woman? Speak quickly, for I have more important matters to attend to.";
        public const string GreetingsFairLadyWhat = "{=EDU0000181}Greetings, fair lady. What business have you with me? Make it brief, for my time is precious.";
        public const string WhoDaresToInterrupt = "{=EDU0000182}Who dares to interrupt my solitude? Speak your mind or be on your way.";
        public const string WhatBringsYouHere = "{=EDU0000183}What brings you here, girl? State your purpose or risk facing my wrath.";
        public const string WellMetTravelerWhat = "{=EDU0000184}Well met, traveler. What is it that you seek? Speak quickly and be on your way.";
        public const string WhatDoYouWantHarlot = "{=EDU0000185}What do you want, harlot? I have no time for your games. State your business and be gone.";
        public const string FarewellGoodSirI = "{=EDU0000186}Farewell, good sir! I thank you for gracing my stall with your presence.";
        public const string AdieuMyFriendMay = "{=EDU0000187}Adieu, my friend! May the knowledge you've acquired from my books enrich your life.";
        public const string FarewellMyDearSir = "{=EDU0000188}Farewell, my dear sir! It was a pleasure to assist you in your quest for knowledge.";
        public const string GodspeedNobleSirI = "{=EDU0000189}Godspeed, noble sir! I bid you farewell and hope to see you again soon.";
        public const string FarewellMyGoodMan = "{=EDU0000190}Farewell, my good man! I thank you for your patronage and bid you a safe journey.";
        public const string MayTheBlessingsOf = "{=EDU0000191}May the blessings of the Almighty be upon you, my friend! Farewell, and happy reading.";
        public const string FareTheeWellKind = "{=EDU0000192}Fare thee well, kind sir! I hope the books you've acquired bring you much joy and enlightenment.";
        public const string MayYourThirstFor = "{=EDU0000193}May your thirst for knowledge never be quenched, my dear sir! Farewell, and may you find what you seek.";
        public const string FarewellMyEsteemedPatron = "{=EDU0000194}Farewell, my esteemed patron! It was an honor to serve you and share my love of books with you.";
        public const string GoodbyeMyDearSir = "{=EDU0000195}Goodbye, my dear sir! I bid you farewell with the hope that my books will bring you many hours of joy and learning.";
        public const string FarewellFairLadyI = "{=EDU0000196}Farewell, fair lady! I thank you for gracing my stall with your presence.";
        public const string AdieuMyDearMadam = "{=EDU0000197}Adieu, my dear madam! May the knowledge you've acquired from my books enrich your life.";
        public const string FarewellMyEsteemedPatroness = "{=EDU0000198}Farewell, my esteemed patroness! It was a pleasure to assist you in your quest for knowledge.";
        public const string GodspeedNobleLadyI = "{=EDU0000199}Godspeed, noble lady! I bid you farewell and hope to see you again soon.";
        public const string FarewellMyKindLady = "{=EDU0000200}Farewell, my kind lady! I thank you for your patronage and bid you a safe journey.";
        public const string MayTheBlessingsOfThe = "{=EDU0000201}May the blessings of the Almighty be upon you, my dear lady! Farewell, and happy reading.";
        public const string FareTheeWellFair = "{=EDU0000202}Fare thee well, fair maiden! I hope the books you've acquired bring you much joy and enlightenment.";
        public const string MayYourThirstForKnowledge = "{=EDU0000203}May your thirst for knowledge never be quenched, my dear lady! Farewell, and may you find what you seek.";
        public const string FarewellMyDearLady = "{=EDU0000204}Farewell, my dear lady! It was an honor to serve you and share my love of books with you.";
        public const string GoodbyeMyEsteemedPatroness = "{=EDU0000205}Goodbye, my esteemed patroness! I bid you farewell with the hope that my books will bring you many hours of joy and learning.";
        public const string FarewellGoodSirIHope = "{=EDU0000206}Farewell, good sir! I hope you will visit me again soon, so that we may continue our discussions of literature and romance.";
        public const string UntilWeMeetAgain = "{=EDU0000207}Until we meet again, my lord. May your heart be as full of joy as your mind is full of knowledge.";
        public const string ItHasBeenA = "{=EDU0000208}It has been a pleasure serving you, my gallant knight. I shall look forward to the day when you return to my humble bookshop.";
        public const string IBidYouAdieu = "{=EDU0000209}I bid you adieu, my lord. May your journey be as bright and fulfilling as the pages of the books you so avidly peruse.";
        public const string UntilNextTimeMy = "{=EDU0000210}Until next time, my good sir. May the knowledge you have gleaned from my books serve you well in all your endeavors.";
        public const string FarewellMyLordRemember = "{=EDU0000211}Farewell, my lord. Remember that my bookshop is always open to a man of your taste and refinement.";
        public const string ItHasBeenAn = "{=EDU0000212}It has been an honor serving a man of your stature and grace. May your travels be safe and your mind be ever expanded by the words within my books.";
        public const string UntilWeMeetAgainMy = "{=EDU0000213}Until we meet again, my lord. May the beauty and wisdom within my books be a constant source of inspiration for you.";
        public const string IShallMissYour = "{=EDU0000214}I shall miss your charming company, my dear sir. May the lessons you have learned within my books serve you well on your journey through life.";
        public const string FarewellMyLordKnow = "{=EDU0000215}Farewell, my lord. Know that the memory of your presence here shall linger within my heart like the fragrance of the roses in my garden.";
        public const string FarewellFairLadyMay = "{=EDU0000216}Farewell, fair lady! May the pages of the books you have selected be as enlightening and beautiful as your own countenance.";
        public const string UntilWeMeetAgainMyLady = "{=EDU0000217}Until we meet again, my lady. May the knowledge you have gained within my books serve to further enhance your already sparkling intellect.";
        public const string ItHasBeenAPleasure = "{=EDU0000218}It has been a pleasure serving a woman of such elegance and grace. May the journey of life bring you as much joy as your presence here has brought me.";
        public const string IBidYouAdieuMy = "{=EDU0000219}I bid you adieu, my lady. May the romance and passion within my books inspire you to ever greater heights of love and devotion.";
        public const string UntilNextTimeMyDear = "{=EDU0000220}Until next time, my dear lady. May the words within my books continue to kindle the fires of your own creativity and inspiration.";
        public const string FarewellFairMaidenRemember = "{=EDU0000221}Farewell, fair maiden. Remember that my bookshop is always open to a woman of your beauty and discerning taste.";
        public const string ItHasBeenAnHonor = "{=EDU0000222}It has been an honor serving you, my lady. May the lessons within my books guide you on your journey through life with ever greater wisdom and insight.";
        public const string UntilWeMeetAgainMyLadyMay = "{=EDU0000223}Until we meet again, my lady. May the knowledge and beauty within my books serve as a constant source of inspiration for your own life and endeavors.";
        public const string IShallMissYourCharming = "{=EDU0000224}I shall miss your charming company, my dear lady. May the memories of our conversations and the knowledge within my books be a constant comfort to you.";
        public const string FarewellMyLadyKnow = "{=EDU0000225}Farewell, my lady. Know that the beauty and radiance of your presence here shall remain within my heart like the glow of the stars in the night sky...";
        public const string DepartSwiftlyFromMy = "{=EDU0000226}Depart swiftly from my sight, you pestilent rat!";
        public const string AwayWithYouYou = "{=EDU0000227}Away with you, you foul and contemptuous knave!";
        public const string MayTheDevilTake = "{=EDU0000228}May the devil take you quickly, and swiftly at that!";
        public const string IBidYouFarewell = "{=EDU0000229}I bid you farewell, but do not return to my establishment!";
        public const string LeaveAtOnceAnd = "{=EDU0000230}Leave at once, and may you never darken my doorway again!";
        public const string TakeYourLeaveWithout = "{=EDU0000231}Take your leave without delay, before I take my own.";
        public const string YourCompanyHasGrown = "{=EDU0000232}Your company has grown increasingly tiresome, away with you, and quickly!";
        public const string BeGoneFromMy = "{=EDU0000233}Be gone from my sight, before I summon the guards to remove you!";
        public const string MayTheRoadYou = "{=EDU0000234}May the road you travel be long and arduous for you, and may you not find rest!";
        public const string ICareNotWhere = "{=EDU0000235}I care not where you go, so long as it is far away from my presence!";
        public const string IWouldLikeTo = "{=EDU0000236}I would like to see what you have";
        public const string IDontNeedAnything = "{=EDU0000237}I don't need anything else for now. Bye.";
        public const string PleasureDoingBusinessWith = "{=EDU0000238}Pleasure doing business with you. [ib:hip][rb:positive][rf:happy]";
        public const string FoundEverythingYouNeed = "{=EDU0000239}Found everything you need? [ib:hip][rb:positive][rf:happy]";
        public const string Satisfied = "{=EDU0000240}Satisfied? [ib:hip][rb:negative][if:angry]";
        public const string ThankYou = "{=EDU0000241}Thank you!";
        public const string CanIHelpYou = "{=EDU0000242}Can I help you with anything else? [ib:confident][if:convo_calm_friendly]";
        public const string AnythingElseConfident = "{=EDU0000243}Anything else? [ib:confident][if:convo_calm_friendly]";
        public const string WhatElse = "{=EDU0000244}What else? [ib:hip][if:angry]";
        public const string NotEnoughGold = "{=EDU0000245}Not enough gold...";
        public const string Bought = "{=EDU0000246}Bought ";
        public const string Sold = "{=EDU0000247}Sold ";
        public const string YeahSawRecentlyLook = "{=EDU0000248}Yeah, saw {VENDOR.FIRSTNAME} recently. Look around the town.";
        public const string IHeardYouCan = "{=EDU0000249}I heard you can find what you are looking for in {SETTLEMENT}.";
        public const string NoHaventHeardLately = "{=EDU0000250}No, haven't heard lately.";
        public const string Thanks = "{=EDU0000251}Thanks!";
        public const string AnythingElse = "{=EDU0000252}Anything else?";
        public const string GoodSirIWas = "{=EDU0000253}Good sir, I was hoping to purchase a book, and I was wondering if you have seen any book vendors in the area. Have any passed through your establishment recently?";
        public const string PrayKindSirHave = "{=EDU0000254}Pray, kind sir, have you had any news of any book vendors traveling in the vicinity? I am in search of some new reading material.";
        public const string ExcuseMeGoodSir = "{=EDU0000255}Excuse me, good sir. I am a bibliophile and I am on the lookout for a book vendor. Have any such merchants come through your establishment recently?";
        public const string MyGoodManI = "{=EDU0000256}My good man, I am in need of a book and was hoping to find a vendor nearby. Might you have seen any such tradespeople in recent days?";
        public const string HailSirIAm = "{=EDU0000257}Hail, sir. I am a lover of books and am seeking to purchase one. Would you happen to know of any book vendors that have passed through here lately?";
        public const string GreetingsSirIAm = "{=EDU0000258}Greetings, sir. I am in quest of a book and I was wondering if you have come across any book vendors recently. I would be much obliged if you could assist me in my search.";
        public const string MightYouBeSo = "{=EDU0000259}Might you be so kind as to inform me, good sir, if any book vendors have been seen in these parts recently? I am eager to add to my collection.";
        public const string GoodDaySirI = "{=EDU0000260}Good day, sir. I am in need of a book, and I was hoping to find a vendor nearby. Have you heard of any such merchants traveling in the area?";
        public const string IHopeThisFinds = "{=EDU0000261}I hope this finds you well, sir. I am a passionate reader and I am searching for a book vendor. Have any such individuals come to your establishment in recent times?";
        public const string ExcuseMeSirI = "{=EDU0000262}Excuse me, sir. I am a scholar and I am in need of some new reading material. Have you seen any book vendors around these parts lately?";
        public const string GoodSirIWasHoping = "{=EDU0000263}Good sir, I was hoping to expand my library, and I was wondering if you have seen any book vendors in the area recently. Any information you could provide would be greatly appreciated.";
        public const string DoYouKnowOf = "{=EDU0000264}Do you know of anyone who can help me to improve my skills?";
        public const string GreatIWillMark = "{=EDU0000266}Great! I will mark it on my map.";
        public const string IWantToLearn = "{=EDU0000267}{WEAPON_ICON} I want to learn how to make new weapon parts. Can you teach me?";
        public const string NotTodayComeTomorrow = "{=EDU0000268}Not today. Come tomorrow.";
        public const string OkAnythingElse = "{=EDU0000269}Ok. Anything else?";
        #endregion

        #region Menus
        public const string LearnToRead = "{=EDU0000044}Learn to read";
        public const string NobodyWantsToTeach = "{=EDU0000045}Nobody wants to teach you how to read. They think it's hopeless... (INT < {MIN_INT})";
        public const string YouFoundAScholar = "{=EDU0000046}You found a scholar who agreed to teach you how to read for {READ_PRICE}{GOLD_ICON} per hour.";
        public const string LetsDoThis = "{=EDU0000047}Let's do this!";
        public const string Leave = "{=EDU0000048}Leave";
        public const string MaybeNextTime = "{=EDU0000049}Maybe next time...";
        public const string TheScholarBeginsBy = "{=EDU0000050}The scholar begins by introducing the concept of the alphabet and the sounds each letter makes. He moves on to basic words and teaches how to pronounce them, as well as how to read them in context. The scholar emphasizes the importance of pronunciation and enunciation to accurately read and understand texts.";
        public const string Paid = "{=EDU0000051}Paid {READ_PAID}{GOLD_ICON}";
        public const string NotEnoughGoldTo = "{=EDU0000052}Not enough gold to continue learning...";
        public const string StopForNow = "{=EDU0000053}Stop for now";
        public const string LocalVillagersLookConfused = "{=EDU0000054}Local villagers look confused. After a short talk between themselves, the brightest of them points towards the town...";
        public const string LocalsLookPuzzledAfter = "{=EDU0000055}Locals look puzzled. After scratching their heads they suggest you should go to the town...";
        public const string ManageYourEducation = "{=EDU0000056}Manage your education";
        public const string CurrentlyReading = "{=EDU0000057}Currently reading: {newline}{newline}{READING_DATA}";
        public const string YouAreNotReading = "{=EDU0000058}You are not reading anything currently.";
        public const string SelectWhatToRead = "{=EDU0000059}Select what to read";
        public const string ThisLooksLikeA = "{=EDU0000060}This looks like a good book to read";
        public const string YouHaveAlreadyRead = "{=EDU0000061}You have already read this book.";
        public const string FromNowOnYou = "{=EDU0000062}From now on, you will read:";
        public const string Select = "{=EDU0000063}Select";
        public const string DecideNotToRead = "{=EDU0000065}Decide not to read anything";
        public const string YouCanRead = "{=EDU0000066}You can read!";
        public const string LetItBeKnown = "{=EDU0000067}Let it be known throughout the land that you are literate!";
        public const string StartReading = "{=EDU0000076}Start reading";
        public const string MeetTheScholar = "{=EDU0000081}Meet the scholar";
        public const string NoScholarsHere = "{=EDU0000082}No scholars here...";
        public const string ProbablyTavernKeeperCould = "{=EDU0000083}Propably Tavern Keeper could help...";
        public const string ScholarOffersTraining = "{=EDU0000084}{SCHOLAR_NAME}{newline}{newline}offers training in {SKILL_NAME} ({SCHOLAR_LEVEL}){newline}{newline}Price: {SCHOLAR_PRICE}{GOLD_ICON}/h  Duration: {TRAINING_DURATION}h";
        public const string WhoWillParticipate = "{=EDU0000085}Who will participate?";
        public const string RecentlyTrainedNeedTo = "{=EDU0000086}Recently trained, need to rest";
        public const string SelectWhoWillTrain = "{=EDU0000087}Select who will train";
        public const string PricePerPersonWith = "{=EDU0000088}Price per person {PERSON_PRICE} with {PARTICIPANT_NUMBER} attendee(s).{newline}{newline}Total price: {TOTAL_PRICE}";
        public const string IllBeBack = "{=EDU0000089}I'll be back...";
        public const string StartTraining = "{=EDU0000090}Start training?";
        public const string IsReadyToStart = "{=EDU0000091}{SCHOLAR_NAME} is ready to start training on {SKILL_NAME}.{newline}{newline}Training will cost {TOTAL_PRICE} for {PARTICIPANT_NUMBER} participant(s).{newline}{newline}Should we proceed?";
        public const string TrainingBy = "{=EDU0000092}Training by {SCHOLAR_NAME}, {SCHOLAR_LEVEL} in {SKILL_NAME}";
        public const string IChangedMyMind = "{=EDU0000093}I changed my mind...";
        public const string Interrupt = "{=EDU0000094}Interrupt";
        public const string TheQualityOfTraining = "{=EDU0000095}The quality of training decreased due to insufficient concentration of the participants...";
        public const string TrainingFinished = "{=EDU0000096}Training finished";
        public const string AllCapablePartyMembers = "{=EDU0000097}All capable party members";
        public const string CantAttendWounded = "{=EDU0000098}Can't attend - Wounded";
        public const string YouCantRead = "{=EDU0000099}You can't read...";
        public const string BookStash = "{=EDU0000113}Book Stash";
        #endregion

        #region Scholars
        public const string And = "{=EDU0000000}and";
        public const string Novice = "{=EDU0000077}novice";
        public const string Intermediate = "{=EDU0000078}intermediate";
        public const string Advanced = "{=EDU0000079}advanced";
        public const string Expert = "{=EDU0000080}expert";
        public const string TrySearchingIn = "{=EDU0000265}Try searching in ";
        public const string LadyPokesalot = "{=EDU0000273}Lady Pokesalot";
        public const string LadyBladeBelle = "{=EDU0000274}Lady Blade Belle";
        public const string FencingDevil = "{=EDU0000275}Fencing Devil";
        public const string Ironclad = "{=EDU0000276}Ironclad";
        public const string HoleyWatnic = "{=EDU0000277}Holey Watnic";
        public const string SimmonTheBrute = "{=EDU0000278}Simmon the Brute";
        public const string Snakeface = "{=EDU0000279}Snakeface";
        public const string BlorgTheUsplit = "{=EDU0000280}Blorg the Usplit";
        public const string LadyThrustalot = "{=EDU0000281}Lady Thrustalot";
        public const string Speargertha = "{=EDU0000282}Speargertha";
        public const string IngvarTheImpaler = "{=EDU0000283}Ingvar the Impaler";
        public const string GruumshTheGrim = "{=EDU0000284}Gruumsh the Grim";
        public const string SirRobinOfThe = "{=EDU0000285}Sir Robin of the Bow";
        public const string RonaEagleEye = "{=EDU0000286}Rona Eagle Eye";
        public const string DameArcheress = "{=EDU0000287}Dame Archeress";
        public const string MalikAlQaws = "{=EDU0000288}Malik al-Qaws";
        public const string PikTheDokson = "{=EDU0000289}Pik the Dokson";
        public const string MalcolmTheFast = "{=EDU0000290}Malcolm the Fast";
        public const string EveTheHunter = "{=EDU0000291}Eve the Hunter";
        public const string JohnWrongside = "{=EDU0000292}John Wrongside";
        public const string MavikVogKacher = "{=EDU0000293}Mavik Vog Kacher";
        public const string BenzurTheLeftie = "{=EDU0000294}Benzur the Leftie";
        public const string RavensEye = "{=EDU0000295}Raven's Eye";
        public const string MasterLi = "{=EDU0000296}Master Li";
        public const string LadyStirrupStruggler = "{=EDU0000297}Lady Stirrup Struggler";
        public const string SirEdwardEquestrian = "{=EDU0000298}Sir Edward Equestrian";
        public const string LadyIsabellaOfThe = "{=EDU0000299}Lady Isabella of the Iron Horse";
        public const string BlackHorseman = "{=EDU0000300}Black Horseman";
        public const string GoodwillGesturo = "{=EDU0000301}Goodwill Gesturo";
        public const string LadySprintalot = "{=EDU0000302}Lady Sprintalot";
        public const string CountessFlexington = "{=EDU0000303}Countess Flexington";
        public const string EdTheRock = "{=EDU0000304}Ed the Rock";
        public const string JohnTheIronbender = "{=EDU0000305}John the Ironbender";
        public const string EdwardSmellstone = "{=EDU0000306}Edward Smellstone";
        public const string HenryFurnaceheart = "{=EDU0000307}Henry Furnaceheart";
        public const string NicholasAnvilborn = "{=EDU0000308}Nicholas Anvilborn";
        public const string LoraTheCurious = "{=EDU0000309}Lora the Curious";
        public const string TrackerZiggy = "{=EDU0000310}Tracker Ziggy";
        public const string StruckSwampman = "{=EDU0000311}Struck Swampman";
        public const string IxtamnetovTheGreenman = "{=EDU0000312}Ixtamnetov the Greenman";
        public const string VovaTheLoser = "{=EDU0000313}Vova the Loser";
        public const string VoralTheHorseface = "{=EDU0000314}Voral the Horseface";
        public const string GerdaTeikitol = "{=EDU0000315}Gerda Teikitol";
        public const string GenBehindThePuddle = "{=EDU0000316}Gen 'Behind the Puddle'";
        public const string KasapBloodhand = "{=EDU0000317}Kasap Bloodhand";
        public const string NikoTheChildthief = "{=EDU0000318}Niko the Childthief";
        public const string AlexTheLatrineGrabber = "{=EDU0000319}Alex the Latrine Grabber";
        public const string UskiiTheLiberator = "{=EDU0000320}Uskii the Liberator";
        public const string LadyWinsome = "{=EDU0000321}Lady Winsome";
        public const string LadyGracealot = "{=EDU0000322}Lady Gracealot";
        public const string DameCharmelle = "{=EDU0000323}Dame Charmelle";
        public const string BaronessLovelyn = "{=EDU0000324}Baroness Lovelyn";
        public const string SirBaaalot = "{=EDU0000325}Sir Baaalot";
        public const string LordXi = "{=EDU0000326}Lord Xi";
        public const string TitusValerius = "{=EDU0000327}Titus Valerius";
        public const string MasterGreenzee = "{=EDU0000328}Master Greenzee";
        public const string SimonTheShrewd = "{=EDU0000329}Simon the Shrewd";
        public const string MoisheTheCounter = "{=EDU0000330}Moishe the Counter";
        public const string JacobTheJeweler = "{=EDU0000331}Jacob the Jeweler";
        public const string MustafaTheGoldenPalm = "{=EDU0000332}Mustafa the Golden Palm";
        public const string DondonSilenius = "{=EDU0000333}Dondon Silenius";
        public const string PetroTheMule = "{=EDU0000334}Petro the Mule";
        public const string ReginaldDeCornhill = "{=EDU0000335}Reginald de Cornhill";
        public const string UrsulaTheUnflappable = "{=EDU0000336}Ursula the Unflappable";
        public const string VetTheBroomstick = "{=EDU0000337}Vet the Broomstick";
        public const string MadamTonicia = "{=EDU0000338}Madam Tonicia";
        public const string BaronMercury = "{=EDU0000339}Baron Mercury";
        public const string ArchdukeParacelsusMagnificus = "{=EDU0000340}Archduke Paracelsus Magnificus";
        public const string HildaGeargrinder = "{=EDU0000341}Hilda Geargrinder";
        public const string JasonTheBuilder = "{=EDU0000342}Jason the Builder";
        public const string ConstructorCedric = "{=EDU0000343}Constructor Cedric";
        public const string ErikTheBoatmaker = "{=EDU0000344}Erik the Boatmaker";
        #endregion

        #region Book vendors
        public const string Eadric = "{=EDU0000001}Eadric";
        public const string Ingeborg = "{=EDU0000002}Ingeborg";
        public const string Ahsan = "{=EDU0000003}Ahsan";
        public const string TheBookVendor = "{=EDU0000004} the Book Vendor";
        public const string EadricIsAMiddle = "{=EDU0000005}Eadric is a middle-aged book vendor who hails from the Empire but pretends to be from the North. Short in height and always wearing monk clothes, he speaks in a pleasant voice and is incredibly polite. However, Eadric is also mysterious, always careful and cautious, as if hiding from someone. His past is shrouded in secrecy, and he keeps himself hidden from those around him, never revealing too much about himself. Despite this, he is known for his vast knowledge of literature and his impeccable customer service.";
        public const string IngeborgIsAYoung = "{=EDU0000006}Ingeborg is a young, tall, blonde girl from the Nord who can defend herself. Her father, a former soldier, taught her how to fight, while her mother instilled in her a passion for literature. She travels and sells books, using her skills to protect herself along the way. Despite her tough exterior, Ingeborg has a kind heart and is known for her extensive knowledge of literature.";
        public const string AhsanAnOldMan = "{=EDU0000007}Ahsan, an old man from a southern village, was always known for his hot temper. Despite his abrasive personality, he had a deep love of books, becoming a respected book vendor. As he grew older, Ahsan became increasingly isolated, retreating into his books as a shield against the world. Despite his grumpiness, he was revered for his knowledge and dedication to literature.";
        public const string EducationCantCreateBook = "{=EDU0000348}Education: Can't create book vendors... Reinstall the mod.";
        #endregion

        #region Weapon parts
        public const string SelectWhatPartsTo = "{=EDU0000270}Select what parts to learn:";
        public const string Selected = "{=EDU0000271}Selected: {PIECE_NAME}: {PRICE}{GOLD_ICON}";
        public const string YouDontHaveEnough = "{=EDU0000272}You don't have enough gold. Total price: {PRICE}{GOLD_ICON}";
        public const string EducationUnableToCall = "{=EDU0000349}Education: Unable to call OpenPart, incompatible game version!";
        #endregion

        #region Companions
        public const string LearnedHowToRead = "{=EDU0000120}{HERO_NAME} learned how to read!";
        #endregion

        #region Book Stash
        public const string ReadingLabel = "{=EDU0000101}Reading";
        public const string Books = "{=EDU0000102}Books";
        public const string Scrolls = "{=EDU0000103}Scrolls";
        public const string ReadLabel = "{=EDU0000104}Read";
        public const string ReadingWillIncreaseSkill = "{=EDU0000105}Reading {BOOK_NAME}, will increase {SKILL_NAME} skill.";
        public const string CurrentlyNotReadingAnything = "{=EDU0000106}Currently not reading anything.";
        public const string PartysBookStash = "{=EDU0000107}Party's Book Stash";
        public const string StopReading = "{=EDU0000108}Stop Reading";
        public const string PartyHasNoBooks = "{=EDU0000109}Party has no books";
        public const string PartyHasNoScrolls = "{=EDU0000110}Party has no scrolls";
        public const string CantRead = "{=EDU0000111}Can't read";
        public const string LearningToRead = "{=EDU0000112}Learning to read";
        public const string NeedIntToLearn = "{=EDU0000114}Need INT {MIN_INT} to learn to read.";
        public const string WillStartToLearn = "{=EDU0000115}Will start to learn to read soon.";
        public const string SeekScholarsInThe = "{=EDU0000116}Seek scholars in the town to learn to read.";
        public const string ItsNotEasyAnd = "{=EDU0000117}It's not easy and takes time...";
        public const string SelectBookOrScroll = "{=EDU0000118}Select book or scroll to read.";
        public const string BuyBooksOrScrolls = "{=EDU0000119}Buy Books or Scrolls from vendors to read.";
        public const string SelectTheNextBook = "{=EDU0000123}Select the next book automatically";
        public const string TheCompanionWillSelect = "{=EDU0000124}The companion will select the next book to read automatically upon finishing reading the current one";
        public const string Close = "{=EDU0000345}Close";
        public const string IntValue = "{=EDU0000346}INT: {INT_VALUE}";
        #endregion

        #region Map notification
        public const string CanRead = "{=EDU0000125}Can read!";
        #endregion
    }
}
