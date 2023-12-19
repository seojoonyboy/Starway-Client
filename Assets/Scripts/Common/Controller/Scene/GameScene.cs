using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Video;

using Snowballs.Client.Controller;
using Snowballs.Client.Controller.Tutorial;
using Snowballs.Client.View;
using Snowballs.Client.Model;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Type;

using Snowballs.Network;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;

using Kino;
using Snowballs.Client.Controller.Etc;
using Snowballs.Network.API;
using UnityEngine.SceneManagement;
using Snowballs.Client.Etc;

namespace Snowballs.Client.Scene
{
    public partial class GameScene : Scene
    {
        [SerializeField] private NetworkManager networkManager;

        [SerializeField] private GameSceneResolutionController resolutionController;
        [SerializeField] private PopupRootResolutionController popupResolutionController;
        [SerializeField] private MaskController maskController;
        [SerializeField] private FirebaseManager firebaseManager;
        [SerializeField] private TutorialManager _tutorialManager;
        
        public TutorialManager TutorialManager => this._tutorialManager;

        [SerializeField] private VideoPlayer _videoPlayer;
        public VideoPlayer VideoPlayer => this._videoPlayer;

        [SerializeField] private VideoPlayer rhythmBackgroundVideoPlayer;
        public VideoPlayer RhythmBackgroundVideoPlayer => this.rhythmBackgroundVideoPlayer;

        [SerializeField] private VideoPlayer[] rhythmBoardVideoPlayers;
        public VideoPlayer[] RhythmBoardVideoPlayers => this.rhythmBoardVideoPlayers;


        [SerializeField] private IconResource _iconResource;
        public IconResource IconResource => this._iconResource;
        public NetworkManager NetworkManager => this.networkManager;
        public MaskController MaskController => this.maskController;
        public GoodsView GoodsView => this.goodsView;

        public static GameScene Instance = null;

        [SerializeField] private GameObject bgCanvasObj;

        [SerializeField] private GoodsView goodsView;
        [SerializeField] private MenuView menuView;

        [SerializeField] private AudioController audioController;
        public AudioController AudioController => this.audioController;

        [SerializeField] private HeartAutoCharger _heartAutoCharger;
        public HeartAutoCharger HeartAutoCharger => this._heartAutoCharger;

        [SerializeField] private CloverAutoCharger _cloverAutoCharger;
        public CloverAutoCharger CloverAutoCharger => this._cloverAutoCharger;

        [SerializeField] private RhythmTicketAutoCharger _rhythmTicketAutoCharger;
        public RhythmTicketAutoCharger RhythmTicketAutoCharger => this._rhythmTicketAutoCharger;

        public GameSceneResolutionController ResolutionController => this.resolutionController;
        public Camera sceneCam;

        [Header("재화 아이콘 이미지")]
        [SerializeField] private Sprite goldIcon;
        [SerializeField] private Sprite heartIcon;
        [SerializeField] private Sprite diamondIcon;
        [SerializeField] private Sprite cloverIcon;

        [SerializeField] private GameObject black;

        [SerializeField] private SystemController systemController;

        public bool isEffect;

        [Header("숨기기 기능")]        
        [SerializeField] private Animator menu;
        [SerializeField] private Animator goods;
        bool isEnable = true;

        #region tweenRd
        // tweenRd
        [SerializeField] private float loadingTime; // 로딩창이 뜨는 총 시간
        public float _loadingTime
        {
            get
            {
                return this.loadingTime;
            }
        }
        [SerializeField] private TimeSpan intervalTime;
        public TimeSpan _intervalTime
        {
            get
            {
                return this.intervalTime;
            }
        }
        #endregion
        // 로비에 사용할 배경 텍스쳐.
        private Texture lobbyTexture;
        public Texture LobbyTexture
        {
            get
            {
                return this.lobbyTexture;
            }
        }
        //=> this.lobbyTexture;

        public SceneController.Scene sceneGet;
       
        [SerializeField] private GameObject webViewTop;
        
        public GameObject WebViewTop
        {
            get { return this.webViewTop; }
        }

        [Header("카메라 설정")]
        [SerializeField] private AnalogGlitch analogGlitch;
        [SerializeField] private DigitalGlitch digitalGlitch;
        [SerializeField] private Animation glitchAnim;

        [SerializeField] private AnimationClip showGlitchAnim;
        [SerializeField] private AnimationClip hideGlitchAnim;

        [Header("Post-process 설정")]
        [SerializeField] private PostProcessVolume postProcessVolume;
        [SerializeField] private LimitlessGlitch6 limitlessGlitch6;
        [SerializeField] private LimitlessGlitch7 limitlessGlitch7;
        [SerializeField] private LimitlessGlitch8 limitlessGlitch8;

        [Header("파티클 이펙트 프리팹")]
        [SerializeField] private GameObject heartStartPointEffect;  //하트 시작점 이펙트
        [SerializeField] private GameObject heartTailEffect;        //하트 꼬리 이펙트
        public GameObject _heartTailEffect => this.heartTailEffect;
        [SerializeField] private GameObject heartEndPointEffect;    //하트 도달시 이펙트
        [SerializeField] private GameObject passKeyEffectPrefab;    //패스의 획득 이펙트

        [SerializeField] private GameObject touchEffect;
        
        [SerializeField] private GoodsEffects goodsEffects;
        public GoodsEffects GoodsEffects => this.goodsEffects;
        
        [SerializeField] private GameObject goldHitEffect;
        public GameObject _goldHitEffect => this.goldHitEffect;

        [SerializeField] private GameObject heartHitEffect;
        public GameObject _heartHitEffect => this.heartHitEffect;

        [SerializeField] private GameObject diaHitEffect;
        public GameObject _diaHitEffect => this.diaHitEffect;

        [SerializeField] private GameObject goodsTailEffect;
        public GameObject _goodsTailEffect => this.goodsTailEffect;

        [SerializeField] private GameObject starTailEffect;
        public GameObject _starTailEffect => this.starTailEffect;

        [SerializeField] private GameObject point;
        public GameObject _point => this.point;

        public static int dummyDiaCount = 0;

        [SerializeField] private GameObject newMark;
        public GameObject NewMark => this.newMark;



