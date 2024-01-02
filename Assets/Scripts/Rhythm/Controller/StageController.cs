using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Artistar.Rhythm.Core;
using Snowballs.Client.Controller.Tutorial;
using Constants = Artistar.Rhythm.Core.Constants;
using Snowballs.Client.Scene;
using Snowballs.Network.Dto;
using Snowballs.Client.Model;
using StageMode = Artistar.Rhythm.Core.StageMode;
using Snowballs.Util;
using Snowballs.Client.Controller;
using System.Collections;
using Snowballs.Client.Type;
using Cysharp.Threading.Tasks;
#if UNITY_ANDROID
using UnityEngine.AdaptivePerformance;
using UnityEngine.AdaptivePerformance.Samsung.Android;
#endif

namespace Artistar.Rhythm.Controller
{
    public enum StageState
    {
        Init = 0,
        Play = 1,
        Pause = 2,
        Completed = 3,
    };

    public enum StagePlayState
    {
        Normal = 0,
        Fever = 1,
    };

    /// <summary>
    /// 스테이지의 가장기본을 제어하는 StageController. 
    /// 노트관리나 스테이지상태 등등 굵직한것들을 관리하고 분할된 StageController 의 함수를 호출.
    /// 
    /// 
    /// = StageAutoController   - 스테이지 오토플레이에 대한 제어
    /// = StageEffectController  - 스테이지 이펙트에 대한 제어
    /// = StageSoundController - 스테이지 사운드에 대한 제어
    /// = StageTouchController  - 스테이지 터치에 대한 제어
    /// = StageUIController       - 스테이지 UI에 대한 제어
    /// = StageVideoController  - 스테이지 비디오에 대한 제어
    /// 
    /// 
    ///  StageController 에서 전반적인 데이터 및 화면을 초기화하고 
    ///  Update 문에서 노트에 대한 생성 움직임와 판정 그리고 스테이지 상태 처리.
    ///  StageController의 근본이 되는 스크립트.
    /// </summary>

    public partial class StageController : BaseController
    {

        // StageController 싱글톤 인스턴스.
        public static StageController Instance;

        public delegate void DelegateController(UInt32 reserved = 0);

      //  public DelegateController delegateUpdateDashboard = null; // 데쉬보드 호출

        public DelegateController delegatePlayOrPause = null; // 플레이 or 정지

        public DelegateController delegateCompleted = null; // 완료 후 

        public DelegateController delegateNoteCheck = null; // 판정 첵크


        #region ObjectPool

        /// <summary>
        /// https://docs.unity3d.com/ScriptReference/Pool.ObjectPool_1.html 
        /// 유니티에서 공식 제공하는 오브젝트 풀링 사용.
        /// </summary>

        // NoteController 형식의 오브젝트풀 객체.
        private IObjectPool<NoteController> noteObjectPool;

        // LineController 형식의 오브젝트풀 객체.
        private IObjectPool<LineController> lineObjectPool;

        // TouchEffectController 형식의 오브젝트풀 객체.
        private IObjectPool<TouchEffectController> touchObjectPool;

        // 외부에서 접근이 필요해 생성한 Property.
        public IObjectPool<TouchEffectController> TouchObjectPool
        {
            get
            {
                return touchObjectPool;
            }
        }


        // 오브젝트 풀링에 생성 될 노트 프리팹.
        [SerializeField]
        private GameObject noteObjectPrefab;

        // 오브젝트 풀링에 생성 될 라인 프리팹.
        [SerializeField]
        private GameObject lineObjectPrefab;

        // 오브젝트 풀링에 생성 될 터치효과 프리팹.
        [SerializeField]
        private GameObject touchObjectPrefab;

        // 오브젝트 풀링으로 생성을 위한 부모 Transform.
        [SerializeField]
        private Transform objectPoolParent;

        // 오브젝트 풀링으로 생성을 위한 부모 Transform.
        [SerializeField]
        private Transform touchObjectPoolParent;

        // 초기 노트 프리팹 생성 개수.
        int noteCreateCount = 50;

        // 초기 라인 프리팹 생성 개수.
        int lineCreateCount = 20;

        // 초기 터치 효과 프리팹 생성 개수.
        int touchEffectCreateCount = 6;

        #endregion



        #region SerializeField

        // 기본 사용되는 카메라.
        [SerializeField]
        private Camera cam;

        // 튕기기 노트 기본 Animator. (타이밍을 동일하게 가져가기위해 기준이 되는 Animator)
        [SerializeField]
        private Animator flickAnimator;

      //  public Material lineEnableMaterial; 

     //   public Material lineDisableMaterial;

        #endregion



        #region Property

        public Animator FlickAnimator
        {
            get
            {
                return this.flickAnimator;
            }
        }

        #endregion



        // 게임플레이 사용되는 기본 정보를 갖고는 오브젝트들.
        #region GamePlay Variables

        [HideInInspector]
        public UInt32 tickNumber = 0;

        [HideInInspector]
        public float oldTick = 0.0f;
        [HideInInspector]
        public float newTick = 0.0f;
        [HideInInspector]
        public float noteNewTick = 0.0f;
        [HideInInspector]
        public float velocity = 0.0f;

        float oldTrackCurrentTime;
        float trackCurrentTime;
        double trackStartTime;
        double trackPauseTime;
        float trackTotalPauseTime;

        private StageState _state = StageState.Init;
        [HideInInspector]
        public StageState state
        {
            get { return this._state; }
            set
            {
                if (this._state != value)
                {
                    this._state = value;
                    if (StageState.Play == value || StageState.Pause == value)
                    {
                        if (null != this.delegatePlayOrPause)
                            this.delegatePlayOrPause();
                        if (StageState.Play == value)
                        {
                            this.musicAudioSource.Play();
                           // this.isFirstMusic = true;
                        }
                        else
                        {
                            this.musicAudioSource.Pause();
                            trackPauseTime = AudioSettings.dspTime;
                        }
                    }
                }
            }
        }

        private StagePlayState playState = StagePlayState.Normal;

        public StagePlayState PlayState
        {
            get { return this.playState; }
            set
            {
                this.playState = value;
            }
        }

        // 현재 생성되어있는 Knot들.
        private List<Knot> knots = new List<Knot>(50);

        // 현재 생성되어있는 NoteController들.
        private List<NoteController> activeNotes = new List<NoteController>(50);

        // 살아있는 라인들. (기존 Find로 찾고있는것을 리스트나 딕셔너리로 관리하기 위해...)
        private List<LineController> activeLines = new List<LineController>(20);

        private System.Random criticalRandom = new System.Random();

        private int criticalCheckValue = 0;

        private int continueTryCount = 0;


        private int boosterNoteClearCount = 0;

        // 피버 시작된 시간.
        [HideInInspector]
        private float feverStartNewTick = 0f;

        // 피버 마무리 되는 시간.
        [HideInInspector]
        private float feverStartEndTick = 0f;


        private int feverStateCount = 0;

        /// <summary>
        ///  판정변수. 미리 할당한다.
        /// </summary>

        // 초기 HP.
        [HideInInspector]  public double InitialHP = 0;

        //노트별 점수
        [HideInInspector] private int normalNoteHitScore = 0;
        [HideInInspector] private int longNoteHitScore = 0;
        [HideInInspector] private int flickNoteHitScore = 0;
        [HideInInspector] private int boosterNoteHitScore = 0;

        //노트별 피버 점수
        [HideInInspector] private int normalNoteHitFeverScore = 0;
        [HideInInspector] private int longNoteHitFeverScore = 0;
        [HideInInspector] private int flickNoteHitFeverScore = 0;
        [HideInInspector] private int boosterNoteHitFeverScore = 0;


        // 노트별 미스 차감 점수.
        [HideInInspector] public double normalNoteMissScore = 0;
        [HideInInspector] public double longNoteMissScore = 0;
        [HideInInspector] public double flickNoteMissScore = 0;
        [HideInInspector] public double boosterNoteMissScore = 0;

        // 판정등급 스코어 비율
        [HideInInspector] private double perfectSocreRatio = 1d;
        [HideInInspector] private double greatSocreRatio = 1d;
        [HideInInspector] private double goodSocreRatio = 1d;
        [HideInInspector] private double badSocreRatio = 1d;
        [HideInInspector] private double missSocreRatio = 1d;

        // 판정등급 라이프 소실율
        [HideInInspector] public double perfectDecreaseHPRatio = 1d;
        [HideInInspector] public double greatDecreaseHPRatio = 1d;
        [HideInInspector] public double goodDecreaseHPRatio = 1d;
        [HideInInspector] public double badDerceaseHPRatio = 1d;
        [HideInInspector] public double missDecreaseHPRatio = 1d;

        [HideInInspector] public bool perfectCombo = true;
        [HideInInspector] public bool greatCombo = true;
        [HideInInspector] public bool goodCombo = false;
        [HideInInspector] public bool badCombo = false;
        [HideInInspector] public bool missCombo = false;


        // 장착한 카드에 따른 스코어 등급 배율.
        private double scoreGradeRatio = 1d;

        // 장착한 카드에 따른 초기 스코어 등급.
        [HideInInspector] public RhythmScoreGradeType currentScoreGrade = RhythmScoreGradeType.D;

        // 콤보에 따른 배율.
        private double comboRatio = 1d;

        private int comboMinvalue = 0;
        private int comboMaxvalue = 0;

        // 스코어 등급 게이지 Min, Max 값.
        private int gradeGaugeMinValue = 0;
        private int gradeGaugeMaxValue = 0;


        // 장착된 카드의 노트 당 보너스 점수.
        private double cardsBonusScore = 0d;

        // 크리티컬 확률.
        private double criticalRatio = 0d;

        // HP 감소 %.
        [HideInInspector] public double lifeDecreaseRatio = 0d;

        [HideInInspector] public double defaultWeightRatio = 0d;
        [HideInInspector] public double feverWeightRatio = 0d;

        [HideInInspector] public int feverMaxCount = 0;
        [HideInInspector] public float feverRetentionTime = 0f;

        [HideInInspector] public NoteType boosterCountNoteType = NoteType.D;
        [HideInInspector] public int boosterActiveCount = 0;


        [HideInInspector] public bool isNoteSoundPlay = true;

        #endregion



        #region Const Variables


#if UNITY_EDITOR || UNITY_ANDROID
        // 노트 체크하기위한 X값.
        private const float DeviceSyncInterpolationTime = -0f;
#elif UNITY_IOS
        private const float DeviceSyncInterpolationTime = 0.02f;
#else
        private const float DeviceSyncInterpolationTime = 0f;
#endif

        // 플릭노트 체크하기위한 거리 제곱값.
        private const float FlickSqrMagnitude = 3;

        // 롱 플릭노트 체크하기위한 거리 제곱값.
        private const float LongFlickSqrMagnitude = 2f;

        // 노트 체크하기위한 X값.
        private const float NoteCheckXVlaue = 180f;

        // 노트 판정을 위한 매직 넘버..? 
        private const float NoteCheckTimingTime = 0f;

        // 노트 판정 위한 허용 되는 +- 시간.
        private const float NoteCheckTime = 0.250f;

