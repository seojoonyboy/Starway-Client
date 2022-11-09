
namespace Artistar.Puzzle.Core
{
    public enum CellType
    {
        None = 0,               // 정의되지 않음
        Alive = 1,              // 블럭이 들어가서 역할을 수행하여 살아있다고 표현, default
        Dead = 2,               // 고정형 블럭이 들어가서 역할을 수행하지 않아 죽어있다고 표현
    };

    public enum CellAttr
    {
        None = 0,               // 정의되지 않음, default
        Genesis = 1,            // 제네시스 셀인가?
        FlowerpotTerminal = 2,  // 화분종착지점 셀인가?
        WarpIn = 3,             // 블럭 공간이동 입구인가?
        WarpOut = 4,            // 블럭 공간이동 출구인가?
        NoRefresh = 5,          // 맞출 수 있는 블럭이 없는 경우 블럭을 재생성 안하는 셀
    };

    public enum BlockType
    {
        // 활당되지 않은 블록타입
        None = 0,

        // 직사각형 스테이지가 아니라 기억자 스테이지와 같은 일부 사용안하는 블럭의 경우
        // Invalid 타입의 블럭을 할당해야 한다.
        Invalid = 1,                // 사용안하는 블록공간을 표현하기 위해서 사용되는 블록타입

        // 일반블록
        // CAUTION: ClearType과 숫자를 맞추었으므로 변경에 주의 해야 한다.
        Red = 101,                  // 일반블록1
        Blue = 102,                 // 일반블록2
        Green = 103,                // 일반블록3
        Yellow = 104,               // 일반블록4
        Purple = 105,               // 일반블록5
        Pink = 106,                 // 일반블록6
        Brown = 107,                // 일반블록7

        // 특수블록
        PaperPlane = 301,           // 타겟블록 : 같은 ID의 [일반 블록]이 네모 형태로 4개가 연결 되었을 때
        Rocket = 302,               // 십자블록 : 같은 ID의 [일반 블록]이 가로 4개 또는 세로 4개가 연결 되었을 때
        Bomb = 303,                 // 폭탄블록 : 같은 ID의 [일반 블록]이 5개가 L 또는 T 모양으로 연결 될 때
        Mirrorball = 304,           // 미러볼블록 : 같은 ID의 [일반 블록]이 가로 5개 또는 세로 5개가 연결 되었을 때
        ShootingStar = 305,         // 피날레블록 : 같은 ID의 [일반 블록]이 7개가  T 모양으로 연결 될 때

        // 특수블록 조합
        RocketRocket = 501,
        RocketPaperPlane = 502,
        RocketBomb = 503,
        RocketMirrorball = 504,
        PaperPlanePaperPlane = 505,
        PaperPlaneBomb = 506,
        PaperPlaneMirrorball = 507,
        BombBomb = 508,
        BombMirrorball = 509,
        MirrorballMirrorball = 510, // 피넬레와 동일

        // 미션블록
        Trophy = 701,               // 트로피           (O) OK
        // Fireworkbox = 702,       // 폭죽상자          (X)
        Luckyball = 703,            // 럭키볼           (O) OK
        Grass = 704,                // 잔디             (O) OK
        TicketBox = 705,            // 티켓박스          (O) OK
        Barricade = 706,            // 바리케이드         (△) OK
        Gemstone = 707,             // 보석             (O) OK
        // Popcornbox = 708,        // 팝콘             (X)
        RedCarpet = 709,            // 레드카펫          (X)  
        Woodbox = 710,              // 나무상자          (O) OK
        Puddle = 711,               // 물웅덩이          (O) OK
        Stand = 712,                // 2x2블록크기의 관중석 (△) OK

        // etc
        Fence = 901,                // 울타리            (O) OK
        Random = 902,               // 최초 블럭 깔아 줄때 가상으로 사용되는 블럭, 제네시스 셀에서 사용되는 랜덤 블럭용

        // 2022.08.19 : 블록타입 추가
        
