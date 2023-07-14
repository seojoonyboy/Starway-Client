using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json.Linq;

using Artistar.Puzzle.Core;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.view;
using Snowballs.Network;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using TMPro;
using CardSkill = Snowballs.Sheets.Data.CardSkill;

public class InGameController : BaseController
{
    public GameObject UPPER;
    public GameObject LOWER;
    public GameObject SkillBar;
    public TextMeshProUGUI skillText;

    public GameObject[] turns = new GameObject[2];
    public Sprite[] numbers = new Sprite[10];
    public Image[] missionIcons = new Image[3];
    public TextMeshProUGUI[] clears = new TextMeshProUGUI[3];

    public IngameCardSmallView[] CardViews;
    public Transform[] cardWorldPos;
    
    // 스테이지 정보
    [HideInInspector]
    public static StageDto selectedStageDto;
    public static Int32? selectedStageNo;
    public static bool isTestStageMode = false;
    
    private float upperStart = 0f;
    private float lowerStart = 0f;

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

    [Header("Skill 발동 관련")]
    [SerializeField] private Animator skillActiveAnim;
    [SerializeField] private AnimationEventController skillAnimEventController;
    [SerializeField] private CardSkillController cardSkillController;
    [SerializeField] private CardLargeView animCardView;
    [SerializeField] private Sprite textImage_kr;
    [SerializeField] private Sprite textImage_en;
    [SerializeField] private Image skillTextImage;
    [SerializeField] private Material materialGrey;

    [SerializeField] private GameObject skillGaugeMaxEffect;
    private bool _canSkillActive = false;
    public bool CanSkillActive => this._canSkillActive;

    [SerializeField] private MoveCountZeroEffectView moveCountZeroEffectView;
    [SerializeField] private NoBlockToSwapEffectView noBlockToSwapEffectView;
    public NoBlockToSwapEffectView NoBlockToSwapEffectView => this.noBlockToSwapEffectView;
    
    [SerializeField] private GameObject testButtonGroup;
    
    private Coroutine skillCoroutine;
    private BlockCounting blockCounting;

    public int ADMoveCount = 0;
    public static bool IsInGameCameraOn = false;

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
        isLocked = false;
        isPopupAppeared = false;
        isWorkCardSkill = false;
        
        // this.sceneIndex = SceneManager.GetActiveScene().buildIndex;

        // 스테이지 정보 갱신 델리게이트
        stageController.delegateUpdateDashboard = this.UpdateDashboard;

        // 스테이지를 로딩 한다.
        this.LoadStage();

        // 상판 위로 올리고
        this.upperStart = UPPER.transform.localPosition.y;
        UPPER.transform.localPosition = new Vector3(0, this.upperStart + 500, 0);

        // 하판 밑으로 내리고
        this.lowerStart = LOWER.transform.localPosition.y;
        LOWER.transform.localPosition = new Vector3(0, this.lowerStart - 500, 0);

        // 상하판 원래 위치로 이동
        StartCoroutine(this.ShowDashboard());

        // Swap 이후 모든 블록 처리가 끝난 시점에 대한 Delegate
        stageController.delegateCheckResultModalNeed = this.CheckResultModalNeedCondition;

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        RoundPortraitView.Params roundPortraitParams = new RoundPortraitView.Params();
        ProfileStorage profileStorage = GameStorage.Instance.GetStorage<ProfileStorage>();
        int profileCode = playerStorage.PlayerDto.profile;
        var profileImagePath = profileStorage.GetProfileImagePath(profileCode);
        WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
            WWWFile.TYPE.Bytes, String.Empty, profileImagePath);
        TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
        {
            roundPortraitParams.mainImage = texture;
            portraitView.Refresh(roundPortraitParams);
        });

        this.InitSkillCards();
        this.SetBoosterItems();

        this.RefreshBGMButton();
        this.RefreshSoundEffectButton();

        CoroutineTaskManager.AddTask(this.UpdateCardSkillState());

        if (playerStorage.Locale == "ko")
        {
            this.skillTextImage.sprite = this.textImage_kr;
        }
        else
        {
            this.skillTextImage.sprite = this.textImage_en;
        }

        InGameController.IsInGameCameraOn = false;
        CoroutineTaskManager.AddTask(this.CheckInGameCameraOn());

        //test code
        //this.stage.skillFever = this.stage.skillFeverMax;
        //end test code
        