        public List<GameObject> testPopupList;
        public int popupCount = 0;
        void Start()
        {
            Instance = this;
            DontDestroyOnLoad(this);

            this.menuView.BindEvent(MenuView.EVENT.ArtBook, this.OnArtBookBtnClicked);
            this.menuView.BindEvent(MenuView.EVENT.MyCard, this.OnMyCardBtnClicked);
            this.menuView.BindEvent(MenuView.EVENT.SelectLobby, this.OnLobbyBtnClicked);            
            this.menuView.BindEvent(MenuView.EVENT.SelectCard, this.OnSelectCardBtnClicked);
            this.menuView.BindEvent(MenuView.EVENT.Shop, this.OnShopBtnClicked);
            this.menuView.BindEvent(MenuView.EVENT.RhythmLobby, this.OnRhythmLobbyBtnClicked);
            this.menuView.BindEvent(MenuView.EVENT.PuzzleLobby, this.OnPuzzleLobbyBtnClicked);

            this.goodsView.BindEvent(GoodsView.EVENT.Heart, this.OnHeartBtnClicked);
            this.goodsView.BindEvent(GoodsView.EVENT.Clover, this.OnCloverBtnClicked);
            this.goodsView.BindEvent(GoodsView.EVENT.RhythmTicket, this.OnRhythmTicketBtnClicked);
            this.goodsView.BindEvent(GoodsView.EVENT.Gold, this.OnGoldBtnClicked);
            this.goodsView.BindEvent(GoodsView.EVENT.Diamond, this.OnDiamondBtnClicked);
            this.goodsView.BindEvent(GoodsView.EVENT.Mail, this.OnMailBoxBtnClicked);

            this.goodsView.gameObject.SetActive(false);
            this.menuView.gameObject.SetActive(false);
            
            resolutionController.Open(() => { });
            
            popupResolutionController.Open((success) => { });

            BroadcastTunnel<string, int>.Add(
                "com.snowballs.SWHJ.SelectCard.pageChanged",
                this.OnSelectCardPageChanged);

            BroadcastTunnel<string, int>.Add(
                "com.snowballs.SWHJ.ConsumeItem", 
                this.RefreshGoodsView);
            
            Snowballs.Network.SBHttp.AddInvokeListener(InvokeKind.MAILBOX, this.RefreshMailBox);
            Snowballs.Network.SBHttp.AddInvokeListener(InvokeKind.SUBSCRIPTION, this.RefreshSubscript);

            this.firebaseManager.Open();
            
#if UNITY_EDITOR
            this.systemController.OnOpenDebugErrorPopup();
#else
            if (Debug.isDebugBuild)
            {
                this.systemController.OnOpenDebugErrorPopup();
            }
#endif

            Snowballs.Network.SBHttp.AddInvokeListener(InvokeKind.UNCONFIRMED, this.AccumulateUnConfirmedInvokes);
            Snowballs.Network.SBHttp.AddInvokeListener(InvokeKind.DAILY_EVENT, this.AccumulateUnreceivedDailyReward);
            Snowballs.Network.SBHttp.AddInvokeListener(InvokeKind.PASS, this.AccumulateUnreceivedPassReward);

            Snowballs.Network.SBHttp.AddInvokeListener(InvokeKind.MISSION, this.RefreshMissionData);
            Snowballs.Network.SBHttp.AddInvokeListener(InvokeKind.POPUP_STORE, this.RefreshPopupStoreData);
        }
        
        public static List<InvokeDto> unreceivedStageReward;
        public static List<InvokeDto> unreceivedDailyBonusReward;
        public static List<InvokeDto> unreceivedPassReward;
        public static List<InvokeDto> unreceivedADReward;
        public static List<InvokeDto> unreceivedCardGachaReward;

        public static List<InvokeDto> unreceivedEtcReward; // 그 외 모든것들.

        private void AccumulateUnConfirmedInvokes(InvokeDto invokeDto)
        {
            bool isEtc = true;

            #region StageReward
            if (unreceivedStageReward == null)
                unreceivedStageReward = new List<InvokeDto>();
            
            if (invokeDto.resource == "StageRewardInfo")
            {
                bool isAlreadyExist = unreceivedStageReward
                    .ToList()
                    .Exists(x => x.value == invokeDto.value);
                
                if (!isAlreadyExist)
                {
                    SBDebug.Log("[INVOKE] AccumulateStageUnreceivedReward : " + invokeDto.value);
                    unreceivedStageReward.Add(invokeDto);
                }

                isEtc = false;
            }
            #endregion


            #region ADReward
            if (unreceivedADReward == null)
                unreceivedADReward = new List<InvokeDto>();

            if (invokeDto.resource == "Advertisement")
            {
                bool isAlreadyExist = unreceivedADReward
                    .ToList()
                    .Exists(x => x.value == invokeDto.value);

                if (!isAlreadyExist)
                {
                    SBDebug.Log("[INVOKE] AccumulateUnreceivedADReward : " + invokeDto.value);
                    unreceivedADReward.Add(invokeDto);
                }

                isEtc = false;
            }
            #endregion


            #region PassReward
            if (unreceivedPassReward == null)
                unreceivedPassReward = new List<InvokeDto>();
            
            if (invokeDto.resource == "PassInfo")
            {
                bool isAlreadyExist = unreceivedPassReward
                    .ToList()
                    .Exists(x => x.value == invokeDto.value);

                if (!isAlreadyExist)
                {
                    SBDebug.Log("[INVOKE] AccumulateUnreceivedADReward : " + invokeDto.value);
                    unreceivedPassReward.Add(invokeDto);
                }

                isEtc = false;
            }
            #endregion


            #region DailyBonusReward
            if (unreceivedDailyBonusReward == null)
                unreceivedDailyBonusReward = new List<InvokeDto>();

            if (invokeDto.resource == "DailyBonusInfo")
            {
                bool isAlreadyExist = unreceivedDailyBonusReward
                    .ToList()
                    .Exists(x => x.value == invokeDto.value);

                if (!isAlreadyExist)
                {
                    SBDebug.Log("[INVOKE] AccumulateUnreceivedDailyReward : " + invokeDto.value);
                    unreceivedDailyBonusReward.Add(invokeDto);
                }

                isEtc = false;
            }
            #endregion


            #region CardGachaReward
            if (unreceivedCardGachaReward == null)
                unreceivedCardGachaReward = new List<InvokeDto>();

            if (invokeDto.resource == "CardGachaSon")
            {
                bool isAlreadyExist = unreceivedCardGachaReward
                    .ToList()
                    .Exists(x => x.value == invokeDto.value);

                if (!isAlreadyExist)
                {
                    SBDebug.Log("[INVOKE] AccumulateCardGachaUnreceivedReward : " + invokeDto.value);
                    unreceivedCardGachaReward.Add(invokeDto);
                }

                isEtc = false;
            }
            #endregion


            #region EtcReward
            // 사용가능 한 부분이지만 QA가 필요한 부분이라 일단 주석.
            /*if (unreceivedEtcReward == null)
                unreceivedEtcReward = new List<InvokeDto>();

            if (isEtc)
            {
                bool isAlreadyExist = unreceivedEtcReward
                    .ToList()
                    .Exists(x => x.resource == invokeDto.resource &&  x.value == invokeDto.value);

                if (!isAlreadyExist)
                {
                    SBDebug.Log("[INVOKE] AccumulateEtcUnreceivedReward : " + invokeDto.value);
                    unreceivedEtcReward.Add(invokeDto);
                }

            }*/
            #endregion

        }