        // 노트 Perfect 판정을 위한 허용 되는 시간.
        private const float NoteCheckPerfectTime = 0.050f;

        // 노트 Great 판정을 위한 허용 되는 시간.
        private const float NoteCheckGreatTime = 0.095f;

        // 노트 Good 판정을 위한 허용 되는 시간.
        private const float NoteCheckGoodTime = 0.130f;

        // 노트 Bad 판정을 위한 허용 되는 시간.
        private const float NoteCheckBadTime = 0.250f;

        // 노트 판정을 위한 뒤쪽에 대한 보정값. (원근감 때문에 기준선 위쪽 아래쪽 차이가 있어 보인다.)
        private const float NoteCheckInterpolationValue = 1.15f;

        // 플릭노트의 판정을 좀 더 여유롭게 주기위한 보정 값.
        private const float FlickInterpolationValue = 1.15f;

        // 롱노트 떼기를 좀 더 여유롭게 주기위한 보정 값.
        private const float LongEndInterpolationValue = 1.15f;

        // DeltaTime 의 지난시간 과 AudioSettings.dspTime 지난 시간의 오차 허용 범위. 이값 이상의 오차가 발생할 경우 AudioSettings.dspTime로 현재시간을 적용해준다. (매 프레임 많이 발생하면안됨..)
        private const float MarginOfErrorValue = 0.02f;

        private bool AccurateFlick = true;

        private const string INGAME_CONST = "Ingame";

#endregion



#region Private Variables

        private float delta; // Time.deltaTime 을 담는 변수.

        private bool isRefreshDashboard; // 대쉬보드 업데이트를 해야하는지 판별하는 변수. (좀 더 확인 필요.)

      //  private bool isFirstMusic = true; // 처음만 음악 씽크를 맞추기위한 변수.

        private Dictionary<NoteType, NoteProcessInfo> noteProcessInfo = new Dictionary<NoteType, NoteProcessInfo>();

        public class NoteProcessInfo
        {
            public int noteBasicScore; // 노트 기본 점수.
            public int noteBasicDisScore; // 노트 기본 차감 점수.
        }

#endregion



#region MonoBehaviour Methods

        void Awake()
        {
            // 기기에 따른 프레임 설정.
            this.SetTargetFrameRate();


            // SoundController 초기화.
            this.InitSoundController();


            this.InitValue();
            /// ... 추가로 초기화 필요한 부분 넣으면 된다.
            /// 

            /*stage.bottomMarginTick  = NoteCheckTime = NoteCheckBadTime = PlayerPrefs.GetFloat("noteCheckInput", 0.2f);
            NoteCheckPerfectTime = PlayerPrefs.GetFloat("perfectInput", 0.05f);
            NoteCheckGreatTime = PlayerPrefs.GetFloat("greatInput", 0.075f);
            NoteCheckGoodTime = PlayerPrefs.GetFloat("goodInput", 0.1f);

            FlickSqrMagnitude = PlayerPrefs.GetFloat("flickInput", 20f);
            LongFlickSqrMagnitude = PlayerPrefs.GetFloat("longFlickInput", 4f);

            AccurateFlick = (PlayerPrefs.GetInt("accurateFlickToggle", 0) != 0);*/
        }


        void Start()
        {
            Instance = this;

            this.SetObject();

            // 터치 정보 초기화.
            this.InitTouchInfos();

            // 비디오 이벤트 핸들러 등록.
         //   this.SetLoopReachedEventHandler();

            // 프로토 타입. 응원봉 색상 초기화.
        //    this.SetLightStickColor(0);
        }


        private float previousFrameTime;                // 이전 프레임 시간
        private double lastReportedPlayheadPosition;    // 이전 dspTime
                                            
        public double interpolatedDspTime { get; private set; }

        // 노트, 판정 등에 사용되는 실제 시간 (0초부터)
        public double gameTime { get; private set; }

        public double gameTimeOffset                    // 게임시간 오프셋
        {
            get;
            private set;
        }

        private float oldDeltaTimeTick = 0;
        private float deltaTimeTick = 0;
        private bool isFirstMusic = true;

        private bool isResume = false;
        private bool isEqual = false;
        void Update()
        {
            if (StageState.Play == this._state)
            {
                delta = Time.deltaTime;

                if (null != this.musicAudioWave && null != this.musicAudioSource && this.musicAudioSource.isPlaying)
                {
                 

                    #region Deprecated
                    /////////// 임시임. 나중에 따로 처리해야함. 개발일때만 필요. 라이브에서는 필요하지 않음.
                    /*if (!isSetAudioSourceTime)
                    {
                        this.SetAudioSourceTime();
                    }*/

                    /*#if UNITY_EDITOR || UNITY_ANDROID
                                        this.SetNewTick(this.musicAudioWave.beginTime + this.musicAudioSource.time - this.audioSyncValue);
#elif UNITY_IOS
                                        this.SetNewTick(this.musicAudioWave.beginTime + this.musicAudioSource.time - this.audioSyncValue);
#endif
                                        this.isFirstMusic = false;*/
                    // Debug.Log(AudioSettings.dspTime);

                    /*  float unscaledDeltaTime = Time.unscaledTime - previousFrameTime;
                      if (!AudioListener.pause && unscaledDeltaTime < 0.1f)
                      {
                      //    Debug.Log("11111111");
                          interpolatedDspTime += unscaledDeltaTime;
                      }
                     // Debug.Log("2222222");
                      previousFrameTime = Time.unscaledTime;

                      // dspTime이 변화했으면 보간된 시간 변수에도 적용한다.
                      if (AudioSettings.dspTime != lastReportedPlayheadPosition)
                      {
                        //  Debug.Log("3333333");
                          lastReportedPlayheadPosition = AudioSettings.dspTime;
                          interpolatedDspTime = AudioSettings.dspTime;
                      }
                     // Debug.Log("444444");
                      // 게임 시간 = (보간된 시간) - (게임시간 오프셋)
                      gameTime = interpolatedDspTime - gameTimeOffset;
                      Debug.Log("gameTime : " + (gameTime - this.trackStartTime));
                    */
                    #endregion

                    //문제가 생길수있는 코드니 확인 필요.. #1
                    this.oldTrackCurrentTime = this.trackCurrentTime;

                    this.SetTrackCurrentTime();

                    //문제가 생길수있는 코드니 확인 필요.. #2
                    if (oldTrackCurrentTime == this.trackCurrentTime)
                    {
                        SBDebug.Log("[SDJ] ---- isEqual !!!");
                        isEqual = true;
                    }

                    //SBDebug.Log(deltaTimeTick  + " // " +  this.trackCurrentTime);

                    // DeltaTime과 AudioSettings.dspTime가 설정한 값 이상 차이가 나면 AudioSettings.dspTime 기준으로 셋팅해준다.
                    /*if (Math.Abs(deltaTimeTick - this.trackCurrentTime) > MarginOfErrorValue)
                    {
                        SBDebug.Log("Margin of error Over: " + (deltaTimeTick - this.trackCurrentTime));
                       //deltaTimeTick = this.trackCurrentTime;             
                    }*/

#if UNITY_EDITOR || UNITY_ANDROID
                    //    this.trackCurrentTime = (this.trackCurrentTime + deltaTimeTick) * 0.5f;

                    deltaTimeTick = delta + oldDeltaTimeTick;
                    // 일시정지후 재개했을때 한번 시간설정을 AudioSettings.dspTime 기준으로 셋팅해준다.
                    if (isResume)
                    {
                        deltaTimeTick = this.trackCurrentTime;
                        isResume = false;
                    }

                    this.SetNewTick(this.musicAudioWave.beginTime + this.trackCurrentTime + this.audioSyncValue + DeviceSyncInterpolationTime);
#elif UNITY_IOS
                    // iOS 디바이스에서 AudioSettings.dspTime 로 위치조절하면 노트 움직임이 부드럽지 않음 ㅠㅠ. 왜지... 계단형식으로 받아오는듯..?
                    deltaTimeTick = delta + oldTick;
                    // 일시정지후 재개했을때 한번 시간설정을 AudioSettings.dspTime 기준으로 셋팅해준다.
                    if (isResume || isEqual)
                    {
                        deltaTimeTick = this.trackCurrentTime;
                        isResume = false;
                        isFirstMusic = true;
                        isEqual = false;
                    }

                    if (isFirstMusic)
                    {
                        this.SetNewTick(this.musicAudioWave.beginTime + this.trackCurrentTime + this.audioSyncValue + DeviceSyncInterpolationTime);
                        isFirstMusic = false;
                    }
                    else
                    {
                        this.SetNewTick(deltaTimeTick);
                    }
#endif
                }
                else
                {               
                   // deltaTimeTick = this.oldTick + delta;
                    this.SetNewTick(this.oldTick + delta);
                }

                // 지금은 사용하지 않음. 필요하면 살릴수있다.
                //this.CheckSpeed(this.newTick);

                // AutoPlay 체크.
                if (autoPlay)
                {
                    this.AutoCheck();
                }

                // 고유틱 번호를 만들고
                this.tickNumber++;

                // Knots 들을 업데이트.
                this.UpdateKnots();

                // noteNewTick 값 업데이트.
                this.SetNoteNewTick(this.newTick + this.stage.topMarginTick);
   
                isRefreshDashboard = false;

                // 업데이트된 Knots 들을 처리.
                this.ProcessKnots();

#region TouchCheck
                // 화면 터치를 콘트롤 한다.
#if UNITY_EDITOR || UNITY_STANDALONE

                this.MouseTouchCheck();

#elif UNITY_IOS || UNITY_ANDROID

                this.ScreenTouchCheck();

#endif
#endregion

                // 데쉬보드를 업데이트 한다.
                //if (isRefreshDashboard && null != this.delegateUpdateDashboard)
                //   this.delegateUpdateDashboard();

                this.oldTick = this.newTick;
                this.oldDeltaTimeTick = this.deltaTimeTick;
                // 스테이지의 종료를 체크.
                this.CheckStageComplete();


                this.CheckFeverComplete();


            }

#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.F1))
            {
                CheatClear();
            }

            if (Input.GetKeyDown(KeyCode.F3))
            {
                StartCoroutine(MusicFadeOut());
            }

            if (Input.GetKeyDown(KeyCode.F4))
            {
                StartCoroutine(MusicFadeIn());
            }
#endif


        }


#if !UNITY_EDITOR
        void OnApplicationPause(bool isPaused)
        {
            if (StageState.Play == this._state)
            {
                if(isPaused)
                {
                    TestUIController.instance.OnClickPause();
                }
            }
        }
#endif

#if !UNITY_EDITOR
        private void OnApplicationFocus(bool hasFocus)
        {
            // SBDebug.Log("SJW OnApplicationFocus hasFocus : " + hasFocus);
            
            if (hasFocus)
            {
                // SBDebug.Log("SJW StageState" + this._state);
                // SBDebug.Log("SJW OnApplicationFocus hasFocus is true");

                var rhythmGameStorageStartStageInfo = GameStorage.RhythmGameStorage.StartStageInfo;
                if (rhythmGameStorageStartStageInfo.IsTutorial())
                {
                    if (StageState.Pause == this._state)
                    {
                        SBDebug.Log("SJW resumeTutorial auto");

                        TestUIController.instance.OnClickPausePopupResume();
                    }
                }
            }
        }
#endif
#endregion



#region Public Methods
        public void CheatClear()
        {
#if UNITY_EDITOR || CHEAT
            this.musicAudioSource.Stop();

#if !RHYTHM_TEST
            this.stage.score += 34500;
            this.stage.perfectCount = 100;
            this.stage.goodCount = 50;
            this.stage.badCount = 3;
            this.stage.missCount = 3;
            this.stage.maxCombo = 84;
#endif

            this.UpdateStageState(StageState.Completed);
            if (null != this.delegateCompleted)
                this.delegateCompleted();
#endif
        }


