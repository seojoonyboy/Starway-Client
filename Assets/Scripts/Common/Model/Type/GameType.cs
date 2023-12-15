namespace Snowballs.Client.Type
{
	// 카드 등급.
	public enum CardGradeType
	{
		None = 0,
		Rank1 = 1,
		Rank2 = 2,
		Rank3 = 3,
		Rank4 = 4,
	}

	// 카드 파츠 타입.
	public enum CardPartsType
    {
		Frame = 0,       // 테두리
	}


	// 언어.
	public enum Language
	{
		None = 0,
		ko = 1,
		en = 2,
		jp = 3,
		th = 4
	}

	// 재화나 아이템. UsableItemInfo
	public enum PaymentItem
	{
		None = 0,
		Gold = 1,
		FreeDiamond = 2,
		Mileage = 3,
		Heart = 4,
		SlotItem1 = 5,          //십자가 아이템 고정
		SlotItem2 = 6,          //폭탄 아이템 고정
		SlotItem3 = 7,          //미러볼 아이템 고정
		NormalTicket = 8,       //일반 뽑기 티켓
		EventTicket = 9,        //이벤트 뽑기 티켓
		DecoTicket = 10,   //꾸미기 티켓(사용안함).
		MoveTicket = 11, // 이동 횟수 티켓


		InfiniteModeTicket = 12,

		SubscriptionGachaTicket = 13, //구독자 무료 뽑기 티켓

		Clover = 14,
		
		RhythmTicket = 15,

		Star = 16,
	}
    public enum CurveDirection
	{
		Left=0,
		Right=1,
	}
    public enum CurveDegree
    {
        Soft = 0,
        Hard = 1,
    }

    public enum TailEffectType
    {
	    None = 0,
	    Gold = 1,
	    Heart = 2,
	    FreeDiamond = 3,
	    Clover = 4,
	    PassKey = 5,
	    RhythmTicket=6,
	    StarGet = 7,
    }

    public enum ActiveItemType
    {
		None = 0,
		Heart = 1,
		SlotItem1 = 2,
		SlotItem2 = 3,
		SlotItem3 = 4,
	}

	public enum GachaType
	{
		None = 0,
		Basic = 1,
		Event = 2,
    }

	public enum ItemDataItemType
    {
		UsableItem = 1,
		ActiveItem = 2,
		ItemBox = 3,
		ItemRandomBox = 4,
		Card = 5,
		CardFrameParts = 6,
		CardFrameSet = 7,
		Profile = 8,
		SpecialMagazinePicture = 9,

		LevelUpItem = 10,		// 카드 경험치 아이템.
		EnhanceItem = 11,    // 카드 돌파 아이템.
		CardSon = 12,			// 신규 카드.
		ProfileSon = 13,         // 신규 프로필.
		Frame = 14, // 테두리
        IdCard= 16,         // 신규 명함.
		WishPoint = 17, // 천장 포인트.
	}

	// 추천상점 상품 타입.
	public enum RecommendProductType
	{
		None = 0,
		Subscription = 1,
		Pass = 2,
		Package = 3,
	}

	public enum RecommendAccessType
	{
		None = 0,
		All = 1,
		Subscription = 2,
		Level = 3,
	}


	public enum ShopPageType
    {
		Recommend = 1,
		Resource = 2,
		Mileage = 3,
	}

	public enum RecommendInPopupType
	{
		InGame_Fail = 1,
		InGame_Continue_1 = 2,
		InGame_Continue_2 = 3,
		InGame_Continue_3 = 4,
		BuyHeart = 5,                     // 완료.
		NotEnoughGold = 6,            // 완료.
		BuyGold = 7,                      // 완료.
		BuySlotItem1 = 8,              // 완료.
		BuySlotItem2 = 9,              // 완료.
		BuySlotItem3 = 10,              // 완료.
	}

	public enum ADType
	{
		Shop = 1,
		Message = 2,
		Move = 3,
		//Gacha = 4,
		SonGacha = 5,
	}

	public enum MagazineType
    {
		Level = 1,
		Special = 2,
    }

	public enum ClientErrorType
	{
		TitleDownloadImageError = 50001,

		AssetLoaderError = 50002,
		AssetLoaderErrorCountOver = 50003,

		AssetListNull = 50004,

		CheckPositionError = 50005,

		TermsWebViewError = 50006,


		ResourceDataDownloadException = 50007,

		NotNetworkConnection = 50008,
	}

	public enum EnjoyCardType
    {
		Mine = 1,
		MineDeco = 2,
		Yours = 3,
    }

	public enum SortType
	{
		Acquired = 1,
		Update = 2,
		Grade = 3,
		Level = 4,
		BattleModeScore = 5,

		Complete = 6,
	}
	
	public enum FrameSortType
	{
		Word = 1,
		Acquired = 2,
		Count = 3,
	}
	
	public enum SongSortType
	{
		Word = 1,
		Score = 2,
		Grade = 3,
		Favor = 4,
	}

	public enum FilterType
    {
		Grade,
		Level,
		Member,
		Theme,
    }

	public enum FilterListType
    {
		MyCardMain,
		CardBookMain,


    }


	public enum OrderType
	{
		Asc = 1,
		Desc = 2,
	}
	public enum myinfoType
	{
		Profile,
		BusinessCard,
	}
    public enum SettingType
    {
        Button,
        Icon,
    }

	public enum LobbyIconType
    {
		Ranking = 1,
		Mail = 2,
		Attendance = 3,
		Pass = 4,
		Collection =5,
		Package = 6,
		NormalMission = 7,
		EventMission = 8,
		PopupStore = 9,
    }

	public enum MissionType
	{
		Daily = 1,
		Weekly = 2,
		Event = 3,
	}

	public enum MissionStatusType
    {
		NotAchieve = 1,  // 달성하지 못 한 상태.
		Receivable = 2,   // 달성해서 보상을 받을 수 있는 상태.
		Complete = 3,    // 달성해서 보상까지 받은 상태.
	}

	public enum RhythmLeaderCardsGrade
	{
		None = 0,
		D = 1,
		C = 2,
		B = 3,
		A = 4,
		S = 5,
	}

	public enum PuzzleModeType
    {
		None = 0,
		Normal = 1,
		Starway = 2,
		Infinity = 3,
    }

	public enum RhythmScoreGradeType
    {
		None = 0,
		D = 1,
		C = 2,
		B = 3,
		A = 4,
		S = 5,
    }
}