        private void AccumulateUnreceivedDailyReward(InvokeDto invokeDto)
        {
            if (unreceivedDailyBonusReward == null)
                unreceivedDailyBonusReward = new List<InvokeDto>();

            if (invokeDto.resource == "DailyBonusInfo")
            {
                bool isAlreadyExist = unreceivedDailyBonusReward
                    .ToList()
                    .Exists(x => x.value == invokeDto.value);
                
                if (!isAlreadyExist)
                {
                    SBDebug.Log("[INVOKE] AccumulateUnreceivedDailyReward : " + invokeDto.value);
                    unreceivedDailyBonusReward.Add(invokeDto);
                }
            }
        }

        private void AccumulateUnreceivedPassReward(InvokeDto invokeDto)
        {
            if (unreceivedPassReward == null)
                unreceivedPassReward = new List<InvokeDto>();

            if (invokeDto.resource == "PassInfo")
            {
                bool isAlreadyExist = unreceivedPassReward
                    .ToList()
                    .Exists(x => x.value == invokeDto.value);
                
                if (!isAlreadyExist)
                {
                    SBDebug.Log("[INVOKE] AccumulateUnreceivedPassReward : " + invokeDto.value);
                    unreceivedPassReward.Add(invokeDto);
                }
            }
        }

        private bool isLockBackButton = false;

        public void LockBackButton()
        {
            isLockBackButton = true;
        }

        public void UnLockBackButton()
        {
            isLockBackButton = false;
        }

        private void ShowScreenTouchEffect()
        {
            Vector3 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            position.z = 0;
            touchEffect.SetActive(false);
            touchEffect.transform.position = position;
            touchEffect.SetActive(true);
        }
       
        public void RefreshPopupResolutionController(bool isPortrait)
        {
            this.popupResolutionController.ChangeMatchDependOnOrientation(isPortrait);
        }

        private void Update()
        {
            if(Input.GetMouseButtonDown(0))
            {
                ShowScreenTouchEffect();
            }
           
            if (Input.GetKeyDown(KeyCode.F1))
            {
                Debug.Log(string.Format("<color=cyan>{0}</color>", SBTime.Instance.ServerTime));
            }

            if (Input.GetKeyDown(KeyCode.F2))
            {
                /*GameStorage.PlayerStorage.Subscription.isMembership = true;
                GameStorage.PlayerStorage.Subscription.expiredAt = "2022-11-01T00:00:00";

                int heartItemProductionCode = (int)PaymentItem.Heart;
                int timeChargeInfoCode = SBDataSheet.Instance.UsableItemInfo[heartItemProductionCode].TimeChargeInfo;

                GameStorage.PlayerStorage.HeartDto.chargeReferenceTime = SBTime.Instance.UTCServerTime.ToString("o");
                GameScene.Instance.HeartAutoCharger.CheckCondition();*/


                ViewController.OpenConfirmPopup("안내", "동해물과 동해물과 동해물과 동해물과", (isOk) =>
                {

                });
            }
            

            if (Input.GetKeyDown(KeyCode.F12))
            {
                this.OnRestart();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isWebViewOpen)
                    return;

                if (isLockBackButton)
                    return;

                if (PopupRoot.Instance != null)
                {
                    if (PopupRoot.Instance.IsPopupExist())
                    {
                        PopupRoot.Instance.LastPopup.OnBack();
                    }
                    else
                    {
                        if (SceneController.SceneInstance != null)
                        {
                            SceneController.SceneInstance.Back();
                        }
                    }
                }
            }
            
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.F5))
            {
                //하트 소모 테스트
                this.goodsEffects.GoodsAnimate(
                    1,
                    TailEffectType.Heart,
                    2,
                    GoodsView.Instance.NormalButtonPos.transform,
                    GoodsView.Instance.HeartIconPos,
                    () => { }
                );
            }
            
            if (Input.GetKeyDown(KeyCode.F6))
            {
                this.goodsEffects.GoodsAnimate(
                    5,
                    TailEffectType.FreeDiamond,
                    2,
                    GoodsView.Instance.NormalButtonPos.transform,
                    GoodsView.Instance.FreeDiamondIconPos,
                    () => { }
                );
            }

            if (Input.GetKeyDown(KeyCode.F7))
            {
                GameStorage.PlayerStorage.StageClearGoldCount += 500;

                if (!PopupRoot.Instance.IsPopupExist())
                {
                    this.goodsEffects.GoodsAnimate(
                        10,
                        TailEffectType.Gold,
                        2,
                        GoodsView.GoldStartPos,
                        GoodsView.GoldIconPos,
                        () => { }
                    );
                }
            }

            if (Input.GetKeyDown(KeyCode.F8))
            {
                this.goodsEffects.GoodsAnimate(
                    10,
                    TailEffectType.PassKey,
                    3,
                    GoodsView.GoldStartPos,
                    GoodsView.FreeDiamondIconPos,
                    () => { }
                );
            }
            
            if (Input.GetKeyDown(KeyCode.F9))
            {
                this.goodsEffects.GoodsAnimate(
                    10,
                    TailEffectType.Clover,
                    3,
                    GoodsView.CloverIconPos,
                    GoodsView.FreeDiamondIconPos,
                    () => { }
                );
            }