        // 다시하기 떄문에 초기화가 필요한 노트 정보를 초기화. 확인해보자. 필요없을 수도 있음.
        public void IntiKnot()
        {
            foreach (KeyValuePair<string, List<Knot>> item in InGameLoadingScene.LoadDatas.Knots)
            {
                foreach (Knot knot in item.Value)
                {
                    if (knot is Note)
                    {
                        var note = knot as Note;
                        note.score = 0; 
                        note.jUDGMENT = JUDGMENT.None;
                        note.isCount = false;
                    }
                }
            }
        }


        // 스테이지 정보를 셋팅하고 데이터에 따라 맞춤작업 수행.
        public void LoadStage(string filePath, StageMode mode)
        {
            this.stage.Ready(mode);

            // 스테이지 관련 변수들 초기화.
            this.InitStageVariables();

            this.Init();

            //   if (null != this.delegateUpdateDashboard)
            //       this.delegateUpdateDashboard();

#if !RHYTHM_TEST
            // 스테이지 백그라운드 관련 셋팅.
            this.SetBackgroundSetting();
#endif

            // 조명 이펙트 셋팅. 프로토 타입에 사용했던 함수. 수정 필요함.
            // this.SetBackgroundLight();

            // 상단 좌우측 UI 셋팅. 프로토 타입에 사용했던 함수. 수정 필요함.
            this.SetStatusUI();

          

            // 오브젝트 풀에 사용 할 오브젝트 생성.
            if (this.noteObjectPool == null)
            {
                this.noteObjectPool = new ObjectPool<NoteController>(this.CreateNote, this.OnGetNote, this.OnReleaseNote, this.OnDestroyNote, maxSize: noteCreateCount);

                for (int i = 0; i < noteCreateCount; i++)
                {
                    var note = this.CreateNote();
                    this.noteObjectPool.Release(note);
                }
            }

            if (this.lineObjectPool == null)
            {
                this.lineObjectPool = new ObjectPool<LineController>(this.CreateLine, this.OnGetLine, this.OnReleaseLine, this.OnDestroyLine, maxSize: lineCreateCount);

                for (int i = 0; i < lineCreateCount; i++)
                {
                    var line = this.CreateLine();
                    this.lineObjectPool.Release(line);
                }
            }

            if (this.touchObjectPool == null)
            {
                this.touchObjectPool = new ObjectPool<TouchEffectController>(this.CreateTouchEffect, this.OnGetTouchEffect, this.OnReleaseTouchEffect, this.OnDestroyTouchEffect, maxSize: touchEffectCreateCount);

                for (int i = 0; i < touchEffectCreateCount; i++)
                {
                    var effect = this.CreateTouchEffect();
                    this.touchObjectPool.Release(effect);
                }
            }

            StartCoroutine(this.GameStart());

        }

        private IEnumerator GameStart()
        {
            yield return new WaitForSeconds(3f);

            // 스테이지 상태를 Play 상태로 전환.
            this.UpdateStageState(StageState.Play);
        }


        // activeLines 리스트에서 해당 라인을 찾음.
        public LineController FindLine(Line line)
        {
            for (int i = 0; i < activeLines.Count; i++)
            {
                if (activeLines[i].Line == line)
                {
                    return activeLines[i];
                }
            }

            return null;
        }


        // activeNotes 리스트에서 해당 노트를 찾음.
        public NoteController FindNoteController(Note note)
        {
            for (int i = 0; i < activeNotes.Count; i++)
            {
                if (activeNotes[i].Note == note)
                {
                    return activeNotes[i];
                }
            }
            return null;
        }


        // activeNotes 리스트에서 해당 노트를 찾음.
        public NoteController FindNoteController(uint uniqId)
        {
            for (int i = 0; i < activeNotes.Count; i++)
            {
                if (activeNotes[i].Note.uniq == uniqId)
                {
                    return activeNotes[i];
                }
            }
            return null;
        }


        // 롱노트 마지막 노트를 인자를 받아 쭉 이어져있는 라인과 노트를 제거.
        public void RemoveAllLine(NoteController endNote)
        {
            List<NoteController> notes = new List<NoteController>();
            List<LineController> lines = new List<LineController>();

            bool isLine = true;

            notes.Add(endNote);

            LineController line = FindLine(endNote.Note.backwardLine);
            lines.Add(line);

            NoteController note = line.FromNoteController;
            notes.Add(note);

            do
            {
                if (note.Note.backwardLine == null)
                {
                    isLine = false;
                    break;
                }

                line = FindLine(note.Note.backwardLine);
                lines.Add(line);

                note = line.FromNoteController;
                notes.Add(note);

            } while (isLine);

            for (int i = 0; i < lines.Count; i++)
            {
                lines[i].DestroyLine();
            }

            for (int i = 0; i < notes.Count; i++)
            {
                notes[i].DestroyNote();
            }
        }


        public void PlusContinueTryCount()
        {
            this.continueTryCount += 1;
        }

        public void StopLongTouchSound()
        {
            if (this.isNoteSoundPlay)
            {
                CommonProcessController.MuteEffectSoundNoneNull(INGAME_CONST, 23);
            }
        }


        public void AddPauseTotalTime()
        {
            if (this.trackPauseTime > 0d)
            {
                this.trackTotalPauseTime += (float)(AudioSettings.dspTime - this.trackPauseTime);
                this.trackPauseTime = 0;

                // this.oldDeltaTimeTick = this.trackCurrentTime;
                isResume = true;
            }
        }

#endregion



#region Private Methods

        // 리듬 인게임 Framerate 설정.
        private void SetTargetFrameRate()
        {
#if UNITY_ANDROID
            // 가변 재생이 가능한 기기들이고 60Hz 이상의 프레임이 있는 기기들의 targetFrameRate 을 셋팅해준다.
            // https://docs.unity3d.com/Packages/com.unity.adaptiveperformance.samsung.android@5.0/manual/vrr.html
            if (Holder.Instance != null && Holder.Instance.Active)
            {
                if (VariableRefreshRate.Instance != null)
                {
                    int[] SupportedRefreshRates = VariableRefreshRate.Instance.SupportedRefreshRates;

                    int frameRate = SupportedRefreshRates[SupportedRefreshRates.Length - 1];

                    /*for (int i = 0; i < SupportedRefreshRates.Length; i++)
                    {
                        if (SupportedRefreshRates[i] == 60)
                        {
                            VariableRefreshRate.Instance.SetRefreshRateByIndex(i);
                            Application.targetFrameRate = 60;
                            return;
                        }
                    }*/

                    if (frameRate > 60)
                    {
                        VariableRefreshRate.Instance.SetRefreshRateByIndex(SupportedRefreshRates.Length - 1);

                        Debug.Log("[SDJ] frameRate : " + frameRate);

                        Application.targetFrameRate = frameRate;
                        return;
                    }
                }
            }
#elif !UNITY_EDITOR && UNITY_IOS

            // iOS도 필요에따라 높일지 정해야함.
            // iOS 는 그냥 최대 60으로 감.

#endif
            Application.targetFrameRate = 60;

        }


        private void InitStageVariables()
        {
            // 변수 초기화.
            this.musicAudioWave = null;
            this.tickNumber = 0;
            this.oldTick = 0.0f;
            this.newTick = 0.0f;
            this.noteNewTick = 0.0f;
            this.velocity = this.stage.velocity;

            this.continueTryCount = 0;
            this.boosterNoteClearCount = 0;
        }


        private void InitValue()
        {
            this.InitialHP = InGameLoadingScene.LoadDatas.Variables.initialHP;

            //노트별 점수
            this.normalNoteHitScore = InGameLoadingScene.LoadDatas.Variables.normalNoteHitScore;
            this.longNoteHitScore = InGameLoadingScene.LoadDatas.Variables.longNoteHitScore;
            this.flickNoteHitScore = InGameLoadingScene.LoadDatas.Variables.flickNoteHitScore;
            this.boosterNoteHitScore = InGameLoadingScene.LoadDatas.Variables.boosterNoteHitScore;

            //노트별 피버 점수
            this.normalNoteHitFeverScore = InGameLoadingScene.LoadDatas.Variables.normalNoteHitFeverScore;
            this.longNoteHitFeverScore = InGameLoadingScene.LoadDatas.Variables.longNoteHitFeverScore;
            this.flickNoteHitFeverScore = InGameLoadingScene.LoadDatas.Variables.flickNoteHitFeverScore;
            this.boosterNoteHitFeverScore = InGameLoadingScene.LoadDatas.Variables.boosterNoteHitFeverScore;

            // 노트별 미스 차감 점수.
            this.normalNoteMissScore = InGameLoadingScene.LoadDatas.Variables.normalNoteMissScore;
            this.longNoteMissScore = InGameLoadingScene.LoadDatas.Variables.longNoteMissScore;
            this.flickNoteMissScore = InGameLoadingScene.LoadDatas.Variables.flickNoteMissScore;
            this.boosterNoteMissScore = InGameLoadingScene.LoadDatas.Variables.boosterNoteMissScore;

            // 판정등급 스코어 비율
            this.perfectSocreRatio = InGameLoadingScene.LoadDatas.Variables.perfectSocreRatio;
            this.greatSocreRatio = InGameLoadingScene.LoadDatas.Variables.greatSocreRatio;
            this.goodSocreRatio = InGameLoadingScene.LoadDatas.Variables.goodSocreRatio;
            this.badSocreRatio = InGameLoadingScene.LoadDatas.Variables.badSocreRatio;
            this.missSocreRatio = InGameLoadingScene.LoadDatas.Variables.missSocreRatio;

            // 판정등급 스코어 비율
            this.perfectDecreaseHPRatio = InGameLoadingScene.LoadDatas.Variables.perfectDecreaseHPRatio;
            this.greatDecreaseHPRatio = InGameLoadingScene.LoadDatas.Variables.greatDecreaseHPRatio;
            this.goodDecreaseHPRatio = InGameLoadingScene.LoadDatas.Variables.goodDecreaseHPRatio;
            this.badDerceaseHPRatio = InGameLoadingScene.LoadDatas.Variables.badDerceaseHPRatio;
            this.missDecreaseHPRatio = InGameLoadingScene.LoadDatas.Variables.missDecreaseHPRatio;

            this.perfectCombo = InGameLoadingScene.LoadDatas.Variables.perfectCombo;
            this.greatCombo = InGameLoadingScene.LoadDatas.Variables.greatCombo;
            this.goodCombo = InGameLoadingScene.LoadDatas.Variables.goodCombo;
            this.badCombo = InGameLoadingScene.LoadDatas.Variables.badCombo;
            this.missCombo = InGameLoadingScene.LoadDatas.Variables.missCombo;

            // 장착한 카드에 따른 스코어 등급 배율.
            this.scoreGradeRatio = InGameLoadingScene.LoadDatas.Variables.scoreGradeRatio;

            this.currentScoreGrade = InGameLoadingScene.LoadDatas.Variables.currentScoreGrade;
            this.gradeGaugeMaxValue = InGameLoadingScene.LoadDatas.Variables.gradeScoreMaxGaugeValue;

            // 장착된 카드의 노트 당 보너스 점수.
            this.cardsBonusScore = InGameLoadingScene.LoadDatas.Variables.cardsBonusScore;

            this.criticalRatio = InGameLoadingScene.LoadDatas.Variables.cardsBonusScore;
            this.lifeDecreaseRatio = InGameLoadingScene.LoadDatas.Variables.lifeDecreaseRatio;

            this.defaultWeightRatio = InGameLoadingScene.LoadDatas.Variables.defaultWeighRatio;
            this.feverWeightRatio = InGameLoadingScene.LoadDatas.Variables.feverWeighRatio;

            this.feverMaxCount = InGameLoadingScene.LoadDatas.Variables.feverMaxCount;
            this.feverRetentionTime = InGameLoadingScene.LoadDatas.Variables.feverRetentionTime;

            this.boosterCountNoteType = InGameLoadingScene.LoadDatas.Variables.boosterCountNoteType;
            this.boosterActiveCount = InGameLoadingScene.LoadDatas.Variables.boosterActiveCount;
        }