        // 동일기능, 나무상자타입 추가 = Woodbox(710)
        IceCube = 7101,
        TopiarySpring = 7102,
        TopiaryWinter = 7103,
        FloorLamp = 7104,

        // 동일기능, 럭키볼타입 추가 = Lockyball(703)
        TeaCup = 7031,
        Vase = 7032,
        Pumpkin = 7033,
        Lantern = 7034,

        // 동일기능, 보석타입 추가 = Gemstone(707)
        Coconut = 7071,
        CannedSoda = 7072,
        CannedFood = 7073,
        JewelStash = 7074,

        // 동일기능, 잔디타입 추가 = Grass(704)
        Snow = 7041,

        // 동일기능, 2x2 관중석타입 추가 = Stand(712)
        Pizza = 7121,
        Fridge = 7122,
        Fishbowl = 7123,

        // 신규기능, 2x2 풍선타입
        RainbowBalloonBox = 720,
        RedBalloonBox = 721,
        YellowBalloonBox = 722,
        GreenBalloonBox = 723,
        PurpleBalloonBox = 724,

        // 신규기능, 색깔나무상자
        RedWoodbox = 730,
        YellowWoodbox = 731,
        GreenWoodbox = 732,
        PurpleWoodbox = 733,

        // 신규기능, 2x2 금고
        Vault = 713,

        // 신규기능, 금속상자
        IronBox = 714,

        // 2022.08.31 : 카드스킬블록 추가

        CardSkill = 903,
    };

    // 블럭 종류에 따른 속성
    public enum BlockAttr
    {
        None = 0,               // 정의되지 않음
        Movable = 1,            // 일반블록, default
        Fixable = 2,            // 고정블록

        Nullable = 99,          // 특수블록을 적용할 때 임시 백업용으로 사용한다.
    };

    // 중력의 영향으로 블럭이 떨어지는 상태
    // BlockAttr가 Movable 속성이 있어야 상태값의 변화를 수용한다.
    public enum BlockState
    {
        None = 0,               // 정의되지 않음
        Fixed = 1,              // 고정 상태, default
        Floating = 2,           // 플로팅 상태
    };

    // 2x2 등의 비정형 크기 블록의 종속관계
    public enum BlockRank 
    {
        None = 0,
        Master = 1,
        Slave = 2,
    };

    public enum GenesisType
    {
        None = 0,               // 정의 되지 않았다.
        Randomable = 1,         // 랜덤으로 블럭을 채워준다. 
        Stackable = 2,          // 미리 채워진 방식으로 블록을 추가한다.
        RepeatedlyStackable = 3,// 미리 채워진 방식으로 블록을 추가하고 전체를 반복한다.
    };

    public enum MatchType
    {
        None = 0,

        NormalLeftHorizontal = 1001,                     // 수평3칸, 기준블럭이 왼쪽
        NormalCenterHorizontal = 1002,                   // 수평3칸, 기준블럭이 중앙
        NormalRightHorizontal = 1003,                    // 수평3칸, 기준블럭이 오른쪽
        NormalTopVertical = 1004,                        // 수직3칸, 기준블럭이 윗쪽
        NormalCenterVertical = 1005,                     // 수직3칸, 기준블럭이 중앙
        NormalBottomVertical = 1006,                     // 수직3칸, 기준블럭이 아랫쪽
        
        SpecialTargetRightBottom = 2001,                 // 2x2, 기준블럭이 우하단 기준
        SpecialTargetLeftBottom = 2002,                  // 2x2, 기준블럭이 좌하단 기준
        SpecialTargetLeftTop = 2003,                     // 2x2, 기준블럭이 좌상단 기준
        SpecialTargetRightTop = 2004,                    // 2x2, 기준블럭이 우상단 기준
        
