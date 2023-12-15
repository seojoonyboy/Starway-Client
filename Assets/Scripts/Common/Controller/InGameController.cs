using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

using UnityEngine;
using UnityEngine.UI;

using Newtonsoft.Json.Linq;
using TMPro;

using Artistar.Puzzle.Core;

using Snowballs.Client.Controller;
using Snowballs.Client.Controller.LogMonitor;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.View.ingame;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Client.Etc;
using Snowballs.Client.Foundation;
using Snowballs.Network;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Util;
using Random = UnityEngine.Random;

public class InGameController : BaseController
{
    public GameObject SkillBar;
    public TextMeshProUGUI skillText;

    public TextMeshProUGUI[] clears = new TextMeshProUGUI[3];

    public PuzzleCard[] puzzleCards;
    public Transform[] cardWorldPos;

    // 스테이지 정보
    [HideInInspector]
    public static StageDto selectedStageDto;                    //기존 모드인 경우 [노말, 스타웨이, 무한] 세팅
    public static StageScoreDto selectedScoreStageDto;          //스코어 모드인 경우 세팅
    public static Int32? selectedStageNo;                       //스테이지 고유 번호
    public static JObject selectedDummyJsonData;
    public static int selectedScoreModeInfoCode;
    public static bool isScoreModeSelected = false;
    public static string prevRecordedScoreStrValue;                        //기록된 이전 스코어 정보
    public static bool isTestStageMode = false;

    // 세팅 메뉴 관련
    [Header("Setting Menu")]
    [SerializeField] private GameObject settingMenu;
    [SerializeField] private Animator settingMenuAnimator;
    [SerializeField] private AnimationEventController animEventController;

    [SerializeField] private Material grayMaterial;
    [SerializeField] private Image bgmImage;
    [SerializeField] private Image soundEffectImage;

    [Header("Portrait 관련")]
    [SerializeField] private RoundPortraitView portraitView;

    [Header("상단 UI 관련")]
    [SerializeField] private IngameNormalAndTimeModeUIView normalAndTimeModeUIView;
    [SerializeField] private IngameNormalModeUIView normalModeUIView;
    [SerializeField] private IngameTimeAttackModeUIView timeAttackModeUIView;

    [Header("Skill 발동 관련")]
    [SerializeField] private IngameRotationCardSkillController rotationCardSkillController;
    [SerializeField] private IngameCardSkillController normalCardSkillController;
    
    [SerializeField] private CardSkillController cardSkillController;       //카드 스킬 사용시 연출 이펙트
    
    [SerializeField] private Material materialGrey;
    public Material MaterialGrey => this.materialGrey;

    [SerializeField] private GameObject skillGaugeMaxEffect;
    [SerializeField] private ParticleSystem skillGaugeUpEffect;
    
    // 전 수치 저장용
    private float skillFeverNum = 0;
    private bool _canSkillActive = false;
    public bool CanSkillActive => this._canSkillActive;

    [SerializeField] private MoveCountZeroEffectView moveCountZeroEffectView;
    [SerializeField] private NoBlockToSwapEffectView noBlockToSwapEffectView;
    public NoBlockToSwapEffectView NoBlockToSwapEffectView => this.noBlockToSwapEffectView;

    [SerializeField] private GameObject testButtonGroup;

    private Coroutine skillCoroutine;

    public int ADMoveCount = 0;
    public static bool IsInGameCameraOn = false;

    private IngameUpperUIView selectedUpperUIView;
    public IngameUpperUIView SelectedUpperUIView => this.selectedUpperUIView;

    [SerializeField] private IngameAnimController ingameAnimController;
    public IngameAnimController IngameAnimController => this.ingameAnimController;
    public StageController StageController => BaseController.stageController;

    [Header("Dimmed 처리 관련")]
    [SerializeField] private Canvas dimmedCanvas;
    [SerializeField] private Canvas highlightCanvas;

    double battleLeaderCardTotalLevelScore = 0;

    // 게임 STATE
    public enum STATE
    {
        None = -1,
        LoadingStage = 0,
        LoadStageFinished = 1,
        InGame = 2,
        GameOver = 10
    }

    void Awake()
    {
        // 프레임 레이트를 설정한다.
        Application.targetFrameRate = 60;
        // 인게임에 들어오면 중력효과 카운팅도 초기화 하여
        // 이전 강제 씬 전환에 카운트가 틀어진것을 맞춘다.
        BlockController.gravityCount = 0;

        Input.multiTouchEnabled = false;
        GameScene.Instance.LockBackButton();
    }

    // Start is called before the first frame update
    void Start()
    {
        //GameStorage.EventStackStorage.ResetStageClearEventInfo();
        
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
            case CommonProcessController.IKONINFO:    
                IngameBlockPoolController.InitPool(300, 20);
                break;
            default:
                break;
        }

        ExceptionLogController.Instance
            .BeginLog(ExceptionLogController.LogType.INGAME);

        isLocked = false;
        isGameOverPopupAppeared = false;
        isWorkCardSkill = false;

        // this.sceneIndex = SceneManager.GetActiveScene().buildIndex;

        // 스테이지 정보 갱신 델리게이트
        stageController.delegateUpdateDashboard = this.UpdateDashboard;

        // 스테이지를 로딩 한다.
        if (!InGameController.isScoreModeSelected) this.LoadStage();
        else this.LoadScoreModeStage();

        this.UpdateMoveCountUI();

        // Swap 이후 모든 블록 처리가 끝난 시점에 대한 Delegate
        stageController.delegateCheckResultModalNeed = this.CheckResultModalNeedCondition;

        PlayerStorage playerStorage = GameStorage.PlayerStorage;
        RoundPortraitView.Params portraitViewParams = new RoundPortraitView.Params();
        int profileCode = playerStorage.PlayerDto.profile;

        if (profileCode != 0)
        {
            var profileImagePath = GameStorage.ProfileSonStorage.GetProfileImagePath(profileCode);
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, profileImagePath);
            TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
            {
                portraitViewParams.mainImage = texture;
                portraitView.Refresh(portraitViewParams);
            });
        }
        else
        {
            portraitViewParams.mainImage = null;
            portraitView.Refresh(portraitViewParams);
        }


        CoroutineTaskManager.AddTask(this.InitSkillCards());

        this.SetBoosterItems();

        this.RefreshBGMButton();
        this.RefreshSoundEffectButton();

        CoroutineTaskManager.AddTask(this.UpdateCardSkillState());

        InGameController.IsInGameCameraOn = false;
        CoroutineTaskManager.AddTask(this.CheckInGameCameraOn());

        if (this.stage.mode == Mode.NormalAndTime)
        {
            var signal = new CancellableSignal(() => { return this == null; });
            CoroutineTaskManager.AddTask(this.UpdatePlayTimeUITask(signal));
        }
        else if (this.stage.mode == Mode.TimeAttack)
        {
            this.ingameAnimController.AppearStartAnim(() => { });

            var signal = new CancellableSignal(() => { return this == null; });
            CoroutineTaskManager.AddTask(UpdateRemainTimeUITask(signal));
        }

        //test code
        //this.stage.skillFever = this.stage.skillFeverMax;
#if CHEAT //ENABLE_SELECT_SERVER. 일단 임시로 CHEAT 로 바꿈. ENABLE_SELECT_SERVER 로 인하여 게임이 꺼지는 이슈때문에..
        bool isLiveServer = SBConfigs.Instance.AccessInfoUrl.ToLower().Contains("live");
        this.testButtonGroup.SetActive(!isLiveServer);
        if (!isLiveServer)
        {
            this.testButtonGroup.transform.Find("StageNumberText").GetComponent<TextMeshProUGUI>().text
                = this.stage.name;
        }
#else
        this.testButtonGroup.SetActive(false);
#endif
        //end test code
    }

    private void OnDisable()
    {
        CommonProcessController.ResetEffectSound();
    }

    //Mode에 따른 상단 UI 세팅
    private void InitUpperUI()
    {
        if (!InGameController.isScoreModeSelected)
        {
            this.selectedUpperUIView = this.normalModeUIView;
        }
        else
        {
            if (this.stage.mode == Mode.TimeAttack)
            {
                this.selectedUpperUIView = this.timeAttackModeUIView;
            }
            else if (this.stage.mode == Mode.NormalAndTime)
            {
                this.selectedUpperUIView = this.normalAndTimeModeUIView;
            }
        }

        this.selectedUpperUIView.gameObject.SetActive(true);
    }

    IEnumerator CheckInGameCameraOn()
    {
        var wfef = new WaitForEndOfFrame();
        do
        {
            yield return wfef;
        } while (!InGameController.IsInGameCameraOn);

        SBDebug.Log("InGameCameraOn!");

        if (ADMoveCount > 0)
        {
            yield return new WaitForSeconds(1.0f);
            BaseController.stageController.ShowADPlus(ADMoveCount);
        }
    }

    void RefreshBGMButton()
    {
        SpriteMulti spriteMulti = this.bgmImage.GetComponent<SpriteMulti>();
        this.bgmImage.sprite = (AudioController.SoundBGMAvailable)
            ? spriteMulti.GetSpriteIndex(0)
            : spriteMulti.GetSpriteIndex(1);

        this.bgmImage.transform.GetChild(0).GetComponent<Image>().color =
            (AudioController.SoundBGMAvailable) ? Color.white : Color.black;
    }

    void RefreshSoundEffectButton()
    {
        SpriteMulti spriteMulti = this.soundEffectImage.GetComponent<SpriteMulti>();
        this.soundEffectImage.sprite = (AudioController.SoundEffectAvailable)
            ? spriteMulti.GetSpriteIndex(0)
            : spriteMulti.GetSpriteIndex(1);
        
        this.soundEffectImage.transform.GetChild(0).GetComponent<Image>().color = (AudioController.SoundEffectAvailable) 
            ? Color.white : Color.black;
    }

    private float playTime = 0;
    public float PlayTime => this.playTime;

    private void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (Input.GetKeyUp(KeyCode.A))
            {
                this.stage.skillFever = this.stage.skillFeverMax;
            }
        }