        float unscaledDeltaTime;
        void SetTrackCurrentTime()
        {
        //    this.trackCurrentTime = (float)(AudioSettings.dspTime - this.trackStartTime);

            /*unscaledDeltaTime = Time.unscaledTime - previousFrameTime;
            if (!AudioListener.pause && unscaledDeltaTime < 0.1f)
            {
                interpolatedDspTime += unscaledDeltaTime;
            }
            previousFrameTime = Time.unscaledTime;*/

            // dspTime이 변화했으면 보간된 시간 변수에도 적용한다.
            if (AudioSettings.dspTime != lastReportedPlayheadPosition)
            {
                lastReportedPlayheadPosition = AudioSettings.dspTime;
                interpolatedDspTime = AudioSettings.dspTime;
            }

            this.trackCurrentTime = (float)(interpolatedDspTime - gameTimeOffset - this.trackStartTime - this.trackTotalPauseTime);
           // Debug.Log("gameTime : " + (gameTime - this.trackStartTime));
        }


        // 스테이지 상태를 업데이트.
        private void UpdateStageState(StageState state)
        {
            if (this.state != state)
            {
                this.state = state;
            }
        }


        private void SetNewTick(float tick)
        {
            // SBDebug.Log("tick : " + tick);
            this.newTick = tick;
        }


        private void SetNoteNewTick(float tick)
        {
            this.noteNewTick = tick;
        }


        private void UpdateKnots()
        {
            this.stage.FindBySpan(0, this.noteNewTick, this.newTick + this.stage.topMarginTick, ref this.knots);
        }


        private void ProcessKnots()
        {
            for (int i = 0; i < this.knots.Count; i++)
            {
                switch (this.knots[i].knotType)
                {
                    case KnotType.Note:
                        Note note = (Note)this.knots[i];
                        NoteController controller = this.FindNoteController(note);
                        if (!controller)
                        {
                            var noteController = noteObjectPool.Get();
                            noteController.SetNote(note, this.velocity);

                            this.activeNotes.Add(noteController);

                            isRefreshDashboard = true;

                            Line line = note.forwardLine;
                            if (null != line)
                            {
                                LineController lineController = lineObjectPool.Get();
                                lineController.SetLine(line);
                                this.activeLines.Add(lineController);
                            }
                        }
                        break;
                    case KnotType.Speed:
                        Speed speed = (Speed)this.knots[i];
                        this.velocity = speed.velocity;
                        break;
                    case KnotType.Wave:
                        Wave wave = (Wave)this.knots[i];
                        if (!this.musicAudioSource.isPlaying)
                        {
                            // wave.Play(this.musicAudioSource);
                            this.StartMusic();
                            this.musicAudioWave = wave;
                          //  this.isFirstMusic = true;
                            audioIndex++;
                        }
                        break;
                    case KnotType.BPM:
                    case KnotType.Meter:
                    case KnotType.Info:
                    case KnotType.Width:
                    case KnotType.Memo:
                    case KnotType.Grid:
                        break;
                    default:
                        Debug.Log(string.Format("UNKNOWN KNOT TYPE : {0}", this.knots[i].knotType.ToString().ToUpper()));
                        break;
                }
            }
        }

        void StartMusic()
        {
            this.musicAudioSource.clip = InGameLoadingScene.LoadDatas.AudioClips[audioIndex];
            this.musicAudioSource.Play();
            this.trackStartTime = AudioSettings.dspTime;
            this.musicAudioSource.PlayScheduled(this.trackStartTime);
        }


        private void CheckStageComplete()
        {
            // 플레이가 완료되었다면 컴플릿티드 모드로 변환한다.
            if (this.stage.totalPlayTime < this.oldTick)
            {
                this.UpdateStageState(StageState.Completed);

                this.musicAudioSource.Stop();

                this.ForcedFerverOff();

                if (null != this.delegateCompleted)
                    this.delegateCompleted();
            }
        }


        float distance = 0;
        int index = -1;
        Vector3 offset;
        float sqrLen;
        private int GetTouchChannel(Vector2 pos)
        {
            this.SetTouchChannel();

            distance = 0;
            index = -1;
            for (int k = 0; k < channelPos.Count; k++)
            {
                /*if (pos.x >= channelPos[k].x - 160f && pos.x <= channelPos[k].x + 160f)
                {
                    return k;
                }*/

                offset = pos - channelPos[k];
                sqrLen = offset.sqrMagnitude;

                if (k == 0)
                {
                    distance = sqrLen;
                    index = k;
                }
                else
                {
                    if (sqrLen < distance)
                    {
                        distance = sqrLen;
                        index = k;
                    }
                }
            }

            return index;
        }

        // 살아있는 노트컨트롤 중에 +- NoteCheckTime 값에 따른 근처 노트를 찾는다.
        private NoteController FindNotesByPosition(Vector2 pos, TouchPhase touchPhase, out JUDGMENT check)
        {
            this.SetTouchChannel();

            float checkTime = NoteCheckTime;

            for (int i = 0; i < activeNotes.Count; i++)
            {
                float time = activeNotes[i].Note.beginTime;

                float leftValue = 0;
                float rightValue = 0;

                if (newTick >= time - checkTime && newTick <= time + checkTime)
                {
                    this.SideAreaInterpolation(activeNotes[i].Note.NoteChannel, out leftValue, out rightValue);

                    /*if(pos.x >= activeNotesPos.x - leftValue && pos.x <= activeNotesPos.x + rightValue)
                    {
                        check = CheckGrade(activeNotes[i], time);
                        if (check != JUDGMENT.None)
                        {
                            return activeNotes[i];
                        }
                    }
                    else
                    {
                        check = JUDGMENT.Miss;
                    }*/

                    for (int k = 0; k < channelPos.Count; k++)
                    {
                        if (pos.x >= channelPos[k].x - leftValue && pos.x <= channelPos[k].x + rightValue)
                        {
                            if (k + 1 == activeNotes[i].Note.NoteChannel)
                            {
                                check = this.CheckGrade(activeNotes[i], time, touchPhase == TouchPhase.Ended);
                                if (check != JUDGMENT.None)
                                {
                                    if (touchPhase == TouchPhase.Ended)
                                    {
                                        if (activeNotes[i].Note.jUDGMENT == JUDGMENT.None)
                                        {
                                            return activeNotes[i];
                                        }
                                    }
                                    else
                                    {
                                        return activeNotes[i];
                                    }
                                    /*if (activeNotes[i].note.IsFlickNote && activeNotes[i].note.backwardLine != null)
                                    {
                                        if (newTick >= time - 0.05f && newTick <= time + NoteCheckTime)
                                        {
                                            return activeNotes[i];
                                        }
                                    }
                                    else
                                    {
                                        return activeNotes[i];
                                    }*/
                                }
                            }
                        }
                    }
                }
            }

            check = JUDGMENT.None;

            return null;
        }


        // 채널 양끝 쪽 좌우측 영역을 좀더 유하게 주기위해 보간.
        private void SideAreaInterpolation(int channel, out float leftValue, out float rightValue)
        {
            switch(channel)
            {
                case 1:
                    leftValue = NoteCheckXVlaue * 1.5f;
                    rightValue = NoteCheckXVlaue * 1f;
                    break;

                case 2:
                    leftValue = NoteCheckXVlaue * 1.1f;
                    rightValue = NoteCheckXVlaue * 1f;
                    break;

                case 4:
                    leftValue = NoteCheckXVlaue * 1f;
                    rightValue = NoteCheckXVlaue * 1.1f;
                    break;

                case 5:
                    leftValue = NoteCheckXVlaue * 1f;
                    rightValue = NoteCheckXVlaue * 1.5f;
                    break;

                default:
                    leftValue = NoteCheckXVlaue;
                    rightValue = NoteCheckXVlaue;
                    break;
            }
        }


        /*private JUDGMENT CheckGrade(NoteController note, float beginTime, bool isEnd = false)
        {
            float value;
            bool perfectTimeCheck = false;
            bool greatTimeCheck = false;
            bool goodTimeCheck = false;
            bool badTimeCheck = false;

            // 시간 기반.
            value = newTick - (NoteCheckTimingTime * velocity); // NoteCheckTimingTime 는 매직넘버. 근데 사용안해도 될듯?.

            bool isFlick = note.Note.IsFlickNote;

            if (this.IsBetweenValue(value, beginTime - this.GetCheckValue(JUDGMENT.Perfect, isEnd, isFlick, false), beginTime + this.GetCheckValue(JUDGMENT.Perfect, isEnd, isFlick, true)))
            {
                perfectTimeCheck = true;
            }
            else if (this.IsBetweenValue(value, beginTime - this.GetCheckValue(JUDGMENT.Great, isEnd, isFlick, false), beginTime + this.GetCheckValue(JUDGMENT.Great, isEnd, isFlick, true)))
            {
                greatTimeCheck = true;
            }
            else if (this.IsBetweenValue(value, beginTime - this.GetCheckValue(JUDGMENT.Good, isEnd, isFlick, false), beginTime + this.GetCheckValue(JUDGMENT.Good, isEnd, isFlick, true)))
            {
                goodTimeCheck = true;
            }
            else if (this.IsBetweenValue(value, beginTime - this.GetCheckValue(JUDGMENT.Bad, isEnd, isFlick, false), beginTime + this.GetCheckValue(JUDGMENT.Bad, isEnd, isFlick, true)))
            {
                badTimeCheck = true;
            }

            //Debug.Log("beginTime : " + beginTime + " / value : " + value);

            if (perfectTimeCheck) return JUDGMENT.Perfect;
            else if (greatTimeCheck) return JUDGMENT.Great;
            else if (goodTimeCheck) return JUDGMENT.Good;
            else if (badTimeCheck) return JUDGMENT.Bad;
            else return JUDGMENT.Miss;
        }*/