#endif
        }

        private List<WWWFile.DownloadPath> backgroundPaths;
        public IEnumerator DownloadTitleImage()
        {
            List<WWWFile.DownloadPath> needToDownloadList = new List<WWWFile.DownloadPath>();
            this.backgroundPaths = new List<WWWFile.DownloadPath>();
            
            foreach (string imageUrl in SBConfigs.Instance.BgImages)
            {
                string[] versionString = imageUrl.Split("?v=");

                string fileUrl = (versionString.Length > 1) ? versionString[0] : imageUrl;

                string filePath = AssetPathController.PATH_FOLDER_TITLE_IMAGE + Path.GetFileName(fileUrl);

                WWWFile.DownloadPath path = new WWWFile.DownloadPath(
                    WWWFile.TYPE.Bytes, 
                    imageUrl, 
                    filePath
                );
#if !BUILTIN_RESOURCE

                int version = (versionString.Length > 1) ? Convert.ToInt32(versionString[1]) : 1;

                string prefsString = "background_" + Path.GetFileName(fileUrl);

                SBDebug.Log("prefsString Get : " + prefsString + " : " + PlayerPrefs.GetInt(prefsString));

                int installVersion = PlayerPrefs.GetInt(prefsString, 0);

                if (!File.Exists(filePath) || version > installVersion)
                {
                    needToDownloadList.Add(path);
                }
#endif
                this.backgroundPaths.Add(path);
            }

#if !BUILTIN_RESOURCE
            foreach (string videoUrl in SBConfigs.Instance.BgVideos)
            {
                string filePath = AssetPathController.PATH_FOLDER_TITLE_IMAGE + Path.GetFileName(videoUrl);
                WWWFile.DownloadPath path = new WWWFile.DownloadPath(
                    WWWFile.TYPE.Bytes, 
                    videoUrl, 
                    filePath
                );

                if (!File.Exists(filePath))
                {
                    needToDownloadList.Add(path);
                }
                this.backgroundPaths.Add(path);
            }
            
            CancellableSignal signal = new CancellableSignal();
            yield return AssetController.OnDownloadFiles(
                signal,
                needToDownloadList,
                null
            );
#endif

            this.UpdateBg();
            yield return null;
        }


        public void SetVoiceAudio()
        {
            this.audioController.SetVoiceAudio();
        }

        public Sprite GoldIcon()
        {
            return this.goldIcon;
        }

        public Sprite DiaIcon()
        {
            return this.diamondIcon;
        }

        public Sprite HeartIcon()
        {
            return this.heartIcon;
        }

        public Sprite CloverIcon()
        {
            return this.cloverIcon;
        }

        public void UpdateBg()
        {
            if (this.backgroundPaths.Count > 0)
            {
                int rndIndex = Random.Range(0, this.backgroundPaths.Count - 1);
                var selectPath = backgroundPaths[rndIndex];
                
                WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                    WWWFile.TYPE.Bytes, String.Empty, selectPath.GetFilePath());
                TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                {
                    resolutionController.SetBackground(texture);
                });
            }
        }

        public void LoadLobbyBackground(Action callback = null)
        {
            MagazineKind kind = GameStorage.PlayerStorage.GetDelegatePictureKind;
            int picture = GameStorage.PlayerStorage.GetDelegatePicture;         

            if (GameStorage.PlayerStorage.GetDelegatePicture != 0)
            {
                string imagePath = (kind == MagazineKind.STAGE) ? SBDataSheet.Instance.StageMagazinePicture[picture].GetMagazineResourceByLargeImage().KoKRAddress : SBDataSheet.Instance.SpecialMagazinePicture[picture].GetMagazineResourceByLargeImage().KoKRAddress;

                WWWFile.DownloadPath path = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + imagePath);

                TextureController.GetTexture(path, false, (isSuccess, texture) =>
                {
                    this.lobbyTexture = (Texture)texture;
                    if(callback != null)
                        callback();
                });

                isEffect = false;
            }
            else
            {
                switch (CommonProcessController.GetNameString())
                {
                    case CommonProcessController.KWONEUNBIINFO:
                    case CommonProcessController.IKONINFO: 
                        this.lobbyTexture = Resources.Load<Texture2D>("NewUI_StarWay/X.Background/LobbyDefault_bg");
                        break;
                    
                    default:
                        this.lobbyTexture = Resources.Load<Texture2D>("NewUI_StarWay/X.Background/LobbyDefault_bg");
                        break;
                }
                
                if (callback != null)
                    callback();
                isEffect = true;
            }
        }

        protected override void OnClose()
        {
            this.RemoveMainViewEvents();
            
            BroadcastTunnel<string, int>.Remove(
                "com.snowballs.SWHJ.SelectCard.pageChanged", 
                this.OnSelectCardPageChanged
            );

            BroadcastTunnel<string, int>.Remove(
                "com.snowballs.SWHJ.ConsumeItem", 
                this.RefreshGoodsView
            );

            Snowballs.Network.SBHttp.RemoveInvokeListener(InvokeKind.MAILBOX);
            Snowballs.Network.SBHttp.RemoveInvokeListener(InvokeKind.SUBSCRIPTION);
            Snowballs.Network.SBHttp.RemoveInvokeListener(InvokeKind.UNCONFIRMED);
            Snowballs.Network.SBHttp.RemoveInvokeListener(InvokeKind.DAILY_EVENT);
            Snowballs.Network.SBHttp.RemoveInvokeListener(InvokeKind.PASS);
            Snowballs.Network.SBHttp.RemoveInvokeListener(InvokeKind.MISSION);
            Snowballs.Network.SBHttp.RemoveInvokeListener(InvokeKind.POPUP_STORE);
        }

        public void ActiveGameSceneNewMarks()
        {
            foreach (RedDotMarker redDotMarker in this.menuView.redDotMarkers)
            {
                redDotMarker.enabled = true;
            }
        }

        public void OnRestart()
        {
            Debug.Log("<color=#00FF22>========= R E S T A R T =========</color>");
            StartCoroutine(OnReStart());
        }

        IEnumerator OnReStart()
        {
#if UNITY_EDITOR
            Wappen.Editor.GameViewUtils.ChangeGameViewPortrait();
#endif

            if (Screen.orientation != ScreenOrientation.Portrait)
            {
                Screen.autorotateToLandscapeLeft = false;
                Screen.autorotateToLandscapeRight = false;
                Screen.autorotateToPortrait = true;
                Screen.autorotateToPortraitUpsideDown = false;

                Screen.orientation = ScreenOrientation.Portrait;
                UnityEngine.Screen.orientation = ScreenOrientation.AutoRotation;
            }

            yield return new WaitForSeconds(0.5f);

            PopupRoot.Instance.CloseForcedAllPopup();
            this.OnClose();
            PurchaseController.Close();

            SBConfigs.Instance.ResetToken();

            GameScene.Instance = null;

            Destroy(this.gameObject);
            SceneManager.LoadScene("EntryScene", LoadSceneMode.Single);
        }

        public void SetMenuViewText()
        {
            this.menuView.SetText();
        }

        private void RemoveMainViewEvents()
        {
            this.menuView.RemoveEvent(MenuView.EVENT.ArtBook);
            this.menuView.RemoveEvent(MenuView.EVENT.MyCard);
            this.menuView.RemoveEvent(MenuView.EVENT.SelectLobby);
            this.menuView.RemoveEvent(MenuView.EVENT.RhythmLobby);
            this.menuView.RemoveEvent(MenuView.EVENT.PuzzleLobby);
            this.menuView.RemoveEvent(MenuView.EVENT.SelectCard);
            this.menuView.RemoveEvent(MenuView.EVENT.Shop);
        }

        public void RefreshMenuUI(bool isActive)
        {
          //  if (this.menuView.gameObject.activeInHierarchy != isActive)
        //    {
                this.menuView.gameObject.SetActive(isActive);
         //   }
        }

        public void OnArtBookBtnClicked(int evt, object go)
        {
            LoadingIndicator.Show();

            TextureController.ClearTextures();

            SceneController.OpenScene(SceneController.Scene.ArtBook, () =>
            {
                LoadingIndicator.Hide();
            });    
        }

        public void OnMyCardBtnClicked(int evt, object go)
        {
            LoadingIndicator.Show();

            TextureController.ClearTextures();
            
            MyCardScene.myCardForcedState = MyCardScene.ViewState.ClickMenu;

            SceneController.OpenScene(SceneController.Scene.MyCard, () =>
            {
                LoadingIndicator.Hide();
            });
        }
        public void OnLobbyBtnClicked(int evt, object go)
        {
            LoadingIndicator.Show();

            TextureController.ClearTextures();

            SceneController.OpenScene(SceneController.Scene.SelectLobby, () => {
            });
        }

        public void OnSelectCardBtnClicked(int evt, object go)
        {
            LoadingIndicator.Show();

            TextureController.ClearTextures();

            List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

            pathList.Add(GameStorage.StoreStorage.CardGachaDisplayList[0].ProductImagePath);
            TextureController.PreloadTexture(pathList, (result) =>
            {
                SceneController.OpenScene(SceneController.Scene.SelectCard, () =>
                {
                    LoadingIndicator.Hide();
                    
                });
            });

        }

        public void OnShopBtnClicked(int evt, object go)
        {
            LoadingIndicator.Show();

            TextureController.ClearTextures();

            SceneController.OpenScene(SceneController.Scene.Shop, () =>
            {
                LoadingIndicator.Hide();
                
            });
        }

        public void OnRhythmLobbyBtnClicked(int evt, object go)
        {
            LoadingIndicator.Show();

            TextureController.ClearTextures();

            SceneController.OpenScene(SceneController.Scene.RhythmLobby, () =>
            {
                LoadingIndicator.Hide();

            });
        }

        public void OnPuzzleLobbyBtnClicked(int evt, object go)
        {
            LoadingIndicator.Show();

            TextureController.ClearTextures();
            
            PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickPuzzle;

            SceneController.OpenScene(SceneController.Scene.PuzzleLobby, () =>
            {
                LoadingIndicator.Hide();

            });
        }

        public void OnHeartBtnClicked(int evt, object go)
        {
            if(GameStorage.PlayerStorage.Heart >= ((GameStorage.PlayerStorage.IsSubscription) ? SBDataSheet.Instance.SubscribeBuff[1].GetBuffByBuff().Value + SBDataSheet.Instance.TimeChargeItemInfo[1].ChargeMaxValue : SBDataSheet.Instance.TimeChargeItemInfo[1].ChargeMaxValue))
            {
                Toast.Active(LocaleController.GetSystemLocale(SBDataSheet.Instance.ToastMsgInfo[18].MsgLocale), 0.8f);
                return;
            }

            bool isGameScene = SceneController.currentSceneSceneId == SceneController.Scene.InGame;
            if (isGameScene)
            {
                ViewController.OpenBuyHeartPopup(() => { });
            }
            else
            {
                ViewController.OpenBuyHeartPopup(() => { }, true);
            }
        }

        public void OnCloverBtnClicked(int evt, object go)
        {
            if (GameStorage.PlayerStorage.Clover >= SBDataSheet.Instance.TimeChargeItemInfo[2].ChargeMaxValue)
            {
                Toast.Active(LocaleController.GetSystemLocale(SBDataSheet.Instance.ToastMsgInfo[19].MsgLocale), 0.8f);
                return;
            }

            if(PopupRoot.Instance.FindPopup("BuyCloverPopup"))
            {
                return;
            }

            bool isGameScene = SceneController.currentSceneSceneId == SceneController.Scene.InGame;
            if (isGameScene)
            {
                ViewController.OpenCloverBuyPopup((isOk) => { });
            }
            else
            {
                ViewController.OpenCloverBuyPopup((isOk) => { });
            }
        }


        public void OnRhythmTicketBtnClicked(int evt, object go)
        {
            // 임시로 주석
            if (GameStorage.PlayerStorage.RhythmTicket >= SBDataSheet.Instance.TimeChargeItemInfo[3].ChargeMaxValue)
            {
                // 토스트메시지 추가 요청 필요.
                Toast.Active(LocaleController.GetSystemLocale(SBDataSheet.Instance.ToastMsgInfo[20].MsgLocale), 0.8f);
                return;
            }

            if (PopupRoot.Instance.FindPopup("BuyRhythmTicketPopup"))
            {
                return;
            }

            bool isGameScene = SceneController.currentSceneSceneId == SceneController.Scene.InGame;
            if (isGameScene)
            {
                ViewController.OpenRhythmTicketBuyPopup((isOk) => { });
            }
            else
            {
                ViewController.OpenRhythmTicketBuyPopup((isOk) => { });
            }
        }


        public void OnGoldBtnClicked(int evt, object go)
        {
            //if (SceneController.currentSceneSceneId == SceneController.Scene.Shop)
            //{
            //    //return;
            //    LoadingIndicator.Show();
            //    GameStorage.ShopPageType = ShopPageType.Resource;
            //    LoadingIndicator.Hide();
            //    return;
            //}

            LoadingIndicator.Show();
            GameStorage.ShopPageType = ShopPageType.Resource;
            SceneController.OpenScene(SceneController.Scene.Shop, () =>
            {
                LoadingIndicator.Hide();
                PopupRoot.Instance.CloseForcedAllPopup();       //상점으로 이동시 모든 팝업을 제거한다.
            });
        }

        public void OnDiamondBtnClicked(int evt, object go)
        {
            // if(SceneController.currentSceneSceneId == SceneController.Scene.Shop)
            // {
            //     return;
            // }

            LoadingIndicator.Show();
            GameStorage.ShopPageType = ShopPageType.Resource;
            SceneController.OpenScene(SceneController.Scene.Shop, () =>
            {
                LoadingIndicator.Hide();
                PopupRoot.Instance.CloseForcedAllPopup();       //상점으로 이동시 모든 팝업을 제거한다.
            });
        }
        private void OnMailBoxBtnClicked(int arg1, object arg2)
        {
            if(SceneController.currentSceneSceneId == SceneController.Scene.Shop)
            {
                return;
            }
            
            LoadingIndicator.Show();

            GamePost.GetList((response =>
            {
                LoadingIndicator.Hide();
                if (response.code == (int)ResponseCode.OK)
                {
                    MailBoxPopup.Params p = new MailBoxPopup.Params();
                    p.Code = 1;
                    p.adRewardHeaderLocaleCode = 10001;
                    p.adRewardDescLocaleCode = 10002;
                    p.viewBtnLocaleCode = 10003;
                    p.receiveBtnLocaleCode = 10004;
                    p.moveBtnLocaleCode = 10005;
                    p.footerDescLocaleCode = 10006;
                    p.posts = response.data.posts;
                    Popup.Load("MailBox/MailBoxPopup", p, (popup, result) => 
                    {
                        GameScene.Instance.NewMarkMailBox();
                    });
                }
                else
                {
                    //response error
                }
            }));
        }
        

        private void OnSelectCardPageChanged(int pageIndex) { }
    }
    