        SpecialTargetRightBottom3MatchHorizontal = 2501, // 2x2+1, 기준블록 우하단+수평3매치
        SpecialTargetRightBottom3MatchVertical = 2502,   // 2x2+1, 기준블록 우하단+수직3매치
        SpecialTargetLeftBottom3MatchHorizontal = 2503,  // 2x2+1, 기준블록 좌하단+수평3매치
        SpecialTargetLeftBottom3MatchVertical = 2504,    // 2x2+1, 기준블록 좌하단+수직3매치
        SpecialTargetLeftTop3MatchHorizontal = 2505,     // 2x2+1, 기준블록 좌상단+수평3매치
        SpecialTargetLeftTop3MatchVertical = 2506,       // 2x2+1, 기준블록 좌상단+수직3매치
        SpecialTargetRightTop3MatchHorizontal = 2507,    // 2x2+1, 기준블록 우상단+수평3매치
        SpecialTargetRightTop3MatchVertical = 2508,      // 2x2+1, 기준블럭 우상단+수직3매치

        SpecialCrossHorizontalLeft = 3001,               // 1x4, 수평모양 좌측기준블록
        SpecialCrossHorizontalRight = 3002,              // 1x4, 수평모양 우측기준블록
        SpecialCrossVerticalTop = 3003,                  // 4x1, 수직모양 윗쪽기준블록
        SpecialCrossVerticalBottom = 3004,               // 4x1, 수직모양 아랫쪽기준블록
        
        SpecialBombSickleRightTop = 4001,                // ㄱ자 모양, 우상단 기준블록
        SpecialBombSickleRightBottom = 4002,             // 90도 돌린 ㄱ자 모양, 우하단 기준블록
        SpecialBombSickleLeftBottom = 4003,              // 180도 돌린 ㄱ자 모양 => ㄴ자 모양, 좌하단 기준블록
        SpecialBombSickleLeftTop = 4004,                 // 270도 돌린 ㄱ자 모양, 좌상단 기준블록
        SpecialBombTeeTop = 4005,                        // T자모양 : 기준블록이 윗쪽
        SpecialBombTeeLeft = 4006,                       // T자모양 : 기준블록이 왼쪽
        SpecialBombTeeBottom = 4007,                     // T자모양 : 기준블록이 아랫쪽
        SpecialBombTeeRight = 4008,                      // T자모양 : 기준블록이 오른쪽

        SpecialBombTeeTop4MatchLeft = 4501,              // T자모양 : 기준블록 상단 4Match 좌측
        SpecialBombTeeTop4MatchRight = 4502,             // T자모양 : 기준블록 상단 4Match 우측
        SpecialBombTeeLeft4MatchTop = 4503,              // T자모양 : 기준블록 좌측 4Match 상단
        SpecialBombTeeLeft4MatchBottom = 4504,           // T자모양 : 기준블록 좌측 4Match 하단
        SpecialBombTeeBottom4MatchLeft = 4505,           // T자모양 : 기준블록 하단 4Match 좌측
        SpecialBombTeeBottom4MatchRight = 4506,          // T자모양 : 기준블록 하단 4Match 우측
        SpecialBombTeeRight4MatchTop = 4507,             // T자모양 : 기준블록 우측 4Match 상단
        SpecialBombTeeRight4MatchBottom = 4508,          // T자모양 : 기준블록 우측 4Match 하단

        SpecialLaserHorizontal = 5001,                   // 5x1, 특수블럭/레이져 : 수직모양 I
        SpecialLaserVertical = 5002,                     // 1x5, 특수블럭/레이져 : 수평모양 I

        SpecialFinaleTeeTop = 6001,                      // 특수블럭/피날레 : 기준블록이 윗쪽
        SpecialFinaleTeeLeft = 6002,                     // 특수블럭/피날레 : 기준블록이 왼쪽
        SpecialFinaleTeeBottom = 6003,                   // 특수블럭/피날레 : 기준블록이 아랫쪽
        SpecialFinaleTeeRight = 6004,                    // 특수블럭/피날레 : 기준블록이 오른쪽
    };

    public enum ClearType
    {
        None = 0,

        // 일반블록 제거 횟수
        Normal = 100,
        // CAUTION: 일부러 아래 1~7은 블럭타입과 동일하게 맞추었다.
        Red = 101,
        Blue = 102,
        Green = 103,
        Yellow = 104,
        Purple = 105,
        Pink = 106,
        Brown = 107,