        private JUDGMENT CheckGrade(NoteController note, float beginTime, bool isEnd = false)
        {
            float value;
            bool perfectTimeCheck;
            bool greatTimeCheck;
            bool goodTimeCheck;
            bool badTimeCheck;
            // 시간 기반.
            value = newTick - (NoteCheckTimingTime * velocity); // NoteCheckTimingTime 는 매직넘버. 근데 사용안해도 될듯?.
            float perfectCheckValue = (isEnd) ? NoteCheckPerfectTime * 1.15f : NoteCheckPerfectTime;
            float greatCheckValue = (isEnd) ? NoteCheckGreatTime * 1.15f : NoteCheckGreatTime;
            float goodCheckValue = (isEnd) ? NoteCheckGoodTime * 1.15f : NoteCheckGoodTime;
            float badCheckValue = (isEnd) ? NoteCheckBadTime * 1.15f : NoteCheckBadTime;
            if (note.Note.IsFlickNote)
            {
                perfectTimeCheck = beginTime >= value - (perfectCheckValue * NoteCheckInterpolationValue * FlickInterpolationValue) && beginTime <= value + perfectCheckValue * FlickInterpolationValue;
                greatTimeCheck = beginTime >= value - (greatCheckValue * NoteCheckInterpolationValue * FlickInterpolationValue) && beginTime <= value + greatCheckValue * FlickInterpolationValue;
                goodTimeCheck = beginTime >= value - (goodCheckValue * NoteCheckInterpolationValue * FlickInterpolationValue) && beginTime <= value + goodCheckValue * FlickInterpolationValue;
                badTimeCheck = beginTime >= value - (badCheckValue * NoteCheckInterpolationValue * FlickInterpolationValue) && beginTime <= value + badCheckValue * FlickInterpolationValue;
            }
            else
            {
                perfectTimeCheck = beginTime >= value - (perfectCheckValue * NoteCheckInterpolationValue) && beginTime <= value + perfectCheckValue;
                greatTimeCheck = beginTime >= value - (greatCheckValue * NoteCheckInterpolationValue) && beginTime <= value + greatCheckValue;
                goodTimeCheck = beginTime >= value - (goodCheckValue * NoteCheckInterpolationValue) && beginTime <= value + goodCheckValue;
                badTimeCheck = beginTime >= value - (badCheckValue * NoteCheckInterpolationValue) && beginTime <= value + badCheckValue;
            }
            // Debug.Log("beginTime : " + beginTime + " / value : " + value);
            // 위치 기반.
            /*var yValue = note.transform.localPosition.y;
            float basicValue = -625f;
            var perfectTimeCheck = yValue >= basicValue - 60f * 0.7f && yValue <= basicValue + 60f;
            var greatTimeCheck = yValue >= basicValue - 90f * 0.7f && yValue <= basicValue + 90f;
            var goodTimeCheck = yValue >= basicValue - 150f * 0.7f && yValue <= basicValue + 150f;*/
            if (perfectTimeCheck) return JUDGMENT.Perfect;
            else if (greatTimeCheck) return JUDGMENT.Great;
            else if (goodTimeCheck) return JUDGMENT.Good;
            else if (badTimeCheck) return JUDGMENT.Bad;
            else return JUDGMENT.Miss;
        }


        private float GetCheckValue(JUDGMENT judgment, bool isEnd, bool isFlick, bool isMax)
        {
            float checkValue = 0;

            switch (judgment)
            {
                case JUDGMENT.Perfect:
                    checkValue = NoteCheckPerfectTime;
                    break;

                case JUDGMENT.Great:
                    checkValue = NoteCheckGreatTime;
                    break;

                case JUDGMENT.Good:
                    checkValue = NoteCheckGoodTime;
                    break;

                case JUDGMENT.Bad:
                    checkValue = NoteCheckBadTime;
                    break;
            }

            //롱노트 끝일때만 판정을 위아래로 보간. 롱노트 끝을 뗄때 판정이 들어가서 보간을 넣음.
            if (isEnd)
            {
                checkValue = checkValue * LongEndInterpolationValue;
            }

            // 튕기기 노트를 보간.
            if (isFlick)
            {
                checkValue = checkValue * FlickInterpolationValue;
            }         

            if(isMax)
            {
                // 노트 판정을 위한 뒤쪽에 대한 전체적인 보정.
                if (NoteCheckInterpolationValue != 1.0f)
                {
                    checkValue = checkValue * NoteCheckInterpolationValue;
                }
            }

            return checkValue;
        }


        private bool IsBetweenValue(float value, float min, float max)
        {
            if (min <= value && value <= max)
            {
                return true;
            }
            return false;
        }


        // 콤보 수 +1
        private void ComboAndDamageCheck(NoteController note)
        {
            switch (note.Note.jUDGMENT)
            {
                case JUDGMENT.Perfect:
                    if(this.perfectCombo)
                    {
                        TestUIController.instance.ComboScore++;
                    }
                    else
                    {
                        TestUIController.instance.ComboReset();
                    }

                    if (this.perfectDecreaseHPRatio != 0)
                    {
                        TestUIController.instance.JudgmentDamage(this.perfectDecreaseHPRatio, note);
                    }

                    break;
                case JUDGMENT.Great:
                    if (this.greatCombo)
                    {
                        TestUIController.instance.ComboScore++;
                    }
                    else
                    {
                        TestUIController.instance.ComboReset();
                    }

                    if (this.greatDecreaseHPRatio != 0)
                    {
                        TestUIController.instance.JudgmentDamage(this.greatDecreaseHPRatio, note);
                    }
                    break;

                case JUDGMENT.Good:
                    if (this.goodCombo)
                    {
                        TestUIController.instance.ComboScore++;
                    }
                    else
                    {
                        TestUIController.instance.ComboReset();
                    }

                    if (this.goodDecreaseHPRatio != 0)
                    {
                        TestUIController.instance.JudgmentDamage(this.goodDecreaseHPRatio, note);
                    }

                    break;

                case JUDGMENT.Bad:
                    if (this.badCombo)
                    {
                        TestUIController.instance.ComboScore++;
                    }
                    else
                    {
                        TestUIController.instance.ComboReset();
                    }

                    if (this.badDerceaseHPRatio != 0)
                    {
                        TestUIController.instance.JudgmentDamage(this.badDerceaseHPRatio, note);
                    }    

                    break;
            }     
        }


        // 터치 된 노트에 대해 다음 스텝을 처리하는 부분.
        private void NoteResultProcessing(NoteController controller, JUDGMENT judgment)
        {
            PlayNoteResultEffect(controller);

            controller.Note.jUDGMENT = judgment;
            controller.Note.SetNoteCheckBy(judgment);
            controller.Note.isCount = true;

            this.ComboAndDamageCheck(controller);

            this.CheckFever(controller);
            this.ScoreCalculator(controller);
        }

        Color color;
        Color subColor;

        private void PlayNoteResultEffect(NoteController controller)
        {
            if (InGameLoadingScene.LoadDatas.StageBackgroundType == InGameLoadingData.BackgroundType.BackgroundStage)
            {
                if (controller.Note.effect.lightStickMove != 0)
                {
                    this.PlayLightStick(controller.Note.effect.lightStickMove, controller.Note.effect.lightStickTime);
                }

                if (!string.IsNullOrEmpty(controller.Note.effect.color))
                {
                    ColorUtility.TryParseHtmlString(controller.Note.effect.color, out color);
                    ColorUtility.TryParseHtmlString(controller.Note.effect.subColor, out subColor);

                    this.ChangeColorLightSitck(color, subColor);
                }


                if (controller.Note.effect.specialEffect != 0)
                {
                    this.PlaySpecialEffect(controller.Note.effect.specialEffect);
                }


                if (!string.IsNullOrEmpty(controller.Note.effect.videoName))
                {
                    this.ChangeVideo(controller.Note.effect.videoType, controller.Note.effect.videoName).Forget();
                    //  this.PlayBackgroundVideo(controller.Note.effect.videoType, controller.Note.effect.videoName);
                }
            }
        }

        double noteScore = 0d;
        double judgmentValue = 1d;
        double allScore = 0;
        double scoreGradeAllScore = 0;
        double weightRatio = 0;
        // 스태이지 스코어 계산. 임시임.
        private void ScoreCalculator(NoteController note)
        {
#if RHYTHM_TEST
            this.stage.score += 100;
            TestUIController.instance.RefreshScore();
#else
            noteScore = 0d;
            judgmentValue = 1d;
            allScore = 0;
            scoreGradeAllScore = 0;

            switch (note.Note.type)
            {
                case NoteType.A:
                    noteScore = (playState == StagePlayState.Fever) ? this.normalNoteHitFeverScore : this.normalNoteHitScore;
                    this.stage.normalNoteClearCount++;
                    break;
                case NoteType.B:
                    noteScore = (playState == StagePlayState.Fever) ? this.longNoteHitFeverScore : this.longNoteHitScore;
                    this.stage.longNoteClearCount++;
                    break;
                case NoteType.C:
                    noteScore = (playState == StagePlayState.Fever) ? this.flickNoteHitFeverScore : this.flickNoteHitScore;
                    this.stage.flickNoteClearCount++;
                    break;
                case NoteType.D:
                    noteScore = (playState == StagePlayState.Fever) ? this.boosterNoteHitFeverScore : this.boosterNoteHitScore;
                    this.stage.boosterNoteClearCount++;
                    break;
            }

            switch (note.Note.jUDGMENT)
            {
                case JUDGMENT.Perfect:
                    judgmentValue = perfectSocreRatio;
                    break;
                case JUDGMENT.Great:
                    judgmentValue = greatSocreRatio;
                    break;
                case JUDGMENT.Good:
                    judgmentValue = goodSocreRatio;
                    break;
                case JUDGMENT.Bad:
                    judgmentValue = badSocreRatio;
                    break;

            }

            // 콤보 배율 셋팅
            if (TestUIController.instance.ComboScore < comboMinvalue || TestUIController.instance.ComboScore > comboMaxvalue)
            {
                this.comboRatio = GameStorage.RhythmGameStorage.GetComboBonusRatio((int)TestUIController.instance.ComboScore, out comboMinvalue, out comboMaxvalue);
            }


            allScore = (100d + noteScore + this.cardsBonusScore) * this.scoreGradeRatio * this.comboRatio * (judgmentValue * 0.01d);


            // 크리티컬 체크
            criticalCheckValue = criticalRandom.Next(100);

            if (criticalRatio >= criticalCheckValue)
            {
                allScore = allScore * 2d;
            }

            this.stage.score += allScore;


            // 스코어 등급 점수 계산 
          
            if (playState == StagePlayState.Fever)
            {
                weightRatio = this.feverWeightRatio;
            }
            else
            {
                weightRatio = this.defaultWeightRatio;
            }

            scoreGradeAllScore =(((double)gradeGaugeMaxValue / 100d * weightRatio) + (noteScore / 10d * (judgmentValue * 0.01d))) * this.comboRatio;
            this.stage.scoreGradeScore += scoreGradeAllScore;

            // 등급 게이지값 셋팅
            if (this.stage.scoreGradeScore >= gradeGaugeMaxValue)
            {
                UpdateScoreGrade();
                TestUIController.instance.RefreshScoreGrade(this.currentScoreGrade);
            }

            TestUIController.instance.RefreshScore();

            if (gradeGaugeMaxValue != Int32.MaxValue)
            {
                TestUIController.instance.RefresGradeScoreGauge((int)this.stage.scoreGradeScore, gradeGaugeMaxValue);
            }
#endif
        }