#if UNITY_EDITOR
    [UnityEditor.CustomEditor(typeof(GameScene))]
    public class GameSceneExtend : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            this.DeleteAllPlayerPrefsBtn();
        }
        
        private void DeleteAllPlayerPrefsBtn()
        {
            GUILayout.BeginHorizontal();
            //NOTE : 계정정보 삭제
            GUILayout.Label("Delete All Player Prefs");
            using (new BackGroundColorScope(Color.green))
            {
                if (GUILayout.Button("Delete", GUILayout.Width(100)))
                {
                    PlayerPrefs.DeleteAll();
                    Directory.Delete(AssetPathController.PATH_FOLDER_DOCUMENT.ToString(), true);
                    UnityEditor.EditorUtility.DisplayDialog("Succeed", "Delete all Player Information succeed.", "OK");
                }
            }
            GUILayout.EndHorizontal();
        }
    }
    
    public class BackGroundColorScope : GUI.Scope
    {
        private Color color;
        public BackGroundColorScope(Color color)
        {
            this.color = GUI.backgroundColor;
            GUI.backgroundColor = color;
        }

        protected override void CloseScope()
        {
            GUI.backgroundColor = color;
        }
    }
#endif

    /// <summary>
    /// 재화 관련 제어
    /// </summary>
    public partial class GameScene : Scene
    {
        private Coroutine goldAutoCharge;
        
        public int? GoldMaxValue
        {
            get
            {
                try
                {
                    int usableItemInfoCode = (int)PaymentItem.Gold;
                    return SBDataSheet.Instance.UsableItemInfo[usableItemInfoCode].MaxValue;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }
        
        public int? FreeDiaMaxValue
        {
            get
            {
                try
                {
                    int usableItemInfoCode = (int)PaymentItem.FreeDiamond;
                    return SBDataSheet.Instance.UsableItemInfo[usableItemInfoCode].MaxValue;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }
        
        public int? MileageMaxValue
        {
            get
            {
                try
                {
                    int usableItemInfoCode = (int)PaymentItem.Mileage;
                    return SBDataSheet.Instance.UsableItemInfo[usableItemInfoCode].MaxValue;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }
        
        public int? NormalTicketMaxValue
        {
            get
            {
                try
                {
                    int usableItemInfoCode = (int)PaymentItem.NormalTicket;
                    return SBDataSheet.Instance.UsableItemInfo[usableItemInfoCode].MaxValue;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }
        
        public int? EventTicketMaxValue
        {
            get
            {
                try
                {
                    int usableItemInfoCode = (int)PaymentItem.EventTicket;
                    return SBDataSheet.Instance.UsableItemInfo[usableItemInfoCode].MaxValue;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }
        
        public int? DecoTicketMaxValue
        {
            get
            {
                try
                {
                    int usableItemInfoCode = (int)PaymentItem.DecoTicket;
                    return SBDataSheet.Instance.UsableItemInfo[usableItemInfoCode].MaxValue;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }

        public void ShowGlitch()
        {
            /* glitchAnim.clip = showGlitchAnim;
             glitchAnim.Rewind();
             glitchAnim.Play();
            */

            /*if(limitlessGlitch6 == null)
             postProcessVolume.profile.TryGetSettings(out limitlessGlitch6);

             limitlessGlitch6.active = true;
             limitlessGlitch6.amount.value = 16f;
             t = 0;
             limitlessGlitch6.interval.value = Limitless.Enums.IntervalMode.Infinite;
             CoroutineTaskManager.AddTask(ChangeGlitchValue());*/

            if(limitlessGlitch7 == null)
                postProcessVolume.profile.TryGetSettings(out limitlessGlitch7);

            limitlessGlitch7.active = true;     
            t = 0;
            CoroutineTaskManager.AddTask(ChangeGlitch7Value());
        }

        //    private float speed = 25f;
        private float speed = 50f;
        private float t;

       /* IEnumerator ChangeGlitchValue()
        {
            yield return new WaitForSeconds(1.0f);

            do
            {

                t += Time.deltaTime * speed;

                if( t > 16f)
                {
                    limitlessGlitch6.amount.value = 0f;
                }    
                else
                    limitlessGlitch6.amount.value =16f - t;

                yield return null;
            }
            while (t <= 16f);

            limitlessGlitch6.active = false;
            yield return null;
        }*/

        IEnumerator ChangeGlitch7Value()
        {
            yield return new WaitForSeconds(0.25f);

            limitlessGlitch7.active = false;
            yield return null;
        }

        public void HideGlitch()
        {
       
          
        }

        private TimeChargeItemInfo timeChargeItemInfo;

        public void RefreshGoodsView()
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

            if (playerStorage == null)
                return;

            var playerGold = (int)playerStorage.Gold;
            var playerDia = (int)playerStorage.Diamond;
            var playerHeart = (int)playerStorage.Heart;
            var playerMileage = (int)playerStorage.Mileage;
            var playerNormalTicket = (int)playerStorage.NormalTicket;
            var playerEventTicket = (int)playerStorage.EventTicket;
            var playerDecoTicket = (int)playerStorage.DecoTicket;
            Debug.Log(string.Format(
                "<color=green>Gold : {0}, Dia : {1}, Heart : {2}</color>", playerGold, playerDia, playerHeart)
            );
            
            this.goodsView.RefreshDiamondCount(playerDia, this.FreeDiaMaxValue);

            this.goodsView.RefreshGoldCount(playerGold, this.GoldMaxValue);

            this.goodsView.RefreshMileageCount(playerMileage, this.MileageMaxValue);
            this.goodsView.RefreshNormalTicketCount(playerNormalTicket, this.NormalTicketMaxValue);
            this.goodsView.RefreshEventTicketCount(playerEventTicket, this.EventTicketMaxValue);
            this.goodsView.RefreshDecoTicketCount(playerDecoTicket, this.DecoTicketMaxValue);
        }

        public void RefreshGoodsView(int itemType)
        {
            this.RefreshGoodsView();
        }

        public void RefreshGameUI(SceneController.Scene scene)
        {
            this.menuView.SceneChangeRefresh(scene);
            if(scene == SceneController.Scene.PuzzleLobby || scene == SceneController.Scene.RhythmLobby || scene == SceneController.Scene.SelectLobby)
            {
                sceneGet = scene;
            }

            this.menuView.InitLobbyMenuButtonConfig();
        }
       
        public void RefreshAudio(SceneController.Scene scene)
        {
            this.audioController.SceneChangePlay(scene);
        }

        public void StopBGM()
        {
            this.audioController.StopBGM();
        }

        public void PlayBGM()
        {
            this.audioController.PlayBGM();
        }
        public void StopSoundEffect()
        {
            this.audioController.StopSoundEffect();
        }

        public void SetSoundEffectAvailable()
        {
            this.audioController.SetSoundEffectAvailable();
        }

        public void PlayTutorialVoiceSound(int artistVoiceBundleCode)
        {
            this.audioController.PlayTutorialVoice(artistVoiceBundleCode);
        }
        
        public void PlayTitleVoiceSound(AudioController.LogoVoiceType logoVoiceType, float volume = 1.0f){
            this.audioController.PlayTitleLogoVoice(logoVoiceType, volume);
        }

        public void PlaySoundEffect(string sheetName, int id, Action onFinished, float volume = 1.0f)
        {
            this.audioController.PlaySoundEffect(sheetName, id, onFinished, volume);
        }

        public void PlaySoundEffect(string sheetName, int id, float volume = 1.0f)
        {
            this.audioController.PlaySoundEffect(sheetName, id, null, volume);
        }

        public void PlaySoundEffect(string sheetName, int id, float delay, float volume = 1.0f)
        {
            this.audioController.PlaySoundEffectWithDelay(
                sheetName, 
                id, 
                null, 
                delay,
                false, 
                volume
            );
        }

        public void PlaySoundEffectAtZeroIndex(string sheetName, int id, float volume = 1.0f)
        {
            this.audioController.PlaySoundEffect(sheetName, id, null, volume, true);
        }

        public void PlayOneShotSoundEffect(string sheetName, int id, int index = 0, float volume = 1.0f)
        {
            this.audioController.PlayOneShotSoundEffect(sheetName, id, null, index , volume);
        }

        public void FadeInOutBGM(float duration, float startVolume, float minVolume)
        {
            this.audioController.FadeInOutBGM(duration, startVolume, minVolume);
        }

        public void ResetSoundEffect()
        {
            this.audioController.ResetSoundEffect();
        }

        public void MuteSoundEffect(string sheetName, int id)
        {
#if !UNITY_EDITOR && UNITY_ANDROID
            this.audioController.MuteSoundEffectOboeAudio(sheetName, id);
#else
            this.audioController.MuteSoundEffect(sheetName, id);
#endif
        }

        public void MuteSoundEffectNoneNull(string sheetName, int id)
        {
#if !UNITY_EDITOR && UNITY_ANDROID
            this.audioController.MuteSoundEffectOboeAudio(sheetName, id);
#else
            this.audioController.MuteSoundEffectNoneNull(sheetName, id);
#endif
        }


        public void PlayVoice(AudioController.VoiceBundle voice, bool isPlayBgm = true)
        {
            if (GameStorage.PlayerStorage.EquipedProfile == 0)
                return;

            var artistCode = SBDataSheet.Instance.ProfileSon[GameStorage.PlayerStorage.EquipedProfile].ArtistCode;

            this.audioController.PlayVoice(voice, artistCode, isPlayBgm);
        }

        public void AllStopCourutine()
        {
            this.audioController.AllStopCourutine();
        }

        public void SetBGMVolume(float value)
        {
            this.audioController.SetBGMVolume(value);
        }


        public void ShowBlack()
        {
            this.black.SetActive(true);
        }

        public void HideBlack()
        {
            this.black.SetActive(false);
        }

        public void NewMarkMailBox(int age = 0)
        {
            if (GameStorage.MailBoxStorage.UnreadMailBoxCount > 0 && GameStorage.MailBoxStorage.UnreadMailBoxCount > GameStorage.MailBoxStorage.LastMailBoxCount)
            {
                newMark.gameObject.SetActive(true);
            }
            else
            {
                //if (GameStorage.ADStorage.IsEnable(type.ADType.Message))
                //{

                //}
                //else
                //{
                //    newMark.gameObject.SetActive(false);
                //}

                var now = SBTime.Instance.ServerTime;

                if (GameStorage.MailBoxStorage.MessageADViewDate.Year != now.Year && GameStorage.MailBoxStorage.MessageADViewDate.Month != now.Month && GameStorage.MailBoxStorage.MessageADViewDate.Day != now.Day)
                {
                    newMark.gameObject.SetActive(true);
                }
                else
                {
                    newMark.gameObject.SetActive(false);
                }
            }
        }

        private void RefreshMailBox(InvokeDto invokeDto)
        {
            GameStorage.MailBoxStorage.UnreadMailBoxCount = invokeDto.value;
            SBDebug.Log("@@@@@@@ invokeDto.value = " + invokeDto.value);
        }

        private void RefreshSubscript(InvokeDto invokeDto)
        {
            var networkManager = GameScene.Instance.NetworkManager;
            networkManager.GetSubscription((response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    GameStorage.PlayerStorage.SetSubscriptionData(response.data);
                }
            });
        }

        private void RefreshPopupStoreData(InvokeDto invokeDto)
        {
            // 데이터가 있으면..
            if (!string.IsNullOrEmpty(invokeDto.resource))
            {
                if (GameStorage.PopupStoreStorage == null)
                    return;

                if(invokeDto.value == 0)
                {
                    return;
                }

                SBDebug.Log(string.Format(
                    "<color=red>PopupStore 발생! invokeDto.resource : {0}</color>", 
                    invokeDto.resource)
                );

                int.TryParse(invokeDto.resource, out var popupStoreCode);
                int exposurePos = SBDataSheet.Instance.PopUpStore[popupStoreCode].ExposurePos;
                int popUpStoreTypeCnt = SBDataSheet.Instance.PopUpStore[popupStoreCode].PopUpStoreTypeCnt;

                //서버에서 1000나눠서 Value값을 보내주기 때문에 다시 1000을 곱함
                ulong invokeValue = (ulong)invokeDto.value * 1000;     //ecma262 format
                DateTime serverTime = SBTime.Instance.ecma262ToServerTime(invokeValue);
                EventStackStorage.OpenPopupStoreEventInfo openPopupStoreEventInfo = 
                    new EventStackStorage.OpenPopupStoreEventInfo(popupStoreCode, serverTime, exposurePos, popUpStoreTypeCnt);

                var currentAvailablePopupStore = GameStorage.PopupStoreStorage
                    .GetAvailablePopupStore();

                if (currentAvailablePopupStore != null)
                {
                    bool isExist = currentAvailablePopupStore.Exists(x => x.Code == popupStoreCode);
                    if (!isExist)
                    {
                        GameStorage.EventStackStorage.AddEvent(openPopupStoreEventInfo);
                        GameStorage.PopupStoreStorage.AddAvailablePopupStore(invokeDto);
                        
                        //exposurePos 값에 따라서 즉시 띄워야 하는 경우 BroadcastTunnel을 통해서 글로벌 이벤트를 받아 띄운다.
                        BroadcastTunnel<string, EventStackStorage.OpenPopupStoreEventInfo>
                            .Notify("Snowballs.Client.NewPopupStoreOpen", openPopupStoreEventInfo);

                        if (exposurePos == 2)
                        {
                            SBDebug.Log("<color=red>퍼즐 로비 관련 팝업 상점 발생!!</color>");
                            SBDebug.Log("<color=red>PuzzleLobby popupStoreCode : " + popupStoreCode + "</color>");
                            _AddVisiblePopupStoreInPuzzleLobby(invokeDto);
                        }
                        else if (exposurePos == 3)
                        {
                            SBDebug.Log("<color=red>리듬 로비 관련 팝업 상점 발생!!</color>");
                            SBDebug.Log("<color=red>RhythmLobby popupStoreCode : " + popupStoreCode + "</color>");
                            _AddVisiblePopupStoreInRhythmLobby(invokeDto);
                        }
                    }
                }
            }

            void _AddVisiblePopupStoreInPuzzleLobby(InvokeDto invokeDto)
            {
                string resourceStr = invokeDto.resource;
                Int32.TryParse(resourceStr, out var popupStoreCode);
            
                //서버에서 1000나눠서 Value값을 보내주기 때문에 다시 1000을 곱함
                ulong invokeValue = (ulong)invokeDto.value * 1000;     //ecma262 format
                DateTime serverTime = SBTime.Instance.ecma262ToServerTime(invokeValue);
                
                PopUpStore popUpStore = SBDataSheet.Instance.PopUpStore[popupStoreCode];
                PopupStoreStorage.PopupStoreData popupStoreData = new PopupStoreStorage.PopupStoreData(popUpStore, serverTime);
                
                GameStorage.PopupStoreStorage
                    .AddVisiblePopupStoreInPuzzleLobby(popupStoreData);
            }

            void _AddVisiblePopupStoreInRhythmLobby(InvokeDto invokeDto)
            {
                string resourceStr = invokeDto.resource;
                Int32.TryParse(resourceStr, out var popupStoreCode);
            
                //서버에서 1000나눠서 Value값을 보내주기 때문에 다시 1000을 곱함
                ulong invokeValue = (ulong)invokeDto.value * 1000;     //ecma262 format
                DateTime serverTime = SBTime.Instance.ecma262ToServerTime(invokeValue);
                
                PopUpStore popUpStore = SBDataSheet.Instance.PopUpStore[popupStoreCode];
                PopupStoreStorage.PopupStoreData popupStoreData = new PopupStoreStorage.PopupStoreData(popUpStore, serverTime);
                
                GameStorage.PopupStoreStorage
                    .AddVisiblePopupStoreInRhythmLobby(popupStoreData);
            }
        }

        private void RefreshMissionData(InvokeDto invokeDto)
        {
            // 데이터가 있으면..
            if (!string.IsNullOrEmpty(invokeDto.resource))
            {
                if (GameStorage.MissionStorage == null)
                    return;

                GameStorage.MissionStorage.UpdateMissionCount(Int32.Parse(invokeDto.resource), invokeDto.value);
            }
        }
        //    UniWebView webView;

        bool isWebViewOpen = false;
        public void OpenWebView(string url, Action closeCallback = null)
        {
#if UNITY_EDITOR
            Application.OpenURL(url);
            return;
#endif

            var webViewGameObject = new GameObject("UniWebView");
#if UNITY_ANDROID
            //UniWebView.SetWebContentsDebuggingEnabled(true);
#endif
            UniWebView webView = webViewGameObject.AddComponent<UniWebView>();
#if UNITY_IOS
			var userAgent = System.Text.RegularExpressions.Regex.Replace(webView.GetUserAgent(), "(Mobile\\/[A-Za-z0-9]+)$", "Version/14.1.2 $1 Safari/604.1");
			webView.SetUserAgent(userAgent);
#endif
            webView.SetShowToolbar(true, false, true, true);
            webView.SetShowToolbarNavigationButtons(true);

            webView.Load(url);
#if UNITY_ANDROID
            //Note. 화면의 96% [높이 기준] WebView Frame 설정, 상단 영역은 화면의 4% 차지
            webView.Frame = new Rect(0, Screen.height * 0.04f, Screen.width, Screen.height * 0.96f);
#elif UNITY_IOS
            webView.Frame = new Rect(0, 0, Screen.width, Screen.height);
#endif

            LoadingIndicator.Show();
            isWebViewOpen = true;

            GoodsView.ForcedActive(false);

            webView.Show(true, UniWebViewTransitionEdge.Bottom, 0.35f, () =>
            {
#if UNITY_ANDROID
                WebViewTop.gameObject.SetActive(true);
#endif 
                LoadingIndicator.Hide();
            });

            webView.OnMessageReceived += (view, message) =>
            {
                SBDebug.Log("WebView SJW OnMessageReceived: " + message);
            };

            action = () =>
            {
                if (webView != null)
                {
                    isWebViewOpen = false;
                    GoodsView.ForcedActive(true);
#if UNITY_ANDROID
                    WebViewTop.gameObject.SetActive(false);
#endif
                    if (closeCallback != null)
                        closeCallback();
                    Destroy(webView);
                    webView = null;
                }
            };

            webView.OnShouldClose += (view) =>
            {
                action();
                action = null;
                return true;
            };
        }

        Action action;

        public void AddWebViewCloseListener(Action action)
        {
            this.action = action;
        }
        
        public void OnClickWebViewClose()
        {
            action();
            action = null;
        }

        public void OnClickEnable()
        {            
            //menu.SetActive(isEnable);
            //goods.SetActive(isEnable);
            if(isEnable)
            {
                OnMenu(() => { });
                OnGoods(() => { });
            }
            else
            {
                OffMenu(() => { });
                OffGoods(() => { });
            }
            isEnable = !isEnable;
        }

        public void OnMenu(Action callback)
        {
            this.menu.Play("MenuOn", -1, 0);
            StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

            IEnumerator DoAnim(Action onAnimFinished)
            {
                yield return new WaitForSeconds(0.5f);
                onAnimFinished?.Invoke();
            }
        }
        public void OffMenu(Action callback)
        {
            this.menu.Play("MenuOff", -1, 0.5f);
            StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

            IEnumerator DoAnim(Action onAnimFinished)
            {
                yield return new WaitForSeconds(0.5f);
                onAnimFinished?.Invoke();
            }
        }

        public void OnGoods(Action callback)
        {
            this.goods.Play("GoodsOn", -1, 0);
            StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

            IEnumerator DoAnim(Action onAnimFinished)
            {
                yield return new WaitForSeconds(0.5f);
                onAnimFinished?.Invoke();
            }
        }
        public void OffGoods(Action callback)
        {
            this.goods.Play("GoodsOff", -1, 0.5f);
            StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

            IEnumerator DoAnim(Action onAnimFinished)
            {
                yield return new WaitForSeconds(0.5f);
                onAnimFinished?.Invoke();
            }
        }

        public void UpdateHomeButtonNewMark()
        {
            var homeButtonRedDotMarker = this.menuView.redDotMarkers[0];
            var selectLobbyButtonRedDotMarker = this.menuView.redDotMarkers[1];

            bool isRedDotExist = GameStorage.LobbyRedDotExist == 1;
            if (isRedDotExist)
            {
                homeButtonRedDotMarker.ActiveRedDotMarker();
                selectLobbyButtonRedDotMarker.ActiveRedDotMarker();
            }
            else
            {
                homeButtonRedDotMarker.DeactiveRedDotMarker();
                selectLobbyButtonRedDotMarker.DeactiveRedDotMarker();
            }
        }
    }
}