#endif

        playTime += Time.deltaTime;

#if UNITY_ANDROID
        this.BackKeyCheck();
#endif
        if(preSkillValue != this.stage.skillFever)
        {
            int value = (this.stage.skillFever > this.stage.skillFeverMax) ? this.stage.skillFeverMax : this.stage.skillFever;

            this.skillText.text = string.Format("{0}/{1}", value, this.stage.skillFeverMax);
            preSkillValue = value;
        }

        if (!isTestStageMode) { }
        else
        {
            this.canShowGaugeEffect = true;
        }
        
        this.SetSkillBar((float)this.stage.skillFever / (float)this.stage.skillFeverMax);

#if UNITY_EDITOR
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (Input.GetKeyUp(KeyCode.Q))
            {
                this.CheckClear();
            }

            if (Input.GetKeyUp(KeyCode.E))
            {
                if (this.stage.mode == Mode.Normal)
                {
                    this.playTime += 10000;

                    this.stage.turn = this.stage.totalTurn;

                    BaseController.stageController.UpdateDashboard();

                    CheckResultModalNeedCondition();
                }
            }

        }
#endif
    }

    int preSkillValue = -1;

    public static bool isLocked = true;

    public void CheckClear()
    {
        SBDebug.Log("CHEAT!");
        if (this.stage.mode == Mode.Normal)
        {
            this.playTime += 10000;

            for (int i = 0; i < this.stage.clears.Count; i++)
            {
                this.stage.clears[i].current = this.stage.clears[i].total;
            }

            BaseController.stageController.UpdateDashboard();

            CheckResultModalNeedCondition();
        }
    }

    void BackKeyCheck()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isLocked)
        {
            if (this.highlightCanvas.gameObject.activeSelf)
            {
                this.DeactiveSettingMenu();
                return;
            }
            
            if (PopupRoot.Instance != null)
            {
                if (PopupRoot.Instance.IsPopupExist()) { }
                else
                {
                    switch (this.currentState)
                    {
                        case STATE.LoadStageFinished:
                        case STATE.InGame:
                            if (this.settingMenu.activeSelf)
                            {
                                this.DeactiveSettingMenu();
                            }
                            else
                            {
                                this.ActiveSettingMenu();
                                // this.OnClickToLobby();
                            }
                            break;

                        case STATE.GameOver:
                            break;
                    }
                }
            }
        }
    }

    public void UpdateMoveCountUI()
    {
        int remainTurn = this.stage.remainTurn;
        if (this.selectedUpperUIView != null)
            this.selectedUpperUIView.UpdateRemainMoveCount(remainTurn);
    }
    
    private bool canShowGaugeEffect = true;
    public bool isSoundInvoked = false;
    IEnumerator UpdateCardSkillState()
    {
        while (true)
        {
            if(this == null) yield break;

            if (this.CanSkillActive)
            {
                if (canShowGaugeEffect)
                {
                    if(!this.skillGaugeMaxEffect.activeSelf)
                        this.skillGaugeMaxEffect.SetActive(true);

                    if (isSoundInvoked)
                    {
                        CommonProcessController.PlayVoice(AudioController.VoiceBundle.SkillGaugeMax);
                        isSoundInvoked = true;
                    }
                }
                else
                {
                    this.skillGaugeMaxEffect.SetActive(false);
                }

                if (!isScoreModeSelected)
                {
                    foreach (PuzzleCard cardView in this.puzzleCards)
                    {
                        if (!cardView.IsUsed)
                        {
                            cardView.SetAvailableState();
                        }
                        else
                        {
                            cardView.SetUnavailableState();
                        }
                    }
                }
                else
                {
                    var cardViews = this.rotationCardSkillController.GetComponentsInChildren<PuzzleCard>();
                    foreach (PuzzleCard cardView in cardViews)
                    {
                        if (!cardView.IsUsed)
                        {
                            cardView.SetAvailableState();
                        }
                        else
                        {
                            cardView.SetUnavailableState();
                        }
                    }
                }
            }
            else
            {
                if(this.skillGaugeMaxEffect.activeSelf)
                    this.skillGaugeMaxEffect.SetActive(false);

                if (!isScoreModeSelected)
                {
                    foreach (PuzzleCard cardView in this.puzzleCards)
                    {
                        cardView.SetUnavailableState();
                    }
                }
                else
                {
                    var cardViews = this.rotationCardSkillController.GetComponentsInChildren<PuzzleCard>();
                    foreach (PuzzleCard cardView in cardViews)
                    {
                        cardView.SetUnavailableState();
                    }
                }
            }
            yield return new WaitForEndOfFrame();
        }
    }

    private void SetBoosterItems()
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        var boosterItems = playerStorage.GetIngameSelectedItems();
        if(boosterItems == null) return;

        foreach (PaymentItem boosterItem in boosterItems)
        {
            switch (boosterItem)
            {
                case PaymentItem.SlotItem1:
                    this.cardSkillController
                        .OnClickBoosterItem(1);
                    break;
                case PaymentItem.SlotItem2:
                    this.cardSkillController
                        .OnClickBoosterItem(2);
                    break;
                case PaymentItem.SlotItem3:
                    this.cardSkillController
                        .OnClickBoosterItem(3);
                    break;
            }
        }
    }

    private IEnumerator InitSkillCards()
    {
        if(isScoreModeSelected)
            yield return new WaitForSeconds(3.0f);

        this.normalCardSkillController.gameObject.SetActive(false);
        this.rotationCardSkillController.gameObject.SetActive(false);

        IngameCardSkillController.Params cardSkillControllerParam = new IngameCardSkillController.Params();

        BaseIngameCardSkillController skillController;
        if(!InGameController.isScoreModeSelected)
        {
            this.normalCardSkillController.gameObject.SetActive(true);
            skillController = this.normalCardSkillController;
        }
        else
        {
            this.rotationCardSkillController.gameObject.SetActive(true);
            skillController = this.rotationCardSkillController;
        }

        cardSkillControllerParam.onClickCard = this.OnClickCard;
        cardSkillControllerParam.inGameController = this;

        skillController.Init(cardSkillControllerParam);
    }

    private bool isWorkCardSkill = false;       //이미 카드 스킬 발동중인가?
    private void OnClickCard(PuzzleCard.IngameParams cardParam)
    {
        // 정지상태
        if(!InGameController.isScoreModeSelected)
            BaseController.stageController.isSkillPlaying = true;
        
        if(this.isWorkCardSkill) return;        //카드 스킬 연속 클릭 방지

        this.canShowGaugeEffect = false;        //스킬게이지 이펙트를 비활성화 시킨다.
        this.isWorkCardSkill = true;
        //빈카드 사용에 대한 처리
        if (cardParam == null)
        {
            this.isWorkCardSkill = false;
            this.canShowGaugeEffect = true;

            return;
        }
        
        //Note. 인게임 카드 스킬 발동 연출용 CardView 따로 만들 예정
        // cardParam.cardViewBaseParam.backgroundPath = null;
        // cardParam.cardViewBaseParam.backgroundSubPath = null;
        // cardParam.cardViewBaseParam.decorationPath = null;
        // cardParam.cardViewBaseParam.LBPath = null;
        // cardParam.cardViewBaseParam.LTPath = null;
        // cardParam.cardViewBaseParam.RBPath = null;
        // cardParam.cardViewBaseParam.RTPath = null;

        if (!isScoreModeSelected)
        {
            if (cardParam.cardSkillCode.HasValue)
            {
                this.normalCardSkillController.OnClick(
                    cardParam.cardIndex,
                    cardParam.cardSkillCode.Value,
                    cardParam.cardSkillSetSon,
                    cardParam.cardTransform,
                    cardParam.blockGlowPrefab,
                    cardParam.skillBlockTexture,
                    cardParam.skillBlockBeforeRemoveEffectTexture,
                    InGameController.isScoreModeSelected
                );
                this.isWorkCardSkill = false;
                this.canShowGaugeEffect = true;
            }
        }
        else
        {
            this.SkillActiveAnim(
                () =>
                {
                    if (cardParam.cardSkillCode.HasValue)
                    {
                        this.stage.skillFever = 0;
                        
                        this.rotationCardSkillController.OnClickCard(
                            cardParam.cardSkillCode.Value,
                            cardParam.cardSkillSetSon,
                            cardParam.cardTransform,
                            cardParam.blockGlowPrefab,
                            cardParam.skillBlockTexture,
                            cardParam.skillBlockBeforeRemoveEffectTexture,
                            InGameController.isScoreModeSelected
                        );
                        this.isWorkCardSkill = false;
                        this.canShowGaugeEffect = true;
                        this.isSoundInvoked = false;
                    }
                }
            );
        }
    }
    
    public bool isGameOverPopupAppeared = false;
    private void CheckResultModalNeedCondition()
    {
        //클리어 했는가?
        if (this.stage.IsCleared && this.StageController.isIdling)
        {
            stageController.lockInput = true;
            this.OpenStageClearPopup();
            return;
        }

        if (!InGameController.isScoreModeSelected)
        {
            CheckRemainTurn();
        }
        else
        {
            if (this.stage.mode == Mode.NormalAndTime)
            {
                CheckRemainTurn();
            }
        }

        void CheckRemainTurn()
        {
            //턴 수가 남았는가?
            if (this.stage.remainTurn <= 0 && !this.stage.IsCleared && this.StageController.isIdling)
            {
                stageController.lockInput = true;
                this.OpenGameOverPopup();
                return;
            }
        }
    }

    //ScoreMode인 경우 호출하는 함수
    private void LoadScoreModeStage()
    {
        UndoManager.singleton.Clear();
        // 초기화 순서 중요함
        BaseController.stageController.LoadStage(InGameController.selectedDummyJsonData);

        // 데쉬보드 초기 설정
        this.InitDashboard();

        this.ChangeState(STATE.LoadStageFinished);

        BaseController.stageController.delegateUpdateSeconds = this.UpdateSeconds;
        BaseController.stageController.delegateTimeout = this.OnTimeOut;
        BaseController.stageController.delegateCalcScore = this.CalcScore;

        //기본 블록 제거 점수 세팅
        int normalRemoveBasicScoreConfigCode = 17;
        if (SBDataSheet.Instance.GameConfig[normalRemoveBasicScoreConfigCode] != null)
        {
            Stage.SCORE_NORMAL = SBDataSheet.Instance.GameConfig[normalRemoveBasicScoreConfigCode].integerValue;
            SBDebug.Log("SJW CALC #01 기본 일반블록 제거시 점수 : " + Stage.SCORE_NORMAL);
        }

        this.battleLeaderCardTotalLevelScore = GameStorage.MyCardStorage.BattleLeaderCardTotalLevelScoreWithEventScore(InGameController.selectedScoreModeInfoCode);
    }

    private void CalcScore(StageController self, double score)
    {
        SBDebug.Log("SJW CALC #01 배틀 카드 추가 점수 : " + battleLeaderCardTotalLevelScore);

        this.stage.score += (score + battleLeaderCardTotalLevelScore);      //블록 제거 점수 + 배틀 카드 장착 배율
        this.SelectedUpperUIView.UpdateScoreValue(this.stage.score);
        // SBDebug.Log("SJW #01 CurrentScore : " + this.stage.score);
    }

    private void OnTimeOut(StageController controller)
    {
        SelectedUpperUIView.TimeEnd();
        this.OpenStageClearPopup();
    }

    public void UpdateSeconds(StageController controller)
    {
        SBDebug.Log("UpdateSeconds");
    }

    public void LoadStage()
    {
        this.ChangeState(STATE.LoadingStage);

        var stageMode = InGameController.selectedStageDto.mode;
        int stageLevel = InGameController.selectedStageDto.level;

        string stageFilePath = String.Empty;
        if (stageMode == StageMode.NORMAL)
        {
            string stageFileLocaleAddress = SBDataSheet.Instance
                .StageInfo[stageLevel]
                .CollectionAddress;
            stageFilePath = AssetPathController.PATH_FOLDER_ASSETS + stageFileLocaleAddress;
        }
        else if(stageMode == StageMode.CHALLENGE)
        {
            string stageFileLocaleAddress = SBDataSheet.Instance
                .ChallengeStage[stageLevel]
                .CollectionAddress;
            stageFilePath = AssetPathController.PATH_FOLDER_ASSETS + stageFileLocaleAddress;
        }
        else if (stageMode == StageMode.INFINITE)
        {
            //무한모드는 도전 모드 중 무작위 스테이지 하나를 플레이한다.
            string stageFileLocaleAddress = SBDataSheet.Instance
                .ChallengeStage[stageLevel]
                .CollectionAddress;
            stageFilePath = AssetPathController.PATH_FOLDER_ASSETS + stageFileLocaleAddress;
        }
        //else if (stageMode == StageMode.HARD)
        //{
        //    string stageFileLocaleAddress = SBDataSheet.Instance
        //        .StageInfo[stageLevel]
        //        .CollectionAddress;
        //    stageFilePath = AssetPathController.PATH_FOLDER_ASSETS + stageFileLocaleAddress;
        //}
        //else if (stageMode == StageMode.STARWAY)
        //{
        //    string stageFileLocaleAddress = SBDataSheet.Instance
        //        .StageInfo[stageLevel]
        //        .CollectionAddress;
        //    stageFilePath = AssetPathController.PATH_FOLDER_ASSETS + stageFileLocaleAddress;
        //}

        try {
            string json = String.Empty;
            if (File.Exists(stageFilePath))
            {
                json = System.IO.File.ReadAllText(stageFilePath);
            }
            else
            {
                json = Resources.Load<TextAsset>(stageFilePath).text;
            }

            JObject obj = JObject.Parse(json);
            // for UndoManager
            UndoManager.singleton.Clear();
            // 초기화 순서 중요함
            BaseController.stageController.LoadStage(obj);

            // 데쉬보드 초기 설정
            this.InitDashboard();

            if (GameStorage.StageStorage.ADMoveCount > 0)
            {
                this.stage.totalTurn += GameStorage.StageStorage.ADMoveCount;
                BaseController.stageController.UpdateDashboard();
                ADMoveCount = GameStorage.StageStorage.ADMoveCount;
                GameStorage.StageStorage.IsADMoveCount = false;
                GameStorage.StageStorage.ADMoveCount = 0;
            }
            else
            {
                ADMoveCount = 0;
            }

            this.ChangeState(STATE.LoadStageFinished);
        } catch (Exception e) {
            Debug.Log(e.ToString());
        }
    }

    private STATE currentState = STATE.None;
    public STATE CurrentState => this.currentState;
    public void ChangeState(STATE newState)
    {
        if(this.CurrentState == newState) return;

        Debug.Log(
            string.Format("<color=green>GameState Changed to {0}</color>", newState)
        );

        switch (newState)
        {
            case STATE.GameOver:
                this.OpenGameOverPopup();
                break;
        }

        this.currentState = newState;
    }

    private void OpenGameOverPopup()
    {
        //카드 스킬 창이 활성화 되어 있는 경우 강제로 닫아 준다.
        this.SkillFocusModeOff(true);
        
        if(this.isGameOverPopupAppeared) return;
        this.isGameOverPopupAppeared = true;

        if (isTestStageMode)
        {
            this.OnTestStageResult();
            return;
        }

        if (this.stage.mode == Mode.NormalAndTime)
        {
            this.IngameAnimController.AppearGameOverAnim(() => { OpenPopup(); });
        }
        else { OpenPopup(); }

        void OpenPopup()
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

            //인게임 블록 터치 lock
            stageController.lockInput = true;

            ArrayList textures = new ArrayList();
            for (int i = 0; i < this.stage.clears.Count; i++)
            {
                Texture2D texture =
                    Resources.Load("Blocks/MissionIcon/" + this.GetClearIconName(this.stage.clears[i].type)) as Texture2D;
                textures.Add(texture);
            }

            //일반 스테이지가 아닌 경우
            if (isScoreModeSelected)
            {
                if (isScoreModeSelected)
                {
                    //신규모드에 대한 결과화면을 띄움
                    if(this.stage.mode == Mode.NormalAndTime) this.OpenNormalAndTimeAttackModeFinalFailedPopup();
                    else this.OpenTimeAttackFinalPopup();
                }
                return;
            }

            MoveCountZeroEffectView.Params p = new MoveCountZeroEffectView.Params();
            if (playerStorage.Locale == "ko") { p.ImageIndex = 0; }
            else { p.ImageIndex = 1; }

            if((selectedStageDto.mode == StageMode.INFINITE) || (selectedStageDto.mode == StageMode.CHALLENGE))
            {
                //턴수 부족 연출을 먼저 보여주고...
                //도전모드 무한모드에서는 이어하기 팝업이 등장하지 않고 바로 최종 실패 팝업을 띄운다.
                this.moveCountZeroEffectView.Play(p, () =>
                {
                    this.OpenNormalModeFinalFailedPopup();
                });
                return;
            }

            //노말모드인 경우
            bool isFinalFailed = this.stage.retryCount > 2;

            this.moveCountZeroEffectView.Play(p, () =>
            {
                //이어하기 가능한 상황
                if (!isFinalFailed)
                {
                    OpenNormalModeContinueAskPopup(textures);
                }
                //이어하기 횟수 초과
                else
                {
                    //최종 실패 팝업 띄움
                    this.OpenNormalModeFinalFailedPopup();
                }
            });
        }
    }

    private void OnTestStageResult()
    {
        ResultSuccessPopup.Params p = new ResultSuccessPopup.Params();
        p.scoreModeInfoCode = InGameController.selectedScoreModeInfoCode;
        p.stage = this.stage;
        p.stageMode = this.stage.mode;
        p.isLockBackButton = true;
        p.Code = 26;
        p.resultKind = StageScoreState.COMPLETE;
        p.ingameController = this;

        // bool isBetaServer = SBConfigs.Instance.AccessInfoUrl.ToLower().Contains("beta");
        // if (isBetaServer) { BlockLog.Instance.ExportReportToFile(); }
        
        Popup.Load("Ingame/ResultSuccessPopup", p, (popup, result) =>
        {
            List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

            int loadingImageIndex = UnityEngine.Random.Range(1, 16);
            var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);

            pathList.Add(imagePath);

            TextureController.PreloadTexture(pathList, (result) =>
            {
                //로비로 이동
                IngameDesPopup.Params p = new IngameDesPopup.Params();
                p.interval = -1f;
                p.stageLevel = selectedStageDto.level;
                p.imagePath = imagePath;
                p.isLockBackButton = true;

                Popup.Load("Loading/IngameLoadingPopup", p, (popup, result) =>
                { }, (popup) =>
                {
                    CoroutineTaskManager.AddTask(WaitTask(2f, () =>
                    {                    
                        if(GameScene.Instance.sceneGet == SceneController.Scene.PuzzleLobby)
                        {
                            SceneController.OpenScene(SceneController.Scene.PuzzleLobby, () => {
                                popup.Close();
                                if (isScoreModeSelected) PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickScore;
                                else PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickPuzzle;
                            });
                        }
                        else if(GameScene.Instance.sceneGet == SceneController.Scene.RhythmLobby)
                        {
                            SceneController.OpenScene(SceneController.Scene.RhythmLobby, () => { popup.Close(); });
                        }
                        else
                        {
                            SceneController.OpenScene(SceneController.Scene.SelectLobby, () => { popup.Close(); });
                        }                        
                        GameScene.Instance.UnLockBackButton();
                        Input.multiTouchEnabled = true;
                    }));
                });
            });
        });
    }

    public void RequestPaymentItemConsumeProtocol(int stagePurchaseInfoCode, int priceValue, ArrayList textures)
    {
        LoadingIndicator.Show();

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

        int itemProductionCode = SBDataSheet.Instance.StagePurchaseInfo[stagePurchaseInfoCode].PriceItem;
        int beforeCurrency = GameStorage.PlayerStorage.GetCurrencyItemValue((PaymentItem)itemProductionCode);

        //프로토콜을 보내기 이전에 잔여 재화 검사
        if (beforeCurrency < priceValue)
        {
            LoadingIndicator.Hide();

            int notEnoughPopupCode = 0;
            if (itemProductionCode == (int)PaymentItem.Gold)
            {
                notEnoughPopupCode = 40;
                ViewController.OpenBuyGoldPopup((isOnOk) =>
                {
                    this.OpenNormalModeContinueAskPopup(textures);
                });
                return;
            }
            else if (itemProductionCode == (int)PaymentItem.FreeDiamond)
            {
                notEnoughPopupCode = 101;
                ViewController.OpenBuyDiamondPopup((_isOnOk) =>
                {
                    this.OpenNormalModeContinueAskPopup(textures);
                });
                return;
            }
        }
        
        //이어하기에 따른 골드 소모 처리
        int buyNo = (int)GameStorage.Instance.GetStorage<PlayerStorage>()
            .GetStagePurchaseCounting(stagePurchaseInfoCode).total + 1;
        Debug.Log("GameStage.BuyChance buyNo : " + buyNo);
        
        StageChanceDto stageChanceDto =
            new StageChanceDto(
                stagePurchaseInfoCode,
                buyNo,
                beforeCurrency
            );

        ushort stageChangeRequestCount = 0;
        RequestDto<StageChanceDto> stageChanceRequestDto = new RequestDto<StageChanceDto>(
            stageChangeRequestCount,
            stageChanceDto,
            Guid.NewGuid().ToString(),
            SBTime.Instance.ISOServerTime
        );
        GameStage.BuyChance(stageChanceRequestDto, (responseDto) =>
        {
            LoadingIndicator.Hide();

            //test code
            //responseDto.code = 400;
            //end test code

            //골드 소모 처리 성공
            if ((ResponseCode)responseDto.code == ResponseCode.OK)
            {
                LoadingIndicator.Show();
                var acquiredItems = responseDto.data.acquiredItems;

                //획득하는 보상이 있는 경우 (2단계, 3단계 이어하기)
                if ((acquiredItems != null) && (acquiredItems.Length > 0))
                {
                    CommonProcessController.Ack(
                        CommonProcessController.AckType.StagePurchase,
                        buyNo,
                        stagePurchaseInfoCode,
                        (ackResponse) =>
                        {
                            LoadingIndicator.Hide();

                            if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                            {
                                cardSkillController.OnClickContinue(this.stage.retryCount + 1);
                                this.ChangeState(STATE.InGame);

                                this.stage.retryCount++;
                                GameScene.Instance.sceneCam.enabled = false;

                                playerStorage.ConsumeGoods((PaymentItem)itemProductionCode, priceValue);
                                isGameOverPopupAppeared = false;
                            }
                            else
                            {
                                ConfirmPopup.Params popup = new ConfirmPopup.Params();

                                popup.dummyHeaderText = "Ack 실패!";
                                popup.dummyContext = string.Format("에러 코드 : {0}", ackResponse.code);
                                popup.isLockBackButton = true;

                                Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
                                {
                                    //로비로 이동
                                    GameScene.Instance.GoodsView.gameObject.SetActive(false);
                                    if (GameScene.Instance.sceneGet == SceneController.Scene.PuzzleLobby)
                                    {
                                        if (isScoreModeSelected) PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickScore;
                                        else PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickPuzzle;

                                        SceneController.OpenScene(SceneController.Scene.PuzzleLobby);
                                    }
                                    else if (GameScene.Instance.sceneGet == SceneController.Scene.RhythmLobby)
                                    {
                                        SceneController.OpenScene(SceneController.Scene.RhythmLobby);
                                    }
                                    else
                                    {
                                        SceneController.OpenScene(SceneController.Scene.SelectLobby);
                                    }                                    

                                    GameScene.Instance.UnLockBackButton();
                                    Input.multiTouchEnabled = true;
                                });
                            }
                        });
                }
                //획득하는 보상이 없는 경우는 Ack 처리를 하지 않는다. (1단계 이어하기)
                else
                {
                    LoadingIndicator.Hide();

                    GameStorage.PlayerStorage
                        .UpdateStagePurchaseCount(stagePurchaseInfoCode);

                    cardSkillController.OnClickContinue(this.stage.retryCount + 1);
                    this.ChangeState(STATE.InGame);

                    this.stage.retryCount++;
                    GameScene.Instance.sceneCam.enabled = false;

                    playerStorage.ConsumeGoods((PaymentItem)itemProductionCode, priceValue);
                    Debug.Log("After Consume Gold : " + playerStorage.Gold);

                    isGameOverPopupAppeared = false;
                }
            }
            //골드 소모 처리 실패
            else
            {
                //재화 부족 에러
                if ((ResponseCode)responseDto.code == ResponseCode.GameCurrencyNotEnough)
                {
                    LoadingIndicator.Hide();

                    int notEnoughPopupCode = 0;
                    if (itemProductionCode == (int)PaymentItem.Gold)
                    {
                        notEnoughPopupCode = 40;
                        ViewController.OpenBuyGoldPopup((isOnOk) =>
                        {
                            this.OpenNormalModeContinueAskPopup(textures);
                        });
                    }
                    else if (itemProductionCode == (int)PaymentItem.FreeDiamond)
                    {
                        notEnoughPopupCode = 101;
                        ViewController.OpenBuyDiamondPopup((_isOnOk) =>
                        {
                            this.OpenNormalModeContinueAskPopup(textures);
                        });
                    }
                }
                else
                {
                    //네트워크 오류 팝업을 띄운다.
                    ConfirmPopup.Params networkErrorPopup = new ConfirmPopup.Params();
                    networkErrorPopup.dummyHeaderText = "Network Error";
                    networkErrorPopup.isLockBackButton = true;

                    if (playerStorage.Locale == "ko")
                    {
                        networkErrorPopup.dummyContext = "'응답 시간이 초과되었습니다. ";
                        //networkErrorPopup.dummyContext = SBDataSheet.Instance.SystemLocale[27].KoKR;
                    }
                    else
                    {
                        networkErrorPopup.dummyContext = "'응답 시간이 초과되었습니다. ";
                        //networkErrorPopup.dummyContext = SBDataSheet.Instance.SystemLocale[27].EnUS;
                    }

                    Popup.Load("System/ConfirmPopup", networkErrorPopup, (pop, result) =>
                    {
                        //게임씬 카메라를 다시 활성화 시키고...
                        LoadingIndicator.Hide();
                        GameScene.Instance.sceneCam.enabled = false;

                        //이어하기 팝업 다시 띄운다.
                        this.OpenGameOverPopup();
                    });
                }
            }
        });
    }

    private void OpenNormalModeContinueAskPopup(ArrayList textures)
    {
        ContinueAskPopup.Params csParams = new ContinueAskPopup.Params();
        csParams.isLockBackButton = true;
        csParams.missionIcons = textures.ToArray(typeof(Texture2D)) as Texture2D[];
        csParams.revokeText = LocaleController.GetSystemLocale(26);

        //첫 이어하기
        if (this.stage.retryCount == 0)
        {
            csParams.Code = 27;
            csParams.contextLocaleCode = 12042;
            csParams.buttonLocaleCode = 12020;
            csParams.imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[csParams.Code].GetSystemResourceByDesImage());
        }
        //두번째 이어하기
        else if (this.stage.retryCount == 1)
        {
            csParams.Code = 28;
            csParams.contextLocaleCode = 12042;
            csParams.buttonLocaleCode = 12020;
            csParams.imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[csParams.Code].GetSystemResourceByDesImage());
        }
        //세번째 이어하기
        else if (this.stage.retryCount == 2)
        {
            csParams.Code = 29;
            csParams.contextLocaleCode = 12042;
            csParams.buttonLocaleCode = 12020;
            csParams.imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[csParams.Code].GetSystemResourceByDesImage());
        }

        var recommendStoreDataPool = GameStorage.StoreStorage.GetRecommendStorePackagesByPopupCode(csParams.Code);
        if (recommendStoreDataPool.Count > 0)
        {
            int rndIndex = Random.Range(0, recommendStoreDataPool.Count);
            var recommendData = recommendStoreDataPool[rndIndex];

            if (recommendData != null)
            {
                csParams.recommendStoreData = recommendData;
                csParams.packageParam = ViewController.GetPackageParam(recommendData);
            }
            else
            {
                csParams.packageParam = null;
            }
        }

        csParams.currentRetryCount = this.stage.retryCount;

        Popup.Load("Ingame/ContinueAskPopup", csParams, (popup, result) =>
        {
            //이어하기 진행
            if (result.isOnOk)
            {
                int stagePurchaseInfoCode = 1;
                if (this.stage.retryCount == 0) stagePurchaseInfoCode = 1;
                else if (this.stage.retryCount == 1) stagePurchaseInfoCode = 2;
                else if (this.stage.retryCount == 2) stagePurchaseInfoCode = 3;
                else stagePurchaseInfoCode = 1;

                csParams.currencyItemCode = SBDataSheet.Instance.StagePurchaseInfo[stagePurchaseInfoCode].PriceItem;

                int targetPrice = SBDataSheet.Instance.StagePurchaseInfo[stagePurchaseInfoCode].PriceValue;
                this.RequestPaymentItemConsumeProtocol(stagePurchaseInfoCode, targetPrice, textures);

                this.isGameOverPopupAppeared = true;

                stageController.lockInput = false;
            }
            //이어하기 거부
            else
            {
                //최종 실패 팝업 띄움
                this.OpenNormalModeFinalFailedPopup();
            }
        });
    }

    private void OpenTimeAttackFinalPopup()
    {
        this.OpenStageClearPopup();
    }

    private void OpenNormalAndTimeAttackModeFinalFailedPopup()
    {
        int finalScore = (int)this.stage.score +
                         GameStorage.MyCardStorage.BattleLeaderCardTotalDecoScore +
                         GameStorage.MyCardStorage.BattleLeaderCardTotalThemeScore;

        Int64 playTime = 0;
        if (DateTime.MinValue == this.stage.startDate)
        {
            playTime = 0;
        }
        else
        {
            playTime = (long)this.stage.lastSeconds;
        }
        
        var usedTurn = this.stage.turn;

        StageScoreResultDto stageScoreResultDto = new StageScoreResultDto(
            InGameController.selectedStageNo.Value,
            StageScoreState.FAIL,
            score: finalScore,
            move: usedTurn,
            BlockLog.Instance.GetRemovedBlocks(),
            playTime * 1000
        );

        RequestDto<StageScoreResultDto> requestDto = new RequestDto<StageScoreResultDto>(
            0,
            stageScoreResultDto,
            Guid.NewGuid().ToString(),
            SBTime.Instance.ISOServerTime
        );

        //로딩게이지 시작
        LoadingIndicator.Show();

        // bool isBetaServer = SBConfigs.Instance.AccessInfoUrl.ToLower().Contains("beta");
        // if (isBetaServer) { BlockLog.Instance.ExportReportToFile(); }
        
        //종료 프로토콜
        GameStage.ScoreSubmit(requestDto, responseDto =>
        {
            LoadingIndicator.Hide();

            NormalAndTimeModeResultFailPopup.Params resultFailParams = new NormalAndTimeModeResultFailPopup.Params();
            resultFailParams.scoreModeInfoCode = InGameController.selectedScoreModeInfoCode;
            resultFailParams.resultKind = StageScoreState.FAIL;

            if (responseDto.code == (int)ResponseCode.OK) { }
            else { }

            List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

            Popup.Load("Ingame/NormalAndTimeModeResultFailPopup", resultFailParams, (popup, result) =>
            {
                int loadingImageIndex = UnityEngine.Random.Range(1, 16);
                var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);

                pathList.Add(imagePath);

                TextureController.PreloadTexture(pathList, (result) =>
                {
                    //로비로 이동
                    IngameDesPopup.Params p = new IngameDesPopup.Params();
                    if(GameScene.Instance.sceneGet == SceneController.Scene.PuzzleLobby)
                    {
                        if (isScoreModeSelected) PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickScore;
                        else PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickPuzzle;
                        p.nextScene = SceneController.Scene.PuzzleLobby;
                    }
                    else if (GameScene.Instance.sceneGet == SceneController.Scene.RhythmLobby)
                    {
                        p.nextScene = SceneController.Scene.RhythmLobby;
                    }                        
                    else
                    {
                        p.nextScene = SceneController.Scene.SelectLobby;
                    }
                    p.interval = 4f;
                    p.imagePath = imagePath;
                    p.isLockBackButton = true;

                    Popup.Load("Loading/IngameLoadingPopup", p, (popup, result) =>
                    {
                        GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.HeartGoldDia);
                        GameScene.Instance.UnLockBackButton();
                        Input.multiTouchEnabled = true;
                    });
                });
            }, (popup) =>
            {
                CommonProcessController.PlayVoice(AudioController.VoiceBundle.StageFail);
            });
        });
    }

    private void OpenNormalModeFinalFailedPopup()
    {
        //최종 실패
        ResultFailPopup.Params p = new ResultFailPopup.Params();

        p.isLockBackButton = true;
        p.revokeText = LocaleController.GetSystemLocale(26);

        Texture2D[] missionTextures = new Texture2D[this.stage.clears.Count];
        int[] missionAmounts = new int[this.stage.clears.Count];
        for (int i = 0; i < missionTextures.Length; i++)
        {
            Texture2D missionTexture = Resources.Load(
                "Blocks/MissionIcon/" + this.GetClearIconName(this.stage.clears[i].type),
                typeof(Texture2D)) as Texture2D;
            missionTextures[i] = missionTexture;
            missionAmounts[i] = this.stage.clears[i].total;

        }
        p.missionIcons = missionTextures;
        p.missionAmounts = missionAmounts;

        p.Code = 25;
        p.contextLocaleCode = 12012;
        p.yesBtnLocaleCode = 12013;
        p.inGameController = this;

        var recommendStoreDataPool = GameStorage.StoreStorage.GetRecommendStorePackagesByPopupCode(p.Code);

        if (recommendStoreDataPool.Count > 0)
        {
            int rndIndex = Random.Range(0, recommendStoreDataPool.Count);
            var recommendData = recommendStoreDataPool[rndIndex];

            if (recommendData != null)
            {
                p.recommendStoreData = recommendData;
                p.packageParam = ViewController.GetPackageParam(recommendData);
            }
            else
            {
                p.packageParam = null;
            }
        }

        CommonProcessController.PlayVoice(AudioController.VoiceBundle.StageFail);

        Popup.Load("Ingame/ResultFailPopup", p, (popup, result) =>
        {
            //다시하기 수락한 경우
            if (result.isOnOk)
            {
                //부스터 아이템 다시 세팅하고..
                List<PaymentItem> usableItems = new List<PaymentItem>();
                bool[] toggles = (bool[])result.args;

                if (toggles[0])
                    usableItems.Add(PaymentItem.SlotItem1);
                if (toggles[1])
                    usableItems.Add(PaymentItem.SlotItem2);
                if (toggles[2])
                    usableItems.Add(PaymentItem.SlotItem3);

                PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                playerStorage.SetIngameSelectedItems(usableItems);

                //처음부터 다시 시작
                Debug.Log("<color=green>Reload Ingame!!!</color>");
                this.stage.Clear();

                List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                int loadingImageIndex = 0;
                if (InGameController.isScoreModeSelected) { loadingImageIndex = UnityEngine.Random.Range(17, 20); }
                else { loadingImageIndex = UnityEngine.Random.Range(1, 16); }

                var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);
                pathList.Add(imagePath);

                IngameDesPopup.Params ingameDescParams = new IngameDesPopup.Params();
                ingameDescParams.isLockBackButton = true;
                ingameDescParams.imagePath = imagePath;
                ingameDescParams.interval = 4f;
                ingameDescParams.stageLevel = selectedStageDto.level;
                TextureController.PreloadTexture(pathList, (result) =>
                {
                    Popup.Load("Loading/IngameLoadingPopup", ingameDescParams, (popup, result) =>
                    {
                        GameScene.Instance.sceneCam.enabled = false;
                        isGameOverPopupAppeared = false;
                    });

                    SceneController.OpenScene(SceneController.Scene.InGame, () =>
                    {
                        Input.multiTouchEnabled = true;
                    });
                });
            }
            //다시하기를 하지 않고 로비로 나가기
            else
            {
                isLocked = true;

                List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                int loadingImageIndex = 0;
                if (InGameController.isScoreModeSelected) { loadingImageIndex = UnityEngine.Random.Range(17, 20); }
                else { loadingImageIndex = UnityEngine.Random.Range(1, 16); }

                var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);

                pathList.Add(imagePath);

                TextureController.PreloadTexture(pathList, (result) =>
                {
                    //로비로 이동
                    IngameDesPopup.Params p = new IngameDesPopup.Params();
                    p.isLockBackButton = true;
                    p.interval = 2f;
                    p.stageLevel = selectedStageDto.level;
                    p.imagePath = imagePath;

                    Popup.Load("Loading/IngameLoadingPopup", p, (popup, result) =>
                    {
                        //화면에 잠깐 인게임 잔상 남는 이슈에 대한 임시 수정...
                        GameScene.Instance.sceneCam.clearFlags = CameraClearFlags.SolidColor;
                        GameScene.Instance.GoodsView.gameObject.SetActive(false);
                        if(GameScene.Instance.sceneGet == SceneController.Scene.PuzzleLobby)
                        {
                            SceneController.OpenScene(SceneController.Scene.PuzzleLobby);
                            if (isScoreModeSelected) PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickScore;
                            else PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickPuzzle;
                        }
                        else if (GameScene.Instance.sceneGet == SceneController.Scene.RhythmLobby)
                        {
                            SceneController.OpenScene(SceneController.Scene.RhythmLobby);
                        }
                        else
                        {
                            SceneController.OpenScene(SceneController.Scene.SelectLobby);
                        }
                            

                        GameScene.Instance.UnLockBackButton();
                        Input.multiTouchEnabled = true;
                    });
                });
            }

            stageController.lockInput = false;
        });
    }

    public void ActiveSettingMenu()
    {
        stageController.lockInput = true;

        CommonProcessController.PlayButtonSound();

        this.settingMenu.SetActive(true);

        animEventController.AddBeginEventCallback(() =>
        {
            Button[] buttons = this.settingMenu.GetComponents<Button>();
            foreach (Button button in buttons)
            {
                button.interactable = false;
            }
        });
        animEventController.AddEndEventCallback(() =>
        {
            Button[] buttons = this.settingMenu.GetComponents<Button>();
            foreach (Button button in buttons)
            {
                button.interactable = true;
            }
        });

        settingMenuAnimator.Play("Open");
    }

    public void DeactiveSettingMenu()
    {
        stageController.lockInput = false;
        if(!this.settingMenu.activeSelf) return;

        CommonProcessController.PlayButtonSound();

        animEventController.AddEndEventCallback(() =>
        {
            this.settingMenu.SetActive(false);
        });

        settingMenuAnimator.Play("Close");
    }

    public void OnClickToLobby()
    {
        if (isTestStageMode)
        {
            this.OnTestStageResult();
            return;
        }

        //스테이지 클리어 이후로는 로비로 나가기 버튼 클릭을 차단한다.
        if(stage.IsCleared) return;

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        ConfirmWithIconPopup.Params p = new ConfirmWithIconPopup.Params();

        //스코어 모드인 경우
        if (InGameController.isScoreModeSelected)
        {
            CommonProcessController.PlayButtonSound();

            p.Code = 104;
            p.contextLocaleCode = 16301;
            p.yesBtnLocaleCode = 16302;

            int cloverSystemResourceCode = SBDataSheet.Instance.PopupInfo[p.Code].DesImage;
            string cloverImageAddress = string.Empty;
            if (playerStorage.Locale == "ko")
            {
                cloverImageAddress = SBDataSheet.Instance.SystemResource[cloverSystemResourceCode].KoKRAddress;
            }
            else
            {
                cloverImageAddress = SBDataSheet.Instance.SystemResource[cloverSystemResourceCode].EnUSAddress;
            }

            string cloverImageFilePath = AssetPathController.PATH_FOLDER_ASSETS + cloverImageAddress;
            WWWFile.DownloadPath cloverDownloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes,
                String.Empty,
                cloverImageFilePath
            );

            TextureController.GetTexture(cloverDownloadPath, false, (isSuccess, texture) =>
            {
                p.iconImage = Sprite.Create(
                    texture,
                    new Rect(0.0f, 0.0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    100f
                );

                p.isCloseBtnNeed = true;

                //자원을 잃게 된다는 팝업
                Popup.Load("System/ConfirmWithIconPopup", p, (obj, res) =>
                {
                    if (res.isOnOk)
                    {
                        int finalScore = (int)this.stage.score +
                         GameStorage.MyCardStorage.BattleLeaderCardTotalDecoScore +
                         GameStorage.MyCardStorage.BattleLeaderCardTotalThemeScore;

                        Int64 playTime = 0;
                        if (DateTime.MinValue == this.stage.startDate)
                        {
                            playTime = 0;
                        }
                        else
                        {
                            TimeSpan diff = DateTime.Now - this.stage.startDate;
                            playTime = (Int64)diff.TotalMilliseconds;
                        }

                        StageScoreResultDto stageScoreResultDto = new StageScoreResultDto(
                            InGameController.selectedStageNo.Value,
                            StageScoreState.CANCEL,
                            finalScore,
                            0,
                            BlockLog.Instance.GetRemovedBlocks(),
                            playTime * 1000
                        );

                        RequestDto<StageScoreResultDto> requestDto = new RequestDto<StageScoreResultDto>(
                            0,
                            stageScoreResultDto,
                            Guid.NewGuid().ToString(),
                            SBTime.Instance.ISOServerTime
                        );

                        //로딩게이지 시작
                        LoadingIndicator.Show();

                        //종료 프로토콜
                        GameStage.ScoreSubmit(requestDto, responseDto =>
                        {
                            LoadingIndicator.Hide();
                            if (responseDto.code == (int)ResponseCode.OK) { }
                            else { }

                            NormalAndTimeModeResultFailPopup.Params resultFailParams = new NormalAndTimeModeResultFailPopup.Params();
                            resultFailParams.scoreModeInfoCode = InGameController.selectedScoreModeInfoCode;
                            resultFailParams.resultKind = StageScoreState.FAIL;

                            List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                            Popup.Load("Ingame/NormalAndTimeModeResultFailPopup", resultFailParams, (popup, result) =>
                            {
                                int loadingImageIndex = UnityEngine.Random.Range(1, 16);
                                var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);

                                pathList.Add(imagePath);

                                TextureController.PreloadTexture(pathList, (result) =>
                                {
                                    //로비로 이동
                                    IngameDesPopup.Params p = new IngameDesPopup.Params();
                                    if(GameScene.Instance.sceneGet == SceneController.Scene.PuzzleLobby)
                                    {
                                        p.nextScene = SceneController.Scene.PuzzleLobby;
                                        if (isScoreModeSelected) PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickScore;
                                        else PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickPuzzle;
                                    }
                                    else if (GameScene.Instance.sceneGet == SceneController.Scene.RhythmLobby)
                                    {
                                        p.nextScene = SceneController.Scene.RhythmLobby;
                                    }
                                    else
                                    {
                                        p.nextScene = SceneController.Scene.SelectLobby;
                                    }

                                    p.interval = 4f;
                                    p.stageLevel = selectedScoreStageDto.code;
                                    p.imagePath = imagePath;
                                    p.isLockBackButton = true;

                                    Popup.Load("Loading/IngameLoadingPopup", p, (popup, result) => { }, (popup) =>
                                    {
                                        CoroutineTaskManager.AddTask(WaitTask(2f, () =>
                                        {
                                            GameScene.Instance.UnLockBackButton();
                                            Input.multiTouchEnabled = true;
                                        }));
                                    });
                                });
                            }, (popup) =>
                            {
                                CommonProcessController.PlayVoice(AudioController.VoiceBundle.StageFail);
                            });
                        });
                    }
                    else
                    {
                        GameScene.Instance.sceneCam.enabled = false;
                        stageController.lockInput = false;
                    }
                });
            });
            return;
        }

        stageController.lockInput = true;

        BroadcastTunnel<string, int>
            .Notify("com.snowballs.SWHJ.AddActiveItem", (int)PaymentItem.Heart);

        CommonProcessController.PlayButtonSound();

        p.Code = 24;
        p.contextLocaleCode = 12009;
        p.yesBtnLocaleCode = 12010;

        int systemResourceCode = SBDataSheet.Instance.PopupInfo[p.Code].DesImage;
        string imageAddress = string.Empty;
        if (playerStorage.Locale == "ko")
        {
            imageAddress = SBDataSheet.Instance.SystemResource[systemResourceCode].KoKRAddress;
        }
        else
        {
            imageAddress = SBDataSheet.Instance.SystemResource[systemResourceCode].EnUSAddress;
        }

        string imageFilePath = AssetPathController.PATH_FOLDER_ASSETS + imageAddress;
        WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
            WWWFile.TYPE.Bytes,
            String.Empty,
            imageFilePath
        );

        TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
        {
            p.iconImage = Sprite.Create(
                texture,
                new Rect(0.0f, 0.0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f
            );

            p.isCloseBtnNeed = true;

            //자원을 잃게 된다는 팝업
            Popup.Load("System/ConfirmWithIconPopup", p, (obj, res) =>
            {
                //그래도 나가기를 원한다면...
                if (res.isOnOk)
                {
                    this.OpenNormalModeFinalFailedPopup();
                }
                else
                {
                    GameScene.Instance.sceneCam.enabled = false;
                }
            });
        });
    }

    public void ToggleBgm()
    {
        CommonProcessController.PlayButtonSound();

        if (AudioController.SoundBGMAvailable)
        {
            GameScene.Instance.StopBGM();
        }
        else
        {
            GameScene.Instance.PlayBGM();
        }

        this.RefreshBGMButton();
    }

    public void ToggleSoundEffect()
    {
        CommonProcessController.PlayButtonSound();

        if (AudioController.SoundEffectAvailable)
        {
            GameScene.Instance.StopSoundEffect();
        }
        else
        {
            GameScene.Instance.SetSoundEffectAvailable();
        }

        this.RefreshSoundEffectButton();
    }

    IEnumerator WaitTask(float interval, Action cb)
    {
        yield return new WaitForSeconds(interval);
        cb?.Invoke();
    }

    private void InitDashboard()
    {
        this.InitUpperUI();
        this.selectedUpperUIView.InitMissionIcons(this.stage);
    }

    public void OnClickTestCardSkillBlock()
    {
        this.stage.skillFever = this.stage.skillFeverMax;
    }

    private string GetClearIconName(ClearType type)
    {
        if ((int)type == 0)
        {
            return String.Empty;
        }

        string iconName = ((int)type).ToString();
        SBDebug.Log("Icon Name : " + iconName);
        return iconName;
    }

    private const int MAX_MISSION_COUNT = 3;
    private void UpdateDashboard(StageController controller)
    {
        // 남은 턴을 화면에 넣어주고
        int remainTurn = this.stage.remainTurn;
        for (int i = 0; i < this.stage.clears.Count; i++)
        {
            //목표는 최대 3개
            if (i < MAX_MISSION_COUNT)
            {
                if(this.selectedUpperUIView != null)
                    this.selectedUpperUIView.UpdateMissionCount(this.stage);
            }
        }

        this.UpdateMoveCountUI();
    }

    private void OpenStageClearPopup()
    {
        if (isTestStageMode)
        {
            this.isGameOverPopupAppeared = true;
            this.OnTestStageResult();
            return;
        }

        if(this.isGameOverPopupAppeared) return;
        this.isGameOverPopupAppeared = true;

        InGameController.isLocked = true;

        StartCoroutine(Task(1.0f, () =>
        {
            if (this.stage.mode == Mode.Normal)
            {
                CommonProcessController.PlayVoice(AudioController.VoiceBundle.PuzzleStageClear);
            }

            ResultSuccessPopup.Params p = new ResultSuccessPopup.Params();
            p.scoreModeInfoCode = InGameController.selectedScoreModeInfoCode;
            p.stage = this.stage;
            p.stageMode = this.stage.mode;
            p.isLockBackButton = true;
            p.Code = 26;
            p.resultKind = StageScoreState.COMPLETE;
            p.ingameController = this;

            var data = SBDataSheet.Instance.PopupInfo[p.Code].GetPopUpLocale();

            p.yesBtnLocaleCode = data[0].DesLocale;

            bool canClick = true;

            //결과화면 띄우기
            Popup.Load("Ingame/ResultSuccessPopup", p, (popup, result) =>
            {
                if(!canClick) return;
                canClick = false;

                GameScene.Instance.GoodsView.gameObject.SetActive(false);

                //기존 모드인 경우 팝업 닫으면서 결과 요청 프로토콜을 보낸다.
                if (!InGameController.isScoreModeSelected)
                {
                    this.SubmitNotScoreModeResult((isSuccess) =>
                    {
                        if (isSuccess)
                        {
                            SBDebug.Log("<color=green>클리어 관련 서버 요청 처리 성공</color>");
                        }
                        else
                        {
                            SBDebug.Log("<color=red>클리어 관련 서버 요청 처리 실패</color>");
                        }

                        List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                        int loadingImageIndex = UnityEngine.Random.Range(1, 16);
                        var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);

                        pathList.Add(imagePath);

                        TextureController.PreloadTexture(pathList, (result) =>
                        {
                            //로비로 이동
                            IngameDesPopup.Params p = new IngameDesPopup.Params();
                            p.interval = -1f;
                            p.stageLevel = selectedStageDto.level;
                            p.imagePath = imagePath;
                            p.isLockBackButton = true;

                            Popup.Load("Loading/IngameLoadingPopup", p, (popup, result) =>
                            {

                            }, (popup) =>
                            {
                                CoroutineTaskManager.AddTask(WaitTask(2f, () =>
                                {
                                    if(GameScene.Instance.sceneGet == SceneController.Scene.PuzzleLobby)
                                    {
                                        SceneController.OpenScene(SceneController.Scene.PuzzleLobby, () => { 
                                            popup.Close();
                                            if (isScoreModeSelected) PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickScore;
                                            else PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickPuzzle;
                                        });
                                    }
                                    else if (GameScene.Instance.sceneGet == SceneController.Scene.RhythmLobby)
                                    {
                                        SceneController.OpenScene(SceneController.Scene.RhythmLobby, () => { popup.Close(); });
                                    }
                                    else
                                    {
                                        SceneController.OpenScene(SceneController.Scene.SelectLobby, () => { popup.Close(); });
                                    }                                    
                                    GameScene.Instance.UnLockBackButton();
                                    Input.multiTouchEnabled = true;
                                }));
                            });
                        });
                    }, StageState.COMPLETE);
                }
                else
                {
                    int loadingImageIndex = UnityEngine.Random.Range(1, 16);
                    var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);
                    
                    IngameDesPopup.Params ingameDescPopup = new IngameDesPopup.Params();
                    if (GameScene.Instance.sceneGet == SceneController.Scene.PuzzleLobby)
                    {
                        ingameDescPopup.nextScene = SceneController.Scene.PuzzleLobby;
                        if (isScoreModeSelected) PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickScore;
                        else PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickPuzzle;
                    }
                    else if (GameScene.Instance.sceneGet == SceneController.Scene.RhythmLobby)
                    {
                        ingameDescPopup.nextScene = SceneController.Scene.RhythmLobby;
                    }
                    else
                    {
                        ingameDescPopup.nextScene = SceneController.Scene.SelectLobby;
                    }                    
                    ingameDescPopup.interval = 1f;
                    ingameDescPopup.stageLevel = selectedScoreStageDto.stage;
                    ingameDescPopup.imagePath = imagePath;
                    ingameDescPopup.isLockBackButton = true;
                    
                    Popup.Load("Loading/IngameLoadingPopup", ingameDescPopup, (popup, result) => { }, (popup) =>
                    {
                        GameScene.Instance.UnLockBackButton();
                        Input.multiTouchEnabled = true;
                    });
                }
            });
        }));

        IEnumerator Task(float interval, Action cb)
        {
            yield return new WaitForSeconds(interval);
            yield return EndEffectTask();

            cb?.Invoke();
        }

        IEnumerator EndEffectTask()
        {
            bool isFinished = false;
            //성공
            if (this.stage.IsCleared)
            {
                if (this.stage.mode == Mode.TimeAttack)
                {
                    this.IngameAnimController.AppearTimeOutAnim(() =>
                    {
                        isFinished = true;
                    });
                }
                else if (this.stage.mode == Mode.NormalAndTime)
                {
                    this.IngameAnimController.AppearGameClearAnim(() =>
                    {
                        isFinished = true;
                    });
                }
                else { isFinished = true; }
            }
            //실패 [GameOverPopup 함수로 처리]
            else { isFinished = true; }

            yield return new WaitUntil(() => isFinished);
        }
    }

    //서버에 게임 결과를 전송한다.
    public void SubmitNotScoreModeResult(Action<bool> callback, StageState resultKind)
    {
        if (selectedStageNo.HasValue)
        {
            var usedTurn = this.stage.turn;
            var remainTurn = this.stage.remainTurn;
            var stageRetryCount = this.stage.retryCount;
            var stageChanceMove = 5 * stageRetryCount;
            var totalTurn = this.stage.totalTurn - stageChanceMove;
            
            //this.cardViews 로 카드 정보 가져오면 됨
            // foreach (IngameCardSmallView cardSmallView in this.CardViews)
            // {
            //     var cardSkillSet = cardSmallView.GetCardSkillSetSon();
            //     if (cardSkillSet != null)
            //     {
            //         
            //     }
            //     else
            //     {
            //         //비어있는 슬롯임
            //     }
            // }
            StageResultDto stageResultDto = new StageResultDto(
                stageStartNo: selectedStageNo.Value,
                resultKind: resultKind,
                move: usedTurn,
                stageMove: totalTurn,
                stageChanceMove: stageChanceMove,
                removeBlocks: BlockLog.Instance.GetRemovedBlocks(),
                playTime: (Int64)this.PlayTime * 1000     //ms
            );
            
            
            RequestDto<StageResultDto> requestDto = new RequestDto<StageResultDto>(
                0,
                stageResultDto,
                Guid.NewGuid().ToString(),
                SBTime.Instance.ISOServerTime
            );
            
            LoadingIndicator.Show();
            GameStage.Submit(requestDto, responseDto =>
            {
                PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                EventStackStorage eventStackStorage =
                    GameStorage.Instance.GetStorage<EventStackStorage>();
                
                //최종 Submit 성공
                if (responseDto.code == (int)ResponseCode.OK)
                {
                    HistoryDto dto = new HistoryDto("StageRewardInfo", selectedStageDto.level);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
            
                    //최종 클리어인 경우에만 Ack를 보낸다.
                    if (resultKind == StageState.COMPLETE)
                    {
                        var networkManager = GameScene.Instance.NetworkManager;
                        networkManager.Ack(historyRequestDto, (ackResponse) =>
                        {
                            if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                            {
                                playerStorage.prevIngameResult = resultKind;
            
                                if (resultKind == StageState.COMPLETE)
                                {
                                    if (selectedStageDto.mode == StageMode.NORMAL)
                                    {
                                        //클리어한 경우에만 다음 스테이지 정보 갱신 및
                                        //레벨 업 이벤트 추가
                                        eventStackStorage.AddEvent(
                                            new EventStackStorage.StageClearEventInfo(
                                                selectedStageDto.level,
                                                selectedStageDto.mode)
                                        );
            
                                        //마지막 스테이지를 클리어한 경우
                                        if (selectedStageDto.level == responseDto.data.stage.level)
                                        {
                                            //신규 모드에 대한 Stage기록이 newStage로 전달된다.
                                            StageDto[] tmp = playerStorage.StageInfo;
                                            StageDto[] newStageInfo = new StageDto[tmp.Length + 1];
                                            for (int i = 0; i < tmp.Length; i++) { newStageInfo[i] = tmp[i]; }
                                            newStageInfo[tmp.Length] = responseDto.data.newStage;
            
                                            playerStorage.PlayerDto.stages = newStageInfo;
            
                                            if(playerStorage.GetStageDto(StageMode.NORMAL) != null)
                                                playerStorage.GetStageDto(StageMode.NORMAL).level += 1;
            
                                            playerStorage.newStageInfo = responseDto.data.newStage;
                                            playerStorage.UpdatePlayerStageInfo(responseDto.data.newStage);
            
                                            Debug.Log("<color=red>마지막 스테이지 클리어!!!</color>");
                                            PlayerPrefs.SetString("NextWantPlayMode", StageMode.CHALLENGE.ToString());
                                            PlayerPrefs.SetInt("NextPlayStage", 1);
                                            PlayerPrefs.SetInt("ChallengePopupAppeared", 0);
            
                                            //도전모드 오픈 이벤트 예정
                                            eventStackStorage.AddEvent(
                                                new EventStackStorage.OpenNewStageModeEventInfo(StageMode.CHALLENGE)
                                            );
                                        }
                                        //다음 스테이지가 존재하는 경우
                                        else
                                        {
                                            PlayerPrefs.SetString("NextWantPlayMode", StageMode.NORMAL.ToString());
                                            PlayerPrefs.SetInt("NextPlayStage", selectedStageDto.level + 1);
            
                                            StageDto nextStage = new StageDto(
                                                selectedStageDto.mode,
                                                selectedStageDto.level + 1
                                            );
                                            playerStorage.newStageInfo = nextStage;
                                            playerStorage.UpdatePlayerStageInfo(nextStage);
                                        }
                                    }
                                    else if (selectedStageDto.mode == StageMode.CHALLENGE)
                                    {
                                        eventStackStorage.AddEvent(
                                            new EventStackStorage.StageClearEventInfo(
                                                selectedStageDto.level,
                                                selectedStageDto.mode)
                                        );
            
                                        //도전모드의 마지막 스테이지를 클리어한 경우
                                        if (selectedStageDto.level == responseDto.data.stage.level)
                                        {
                                            //신규 모드에 대한 Stage기록이 newStage로 전달된다.
                                            StageDto[] tmp = playerStorage.StageInfo;
                                            StageDto[] newStageInfo = new StageDto[tmp.Length + 1];
                                            for (int i = 0; i < tmp.Length; i++) { newStageInfo[i] = tmp[i]; }
                                            newStageInfo[tmp.Length] = responseDto.data.newStage;
            
                                            playerStorage.PlayerDto.stages = newStageInfo;
            
                                            if(playerStorage.GetStageDto(StageMode.CHALLENGE) != null)
                                                playerStorage.GetStageDto(StageMode.CHALLENGE).level += 1;
            
                                            playerStorage.newStageInfo = responseDto.data.newStage;
                                            playerStorage.UpdatePlayerStageInfo(responseDto.data.newStage);
            
                                            //무한모드의 첫 시작 level을 newStage 값으로 알려준다.
                                            Debug.Log("<color=red>마지막 스테이지 클리어!!!</color>");
                                            PlayerPrefs.SetString("NextWantPlayMode", StageMode.INFINITE.ToString());
                                            PlayerPrefs.SetInt("NextInfiniteModeStage", responseDto.data.newStage.level);
                                            PlayerPrefs.SetInt("InfiniteModePopupAppeared", 0);
            
                                            //무한모드 오픈 이벤트 예정
                                            eventStackStorage.AddEvent(
                                                new EventStackStorage.OpenNewStageModeEventInfo(StageMode.INFINITE)
                                            );
                                        }
                                        else
                                        {
                                            PlayerPrefs.SetString("NextWantPlayMode", StageMode.CHALLENGE.ToString());
                                            PlayerPrefs.SetInt("NextWantPlayStage", selectedStageDto.level + 1);
            
                                            StageDto nextStage = new StageDto(
                                                selectedStageDto.mode,
                                                selectedStageDto.level + 1
                                            );
            
                                            playerStorage.newStageInfo = nextStage;
                                            playerStorage.UpdatePlayerStageInfo(nextStage);
                                        }
                                    }
                                    else if (selectedStageDto.mode == StageMode.INFINITE)
                                    {
                                        //무한모드인 경우 response로 다음에 플레이할 스테이지를 알려준다.
                                        PlayerPrefs.SetString("NextWantPlayMode", StageMode.INFINITE.ToString());
                                        PlayerPrefs.SetInt("NextInfiniteModeStage", responseDto.data.stage.level);
            
                                        StageDto nextStage = new StageDto(
                                            selectedStageDto.mode,
                                            responseDto.data.stage.level
                                        );
            
                                        playerStorage.newStageInfo = nextStage;
                                        playerStorage.UpdatePlayerStageInfo(nextStage);
                                    }
            
                                    if(responseDto.data.item.acquiredItems != null)
                                    {
                                        GameStorage.PlayerStorage.UpdateUsableItems(responseDto.data.item.items);
                                        GameStorage.PlayerStorage.UpdateActiveItems(responseDto.data.item.items);
            
                                        if(Array.Exists(responseDto.data.item.acquiredItems, x => x.code == 1))
                                        {
                                            for(int i = 0; i < responseDto.data.item.acquiredItems.Length; i++ )
                                            {
                                               

                                                //골드
                                                if(responseDto.data.item.acquiredItems[i].code == 1)
                                                {
                                                    int goldAmount = (int)responseDto.data.item.acquiredItems[i].count;
                                                    GameStorage.PlayerStorage.StageClearGoldCount += goldAmount;
                                                }
                                                //하트
                                                else if (responseDto.data.item.acquiredItems[i].code == 4)
                                                {
                                                    int heartAmount = (int)responseDto.data.item.acquiredItems[i].count;
                                                    GameStorage.PlayerStorage.StageClearHeartCount += heartAmount;
                                                }
                                                else
                                                {
                                                    var product = SBDataSheet.Instance.ItemProduction[responseDto.data.item.acquiredItems[i].code];

                                                    if((ItemDataItemType)product.ItemType == ItemDataItemType.UsableItem)
                                                    {
                                                        if((PaymentItem)product.ConnectCode == PaymentItem.Star)
                                                        {
                                                            GameStorage.PlayerStorage.StageClearGetStar = true;
                                                        }
                                                    }
                                                }

                                            }
                                        }
                                    }

                                    EventStackStorage.PassStateChangeEventInfo newPassInfo =
                                        new EventStackStorage.PassStateChangeEventInfo(responseDto.data.pass);
                                    eventStackStorage.AddEvent(newPassInfo);
            
                                    SBDebug.Log(
                                        "<color=green>" +
                                        "Pass Check ingame submit canReceiveBonus : " + responseDto.data.pass.canReceiveBonus
                                        + "</color>"
                                    );
                                    
                                    playerStorage.UpdatePlayerPassInfo(responseDto.data.pass);
                                }
            
                                LoadingIndicator.Hide();
                                GameStorage.ItemStorage.GetReward(responseDto.data.item);
            
                                callback?.Invoke(true);
                            }
                            //ack 오류
                            else
                            {
                                LoadingIndicator.Hide();
                                callback?.Invoke(false);
                            }
                        });
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        playerStorage.UpdatePlayerPassInfo(responseDto.data.pass);
                        callback?.Invoke(false);
                    }
                }
                else
                {
                    LoadingIndicator.Hide();
                }
            });
        }
    }

    IEnumerator UpdatePlayTimeUITask(CancellableSignal signal)
    {
        IngameNormalAndTimeModeUIView uiView = this.selectedUpperUIView as IngameNormalAndTimeModeUIView;

        var wfef = new WaitForSeconds(1.0f);

        do
        {
            yield return wfef;
            if (DateTime.MinValue != this.stage.startDate && !this.stage.IsCleared)
            {
                if(uiView != null) uiView.UpdatePlayTime(this.stage.lastSeconds);
            }
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (true);
    }

    IEnumerator UpdateRemainTimeUITask(CancellableSignal signal)
    {
        IngameTimeAttackModeUIView uiView = this.selectedUpperUIView as IngameTimeAttackModeUIView;

        var wfef = new WaitForEndOfFrame();

        do
        {
            yield return wfef;
            if (DateTime.MinValue != this.stage.startDate && !this.stage.IsCleared)
            {
                TimeSpan diff = DateTime.Now - this.stage.startDate;
                float passedSeconds = (float)diff.TotalSeconds;
                if(uiView != null) uiView.UpdateRemainTime(this.stage.totalClearTime - passedSeconds, this.stage.totalClearTime);
            }
            else
            {
                if(uiView != null) uiView.UpdateRemainTime(this.stage.totalClearTime, this.stage.totalClearTime);
            }
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (true);
    }

    private void SetSkillBar(float ratio)
    {
        ratio = Mathf.Min(1.0f, ratio);
        Image gaugeImage = SkillBar.GetComponent<Image>();

        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
            case CommonProcessController.IKONINFO:    
                gaugeImage.enabled = ratio != 0.0f;
                gaugeImage.material.SetFloat("_main_wave_high",(ratio*0.7f)+0.3f);
                break;
            default:
                // 게이지의 변화가 있거나 게이지가 0이 아닐때 이펙트 발생
                if (!ratio.Equals(skillFeverNum) && ratio != 0)
                    PlaySkillGaugeEffect();
                
                skillFeverNum = ratio;
                break;
        }
        gaugeImage.fillAmount = ratio;
      //  var transform1 = gaugeImage.transform;
      //  Vector2 localScale = transform1.localScale;

        //  transform1.localScale = new Vector2(ratio, localScale.y);

        bool preSkillActive = this._canSkillActive;

        this._canSkillActive = Math.Abs(ratio - 1) < 0.01f;

        //test code
        // this._canSkillActive = true;
        //end test code
        if(!preSkillActive)
        {
            if(this._canSkillActive)
            {
                CommonProcessController.PlayVoice(AudioController.VoiceBundle.SkillGaugeMax);
            }
        }
    }
    
    private void PlaySkillGaugeEffect()
    {
        if (skillGaugeUpEffect != null)
        {
            skillGaugeUpEffect.transform.localPosition =
                new Vector3((((float)this.stage.skillFever / (float)this.stage.skillFeverMax) * 2.84f)+0.23f , 0, 0);
            skillGaugeUpEffect.Play();
        }
    }

    //스킬 발동 애니메이션 재생
    public void SkillActiveAnim(Action onComplete)
    {
        onComplete?.Invoke();
    }

    /// <summary>
    /// 카드 클릭시 인게임 화면 Dimmed 처리
    /// </summary>
    /// <param name="cardIndex">클릭한 카드의 Index</param>
    /// <param name="cells">타겟팅 가능한 Cell 목록</param>
    public void SkillFocusModeOn(PuzzleCard selectedCardView, List<Cell> cells, Action onClosed)
    {
        if(this.dimmedCanvas.gameObject.activeSelf){ return; }
        
        this.highlightCanvas.gameObject.SetActive(true);
        this.dimmedCanvas.gameObject.SetActive(true);

        TextMeshProUGUI descText = this.dimmedCanvas.transform.Find("SubCanvas/Button/CardArea/SkillDesc")
            .GetComponent<TextMeshProUGUI>();
        descText.text = selectedCardView.GetCardSkillDesc();
        
        foreach (Cell cell in cells)
        {
            var stageController = this.StageController.FindBlockController(cell.block);
            foreach (var t in stageController.NormalBlockObject.GetComponent<NormalBlockController>().Obj)
            {
                if(t == null) continue;
                t.gameObject.layer = 8;
            }
        }

        this.prevPos = selectedCardView.transform.localPosition;
        this.prevCardGroupParent = this.puzzleCards[0].transform.parent;
        this.selectedCardView = selectedCardView;

        this.selectedCardView.transform.SetParent(this.highlightCanvas.transform);

        this.targetCells = cells;
        this.onClosed = onClosed;
    }

    private Vector3 prevPos;
    private Transform prevCardGroupParent;
    
    private List<Cell> targetCells;
    private Action onClosed;

    private PuzzleCard selectedCardView;
    public void SkillFocusModeOff(bool isForceToClose = false)
    {
        TextMeshProUGUI descText = this.dimmedCanvas.transform.Find("SubCanvas/Button/CardArea/SkillDesc")
            .GetComponent<TextMeshProUGUI>();
        descText.text = String.Empty;
        
        this.highlightCanvas.gameObject.SetActive(false);
        this.dimmedCanvas.gameObject.SetActive(false);

        if (targetCells != null)
        {
            foreach (Cell cell in targetCells)
            {
                var stageController = this.StageController.FindBlockController(cell.block);

                if (!isForceToClose)
                {
                    //특수블록이 타겟인 경우 NormalBlockController가 존재하지 않는다.
                    var blockController = stageController.NormalBlockObject.GetComponent<NormalBlockController>();
                    if (blockController != null)
                    {
                        foreach (var obj in stageController.NormalBlockObject.GetComponent<NormalBlockController>().Obj)
                        {
                            if(obj != null) obj.gameObject.layer = 0;
                        }
                    }
                }
            }
        }

        if (this.selectedCardView != null)
        {
            Transform cardTf = this.selectedCardView.transform;
        
            cardTf.SetParent(this.prevCardGroupParent);
            cardTf.localScale = new Vector3(1.2f, 1.2f, 1.2f);
            cardTf.localPosition = this.prevPos;
        }
    }

    public void OnCloseDimmedCanvas()
    {
        this.onClosed?.Invoke();
    }
}