        private void UpdateScoreGrade()
        {
            if(currentScoreGrade == RhythmScoreGradeType.S)
            {
                return;
            }

            int preGradeGaugeMaxValue = gradeGaugeMaxValue;

            this.currentScoreGrade = (RhythmScoreGradeType)((int)this.currentScoreGrade + 1);

            GameStorage.RhythmGameStorage.GetGradeMinMaxValue(this.currentScoreGrade, out gradeGaugeMinValue, out gradeGaugeMaxValue);

            this.stage.scoreGradeScore = this.stage.scoreGradeScore - preGradeGaugeMaxValue;
        }

        // 피버모드로 진입하는지 확인하는 함수

        private void CheckFever(NoteController controller)
        {
            if(playState == StagePlayState.Fever || feverStateCount >= this.feverMaxCount)
            {
                return;
            }

            if(controller.Note.type == this.boosterCountNoteType)
            {
                boosterNoteClearCount += 1;
            }
            
            if(boosterNoteClearCount >= this.boosterActiveCount)
            {
                CommonProcessController.PlayVoice(AudioController.VoiceBundle.RhythmFeverMode, false);
                playState = StagePlayState.Fever;
                this.StartFever();
            }
        }

        private void StartFever()
        {
            SBDebug.Log("~~~~~~~~~~~~~~START FEVER~~~~~~~~~~~~~~");
            this.feverStartNewTick = this.newTick;

            this.feverStartEndTick = this.feverStartNewTick + this.feverRetentionTime;

            this.feverStateCount += 1;

            this.boosterNoteClearCount = 0;

            TestUIController.instance.OnFeverUI();
        }

        private void CheckFeverComplete()
        {
            if (this.playState == StagePlayState.Fever)
            {
                // 플레이가 완료되었다면 컴플릿티드 모드로 변환한다.
                if (this.feverStartEndTick < this.oldTick)
                {
                    SBDebug.Log("END FEVER !!!!!");

                    this.feverStartEndTick = 0f;
                    this.feverStartEndTick = 0f;
            
                    this.playState = StagePlayState.Normal;

                    TestUIController.instance.OffFeverUI();
                }
            }
        }

        private void ForcedFerverOff()
        {
            if (this.playState == StagePlayState.Fever)
            {
                SBDebug.Log("END FEVER !!!!!");

                this.feverStartEndTick = 0f;
                this.feverStartEndTick = 0f;
                this.boosterNoteClearCount = 0;

                this.playState = StagePlayState.Normal;

                TestUIController.instance.OffFeverUI();
            }
        }


        private void PlayNoteTouchSound(Note note)
        {
#if !RHYTHM_TEST
            if (!this.isNoteSoundPlay)
                return;

            if (note.jUDGMENT >= JUDGMENT.Bad)
                return;


            switch (note.type)
            {
                case NoteType.A:
                    CommonProcessController.PlayOneShotEffectSound(INGAME_CONST, 24, 0, 0.6f);
                    break;

                case NoteType.B:
                    if (!IsTouchingLong())
                    {
                        CommonProcessController.PlayOneShotEffectSound(INGAME_CONST, 24, 0, 0.6f);
                        CommonProcessController.PlayEffectSoundAtZeroIndex(INGAME_CONST, 23);
                    }
                    break;

                case NoteType.C:
                    CommonProcessController.PlayOneShotEffectSound(INGAME_CONST, 22, 2, 0.6f);
                    break;

                case NoteType.D:
                    CommonProcessController.PlayOneShotEffectSound(INGAME_CONST, 21, 3, 0.6f);
                    break;
            }
#endif
        }



#endregion


        // 코드 정리 필요.
#region TouchPhase Methods

        void TouchPointBegin(Vector2 pos, ref bool isRefreshDashboard, TouchPhase touchPhase, int touchIndex)
        {
            JUDGMENT check;
           // int channel;
            NoteController controller = this.FindNotesByPosition(pos, touchPhase, out check);

            if (null != controller)
            {
                Note note = controller.Note;

                if (touchPhase == TouchPhase.Began)
                {
                    this.GetTouchInfos(touchIndex).IsTouch = true; // 셋 으로 바꾸기.
                }

                this.GetTouchInfos(touchIndex).TouchBeginTime = newTick; // 위에거랑 합치기.

                if (this.IsTouch(touchIndex) && note.IsNormalTypeNote)
                {
                    if (controller.Note.Location == NoteLocationType.EndNote)
                    {
                        return;
                    }

                    controller.BeginTouch();

                    if (controller.Note.jUDGMENT == JUDGMENT.None)
                    {

                        GameEffectController.PlayChannelTouchEffect(note.NoteChannel, note.type);
                        this.PlayChannelEffect(note.NoteChannel - 1);
                        // this.PlayChannelEffect(note.NoteChannel);

                        if (!controller.Note.isCount)
                        {
                            controller.Note.jUDGMENT = check;

                            this.NoteResultProcessing(controller, check);

                            this.PlayNoteTouchSound(controller.Note);

                            this.delegateNoteCheck?.Invoke();
                        }

                        controller.Explode(true);

                        /*if (null != this.delegateUpdateDashboard)
                            isRefreshDashboard = true;*/
                    }
                }
                else
                {
                    controller.FlickBeginTouch(pos);
                }
            }
            else
            {
                this.PlayChannelEffect(GetTouchChannel(pos));
            }
        }


        private void TouchPointMoveStationary(Vector2 pos, ref bool isRefreshDashboard, TouchPhase touchPhase, int touchIndex)
        {
            JUDGMENT check;

            NoteController controller = this.FindNotesByPosition(pos, touchPhase, out check);
            if (null != controller)
            {
                Note note = controller.Note;

                controller.BeginTouch();

                if (note.IsSingleNote && !note.IsFlickNote)
                {
                    return;
                }

                if (this.IsTouch(touchIndex))
                {
                    if (note.Location == NoteLocationType.BeginNote || note.Location == NoteLocationType.CenterNote)
                    {
                     
                        this.PlayTouchEffect(touchIndex);                                                
                        if(!controller.Note.isCount && controller.Note.jUDGMENT != JUDGMENT.None)
                        {

                            this.NoteResultProcessing(controller, controller.Note.jUDGMENT);
                            /*this.ComboPlus(controller.Note.jUDGMENT);
                            controller.Note.SetNoteCheckBy(controller.Note.jUDGMENT);
                            controller.Note.isCount = true;

                            this.ScoreCalculator(controller);*/
                        }

                        controller.Explode(false);

                       // this.delegateNoteCheck?.Invoke();
                    }
                    else if (note.Location == NoteLocationType.EndNote)
                    {
                        this.PlayTouchEffect(touchIndex);
                        /*if (newTick > aaa + 0.1f)
                        {
                            if (touchInfos[touchIndex] != null && GetTouchInfos(touchIndex).FromNote!=null)
                            {
                                GetTouchInfos(touchIndex).FromNote.Note.SetNoteCheckByWithoutConut(GetTouchInfos(touchIndex).FromNote.Note.jUDGMENT);
                                this.delegateNoteCheck?.Invoke();
                                aaa = newTick;
                            }
                        }*/
                        if (controller.Note.jUDGMENT != JUDGMENT.None && controller.Note.jUDGMENT < JUDGMENT.Miss)
                        {
                            //controller.Explode(distance);                                                        

                           /* if (GetTouchInfos(touchIndex).IsTouchEffect)
                            {
                                if (controller.transform.localPosition.y <= Constants.LINE_POSITION_Y)
                                {
                                    GetTouchInfos(touchIndex).IsTouchEffect = false;
                                    if(!controller.note.isCount)
                                    {
                                        controller.note.SetNoteCheckBy(controller.note.jUDGMENT);
                                        controller.note.isCount = true;
                                        this.ComboPlus();
                                    }
                                    this.delegateNoteCheck?.Invoke();
                                }
                                else
                                {
                                    GetTouchInfos(touchIndex).FromNote.Explode(false);
                                    this.PlayTouchEffect(touchIndex);
                                }
                            }*/
                        }
                    }

                    if (note.IsFlickNote)
                    {
                        if (note.backwardLine == null)
                        {
                            if (touchPhase == TouchPhase.Moved && controller.IsFlickBeginTouch)
                            {
                                var offset = controller.FlickBeginTouchPos - pos;
                                float sqrLen = (AccurateFlick) ? offset.magnitude : offset.sqrMagnitude;

                                if (sqrLen >= FlickSqrMagnitude)
                                {        
                                    GameEffectController.PlayChannelTouchEffect(note.NoteChannel, note.type);
                                    if (!controller.Note.isCount)
                                    {                          
                                        this.NoteResultProcessing(controller, check);
                                        this.PlayNoteTouchSound(note);
                                    }

                                    controller.Explode(true);

                                    this.delegateNoteCheck?.Invoke();
                                }
                            }

                            return;
                        }
                        // 롱라인이고 플릭노트면.
                        /*else
                        {
                            if (GetTouchInfos(touchIndex).IsTouchEffect)
                            {
                                if (!controller.isFlickBeginTouch)
                                {
                                    controller.isFlickBeginTouch = true;
                                    controller.beginTouchPos = pos;
                                    //return;
                                }
                                else
                                {
                                    if (touchPhase == TouchPhase.Moved && controller.isFlickBeginTouch)
                                    {
                                        var offset = pos - controller.beginTouchPos;
                                        float sqrLen = offset.sqrMagnitude;

                                        if (sqrLen >= FlickSqrMagnitude)
                                        {
                                            controller.Explode(true);
                                            GameEffectController.PlayChannelTouchEffect(note.NoteChannel);
                                            if (!controller.note.isCount)
                                            {
                                                controller.note.SetNoteCheckBy(check);
                                                controller.note.isCount = true;
                                                this.ComboPlus();

                                                if (GetTouchInfos(touchIndex).IsTouchEffect)
                                                {
                                                    GetTouchInfos(touchIndex).IsTouchEffect = false;
                                                }

                                                TouchInfo newInfo = new TouchInfo();
                                                touchInfos[touchIndex] = newInfo;

                                            }
                                            this.delegateNoteCheck?.Invoke();

                                            return;
                                        }

                                    }
                                }
                            }
                        }*/
                        else
                        {
                            if (GetTouchInfos(touchIndex).IsTouchEffect)
                            {
                                if (!controller.IsFlickBeginTouch)
                                {
                                    controller.FlickBeginTouch(pos);
                                    //return;
                                }
                            }
                        }
                    }

                    if (!GetTouchInfos(touchIndex).IsSetController)
                    {
                        if (note.Location == NoteLocationType.BeginNote || note.Location == NoteLocationType.CenterNote)
                        {
                            var fromNote = controller;
                            var toNote = FindNoteController(controller.Note.forwardLine.toNote);
                            var line = FindLine(note.forwardLine);
                            GetTouchInfos(touchIndex).SetTouchInfo(fromNote, toNote, line);
                        }
                    }
                    else
                    {
                        if (note.Location == NoteLocationType.BeginNote)
                        {
                            if (note.jUDGMENT == JUDGMENT.None)
                            {
                                var fromNote = controller;
                                var toNote = FindNoteController(controller.Note.forwardLine.toNote);
                                var line = FindLine(note.forwardLine);
                                GetTouchInfos(touchIndex).SetTouchInfo(fromNote, toNote, line);
                            }
                        }
                    }

                    if (controller.Note.jUDGMENT == JUDGMENT.None)
                    {
                        if (GetTouchInfos(touchIndex).FromNote == null)
                        {

                        }
                        else
                        {
                            if (!controller.Note.IsFlickNote)
                            {
                                if (note.Location == NoteLocationType.CenterNote)
                                {
                                    controller.Note.jUDGMENT = GetTouchInfos(touchIndex).FromNote.Note.jUDGMENT;
                                    this.delegateNoteCheck?.Invoke();
                                }
                            }
                        }

                        if (note.Location == NoteLocationType.CenterNote)
                        {
                            var fromNote = controller;
                            var toNote = FindNoteController(controller.Note.forwardLine.toNote);
                            var line = FindLine(note.forwardLine);
                            GetTouchInfos(touchIndex).SetTouchInfo(fromNote, toNote, line);
                        }
                    }

                    //this.stage.score += controller.note.score;

                 //   if (null != this.delegateUpdateDashboard)
                //        isRefreshDashboard = true;
                    //this.delegateNoteCheck?.Invoke();                    
                }
            }
            else
            {
                if (GetTouchInfos(touchIndex).IsTouchEffect)
                {
                    if (GetTouchInfos(touchIndex).IsSetController)
                    {
                        var toNote = GetTouchInfos(touchIndex).ToNote;

                        if (toNote != null)
                        {
                            //  Debug.Log(toNote.transform.localPosition.y);
                            if (toNote.transform.localPosition.y <= Constants.LINE_POSITION_Y || toNote.transform.localPosition.y >=50000)
                         //   if (toNote.transform.localPosition.y <= Constants.LINE_POSITION_Y)
                            {
                              //  GetTouchInfos(touchIndex).IsTouchEffect = false;
                              if(toNote.Note.Location == NoteLocationType.EndNote)
                                {
                                    if (GetTouchInfos(touchIndex).Line != null && GetTouchInfos(touchIndex).IsTouchEffect)
                                    {
                                        // GetTouchInfos(touchIndex).IsTouchEffect = false;
                                        StopTouchEffect(touchIndex);

                                        if (!IsTouchingLong() && this.isNoteSoundPlay)
                                        {
                                            CommonProcessController.MuteEffectSoundNoneNull(INGAME_CONST, 23);
                                        }

                                    }

                                    // TouchInfo newInfo = new TouchInfo();
                                    touchInfos[touchIndex].Clear();
                                    return;
                                }
                            }
                            else
                            {
                                //GetTouchInfos(touchIndex).FromNote.Explode(false);
                   
                                this.PlayTouchEffect(touchIndex);
                              /*  if (newTick > aaa + 0.1f)
                                {
                                    GetTouchInfos(touchIndex).FromNote.Note.SetNoteCheckByWithoutConut(GetTouchInfos(touchIndex).FromNote.Note.jUDGMENT);
                                    this.delegateNoteCheck?.Invoke();
                                    aaa = newTick;
                                }*/
                            }
                        }

                        /*var fromNote = GetTouchInfos(touchIndex).FromNote;
                        if (fromNote != null)
                        {
                            if (newTick > aaa + this.stage.GetTempo(fromNote.note.position.bar).duration)
                            {
                                this.delegateNoteCheck?.Invoke();
                                aaa = newTick;
                            }
                        }*/
                    }
                }
            }
        }