#if ENABLE_SELECT_SERVER
        bool isLiveServer = SBConfigs.Instance.AccessInfoUrl.ToLower().Contains("live");
        this.testButtonGroup.SetActive(!isLiveServer);
#else
        this.testButtonGroup.SetActive(false);
#endif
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
        this.bgmImage.material = (AudioController.IsSoundBGM) ? null : grayMaterial;
    }

    void RefreshSoundEffectButton()
    {
        this.soundEffectImage.material = (AudioController.IsSoundEffect) ? null : grayMaterial;
    }


    private float playTime = 0;
    public float PlayTime => this.playTime;
    
    private void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (Input.GetKeyUp(KeyCode.Q))
            {
                this.playTime += 10000;

                for (int i = 0; i < this.stage.clears.Count; i++)
                {
                    this.stage.clears[i].current = this.stage.clears[i].total;
                }

                BaseController.stageController.UpdateDashboard();

                CheckResultModalNeedCondition();
            }

            if (Input.GetKeyUp(KeyCode.E))
            {
                this.playTime += 10000;

                this.stage.turn = this.stage.totalTurn;

                BaseController.stageController.UpdateDashboard();

                CheckResultModalNeedCondition();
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
        
        this.SetSkillBar((float)this.stage.skillFever / (float)this.stage.skillFeverMax);
    }

    int preSkillValue = -1;

    public static bool isLocked = true;
    
    void BackKeyCheck()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isLocked)
        {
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


    private bool canShowGaugeEffect = true;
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
                }
                else
                {
                    this.skillGaugeMaxEffect.SetActive(false);
                }

                foreach (IngameCardSmallView cardView in this.CardViews)
                {
                    if (!cardView.isUsed)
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
                if(this.skillGaugeMaxEffect.activeSelf)
                    this.skillGaugeMaxEffect.SetActive(false);
                
                foreach (IngameCardSmallView cardView in this.CardViews)
                {
                    cardView.SetUnavailableState();
                }
            }
            yield return new WaitForEndOfFrame();
        }
    }

    private void SetBoosterItems()
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        var boosterItems = playerStorage.GetIngameSelectedItems();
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

    private void InitSkillCards()
    {
        MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>();
        var leaderCards = myCardStorage.LeaderCards;

        if ((leaderCards != null) && (SBDataSheet.Instance.CardSkill != null))
        {
            for (int i = 0; i < leaderCards.Count; i++)
            {
                this.CardViews[i].gameObject.SetActive(true);
                
                if (leaderCards[i] == null)
                {
                    this.CardViews[i].SetEmptySlot();
                }
                else
                {
                    int cardID = leaderCards[i].CardData.Code;
                
                    //해당 CardID의 SkillSet을 찾는다.
                    CardInfo cardInfo = SBDataSheet.Instance.CardInfo[cardID];
                    List<CardSkillSet> cardSkillSet = cardInfo.GetCardSkillSet();
                    
                    if(cardSkillSet == null) continue;
                    
                    //SkillSet에서 내 등급에 해당하는 Skill 정보를 찾는다.
                    CardSkillSet targetSkillSet = cardSkillSet.Find(
                        x => x.GradeType == (int)leaderCards[i].grade
                    );

                    if(targetSkillSet == null) continue;
                    
                    CardSkill cardSkill = targetSkillSet.GetCardSkillBySkillType();
                    
                    //card image Param 세팅
                    MyCardStorage.CardItem cardItem = new MyCardStorage.CardItem(leaderCards[i].Raw);
                    var cardViewParam = ViewController.GetLargeCardView(cardItem);
                    CardView cardView = this.CardViews[i];
                    cardView.Refresh(cardViewParam);
                    
                    //skill 관련 Param 세팅
                    IngameCardSmallView.Params cardSkillViewParam = new IngameCardSmallView.Params();
                    cardSkillViewParam.onClick = this.OnClickCard;
                    cardSkillViewParam.index = i;
                    cardSkillViewParam.cardSkillCode = cardSkill.Code;
                    cardSkillViewParam.cardSkillSet = targetSkillSet;
                    cardSkillViewParam.cardTransform = this.cardWorldPos[i].transform;
                    cardSkillViewParam.cardViewBaseParam = cardViewParam;
                    
                    //skill 관련 프리팹 찾아 전달하기
                    string effectFileLocaleName = targetSkillSet.SkillEffect;
                    //todo. asset string 값 연동
                    effectFileLocaleName = "Fx_SkillBlock";
                    
                    StringBuilder idlePrefabPath = new StringBuilder()
                        .Append("Prefabs/CardSkillEffect/")
                        .Append(effectFileLocaleName)
                        .Append("_Idle");
                    
                    StringBuilder tailPrefabPath = new StringBuilder()
                        .Append("Prefabs/CardSkillEffect/")
                        .Append(effectFileLocaleName)
                        .Append("_Tail");
                    
                    cardSkillViewParam.blockGlowPrefab = Resources.Load(idlePrefabPath.ToString()) as GameObject;
                    cardSkillViewParam.skillTailPrefab = Resources.Load(tailPrefabPath.ToString()) as GameObject;
                    
                    //card skill icon 세팅
                    string localeAddress = SBDataSheet.Instance
                        .CardExtraResource[cardSkill.IconImage]
                        .Address;
                    string fileAddress = AssetPathController.PATH_FOLDER_ASSETS + localeAddress;
                    
                    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                        WWWFile.TYPE.Bytes, String.Empty, fileAddress);
                    var tmp = i;
                    TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                    {
                        if (boolRes)
                        {
                            cardSkillViewParam.skillIconTexture = texture;
                        }
                        
                        localeAddress = SBDataSheet.Instance.ProfileResource[cardInfo.SkillBlockIcon].Address;
                        fileAddress = AssetPathController.PATH_FOLDER_ASSETS + localeAddress;
                        downloadPath = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, fileAddress);
                        TextureController.GetTexture(downloadPath, false, (_boolRes, _texture) =>
                        {
                            if (_boolRes)
                            {
                                cardSkillViewParam.skillBlockTexture = _texture;
                            }

                            int skillBlockFlinkResourceCode = SBDataSheet.Instance
                                .CardGrade[targetSkillSet.GradeType]
                                .SkillRange;
                            localeAddress = SBDataSheet.Instance.CardExtraResource[skillBlockFlinkResourceCode].Address;
                            fileAddress = AssetPathController.PATH_FOLDER_ASSETS + localeAddress;
                            downloadPath = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, fileAddress);
                            
                            TextureController.GetTexture(downloadPath, false, (__boolRes, __texture) =>
                            {
                                if (__boolRes)
                                {
                                    cardSkillViewParam.skillBlockBeforeRemoveEffectTexture = __texture;
                                }
                                this.CardViews[tmp].Refresh(cardSkillViewParam);
                            });
                        });
                    });
                }
            }
        }
    }

    private bool isWorkCardSkill = false;       //이미 카드 스킬 발동중인가?
    private void OnClickCard(IngameCardSmallView.Params cardParam)
    {
        if(this.isWorkCardSkill) return;        //카드 스킬 연속 클릭 방지

        this.canShowGaugeEffect = false;        //스킬게이지 이펙트를 비활성화 시킨다.
        this.isWorkCardSkill = true;
        stageController.lockInput = true;
        this.stage.skillFever = 0;
        cardParam.skillIcon.material = this.materialGrey;     //사용한 스킬 아이콘은 회색 처리
        
        //Note. 인게임 카드 스킬 발동 연출용 CardView 따로 만들 예정
        cardParam.cardViewBaseParam.backgroundPath = null;
        cardParam.cardViewBaseParam.borderPath = null;
        cardParam.cardViewBaseParam.decorationPath = null;
        cardParam.cardViewBaseParam.LBPath = null;
        cardParam.cardViewBaseParam.LTPath = null;
        cardParam.cardViewBaseParam.RBPath = null;
        cardParam.cardViewBaseParam.RTPath = null;

        this.CardViews[cardParam.index]
            .transform
            .GetComponent<Animator>()
            .Play("Default");
        
        CommonProcessController.PlayVoice(AudioController.VoiceBundle.UseSkill);

        this.animCardView.Refresh(cardParam.cardViewBaseParam);
        this.SkillActiveAnim(() =>
        {
            if (cardParam.cardSkillCode.HasValue)
            {
                this.cardSkillController
                    .OnClickCardSkill(
                        cardParam.cardSkillCode.Value, 
                        cardParam.cardSkillSet,
                        cardParam.cardTransform,
                        cardParam.skillTailPrefab,
                        cardParam.blockGlowPrefab,
                        cardParam.skillBlockTexture,
                        cardParam.skillBlockBeforeRemoveEffectTexture
                    );
                stageController.lockInput = false;
                this.isWorkCardSkill = false;
                this.canShowGaugeEffect = true;
            }
        });
    }

    private bool isPopupAppeared = false;
    private void CheckResultModalNeedCondition()
    {
        if(this.isPopupAppeared) return;
        
        //클리어 했는가?
        if (this.stage.IsCleared && stageController.isIdling)
        {
            if (isTestStageMode)
            {
                this.OnTestStageResult();
                return;
            }
            
            this.isPopupAppeared = true;
            stageController.lockInput = true;
            this.OpenStageClearPopup();
            return;
        }
        
        //턴 수가 남았는가?
        if (this.stage.remainTurn <= 0 && !this.stage.IsCleared && stageController.isIdling)
        {
            if (isTestStageMode)
            {
                this.OnTestStageResult();
                return;
            }
            
            this.isPopupAppeared = true;
            stageController.lockInput = true;
            this.OpenGameOverPopup();
            return;
        }
    }

    private IEnumerator ShowDashboard()
    {
        // yield return new WaitForSeconds(0.5f);
        const float duration = 0.5f;
        float tick = 0f;
        while (tick <= duration) {
            UPPER.transform.localPosition = new Vector3(0, EasingFunction.EaseOutCubic(this.upperStart + 500, this.upperStart, tick/duration), 0);
            LOWER.transform.localPosition = new Vector3(0, EasingFunction.EaseOutCubic(this.lowerStart - 500, this.lowerStart, tick/duration), 0);
            tick += Time.deltaTime;
            yield return null;
        }
        UPPER.transform.localPosition = new Vector3(0, this.upperStart, 0);
        LOWER.transform.localPosition = new Vector3(0, this.lowerStart, 0);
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
        if (isTestStageMode)
        {
            this.OnTestStageResult();
            return;
        }
        
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        GameScene.Instance.GoodsView.gameObject.SetActive(true);
        GameScene.Instance.GoodsView.OnPopupAppearMode();
        
        //인게임 블록 터치 lock
        stageController.lockInput = true;
        
        ArrayList textures = new ArrayList();
        for (int i = 0; i < this.stage.clears.Count; i++)
        {
            Texture2D texture = 
                Resources.Load("Blocks/MissionIcon/" + this.GetClearIconName(this.stage.clears[i].type)) as Texture2D;
            textures.Add(texture);
        }
        
        //도전모드 무한모드에서는 이어하기 팝업이 등장하지 않음
        if (selectedStageDto.mode != StageMode.NORMAL)
        {
            //최종 실패 팝업 띄움
            this.OpenFinalFailedPopup();
            return;
        }
        
        //노말모드인 경우
        bool isFinalFailed = this.stage.retryCount > 2;
        
        //턴수 부족 연출을 먼저 보여주고...
        MoveCountZeroEffectView.Params p = new MoveCountZeroEffectView.Params();
        if (playerStorage.Locale == "ko") { p.ImageIndex = 0; }
        else { p.ImageIndex = 1; }
        
        this.moveCountZeroEffectView.Play(p, () =>
        {
            //이어하기 가능한 상황
            if (!isFinalFailed)
            {
                OpenContinueAskPopup(textures);
            }
            //이어하기 횟수 초과
            else
            {
                //최종 실패 팝업 띄움
                this.OpenFinalFailedPopup();
            }
        });
    }
    
    private void OnTestStageResult()
    {
        ResultSuccessPopup.Params p = new ResultSuccessPopup.Params();
        p.isLockBackButton = true;
        p.Code = 26;

        isLocked = true;
                
        GameScene.Instance.GoodsView.OffPopupAppearMode();

        List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

        int loadingImageIndex = UnityEngine.Random.Range(1, SBDataSheet.Instance.LoadingImageInfo.Values.Count);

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
                SceneController.OpenScene(SceneController.Scene.Lobby);
                        
                GameScene.Instance.UnLockBackButton();
                Input.multiTouchEnabled = true;
            });
        });
    }
    
    public void RequestGoldConsumeProtocol(int stagePurchaseInfoCode, int priceValue, ArrayList textures)
    {
        LoadingIndicator.Show();
        
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            
        //이어하기에 따른 골드 소모 처리
        int buyNo = (int)GameStorage.Instance.GetStorage<PlayerStorage>()
            .GetStagePurchaseCounting(stagePurchaseInfoCode).total + 1;
        Debug.Log("GameStage.BuyChance buyNo : " + buyNo);
        
        StageChanceDto stageChanceDto =
            new StageChanceDto(
                stagePurchaseInfoCode, 
                buyNo, 
                (Int32)playerStorage.Gold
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
                                
                                playerStorage.ConsumeGoods(PaymentItem.Gold, priceValue);
                                isPopupAppeared = false;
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
                                    SceneController.OpenScene(SceneController.Scene.Lobby);
                                    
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
                
                    playerStorage.ConsumeGoods(PaymentItem.Gold, priceValue);
                    Debug.Log("After Consume Gold : " + playerStorage.Gold);
                    
                    isPopupAppeared = false;
                }

                //Tapjoy Custom Event.
                switch(stagePurchaseInfoCode)
                {
                    case 1:
                        CommonProcessController.TrackEvent("StagePlay", "cnt_stage", CommonProcessController.GetModeString(selectedStageDto.mode), selectedStageDto.level.ToString(), "Continue_1", 1);
                        CommonProcessController.TrackEvent("Economy", "use_gold", "cnt_stage", "Continue_1", priceValue);
                        break;

                    case 2:
                        CommonProcessController.TrackEvent("StagePlay", "cnt_stage", CommonProcessController.GetModeString(selectedStageDto.mode), selectedStageDto.level.ToString(), "Continue_2", 1);
                        CommonProcessController.TrackEvent("Economy", "use_gold", "cnt_stage", "Continue_2", priceValue);
                        break;

                    case 3:
                        CommonProcessController.TrackEvent("StagePlay", "cnt_stage", CommonProcessController.GetModeString(selectedStageDto.mode), selectedStageDto.level.ToString(), "Continue_3", 1);
                        CommonProcessController.TrackEvent("Economy", "use_gold", "cnt_stage", "Continue_3", priceValue);
                        break;
                }

             

            }
            //골드 소모 처리 실패
            else
            {
                //재화 부족 에러
                if ((ResponseCode)responseDto.code == ResponseCode.GameCurrencyNotEnough)
                {
                    LoadingIndicator.Hide();
                    GameScene.Instance.GoodsView.OnPopupAppearMode();
                    ViewController.OpenBuyGoldPopup(() =>
                    {
                        this.OpenContinueAskPopup(textures);
                    });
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

    private void OpenContinueAskPopup(ArrayList textures)
    {
        ContinueAskPopup.Params csParams = new ContinueAskPopup.Params();
        csParams.isLockBackButton = true;
        csParams.missionIcons = textures.ToArray(typeof(Texture2D)) as Texture2D[];

        var recommendData = GameStorage.StoreStorage.GetRecommendProductData(RecommendInPopupType.InGame_Continue_1);

        csParams.revokeText = LocaleController.GetSystemLocale(26);

        //첫 이어하기
        if (this.stage.retryCount == 0)
        {
            csParams.Code = 27;
            csParams.buttonLocaleCode = 12020;
            csParams.imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[csParams.Code].GetSystemResourceByDesImage());
        }
        //두번째 이어하기
        else if (this.stage.retryCount == 1)
        {
            csParams.Code = 28;
            csParams.buttonLocaleCode = 12020;
            csParams.imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[csParams.Code].GetSystemResourceByDesImage());

            recommendData = GameStorage.StoreStorage.GetRecommendProductData(RecommendInPopupType.InGame_Continue_2);
        }
        //세번째 이어하기
        else if (this.stage.retryCount == 2)
        {
            csParams.Code = 29;
            csParams.buttonLocaleCode = 12020;
            csParams.imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[csParams.Code].GetSystemResourceByDesImage());

            recommendData = GameStorage.StoreStorage.GetRecommendProductData(RecommendInPopupType.InGame_Continue_3);
        }

        if (recommendData != null)
        {
            csParams.recommendStoreData = recommendData;
            csParams.packageParam = ViewController.GetPackageParam(recommendData);
        }
        else
        {
            csParams.packageParam = null;
        }

        csParams.currentRetryCount = this.stage.retryCount;

        Popup.Load("Ingame/ContinueAskPopup", csParams, (popup, result) =>
        {
            //이어하기 진행
            if (result.isOnOk)
            {
                GameScene.Instance.GoodsView.OffPopupAppearMode();
                
                int stagePurchaseInfoCode = 1;
                if (this.stage.retryCount == 0) stagePurchaseInfoCode = 1;
                else if (this.stage.retryCount == 1) stagePurchaseInfoCode = 2;
                else if (this.stage.retryCount == 2) stagePurchaseInfoCode = 3;
                else stagePurchaseInfoCode = 1;

                
                int targetPrice = SBDataSheet.Instance.StagePurchaseInfo[stagePurchaseInfoCode].PriceValue;
                this.RequestGoldConsumeProtocol(stagePurchaseInfoCode, targetPrice, textures);
                
                this.isPopupAppeared = true;

                stageController.lockInput = false;
            }
            //이어하기 거부
            else
            {
                //최종 실패 팝업 띄움
                this.OpenFinalFailedPopup();
            }
        });
    }

    private void OpenFinalFailedPopup()
    {
        GameScene.Instance.GoodsView.gameObject.SetActive(true);
        GameScene.Instance.GoodsView.OnPopupAppearMode();
        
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

        var recommendData = GameStorage.StoreStorage.GetRecommendProductData(RecommendInPopupType.InGame_Fail);

        if (recommendData != null)
        {
            p.recommendStoreData = recommendData;
            p.packageParam = ViewController.GetPackageParam(recommendData);
        }
        else
        {
            p.packageParam = null;
        }

        CommonProcessController.PlayVoice(AudioController.VoiceBundle.StageFail);


        // Tapjoy Custom Event.
        CommonProcessController.TrackEvent("StagePlay", "fail_stage", CommonProcessController.GetModeString(selectedStageDto.mode), selectedStageDto.level.ToString(), 1);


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
                
                GameScene.Instance.GoodsView.OffPopupAppearMode();

                List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();
                int loadingImageIndex = UnityEngine.Random.Range(1, SBDataSheet.Instance.LoadingImageInfo.Values.Count);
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
                        isPopupAppeared = false;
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
                
                GameScene.Instance.GoodsView.OffPopupAppearMode();

                List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                int loadingImageIndex = UnityEngine.Random.Range(1, SBDataSheet.Instance.LoadingImageInfo.Values.Count);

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
                        SceneController.OpenScene(SceneController.Scene.Lobby);
                        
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
        
        stageController.lockInput = true;
        
        BroadcastTunnel<string, int>
            .Notify("com.snowballs.SWHJ.AddActiveItem", (int)PaymentItem.Heart);
        
        GameScene.Instance.GoodsView.gameObject.SetActive(true);
        GameScene.Instance.GoodsView.OnPopupAppearMode();
        
        CommonProcessController.PlayButtonSound();

        ConfirmWithIconPopup.Params p = new ConfirmWithIconPopup.Params();
        p.Code = 24;
        p.contextLocaleCode = 12009;
        p.yesBtnLocaleCode = 12010;

        int systemResourceCode = SBDataSheet.Instance.PopupInfo[p.Code].DesImage;
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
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
                GameScene.Instance.GoodsView.OffPopupAppearMode();
            
                //그래도 나가기를 원한다면...
                if (res.isOnOk)
                {
                    this.OpenFinalFailedPopup();
                }
                else
                {
                    GameScene.Instance.sceneCam.enabled = false;
                }
            });
        });
    }

    public void OnClickBGM()
    {
        CommonProcessController.PlayButtonSound();

        if (AudioController.IsSoundBGM)
        {
            GameScene.Instance.StopBGM();
        }
        else
        {
            GameScene.Instance.PlayBGM();
        }

        this.RefreshBGMButton();
    }

    public void OnClickSoundEffect()
    {
        CommonProcessController.PlayButtonSound();

        if (AudioController.IsSoundEffect)
        {
            GameScene.Instance.StopSoundEffect();
        }
        else
        {
            GameScene.Instance.OnSoundEffect();
        }

        this.RefreshSoundEffectButton();
    }

    private void InitDashboard()
    {
        // 클리어 조건의 아이콘과 위치를 잡아준다.
        if (1 == this.stage.clears.Count) {
            this.missionIcons[0].sprite = Resources.Load("Blocks/MissionIcon/" + this.GetClearIconName(this.stage.clears[0].type), typeof(Sprite)) as Sprite;
            this.missionIcons[1].gameObject.SetActive(false);
            this.clears[1].enabled = false;
            this.missionIcons[2].gameObject.SetActive(false);
            this.clears[2].enabled = false;
        } else if (2 == this.stage.clears.Count) {
            this.missionIcons[0].sprite = Resources.Load("Blocks/MissionIcon/" + this.GetClearIconName(this.stage.clears[0].type), typeof(Sprite)) as Sprite;
            this.missionIcons[1].sprite = Resources.Load("Blocks/MissionIcon/" + this.GetClearIconName(this.stage.clears[1].type), typeof(Sprite)) as Sprite;
            this.missionIcons[2].gameObject.SetActive(false);
            this.clears[2].enabled = false;
        } else
        {
            string iconPath = this.GetClearIconName(this.stage.clears[0].type);
            string iconPath2 = this.GetClearIconName(this.stage.clears[1].type);
            string iconPath3 = this.GetClearIconName(this.stage.clears[2].type);

            if (!string.IsNullOrEmpty(iconPath))
            {
                this.missionIcons[0].sprite = Resources.Load(
                    "Blocks/MissionIcon/" + this.GetClearIconName(this.stage.clears[0].type), 
                    typeof(Sprite)) as Sprite;
            }
            else this.missionIcons[0].gameObject.SetActive(false);

            if (!string.IsNullOrEmpty(iconPath2))
            {
                this.missionIcons[1].sprite = Resources.Load(
                    "Blocks/MissionIcon/" + this.GetClearIconName(this.stage.clears[1].type), 
                    typeof(Sprite)) as Sprite;
            }
            else this.missionIcons[1].gameObject.SetActive(false);

            if (!string.IsNullOrEmpty(iconPath3))
            {
                this.missionIcons[2].sprite = Resources.Load(
                    "Blocks/MissionIcon/" + this.GetClearIconName(this.stage.clears[2].type),
                    typeof(Sprite)) as Sprite;
            }
            else this.missionIcons[2].gameObject.SetActive(false);
        }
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

    private void UpdateDashboard(StageController controller)
    {
        // 남은 턴을 화면에 넣어주고
        int remainTurn = this.stage.remainTurn;
        int turn10 = remainTurn / 10;
        int turn1 = remainTurn % 10;
        Image sr10 = this.turns[0].GetComponent<Image>();
        sr10.sprite = this.numbers[turn10];
        Image sr1 = this.turns[1].GetComponent<Image>();
        sr1.sprite = this.numbers[turn1];
        for (int i = 0; i<this.stage.clears.Count; i++)
            this.clears[i].text = this.stage.clears[i].remain.ToString();
    }

    private void OpenStageClearPopup()
    {
        InGameController.isLocked = true;
        
        StartCoroutine(WaitSec(1.0f, () =>
        {
            CommonProcessController.PlayVoice(AudioController.VoiceBundle.StageClear);

            ResultSuccessPopup.Params p = new ResultSuccessPopup.Params();
            p.isLockBackButton = true;
            p.Code = 26;

            var data = SBDataSheet.Instance.PopupInfo[p.Code].GetPopUpLocale();

            p.yesBtnLocaleCode = data[0].DesLocale;

            bool canClick = true;
            Popup.Load("Ingame/ResultSuccessPopup", p, (popup, result) =>
            {
                if(!canClick) return;
                canClick = false;
                
                GameScene.Instance.GoodsView.gameObject.SetActive(false);
                
                this.SubmitResult((isSuccess) =>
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

                    int loadingImageIndex = UnityEngine.Random.Range(1, SBDataSheet.Instance.LoadingImageInfo.Values.Count);

                    var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);

                    pathList.Add(imagePath);

                    TextureController.PreloadTexture(pathList, (result) =>
                    {
                        //로비로 이동
                        IngameDesPopup.Params p = new IngameDesPopup.Params();
                        p.interval = 2f;
                        p.stageLevel = selectedStageDto.level;
                        p.imagePath = imagePath;
                        p.isLockBackButton = true;

                        Popup.Load("Loading/IngameLoadingPopup", p, (popup, result) =>
                        {
                            SceneController.OpenScene(SceneController.Scene.Lobby, () => { });
                            
                            GameScene.Instance.UnLockBackButton();
                            Input.multiTouchEnabled = true;
                        });
                    });
                }, StageState.COMPLETE);
            });
        }));

        IEnumerator WaitSec(float interval, Action cb)
        {
            yield return new WaitForSeconds(interval);
            cb?.Invoke();
        }
    }

    //서버에 게임 결과를 전송한다.
    public void SubmitResult(Action<bool> callback, StageState resultKind)
    {
        if (selectedStageNo.HasValue)
        {
            var totalReport = this.stage.counting.GetReports();
            StageActionDto[] timelines = new StageActionDto[totalReport.Count];

            int index = 0;
            foreach (BufferLog report in totalReport)
            {
                StageBlockDto[] generateBlocks = new StageBlockDto[report.generateBlocks.Count];
                int innerIndex1 = 0;
                foreach (KeyValuePair<BlockType, StageBlockDto> keyValuePair in report.generateBlocks)
                {
                    generateBlocks[innerIndex1] = new StageBlockDto(
                        keyValuePair.Value.kind, 
                        keyValuePair.Value.count
                    );
                    innerIndex1++;
                }

                StageBlockDto[] removeBlocks = new StageBlockDto[report.removeBlocks.Count];
                int innerIndex2 = 0;
                foreach (KeyValuePair<BlockType, StageBlockDto> keyValuePair in report.removeBlocks)
                {
                    removeBlocks[innerIndex2] = new StageBlockDto(
                        keyValuePair.Value.kind, 
                        keyValuePair.Value.count
                    );
                    innerIndex2++;
                }

                timelines[index] = new StageActionDto(
                    kind: report.kind,
                    move: report.move,
                    start: report.start,
                    end: report.end,
                    skillGage: report.skillGage,
                    generateBlocks: generateBlocks,
                    removeBlocks: removeBlocks
                );

                index++;
            }
            
            StageResultDto stageResultDto = new StageResultDto(
                selectedStageNo.Value, 
                resultKind, 
                this.stage.turn,
                0,
                this.stage.retryCount,
                new StageBlockDto[0],
                (Int64)this.PlayTime * 1000     //ms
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
                                        IngameEventStackStorage eventStackStorage =
                                            GameStorage.Instance.GetStorage<IngameEventStackStorage>();
                                        eventStackStorage.AddEvent(
                                            new IngameEventStackStorage.StageClearEventInfo(
                                                selectedStageDto.level, 
                                                selectedStageDto.mode)
                                        );

                                        //마지막 스테이지를 클리어한 경우
                                        if (selectedStageDto.level == responseDto.data.stage.level)
                                        {
                                            ///신규 모드에 대한 Stage기록이 newStage로 전달된다.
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
                                                new IngameEventStackStorage.OpenNewStageModeEventInfo(StageMode.CHALLENGE)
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
                                        IngameEventStackStorage eventStackStorage =
                                            GameStorage.Instance.GetStorage<IngameEventStackStorage>();
                                        eventStackStorage.AddEvent(
                                            new IngameEventStackStorage.StageClearEventInfo(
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
                                                new IngameEventStackStorage.OpenNewStageModeEventInfo(StageMode.INFINITE)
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
                                        if(Array.Exists(responseDto.data.item.acquiredItems, x => x.code == 1))
                                        {

                                            for(int i = 0; i < responseDto.data.item.acquiredItems.Length; i++ )
                                            {
                                                if(responseDto.data.item.acquiredItems[i].code == 1)
                                                {
                                                    GameStorage.PlayerStorage.StageClearGoldCount += (int)responseDto.data.item.acquiredItems[i].count;
                                                }
                                            }

                                            CommonProcessController.TrackEvent("Economy", "earn_gold", "stage_clear", value: GameStorage.PlayerStorage.StageClearGoldCount);
                                        }
                                    }
                                    
                                    IngameEventStackStorage ingameEventStackStorage =
                                        GameStorage.Instance.GetStorage<IngameEventStackStorage>();

                                    IngameEventStackStorage.PassStateChangeEventInfo newPassInfo =
                                        new IngameEventStackStorage.PassStateChangeEventInfo(responseDto.data.pass);
                                    ingameEventStackStorage.AddEvent(newPassInfo);
                                    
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

    private void SetSkillBar(float ratio)
    {
        ratio = Mathf.Min(1.0f, ratio);
        Image gaugeImage = SkillBar.GetComponent<Image>();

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

    //스킬 발동 애니메이션 재생
    public void SkillActiveAnim(Action onComplete)
    {
        this.skillActiveAnim.gameObject.SetActive(true);
        this.skillActiveAnim.Play("Open");
        this.skillAnimEventController.AddEndEventCallback(() =>
        {
            onComplete?.Invoke();
            this.skillActiveAnim.gameObject.SetActive(false);
        });
    }
}