        // 특수블록 폭파 횟수
        Special = 200,
        // CAUTION: 일부러 아래 특수블록5개는 블럭타입과 동일하게 맞추었다.
        PaperPlane = 301,
        Rocket = 302,
        Bomb = 303,
        Mirrorball = 304,
        ShootingStar = 305,

        // 트로피(화분) 화면하단 이동 횟수
        Throphy = 201,
        // 폭죽상자 제거 횟수
        // Fireworkbox = 202,
        // 럭키볼(푸딩)제거 횟수
        Luckyball = 203,
        // 잔디(뽁뽁이)
        Grass = 204,
        // 티켓박스(도시락) 주변에 블록 폭파할 때 티켓 한 개를 수집
        TicketBox = 205,
        // 바리케이드(철창(감옥)) 제거 횟수
        Barricade = 206,
        // 보석(캔)
        Gemstone = 207,
        // 팝콘상자 주변에 블록 폭파 할 때 팝콘 수집, 연쇄 작용 있음
        // Popcornbox = 208,
        // 레드카펫(물감)
        RedCarpet = 209,
        // 나무상자(종이상자)
        Woodbox = 210,
        // 물웅덩이(잔디) 제거 횟수
        Puddle = 211,
        // 관중석(2x2블록크기의 세탁기)
        Stand = 212,

        // 2022.08.19 : 블록타입 추가

        IceCube = 401,
        TopiarySpring = 402,
        TopiaryWinter = 403,
        FloorLamp = 404,
        
        TeaCup = 405,
        Vase = 406,
        Pumpkin = 407,
        Lantern = 408,

        Coconut = 409,
        CannedSoda = 410,
        CannedFood = 411,
        JewelStash = 412,

        Snow = 413,

        Pizza = 414,
        Fridge = 415,
        Fishbowl = 416,

        // 신규기능, 2x2 풍선타입
        BalloonBox = 417,
        RedBalloonBox = 418,
        YellowBalloonBox = 419,
        GreenBalloonBox = 420,
        PurpleBalloonBox = 421,

        // 신규기능, 색깔나무상자
        ColoredWoodbox = 428,
        RedWoodbox = 422,
        YellowWoodbox = 423,
        GreenWoodbox = 424,
        PurpleWoodbox = 425,

        // 신규기능, 2x2 금고
        Vault = 426,

        // 신규기능, 금속상자
        IronBox = 427,

        // 타임어텍 (Mode == 1)
        TimeAttack = 9999,
    };

    public enum CardSkillType
    {
        None = 0,

        Emerald_Horizontal_3 = 1,
        Emerald_Vertical_3 = 2,
        Emerald_Right_Diagonal_3 = 3,
        Emerald_Left_Diagonal_3 = 4,
        Emerald_Random_3 = 5,

        Sapphire_Horizontal_5 = 6,
        Sapphire_Vertical_5 = 7,
        Sapphire_Right_Diagonal_5 = 8,
        Sapphire_Left_Diagonal_5 = 9,
        Sapphire_Cross_5 = 10,
        Sapphire_Plus_5 = 11,
        Sapphire_Random_5 = 12,

        Ruby_Horizontal_9 = 13,
        Ruby_Vertical_9 = 14,
        Ruby_Right_Diagonal_9 = 15,
        Ruby_Left_Diagonal_9 = 16,
        Ruby_Cross_9 = 17,
        Ruby_Plus_9 = 18,
        Ruby_3x3_9 = 19,
        Ruby_Random_9 = 20,

        Gold_Cross_17 = 21,
        Gold_Plus_17 = 22,
        Gold_Horizontal_Cross_17 = 23,
        Gold_Vertical_Cross_17 = 24,
        Gold_Horizontal_Elipse_17 = 25,
        Gold_Vertical_Elipse_17 = 26,
        Gold_Random_17 = 27,
    };

    public enum Mode
    {
        Normal = 0,         //시간제한이 없는 일반 모드
        TimeAttack = 1,     //시간제한
        NormalAndTime = 2,  //시간제한 + 목표 타일
    };
};