        private void TouchPointEnded(Vector2 pos, ref bool isRefreshDashboard, TouchPhase touchPhase, int fingerId)
        {
            JUDGMENT check;

            NoteController controller = this.FindNotesByPosition(pos, touchPhase, out check);
            if (null != controller)
            {
                Note note = controller.Note;

                // 라인에 걸쳐 있는 빠져나가는 노트의 경우는 TouchPointEnded로 검출해야한다.
                if (note.Location == NoteLocationType.EndNote)
                {
                    /*this.stage.score += controller.note.score;
                    if (null != this.delegateUpdateDashboard)
                        isRefreshDashboard = true;
                    this.delegateNoteCheck?.Invoke();*/
                    if (controller.Note.IsFlickNote && controller.Note.backwardLine != null)
                    {
                        if (controller.IsFlickBeginTouch)
                        {
                            var offset = pos - controller.FlickBeginTouchPos;
                            float sqrLen = (AccurateFlick) ? offset.magnitude : offset.sqrMagnitude;

                            if (sqrLen >= LongFlickSqrMagnitude)
                            {
                                GameEffectController.PlayChannelTouchEffect(note.NoteChannel, note.type);
                                controller.Note.jUDGMENT = check;

                                this.PlayNoteTouchSound(controller.Note);

                                this.NoteResultProcessing(controller, check);
                                /*controller.Note.SetNoteCheckBy(check);
                                controller.Note.isCount = true;
                                this.ComboPlus(controller.Note.jUDGMENT);

                                this.ScoreCalculator(controller);*/

                                controller.Explode(true);

                                this.delegateNoteCheck?.Invoke();
                            }
                        }
                    }
                    else
                    {
                        if (!controller.Note.isCount)
                        {
                            GameEffectController.PlayChannelTouchEffect(note.NoteChannel, note.type);
                            this.PlayChannelEffect(note.NoteChannel - 1);
                            controller.Note.jUDGMENT = check;

                            this.NoteResultProcessing(controller, check);

                            if (this.isNoteSoundPlay && controller.Note.jUDGMENT < JUDGMENT.Bad)
                            {
                                CommonProcessController.PlayOneShotEffectSound(INGAME_CONST, 24, 0, 0.6f);
                            }
                            controller.Explode(true);

                            this.delegateNoteCheck?.Invoke();
                        }
                    }
                }
                else if (note.Location == NoteLocationType.CenterNote)
                {
                    if (GetTouchInfos(fingerId).IsSetController)
                    {
                        if (note != null)
                        {
                            TestUIController.instance.CheckMiss(controller);
                            note.jUDGMENT = JUDGMENT.Miss;
                            if (GetTouchInfos(fingerId).ToNote.Note.forwardLine == null)
                            {

                                GetTouchInfos(fingerId).ToNote.Note.jUDGMENT = JUDGMENT.Miss;
                            }

                            this.delegateNoteCheck?.Invoke();
                        }
                    }
                }
            }
            else
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(touchArea, pos, cam))
                {

                    if (GetTouchInfos(fingerId).IsSetController)
                    {

                        var note = FindNoteController(GetTouchInfos(fingerId).ToNote.Note.uniq);

                        if (note != null)
                        {
                            if (note.Note.jUDGMENT == JUDGMENT.None || note.Note.jUDGMENT == JUDGMENT.Miss)
                            {

                                TestUIController.instance.CheckMiss(note);
                                GetTouchInfos(fingerId).FromNote.Note.jUDGMENT = JUDGMENT.Miss;

                                if (GetTouchInfos(fingerId).ToNote.Note.forwardLine == null)
                                {
                                    if (note.Note.Location == NoteLocationType.EndNote)
                                    {
                                        note.Note.jUDGMENT = JUDGMENT.Miss;
                                        note.Note.isCount = true;
                                    }
                                }

                                if (GetTouchInfos(fingerId).Line != null)
                                {
                                    GetTouchInfos(fingerId).Line.SetDisabled();
                                }

                                this.delegateNoteCheck?.Invoke();
                            }
                        }
                        //else
                        //{
                        //    this.delegateNoteCheck?.Invoke();
                        //}
                    }
                }
            }

            // if(GetTouchInfos(fingerId).Line != null && GetTouchInfos(fingerId).IsTouchEffect)
            if (GetTouchInfos(fingerId).IsTouchEffect)
            {
                //   GetTouchInfos(fingerId).LongTouchEffect.StopTouchEffect(fingerId);

                StopTouchEffect(fingerId);

                if (!IsTouchingLong() && this.isNoteSoundPlay)
                {
                    CommonProcessController.MuteEffectSoundNoneNull(INGAME_CONST, 23);
                }

                touchInfos[fingerId].Clear();
                // GetTouchInfos(fingerId).IsTouchEffect = false;
            }

            // TouchInfo newInfo = new TouchInfo();
   
        }

#endregion



#region Deprecated Methods

        // 입력값 Y에 걸쳐 있는 라인 목록을 리턴한다.
        /*private List<LineController> GetOverlayedLines(float y)
        {
            overLayedLines.Clear();

            for (int i = 0; i < activeLines.Count; i++)
            {
                LineController controller = activeLines[i];
                if (null != controller && null != controller.fromNoteController && null != controller.toNoteController)
                {
                    float fromY = controller.fromNoteController.transform.localPosition.y;
                    float toY = controller.toNoteController.transform.localPosition.y;
                    if (fromY <= y && y <= toY)
                    {
                        overLayedLines.Add(controller);
                    }
                }
            }
            return 0 == overLayedLines.Count ? null : overLayedLines;
        }

        private LineController GetLayedLine(Vector2 pos)
        {
            overLayedLines.Clear();

            //Debug.Log("pos x : " + pos.x);
            //var position = cam.ScreenToWorldPoint(new Vector3(pos.x, pos.y, 30));

            //Camera.main.WorldToScreenPoint(activeNotes[i].transform.position);

            LineController line = null;
            for (int i = 0; i < activeLines.Count; i++)
            {
                LineController controller = activeLines[i];
                if (null != controller && null != controller.fromNoteController && null != controller.toNoteController)
                {                    
                    var from = cam.WorldToScreenPoint(controller.fromNoteController.transform.position);
                    var to = cam.WorldToScreenPoint(controller.toNoteController.transform.localPosition);
                    //Debug.Log("from.x : " + from.x);
                    //Debug.Log("pos.x : " + position.x);
                    //Debug.Log("to.x : " + to.x);

                    if (from.x <= pos.x && pos.x <= to.x)
                    {                        
                        if(from.y <= pos.y && pos.y <= to.y)
                        {
                            overLayedLines.Add(controller);
                            line = controller;
                        }                        
                    }
                }
            }

            return line;

        }*/

#endregion



