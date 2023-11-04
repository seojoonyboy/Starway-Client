using UnityEngine;


namespace Artistar.Rhythm.Core
{
    // const
    //      컴파일 상수, 스택에 할당됨(접근이 빠름), 선언과 함께 할당해야함
    // readonly
    //      런타임 상수, 생성자에서 할당 가능, 힙에 저장됨
    public class Constants
    {
        public const int MAX_KNOTS_IN_BRANCH  = 5;
        public const int MAX_CHANNEL = 12;

        public const float SCREEN_WIDTH = 1920f;
        public const float BASE_HEIGHT = 320;
        public const float NOTE_RADIOUS = 200f;
        public const float NOTE_TOUCH_MARGIN_RATIO = 1.5f;
        public const float BASE_LENGTH = 100;

        public const float LINE_RADIUS = 192;

        public const float LINE_POSITION_Y = -550f;

        public const float INIT_POS = 50000;

        public const string PERFECT = "Perfect";
        public const string GOOD = "Good";
        public const string MISS = "Miss";
        public const string BAD = "Bad";
        public const string Great = "Great";
    }

    public enum StageMode
    {
        Straight = 0,
        Pyramid = 1,
        Popcorn = 2,
    };

    public enum DifficultType
    {
        None = 0,
        Easy = 1,
        Normal = 2,
        Hard = 3,
        Extreme = 4,
    };

    public enum GridType
    {
        None = 0,
        X1 = 1,
        X2 = 2,
        X3 = 3,
        X4 = 4,
        X5 = 5,
        X6 = 6,
        X7 = 7,
        X8 = 8,
        Free = 99,
    };

    public enum KnotType
    {
        None = 0,
        Note = 1,
        BPM = 2,
        Meter = 3,
        Info = 4,
        Speed = 5,
        Width = 6,
        Wave = 7,
        Memo = 8,
        Grid = 9,
    };

    public enum KnotAttr
    {
        None = 0,
        Movable = 1,
        Fixed = 2, // 삭제 불가능, 이동 불가능
    };

    public enum NoteType
    {
        None = 0,
        A = 1,  //기본 단노트 
        B = 2,  // 롱 노트
        C = 3,  // 플릭 노트
        D = 4,  // 부스터 노트
        E = 5,
        F = 6,
        G = 7,
        H = 8,
        I = 9,
        J = 10,
    };

    // 라인 타입
    public enum LineType
    {
        None = 0,
        A = 1,
        B = 2,
        C = 3,
        D = 4,
        E = 5,
        F = 6,
        G = 7,
        H = 8,
        I = 9,
        J = 10,
    };

    public enum EaseType
    {
        None = 0,
        Linear = 1,
        EaseIn = 2,
        EaseOut = 3,
    };

    public enum JUDGMENT
    {
        None = 0,
        Perfect = 1,
        Great = 2,
        Good = 3,
        Bad = 4,
        Miss = 5,
    };    

    // 노트 위치 타입.
    public enum NoteLocationType
    {
        None = 0,
        Single = 1, // 롱노트가 아닌 단노트.
        BeginNote = 2, // 롱노트의 시작노트.
        CenterNote = 3,  // 롱노트의 중간 노트.
        EndNote = 4,  // 롱노트의 끝노트.
    }

    public enum RhythmGameType
    {
        None = 0,
        Normal = 1,
        Tutorial = 2,
    }
}