#region Object Pooling Methods

        /// <summary>
        /// 노트 오브젝트 풀 관련 함수들.
        /// </summary>
        /// <returns></returns>

        private NoteController CreateNote()
        {
            NoteController note = Instantiate(noteObjectPrefab, parent: objectPoolParent).GetComponent<NoteController>();
            note.SetManagedPool(noteObjectPool);
            return note;
        }

        private void OnGetNote(NoteController note)
        {
            note.gameObject.SetActive(true);
        }

        private void OnReleaseNote(NoteController note)
        {
            note.SetIsAlive(false);
            note.gameObject.SetActive(false);
            note.InitNotePostition();

            activeNotes.Remove(note);
        }

        private void OnDestroyNote(NoteController note)
        {
            Destroy(note.gameObject);
        }


        /// <summary>
        /// 라인 오브젝트 풀 관련 함수들.
        /// </summary>
        /// <returns></returns>
        private LineController CreateLine()
        {
            LineController line = Instantiate(lineObjectPrefab, parent: objectPoolParent).GetComponent<LineController>();
            line.SetManagedPool(lineObjectPool);
            return line;
        }

        private void OnGetLine(LineController line)
        {
            line.gameObject.SetActive(true);
        }

        private void OnReleaseLine(LineController line)
        {
            if (line.FromNoteController != null)
            {
                RemoveLineTouchEffect(line);
                Dic.Remove(line.FromNoteController.Note.uniq);
            }

            line.SetIsAlive(false);
            line.gameObject.SetActive(false);
            line.InitLine();

      
            activeLines.Remove(line);
        }

        private void OnDestroyLine(LineController line)
        {
            Destroy(line.gameObject);
        }


        /// <summary>
        ///  이펙트 오브젝트 풀 관련 함수들.
        /// </summary>
        /// <returns></returns>
        private TouchEffectController CreateTouchEffect()
        {
            TouchEffectController touchEffect = Instantiate(touchObjectPrefab, parent: touchObjectPoolParent).GetComponent<TouchEffectController>();
            touchEffect.SetManagedPool(touchObjectPool);
            return touchEffect;
        }

        private void OnGetTouchEffect(TouchEffectController touchEffect)
        {
            touchEffect.InitEffect();

            touchEffect.gameObject.SetActive(true);
        }

        private void OnReleaseTouchEffect(TouchEffectController touchEffect)
        {
            touchEffect.InitEffect();

            touchEffect.SetIsAlive(false);
            touchEffect.gameObject.SetActive(false);
        }

        private void OnDestroyTouchEffect(TouchEffectController touchEffect)
        {
            Destroy(touchEffect.gameObject);
        }

#endregion


#region Network


        public void OnRhythmReStart(Action<bool> callback)
        {
            if (InGameLoadingScene.IsTestPlay)
            {
                callback(true);
            }
            else
            {
                var networkManager = GameScene.Instance.NetworkManager;

                RhythmStartDto dto = new RhythmStartDto(
                    GameStorage.RhythmGameStorage.StartStageInfo.musicCode, 
                    (int)GameStorage.RhythmGameStorage.StartStageInfo.difficulty, 
                    true,
                    (int)GameStorage.PlayerStorage.RhythmTicket,
                    GameStorage.RhythmNoteSpeed);

                RequestDto<RhythmStartDto> requestDto = new RequestDto<RhythmStartDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                if(!GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
                {
                    networkManager.RhythmStart(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            GameStorage.PlayerStorage.UpdateItem(response.data.item.items);

                            TextureController.ClearTextures();
                            Resources.UnloadUnusedAssets();
                            GC.Collect();

                            GameStorage.RhythmGameStorage.StartStageInfo.rhythmStartNo = response.data.rhythmStartNo;

                            callback(true);

                        }
                        else
                        {
                            callback(false);
                        }
                    });
                }
                else
                {
                    callback(true);
                }
                
            }
        }



        public void OnRhythmContinue(Action<bool> callback, int beforeCurrencyValue)
        {
            if (InGameLoadingScene.IsTestPlay)
            {
                callback(true);
            }
            else
            {
                var networkManager = GameScene.Instance.NetworkManager;

                RhythmContinueDto dto = new RhythmContinueDto(
                    GameStorage.RhythmGameStorage.StartStageInfo.rhythmStartNo,
                    (int)this.stage.score,
                    beforeCurrencyValue);

                dto.perfect = (int)stage.perfectCount;
                dto.great = (int)stage.greatCount;
                dto.good = (int)stage.goodCount;
                dto.bad = (int)stage.badCount;
                dto.miss = (int)stage.missCount;
                dto.maxCombo = (int)stage.maxCombo;
                dto.continueTime = Convert.ToInt32(BaseController.stageController.newTick);

                RequestDto<RhythmContinueDto> requestDto = new RequestDto<RhythmContinueDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                if (!GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
                {
                    networkManager.RhythmContinue(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            GameStorage.PlayerStorage.UpdateItem(response.data.item.items);

                            //GameStorage.RhythmGameStorage.StartStageInfo.rhythmStartNo = response.data.rhythmStartNo;

                            callback(true);

                        }
                        else
                        {
                            callback(false);
                        }
                    });
                }
                else
                {
                    callback(true);
                }
            }
        }


        public RhythmNoteDto[] GetRhythmNoteDto()
        {
            List<RhythmNoteDto> noteDto = new List<RhythmNoteDto>();

            RhythmNoteDto normalDto = new RhythmNoteDto(1, GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.normalNoteClearCount);
            noteDto.Add(normalDto);

            RhythmNoteDto longDto = new RhythmNoteDto(2, GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.longNoteClearCount);
            noteDto.Add(longDto);

            RhythmNoteDto flickDto = new RhythmNoteDto(3, GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.flickNoteClearCount);
            noteDto.Add(flickDto);

            RhythmNoteDto boostDto = new RhythmNoteDto(7, GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.boosterNoteClearCount);
            noteDto.Add(boostDto);

            return noteDto.ToArray();
        }



        public void RhythmSubmit(Action<bool> callback)
        {
            var networkManager = GameScene.Instance.NetworkManager;
 
            RhythmResultDto dto = new RhythmResultDto(
                GameStorage.RhythmGameStorage.StartStageInfo.rhythmStartNo, 
                RhythmState.COMPLETE, 
                continueTryCount,
                (int)Math.Truncate(GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.totalScore),
                (int)currentScoreGrade,
                GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.perfectCount,
                GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.greatCount,
                GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.goodCount,
                GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.badCount,
                GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.missCount,
                this.GetRhythmNoteDto(),
                GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.maxComboCount,
                Convert.ToInt32(newTick));


            dto.fever = feverStateCount;



            if (InGameLoadingScene.IsTestPlay)
            {
                callback(true);
            }
            else
            {
                RequestDto<RhythmResultDto> requestDto = new RequestDto<RhythmResultDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                if (!GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
                {
                    networkManager.RhythmSubmit(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            this.SetGameStorageRhythmScore();
                            callback(true);
                        }
                        else
                        {
                            callback(false);
                        }
                    });
                }
                else
                {
                    callback(true);
                }
            }
        }

        public void SetGameStorageRhythmScore()
        {
            var data = GameStorage.RhythmGameStorage.rhythmSong.GetRhythmData(GameStorage.RhythmGameStorage.StartStageInfo.musicCode, (int)GameStorage.RhythmGameStorage.StartStageInfo.difficulty);
          
            int score = ((int)Math.Truncate(GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.totalScore));

            if (data == null)
            {
                RhythmDto dto = new RhythmDto(GameStorage.RhythmGameStorage.StartStageInfo.musicCode);
                dto.highRecord = score;
                dto.grade = (int)this.currentScoreGrade;
                dto.mode = (int)GameStorage.RhythmGameStorage.StartStageInfo.difficulty;
                dto.highRecordPerfect = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.perfectCount;
                dto.highRecordGreat = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.greatCount;
                dto.highRecordGood = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.goodCount;
                dto.highRecordBad = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.badCount;
                dto.highRecordMiss = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.missCount;
                dto.highRecordedAt = SBTime.Instance.ISOServerTime;
                //dto.tryCount = continueTryCount;
                dto.totalCount = 1;

                GameStorage.RhythmGameStorage.rhythmSong.SetRhythmData(GameStorage.RhythmGameStorage.StartStageInfo.musicCode, (int)GameStorage.RhythmGameStorage.StartStageInfo.difficulty, dto);
            }
            else
            {
                if (score > data.highRecord)
                {
                    data.highRecord = score;
                    data.highRecordPerfect = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.perfectCount;
                    data.highRecordGreat = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.greatCount;
                    data.highRecordGood = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.goodCount;
                    data.highRecordBad = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.badCount;
                    data.highRecordMiss = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.missCount;
                    data.highRecordedAt = SBTime.Instance.ISOServerTime;
                //    data.tryCount = continueTryCount;
                    data.totalCount += 1;
                    data.grade = (int)this.currentScoreGrade;
                }
                else
                {
                    data.totalCount += 1;
                }
            }
        }

        public void RhythmFail(Action<bool> callback)
        {
            var networkManager = GameScene.Instance.NetworkManager;

            RhythmResultDto dto = new RhythmResultDto(
                  GameStorage.RhythmGameStorage.StartStageInfo.rhythmStartNo,
                  RhythmState.FAIL,
                  continueTryCount,
                  (int)Math.Truncate(GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.totalScore),
                  (int)currentScoreGrade,
                  GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.perfectCount,
                  GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.greatCount,
                  GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.goodCount,
                  GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.badCount,
                  GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.missCount,
                  this.GetRhythmNoteDto(),
                  GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.maxComboCount,
                  Convert.ToInt32(newTick));

            dto.fever = feverStateCount;

            if (InGameLoadingScene.IsTestPlay)
            {
                callback(true);
            }
            else
            {
                RequestDto<RhythmResultDto> requestDto = new RequestDto<RhythmResultDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                if (!GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
                {
                    networkManager.RhythmSubmit(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            callback(true);
                        }
                        else
                        {
                            callback(false);
                        }
                    });
                }
                else
                {
                    callback(true);
                }
            }
        }

        public void RhythmCancel(Action<bool> callback)
        {
            var networkManager = GameScene.Instance.NetworkManager;

            RhythmResultDto dto = new RhythmResultDto(
                  GameStorage.RhythmGameStorage.StartStageInfo.rhythmStartNo,
                  RhythmState.CANCEL,
                  continueTryCount,
                  (int)Math.Truncate(GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.totalScore),
                  (int)currentScoreGrade,
                  GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.perfectCount,
                  GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.greatCount,
                  GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.goodCount,
                  GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.badCount,
                  GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.missCount,
                  this.GetRhythmNoteDto(),
                  GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.maxComboCount,
                  Convert.ToInt32(newTick));

            dto.fever = feverStateCount;

            if (InGameLoadingScene.IsTestPlay)
            {
                callback(true);
            }
            else
            {
                RequestDto<RhythmResultDto> requestDto = new RequestDto<RhythmResultDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                if (!GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
                {
                    networkManager.RhythmSubmit(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            callback(true);
                        }
                        else
                        {
                            callback(false);
                        }
                    });
                }
                else
                {
                    callback(true);
                }
            }
        }

#endregion

    }
}
