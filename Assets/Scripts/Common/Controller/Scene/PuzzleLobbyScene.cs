using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using UnityEngine;
using UnityEngine.UI;

using Artistar.Puzzle.Core;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Foundation;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;

using Newtonsoft.Json.Linq;
using Snowballs.Client.Controller;
using TMPro;
using UnityEngine.UI.Extensions;
using EnhancedUI.EnhancedScroller;
using DG.Tweening;

namespace Snowballs.Client.Scene
{
    public class PuzzleLobbyScene : Scene
    {
        [SerializeField] private PuzzleLobbyResolutionController resolutionController;

        [SerializeField] private RoundPortraitView portraitView;

        [SerializeField] private RawImage lobbyBackground;

        [SerializeField] private InfiniteBoxKeyEffect infiniteBoxKey;
        public InfiniteBoxKeyEffect InfiniteBoxKey => this.infiniteBoxKey;

        [SerializeField] private GameObject gameStart;

        [SerializeField] private GameObject box;

        [SerializeField] private PuzzleLobbyView lobbyView;

        public GameObject keyEnd => this.box;

        public static PuzzleLobbyScene instance = null;

        public static bool lobbySceneGoldEffect = false;

        private PlayerStorage.LoadNextPlayInfoResult _nextPlayInfo;

        [Header("인게임 진입 전 팝업 창")]
        [SerializeField] private GameObject BeforeStart;

        [SerializeField] private GameObject middle;
        [SerializeField] private GameObject adConfirmButton;
        [SerializeField] private GameObject blockPanel;
        [SerializeField] private TextMeshProUGUI missionHeaderText;
        [SerializeField] private TextMeshProUGUI subHeaderText;
        [SerializeField] private TextMeshProUGUI normalButtonText;
        [SerializeField] private TextMeshProUGUI plusButtonSubText;
        [SerializeField] private TextMeshProUGUI autoEquipText;
        [SerializeField] private TextMeshProUGUI levelHeaderText;
        [SerializeField] private TextMeshProUGUI stageModeOnText;
        [SerializeField] private TextMeshProUGUI stageModeOffText;
        [SerializeField] private TextMeshProUGUI hardHeaderText;
        [SerializeField] protected TextMeshProUGUI headerText;
        [SerializeField] private Image headerIcon;
        [SerializeField] private Image hardHeaderIcon;
        [SerializeField] private PuzzleCard[] cardSmallWithSkillViews;
        [SerializeField] private BoosterItemView[] boosterItemViews;
        [SerializeField] private RawImage[] missionIcons;
        [SerializeField] private GameObject infiniteBox;
        [SerializeField] private GameObject starBox;


        [Header("스코어모드")]
        [SerializeField] private HorizontalScrollSnap seasonInfoScroller;
        [SerializeField] private BeforeStartScroeModeStageScroller stageViewScroller;
        [SerializeField] private SeasonInfoScrollView seasonInfoScrollView;
        [SerializeField] private GameObject arrowObj;
        [SerializeField] private GameObject leftButton;
        [SerializeField] private GameObject rightButton;
        [SerializeField] private GameObject stageObj;
        [SerializeField] private GameObject footerObj;
        [SerializeField] private TextMeshProUGUI finishText;
        [SerializeField] private Button allClearRewardButton;
        [SerializeField] private GameObject allClearReceivedButton;
        [SerializeField] private TextMeshProUGUI rightTopHeaderText;
        [SerializeField] private TextMeshProUGUI footerMissionText;
        [SerializeField] private TextMeshProUGUI footerMissionButtonText;

        private int currentInfoDataIndex = 0;
        bool isFirstSeason = false;
        bool isTween = false;

        public Sprite[] rankImage;
        public Image rank_img;


        public enum STATE
        {
            None = 0,
            ResizingCanvas = 1, //runtime 캔버스 해상도 대응
            ResizingCanvasFinished = 2, //해상도 대응 완료
            UpdatePlayerInfo = 3, //플레이어 정보 업데이트
            CheckStageModeChangeEvent = 4,
            DateCheck = 5, //날짜가 바뀌었는지 확인
            UpdateStageButton = 6,
            AckCheck = 7, //미획득 보상 처리
            CheckTutorialVideo = 8, //튜토리얼 영상 체크
            Done = 9, //모든 처리 완료
        }

        void Awake()
        {
            instance = this;
            this.lobbyBackground.texture = Resources.Load<Texture2D>("NewUI_StarWay/06.LobbyUI/default_bg");

            SceneController.SetSceneInstance(this);

            this.StateChange(STATE.ResizingCanvas);
            Application.targetFrameRate = 60;
        }


        // Start is called before the first frame update
        void Start()
        {
            PuzzleLobbyView lobbyView = mainSceneView as PuzzleLobbyView;

            GameScene.Instance.GoodsView.gameObject.SetActive(true);
            this.BindMainViewEvents();
            
            //PuzzleLobby Tutorial 시작
            //GameScene.Instance.TutorialManager.PlayTutorial(12);
        }

        // Update is called once per frame
        void Update()
        {

        }




        private void BindMainViewEvents()
        {
            //this.mainSceneView.BindEvent(LobbyView.EVENT.IngameBtnClicked, this.OnIngameBtnClicked);
            //this.mainSceneView.BindEvent(LobbyView.EVENT.MailBoxBtnClicked, this.OnMailBoxBtnClicked);
            //this.mainSceneView.BindEvent(LobbyView.EVENT.PassBtnClicked, this.OnPassBtnClicked);
            //this.mainSceneView.BindEvent(LobbyView.EVENT.AttendanceBtnClicked, this.OnAttendanceBtnClicked);
            this.mainSceneView.BindEvent(LobbyView.EVENT.ProfileBtnClicked, this.OnProfileBtnClicked);
            this.mainSceneView.BindEvent(PuzzleLobbyView.EVENT.RankingBtnClicked, this.OnRankingBtnClicked);
            //this.mainSceneView.BindEvent(LobbyView.EVENT.PackageBtnClicked, this.OnPackageBtnClicked);
            //this.mainSceneView.BindEvent(LobbyView.EVENT.PassIconInit, this.OnPassIconInitialized);
            //this.mainSceneView.BindEvent(PuzzleLobbyView.EVENT.ScoreModeBtnClicked, this.OnScoreModeBtnClicked);
            this.mainSceneView.BindEvent(PuzzleLobbyView.EVENT.ScoreModeStartBtnClicked, this.OnScoreModeStartBtnClicked);
            //this.mainSceneView.BindEvent(LobbyView.EVENT.NormalMissionBtnClicked, this.OnNormalMissionBtnClicked);
            //this.mainSceneView.BindEvent(LobbyView.EVENT.EventMissionBtnClicked, this.OnEventMissionBtnClicked);
        }


        private void OnRankingBtnClicked(int arg1, object arg2)
        {

            if(lobbyView.isScoeMode)
            {
                //SeasonDetailRankingView.Param rankingViewParam = new SeasonDetailRankingView.Param();
                //rankingViewParam.scoreModeInfoCode = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
                //rankingViewParam.detailPopup = this;
                //rankingView.InitScroller(rankingViewParam);
                SeasonRankingPopup.Param p = new SeasonRankingPopup.Param();
                p.scoreModeInfoCode = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
                Popup.Load("Ranking/SeasonRankingPopup", p, (popup, result) => { });
            }
            else
            {
                LoadingIndicator.Show();
                GameRank.GetRank100((rankDto) =>
                {
                    LoadingIndicator.Hide();

                    if (rankDto != null && (ResponseCode)rankDto.code == ResponseCode.OK)
                    {
                        RankingPopup.Params p = new RankingPopup.Params();
                        p.Code = 71;
                        p.rankDto = rankDto.data;
                        Popup.Load("Ranking/RankingPopup", p, (popup, result) => { });
                    }
                });
            }            
            //랭킹
        }

        // ������ ���� �ʱ�ȭ
        private void ProfileInit()
        {
            GameStorage.Instance.OpenSubStorage(new ProfileStorage());
            GameStorage.Instance.OpenSubStorage(new ProfileSonStorage());
            GameStorage.Instance.OpenSubStorage(new IDCardInfoStorage());

            RoundPortraitView.Params portraitViewParams = new RoundPortraitView.Params();

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();

            int equipedProfile = playerStorage.EquipedProfile;

            PuzzleLobbyView lobbyView = this.mainSceneView as PuzzleLobbyView;
            portraitViewParams.onClickCallback = () => { lobbyView.OnProfileBtn(); };

            if (equipedProfile != 0)
            {
                var profileImagePath = profileStorage.GetProfileImagePath(equipedProfile);
                WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                    WWWFile.TYPE.Bytes, String.Empty, profileImagePath);
                TextureController.GetTexture(downloadPath, true, (boolRes, texture) =>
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

        }

        private void StateChange(STATE to)
        {
            this.SetState(to);
            PuzzleLobbyView lobbyView = (PuzzleLobbyView)this.mainSceneView;
            switch (to)
            {
                case STATE.ResizingCanvas:
                    //lobbyView.HideUI();

                    GameScene.Instance.LockBackButton();
                    resolutionController.Open((() => { this.StateChange(STATE.ResizingCanvasFinished); }));

                    if (Screen.height > 2700)
                    {
                        this.BeforeStart.GetComponent<RectTransform>().sizeDelta =
                            new Vector2(this.BeforeStart.GetComponent<RectTransform>().sizeDelta.x, -1000);
                    }

                    this.InitStartButton(lobbyView);
                    //일반 모드
                    BeforeStartDate();
                    //일반 모드
                    // 스코어 모드
                    SetSeasonData();
                    SetRewardButton(GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code);
                    InitLocales(GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code);
                    SetStageData(GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code);
                    //PlayTutorialVideo();
                    // 스코어 모드
                    lobbyView.OnPuzzleMode(false);
                    break;

                case STATE.ResizingCanvasFinished:
                    this.StateChange(STATE.UpdatePlayerInfo);
                    break;

                case STATE.UpdatePlayerInfo:
                    lobbyView.Refresh();
                    this.ProfileInit();
                    //this.SetSideMenus();

                    GameStorage.ScoreModeStorage.InitImageSetDataDict();
                    break;

                case STATE.CheckStageModeChangeEvent:
                    //this.PeekStageModeChangeEvents();
                    break;

                case STATE.DateCheck:
                    this.StateChange(STATE.UpdateStageButton);
                    break;

                case STATE.UpdateStageButton:
                    this.InitStartButton(lobbyView);

                    break;

                case STATE.AckCheck:
                    this.RequestUnreceivedRewards();
                    break;

                case STATE.CheckTutorialVideo:
                    //this.CheckTutorialVideo();
                    break;

                case STATE.Done:
                    LoadingIndicator.Hide();

                    if (!this.IsLocalPushAvailable())
                    {
                        GameScene.Instance.HeartAutoCharger.CancelAllNotifications();
                    }

                    //lobbyView.ShowUI();

                    if (SceneController.previousSceneId == SceneController.Scene.Login)
                    {
                        CommonProcessController.PlayVoice(AudioController.VoiceBundle.FirstLobby);
                    }

                    PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

                    GameScene.Instance.UnLockBackButton();


                    lobbySceneGoldEffect =
                        SceneController.previousSceneId == SceneController.Scene.InGame ? false : true;
                    //GoodsView ����
                    this.ResourceChanged();

                    GameScene.Instance.GoodsView.gameObject.SetActive(true);

                    if (GameStorage.PlayerStorage.StageClearHeartCount > 0)
                        StartCoroutine(ShowHeartIngameGainEffect());

                    if (GameStorage.PlayerStorage.StageClearGoldCount > 0)
                    {
                        StartCoroutine(ShowCoinEffect());
                    }

                    if (GameStorage.PlayerStorage.StageClearGoldCount > 0 && box.activeSelf)
                    {
                        StartCoroutine(InfiniteKey());
                    }


                    GameScene.Instance.HeartAutoCharger.CheckCondition();
                    GameScene.Instance.CloverAutoCharger.CheckCondition();

                    if (SceneController.previousSceneId == SceneController.Scene.InGame)
                    {
                        if (InGameController.isScoreModeSelected)
                        {
                            lobbyView.OnScoreModeBtn();
                        }
                    }

                    lobbySceneGoldEffect = true;
                    break;
            }
        }


        private bool IsLocalPushAvailable()
        {
            try
            {
                int pushOnOffConfigCode = 12;
                return SBDataSheet.Instance.GameConfig[pushOnOffConfigCode].booleanValue;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private void ResourceChanged(bool isReload = true)
        {
            GameScene.Instance.RefreshGoodsView();
        }


        IEnumerator InfiniteKey()
        {
            yield return new WaitForSeconds(1.0f);

            infiniteBoxKey.ShowEffect(
                gameStart.transform.position,
                box.transform.position);
        }

        //��Ʈ ȹ�� ����Ʈ
        IEnumerator ShowHeartIngameGainEffect()
        {
            yield return new WaitForSeconds(0.8f);
            while (true)
            {
                if (!PopupRoot.Instance.IsPopupExist())
                {
                    break;
                }

                yield return new WaitForSeconds(0.2f);
            }

            int amount = GameStorage.PlayerStorage.StageClearHeartCount;
            if (amount <= 0) yield break;

            string countString = string.Format("+{0}", amount);

            // GameScene.Instance.GoodsView.ShowGetHeart(countString);

            Transform from = GameScene.Instance.GoodsView.NormalButtonPos;
            Transform to = GameScene.Instance.GoodsView.HeartIconPos;

            SBDebug.Log("QQQ 01 PlayerStorage.Heart : " + GameStorage.PlayerStorage.Heart);
            GoodsEffects goodsEffects = GameScene.Instance.GoodsEffects;

            goodsEffects.GoodsAnimate(
                1,
                TailEffectType.Heart,
                2.0f,
                from,
                to,
                () => { GameStorage.PlayerStorage.StageClearHeartCount = 0; });
        }

        // ��� ȹ�� ����Ʈ
        IEnumerator ShowCoinEffect()
        {
            yield return new WaitForSeconds(1.0f);
            while (true)
            {
                if (!PopupRoot.Instance.IsPopupExist())
                {
                    break;
                }

                yield return new WaitForSeconds(0.2f);
            }

            string countString =
                string.Format("+{0}", GameStorage.PlayerStorage.StageClearGoldCount.ConvertCommaString());

            GameScene.Instance.GoodsView.ShowGetGold(countString);

            int count = GameStorage.PlayerStorage.StageClearGoldCount / 100;

            if (GameStorage.PlayerStorage.StageClearGoldCount < 1000 &&
                GameStorage.PlayerStorage.StageClearGoldCount > 0)
            {
                count = 5;
            }
            else if (GameStorage.PlayerStorage.StageClearGoldCount < 10000 &&
                     GameStorage.PlayerStorage.StageClearGoldCount > 1000)
            {
                count = 10;
            }

            GameScene.Instance.GoodsEffects.GoodsAnimate(
                count,
                TailEffectType.Gold,
                2.0f,
                GameScene.Instance.GoodsView.NormalButtonPos,
                GameScene.Instance.GoodsView.GoldIconPos,
                () => { GameStorage.PlayerStorage.StageClearGoldCount = 0; }
            );
            GameStorage.PlayerStorage.StageClearGoldCount = 0;
        }

        //일반 모드//
        public void OnClickNormalConfirmBtn()
        {
            CommonProcessController.PlayButtonSound();

            GoodsEffects goodsEffects = GameScene.Instance.GoodsEffects;
            Transform from = GameScene.Instance.GoodsView.HeartIconPos;
            Transform to = gameStart.transform;

            Transform fromto = middle.transform;

            Transform toAD = adConfirmButton.transform;

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            var targetStageInfo = playerStorage.PlayerDto.stages.ToList().Find(x => x.mode == StageMode.NORMAL);

            //������ ��Ʈ�� ���� ��Ʈ�� ������ ��Ȳ
            ItemDto heartUnlimitedItem = GameStorage.Instance.GetStorage<PlayerStorage>()
                .GetHeartUnlimitedItems();
            if ((heartUnlimitedItem == null) && (playerStorage.Heart <= 0))
            {
                ViewController.OpenBuyHeartPopup(() => { this.blockPanel.SetActive(false); });
                return;
            }

            if (!GameStorage.StageStorage.IsADMoveCount && GameStorage.PlayerStorage.MoveTicket > 0)
            {
                LoadingIndicator.Hide();
                ViewController.OpenConfirmPopup(98, (isOk) =>
                {
                    LoadingIndicator.Show();
                    Enter();
                });
            }
            else
            {
                Enter();
            }

            void Enter()
            {
                //�ΰ��� ���� �õ�...
                CommonProcessController.PlayVoice(AudioController.VoiceBundle.StageStart);

                //��ġ ����...
                LoadingIndicator.Show();

                //��� ó��
                this.blockPanel.SetActive(true);
                var nextPlayInfo = playerStorage.LoadNextPlayInfo();

                StageStartDto stageStartDto;
                //������ ��Ʈ�� �ִ� ���...
                if (heartUnlimitedItem != null)
                {
                    stageStartDto = new StageStartDto(
                        nextPlayInfo.stageMode,
                        nextPlayInfo.stageLevel,
                        StartKind.HEART_INFINITE,
                        (Int32)playerStorage.Heart
                    );
                }
                //������ ��Ʈ�� ���� �Ϲ���Ʈ �Ҹ�
                else
                {
                    stageStartDto = new StageStartDto(
                        nextPlayInfo.stageMode,
                        nextPlayInfo.stageLevel,
                        StartKind.HEART,
                        (Int32)playerStorage.Heart
                    );
                }

                RequestDto<StageStartDto> requestDto = new RequestDto<StageStartDto>(
                    0,
                    stageStartDto,
                    Guid.NewGuid().ToString(),
                    SBTime.Instance.ISOServerTime
                );

                List<PaymentItem> paymentItems = new List<PaymentItem>();
                List<StageItemDto> usedItems = new List<StageItemDto>();

                //�Һ� �� ��ȭ ����Ʈ
                List<PaymentItem> consumePayment = new List<PaymentItem>();

                for (int i = 0; i < boosterItemViews.Length; i++)
                {
                    bool isSelected = boosterItemViews[i].IsSelected;
                    if (!isSelected) continue;

                    if (i == 0)
                    {
                        paymentItems.Add(PaymentItem.SlotItem1);

                        if (boosterItemViews[i].CountState == BoosterItemView.State.Unlimited)
                        {
                            var data = GameStorage.PlayerStorage.PlayerSubDto.items.ToList().Find(x =>
                                x.type == (int)ItemDataItemType.ActiveItem &&
                                x.connectCode == (int)ActiveItemType.SlotItem1);

                            if (data != null)
                            {
                                StageItemDto dtd = new StageItemDto(data.code, true);
                                usedItems.Add(dtd);
                            }
                            else
                            {
                                var sheetItem = SBDataSheet.Instance.ItemProduction.Values.ToList().Find(x =>
                                    x.ItemType == (int)ItemDataItemType.ActiveItem &&
                                    x.ConnectCode == (int)ActiveItemType.SlotItem1);
                                StageItemDto dtd = new StageItemDto(sheetItem.Code, true);
                                usedItems.Add(dtd);
                            }
                        }
                        else if (boosterItemViews[i].CountState != BoosterItemView.State.Unlimited)
                        {
                            StageItemDto dtd = new StageItemDto((int)PaymentItem.SlotItem1, false);
                            usedItems.Add(dtd);

                            consumePayment.Add(PaymentItem.SlotItem1);
                        }

                    }
                    else if (i == 1)
                    {
                        paymentItems.Add(PaymentItem.SlotItem2);

                        if (boosterItemViews[i].CountState == BoosterItemView.State.Unlimited)
                        {
                            var data = GameStorage.PlayerStorage.PlayerSubDto.items.ToList().Find(x =>
                                x.type == (int)ItemDataItemType.ActiveItem &&
                                x.connectCode == (int)ActiveItemType.SlotItem2);

                            if (data != null)
                            {
                                StageItemDto dtd = new StageItemDto(data.code, true);
                                usedItems.Add(dtd);
                            }
                            else
                            {
                                var sheetItem = SBDataSheet.Instance.ItemProduction.Values.ToList().Find(x =>
                                    x.ItemType == (int)ItemDataItemType.ActiveItem &&
                                    x.ConnectCode == (int)ActiveItemType.SlotItem2);
                                StageItemDto dtd = new StageItemDto(sheetItem.Code, true);
                                usedItems.Add(dtd);
                            }
                        }
                        else if (boosterItemViews[i].CountState != BoosterItemView.State.Unlimited)
                        {
                            StageItemDto dtd = new StageItemDto((int)PaymentItem.SlotItem2, false);
                            usedItems.Add(dtd);

                            consumePayment.Add(PaymentItem.SlotItem2);
                        }
                    }
                    else if (i == 2)
                    {
                        paymentItems.Add(PaymentItem.SlotItem3);

                        if (boosterItemViews[i].CountState == BoosterItemView.State.Unlimited)
                        {
                            var data = GameStorage.PlayerStorage.PlayerSubDto.items.ToList().Find(x =>
                                x.type == (int)ItemDataItemType.ActiveItem &&
                                x.connectCode == (int)ActiveItemType.SlotItem3);

                            if (data != null)
                            {
                                StageItemDto dtd = new StageItemDto(data.code, true);
                                usedItems.Add(dtd);
                            }
                            else
                            {
                                var sheetItem = SBDataSheet.Instance.ItemProduction.Values.ToList().Find(x =>
                                    x.ItemType == (int)ItemDataItemType.ActiveItem &&
                                    x.ConnectCode == (int)ActiveItemType.SlotItem3);
                                StageItemDto dtd = new StageItemDto(sheetItem.Code, true);
                                usedItems.Add(dtd);
                            }
                        }
                        else if (boosterItemViews[i].CountState != BoosterItemView.State.Unlimited)
                        {
                            StageItemDto dtd = new StageItemDto((int)PaymentItem.SlotItem3, false);
                            usedItems.Add(dtd);

                            consumePayment.Add(PaymentItem.SlotItem3);
                        }
                    }
                }

                bool isADMoveUse = false;
                int adMoveCount = 0;
                if (GameStorage.PlayerStorage.MoveTicket > 0)
                {
                    isADMoveUse = true;
                    adMoveCount = GameStorage.PlayerStorage.MoveTicket;
                    StageItemDto dtd = new StageItemDto((int)PaymentItem.MoveTicket, false);
                    usedItems.Add(dtd);
                }

                //����� �ν��� ������ ����� Request ������ ���Խ�Ų��.
                requestDto.data.items = usedItems.ToArray();

                List<Int32> skillCodes = new List<Int32>();
                List<MyCardStorage.CardItem> leaderCards = GameStorage.MyCardStorage.LeaderCards;
                foreach (MyCardStorage.CardItem cardItem in leaderCards)
                {
                    //Note.작업을 위해 Dummy로 장착시킨 상태이기 때문에 프로토콜에 장착 정보를 강제로 전달하지 않는다.
                    if (cardItem == null) continue;
                    skillCodes.Add(cardItem.cardID);
                }

                //������ ��ų ī�� ����� Request ������ ���Խ�Ų��.
                requestDto.data.skillCards = skillCodes.ToArray();

                //���� ��û...
                GameStage.Start(requestDto, respDto =>
                {
                    //���� ����
                    if (respDto.code == (int)ResponseCode.OK)
                    {
                        //playerStorage�� ����� ��ų ��� �����Ѵ�.
                        playerStorage.SetIngameSelectedItems(paymentItems);
                        //IngameController�� ������ �������� ������ �����Ѵ�.
                        InGameController.selectedStageNo = respDto.data.stageStartNo;
                        InGameController.selectedStageDto = respDto.data.stage;

                        for (int i = 0; i < consumePayment.Count; i++)
                        {
                            // ��ȭ �Һ�.
                            GameStorage.PlayerStorage.ConsumeGoods(consumePayment[i], 1);

                            switch (consumePayment[i])
                            {
                                case PaymentItem.SlotItem1:
                                    CommonProcessController.TrackEvent("StageItem", "ready_use_cross", 1);
                                    break;

                                case PaymentItem.SlotItem2:
                                    CommonProcessController.TrackEvent("StageItem", "ready_use_bomb", 1);
                                    break;

                                case PaymentItem.SlotItem3:
                                    CommonProcessController.TrackEvent("StageItem", "ready_use_mirrorball", 1);
                                    break;
                            }
                        }


                        if (consumePayment.Count > 0)
                        {
                            switch (stageStartDto.mode)
                            {
                                case StageMode.NORMAL:
                                    CommonProcessController.TrackEvent("StageItem", "stage_useitem", "Normal",
                                        stageStartDto.level.ToString(), 1);
                                    break;

                                case StageMode.CHALLENGE:
                                    CommonProcessController.TrackEvent("StageItem", "stage_useitem", "Challenge",
                                        stageStartDto.level.ToString(), 1);
                                    break;

                                case StageMode.INFINITE:
                                    CommonProcessController.TrackEvent("StageItem", "stage_useitem", "Infinite",
                                        stageStartDto.level.ToString(), 1);
                                    break;
                                case StageMode.HARD:
                                    CommonProcessController.TrackEvent("StageItem", "stage_useitem", "Hard",
                                        stageStartDto.level.ToString(), 1);
                                    break;
                                case StageMode.STARWAY:
                                    CommonProcessController.TrackEvent("StageItem", "stage_useitem", "Starway",
                                        stageStartDto.level.ToString(), 1);
                                    break;
                            }
                        }

                        CommonProcessController.TrackEvent("StagePlay", "try_stage",
                            CommonProcessController.GetModeString(stageStartDto.mode), stageStartDto.level.ToString(),
                            1);

                        //��Ʈ �����ֱ�� Ŭ�� ó��...
                        if (playerStorage.Heart == ((GameStorage.PlayerStorage.IsSubscription)
                                ? SBDataSheet.Instance.SubscribeBuff[1].GetBuffByBuff().Value +
                                  SBDataSheet.Instance.TimeChargeItemInfo[1].ChargeMaxValue
                                : SBDataSheet.Instance.TimeChargeItemInfo[1].ChargeMaxValue))
                        {
                            int heartItemProductionCode = (int)PaymentItem.Heart;
                            int timeChargeInfoCode = SBDataSheet.Instance.UsableItemInfo[heartItemProductionCode]
                                .TimeChargeInfo;
                            int chargeTime = SBDataSheet.Instance.TimeChargeItemInfo[timeChargeInfoCode].ChargeTime;
                            string dtoServerTime = SBTime.Instance.ISOServerTime;
                            //DateTime nextDateTime = SBTime.Instance
                            //      .stringToDateTime(dtoServerTime);
                            playerStorage.HeartDto.chargeReferenceTime = SBTime.Instance.UTCServerTime.ToString("o");
                            GameScene.Instance.HeartAutoCharger.CheckCondition();
                        }

                        CommonProcessController.TrackEvent("Economy", "use_heart", "StartPopup", value: 1);


                        GameStorage.PlayerStorage.UpdateItem(respDto.data.item.items);
                        //�������� response ������ ��Ʈ�� �����Ѵ�.
                        /*if (respDto.data.item.usableItems != null)
                        {
                            var respDtoUsableItem = respDto.data.item.usableItems.ToList().Find(x => x.code == (int)PaymentItem.Heart);
                            if (respDtoUsableItem != null)
                            {
                                playerStorage.Heart = respDtoUsableItem.value;
                                playerStorage.HeartDto.value = respDtoUsableItem.value;
                                playerStorage.HeartDto.chargeReferenceTime = respDtoUsableItem.chargeReferenceTime;

                                GameScene.Instance.HeartAutoCharger.CheckCondition();
                            }
                        }
                        else
                        {
                            SBDebug.LogWarning("GameStage Start �������� Response �� ��Ʈ������ ����!!!");
                        }*/

                        Transform goal = (GameStorage.StageStorage.IsADMoveCount) ? toAD : to;

                        goodsEffects.GoodsAnimate(
                            1,
                            TailEffectType.Heart,
                            2.0f,
                            from,
                            goal,
                            () =>
                            {
                                this.blockPanel.SetActive(false);
                            }
                        );

                        GameStorage.PlayerStorage.StageClearGoldCount = 0;
                        BroadcastTunnel<string, int>
                            .Notify("com.snowballs.SWHJ.AddActiveItem", (int)PaymentItem.Heart);

                        if (isADMoveUse)
                        {
                            GameStorage.StageStorage.ADMoveCount = adMoveCount;
                            // GameStorage.PlayerStorage.ConsumeGoods(PaymentItem.MoveTicket, GameStorage.StageStorage.ADMoveCount);
                        }
                        else
                        {
                            GameStorage.StageStorage.ADMoveCount = 0;
                        }

                    }
                    //��ȭ ���� Response Code�� ���޹��� ���
                    else if (respDto.code == (int)ResponseCode.GameCurrencyNotEnough)
                    {
                        LoadingIndicator.Hide();
                        ConfirmWithIconPopup.Params cfP = new ConfirmWithIconPopup.Params();
                        cfP.Code = 31;
                        cfP.iconImage = GameScene.Instance.HeartIcon();
                        cfP.isCloseBtnNeed = true;

                        Popup.Load("System/ConfirmWithIconPopup", cfP, (subPopup, subResult) =>
                        {
                            if (subResult.isOnOk)
                            {
                                SceneController.OpenScene(SceneController.Scene.Shop);
                            }
                            else
                            {
                            }
                        });
                    }
                });
            }

            StartCoroutine(InvokeAfter(2.0f, () =>
            {
                if (blockPanel.activeSelf)
                {
                    LoadingIndicator.Hide();
                    GameScene.Instance.GoodsView.gameObject.SetActive(false);
                    GameScene.Instance.MaskController.OnFadeIn(false, () =>
                    {
                        List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                        int loadingImageIndex = UnityEngine.Random.Range(1, 16);
                        var imagePath =
                            TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);
                        pathList.Add(imagePath);

                        TextureController.PreloadTexture(pathList, (result) =>
                        {
                            //�κ�� �̵�
                            IngameDesPopup.Params p = new IngameDesPopup.Params();
                            p.interval = 2f;
                            p.stageLevel = this._nextPlayInfo.stageLevel;
                            p.imagePath = imagePath;

                            SceneController.OpenScene(SceneController.Scene.InGame, () =>
                            {
                                GameScene.Instance.MaskController.OffMask();
                                Popup.Load("Loading/IngameLoadingPopup", p, (popup, result) =>
                                {
                                    this.CheckTutorial();
                                    GameScene.Instance.UnLockBackButton();

                                    GameScene.Instance.sceneCam.enabled = false;
                                    InGameController.IsInGameCameraOn = true;

                                    GoodsView.Instance.canChangeView = true;
                                });
                            });
                        });
                    });
                }
                else
                {
                    GameScene.Instance.GoodsView.gameObject.SetActive(true);
                    GoodsView.Instance.ShowHeartPlusIcon();
                }
            }));
            
            IEnumerator InvokeAfter(float sec, Action cb)
            {
                yield return new WaitForSeconds(sec);
                cb?.Invoke();
            }
        }

        public void OnClickADConfirmButton()
        {
            ItemDto heartUnlimitedItem = GameStorage.Instance.GetStorage<PlayerStorage>()
                .GetHeartUnlimitedItems();

            if (heartUnlimitedItem == null && GameStorage.PlayerStorage.Heart < 1)
            {
                ViewController.OpenBuyHeartPopup(() => { });
            }
            else
            {
                CommonProcessController.ShowRewardVideo(ADType.Move, (isRewarded) =>
                {
                    if (isRewarded)
                    {
                        if (heartUnlimitedItem == null && GameStorage.PlayerStorage.Heart < 1)
                        {
                            //���� ��Ʈ�� ���� ���� �÷��̰� �Ұ� �˾� ����.
                            return;

                        }

                        var networkManager = GameScene.Instance.NetworkManager;

                        SBDebug.Log("CurrentUUID = " + IronSourceManager.Instance.CurrentUUID);

                        ADDto dto = new ADDto((int)ADType.Move, IronSourceManager.Instance.CurrentUUID);
                        RequestDto<ADDto> requestDto = new RequestDto<ADDto>(0, dto, Guid.NewGuid().ToString(),
                            SBTime.Instance.ISOServerTime);

                        networkManager.ADReward(requestDto, (response) =>
                        {
                            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                            {
                                GameStorage.PlayerStorage.UpdateADInfoCount((int)ADType.Move);

                                HistoryDto dto = new HistoryDto("Advertisement", (int)ADType.Move);

                                RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto,
                                    Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                                var networkManager = GameScene.Instance.NetworkManager;
                                networkManager.Ack(requestDto, ackResponse =>
                                {
                                    if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                                    {
                                        if (SceneController.currentSceneSceneId == SceneController.Scene.SelectLobby)
                                        {
                                            GameScene.unreceivedADReward.Clear();
                                        }

                                        SBDebug.Log("���� ���� �Ϸ�!!!!!!");

                                        // ���� ��ǰ�� �����Ѵ�.
                                        GameStorage.ItemStorage.GetReward(response.data);

                                        GameStorage.StageStorage.IsADMoveCount = true;
                                        this.OnClickNormalConfirmBtn();
                                    }
                                    else
                                    {
                                        // ���� Ack ����.
                                        SBDebug.Log("ADReward Ack Fail.");
                                    }
                                });
                            }
                            else
                            {
                                // ���� ��û ����.
                                SBDebug.Log("ADReward Fail.");
                            }
                        });
                    }
                });
            }

            /*TweenEffectController effectController = GameScene.Instance.TweenEffectController;
            Transform from = GameScene.Instance.GoodsView.HeartIconPos;
            Transform to = adConfirmButton.transform;
            effectController.ResourceAddEffect(
                PaymentItem.Heart,
                new Vector2(100, 100),
                1,
                from.position,
                to.position,
                () =>
            {
                this.OnTriggerOk();
            });*/
        }

        void BeforeStartDate()
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

            adConfirmButton.gameObject.SetActive(GameStorage.ADStorage.IsEnable(ADType.Move));
            missionHeaderText.text = LocaleController.GetSystemLocale(320);
            subHeaderText.text = LocaleController.GetSystemLocale(12003);
            normalButtonText.text = LocaleController.GetSystemLocale(12004);
            plusButtonSubText.text = LocaleController.GetSystemLocale(12005);
            autoEquipText.text = LocaleController.GetSystemLocale(12007);

            this.GetSlotItems();
            this.InitLeaderCards();

            if (!this.adConfirmButton.gameObject.activeInHierarchy)
            {
                this.gameStart.transform.localPosition = new Vector3(0f, this.gameStart.transform.localPosition.y, 0f);
            }

            var missionDatas = new PuzzleLobbyView.MissionData[3];

            string stageFilePath = String.Empty;
            if (this._nextPlayInfo.stageMode == StageMode.NORMAL)
            {
                string stageFileLocaleAddress = SBDataSheet.Instance
                    .StageInfo[this._nextPlayInfo.stageLevel]
                    .CollectionAddress;
                stageFilePath = AssetPathController.PATH_FOLDER_ASSETS + stageFileLocaleAddress;
            }
            else if (this._nextPlayInfo.stageMode == StageMode.CHALLENGE)
            {
                string stageFileLocaleAddress = SBDataSheet.Instance
                    .ChallengeStage[this._nextPlayInfo.stageLevel]
                    .CollectionAddress;
                stageFilePath = AssetPathController.PATH_FOLDER_ASSETS + stageFileLocaleAddress;
            }
            else if (this._nextPlayInfo.stageMode == StageMode.INFINITE)
            {
                //무한모드는 도전 모드 중 무작위 스테이지 하나를 플레이한다.
                string stageFileLocaleAddress = SBDataSheet.Instance
                    .ChallengeStage[this._nextPlayInfo.stageLevel]
                    .CollectionAddress;
                stageFilePath = AssetPathController.PATH_FOLDER_ASSETS + stageFileLocaleAddress;
            }

            try
            {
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
                JArray clears = obj["clears"] as JArray;

                if (clears != null)
                {
                    int index = 0;
                    foreach (var jToken in clears)
                    {
                        var o = (JObject)jToken;
                        Clear clear = new Clear();
                        clear.FromJObject(o);

                        string iconPath = GetClearIconName(clear.type);

                        if (!string.IsNullOrEmpty(iconPath) && (clear.total != 0))
                        {
                            var texture = Resources.Load(
                                "Blocks/MissionIcon/" + GetClearIconName(clear.type),
                                typeof(Texture2D)) as Texture2D;
                            missionDatas[index] = new PuzzleLobbyView.MissionData(
                                texture,
                                clear.total
                            );
                        }
                        else
                        {
                            missionDatas[index] = new PuzzleLobbyView.MissionData(
                                null,
                                0
                            );
                        }

                        index++;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log(e.ToString());
            }


            string GetClearIconName(ClearType type)
            {
                if ((int)type == 0)
                {
                    return String.Empty;
                }

                string iconName = ((int)type).ToString();
                SBDebug.Log("Icon Name : " + iconName);
                return iconName;
            }


            for (int i = 0; i < missionDatas.Length; i++)
            {
                if ((missionDatas[i] == null) || (missionDatas[i].missionIconTexture == null))
                {
                    this.missionIcons[i].transform.parent
                        .gameObject.SetActive(false);
                    continue;
                }

                this.missionIcons[i].texture = missionDatas[i].missionIconTexture;
                this.missionIcons[i].transform.Find("Num")
                    .GetComponent<TextMeshProUGUI>().text = missionDatas[i].amount.ToString();
            }

            //var stageMode = this._nextPlayInfo.stageMode;

            var stageDifficult = SBDataSheet.Instance.StageInfo[this._nextPlayInfo.stageLevel].StageDifficult;

            var headerArgs = new string[] { this._nextPlayInfo.stageLevel.ToString() };
            var dummyHeaderText = string.Empty;
            string localeHeaderText = LocaleController.GetSystemLocale(411);
            var hardLocaleCode = 12043;

            switch (this._nextPlayInfo.stageMode)
            {
                case StageMode.NORMAL:
                    if (stageDifficult.Equals(2))
                    {
                        //this.headerIcon.gameObject.SetActive(false);
                        //this.hardHeaderIcon.gameObject.SetActive(true);                                        
                        this.levelHeaderText.text = stageModeOnText.text = stageModeOffText.text = LocaleController.GetSystemLocale(hardLocaleCode);

                        this.hardHeaderText.text = !string.IsNullOrEmpty(localeHeaderText)
                            ? (headerArgs != null && headerArgs.Length > 0)
                                ? string.Format(localeHeaderText, headerArgs)
                                : localeHeaderText
                            : dummyHeaderText;
                        //this.hardHeaderText.gameObject.SetActive(true);
                        this.headerText.gameObject.SetActive(false);                        
                    }
                    else
                    {
                        //this.headerIcon.gameObject.SetActive(true);
                        //this.hardHeaderIcon.gameObject.SetActive(false);
                        //this.hardHeaderText.gameObject.SetActive(false);
                        this.headerText.text = !string.IsNullOrEmpty(localeHeaderText)
                            ? (headerArgs != null && headerArgs.Length > 0)
                                ? string.Format(localeHeaderText, headerArgs)
                                : localeHeaderText
                            : dummyHeaderText;                        
                    }
                    this.infiniteBox.SetActive(false);
                    break;
                case StageMode.INFINITE:
                    var infiniteLocaleCode = 12002;
                    this.levelHeaderText.text = stageModeOnText.text = stageModeOffText.text = LocaleController.GetSystemLocale(infiniteLocaleCode);
                    this.headerText.text = LocaleController.GetSystemLocale(12000).Replace("{0}", "").Trim();
                    //this.headerIcon.gameObject.SetActive(false);
                    //this.hardHeaderIcon.gameObject.SetActive(true);
                    this.hardHeaderText.text = String.Empty;
                    this.headerText.gameObject.SetActive(false);
                    this.infiniteBox.SetActive(true);
                    break;
                case StageMode.HARD:
                    this.levelHeaderText.text = stageModeOnText.text = stageModeOffText.text = LocaleController.GetSystemLocale(hardLocaleCode);
                    //this.headerIcon.gameObject.SetActive(false);
                    //this.hardHeaderIcon.gameObject.SetActive(true);
                    this.hardHeaderText.text = this.headerText.text;
                    //this.hardHeaderText.gameObject.SetActive(true);
                    this.headerText.gameObject.SetActive(false);
                    this.infiniteBox.SetActive(false);
                    break;
                case StageMode.CHALLENGE:
                    var starwayLocaleCode = 12044;
                    this.levelHeaderText.text = stageModeOnText.text = stageModeOffText.text = LocaleController.GetSystemLocale(starwayLocaleCode);
                    //this.headerIcon.gameObject.SetActive(false);
                    //this.hardHeaderIcon.gameObject.SetActive(true);
                    //this.hardHeaderText.gameObject.SetActive(true);
                    //this.hardHeaderText.text = this.headerText.text;
                    this.headerText.gameObject.SetActive(false);
                    this.infiniteBox.SetActive(false);
                    break;
            }

        }

        private void GetSlotItems()
        {
            int[] codes = new int[]
            {
                (int)PaymentItem.SlotItem1,
                (int)PaymentItem.SlotItem2,
                (int)PaymentItem.SlotItem3,
            };

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

            int[] amounts = new int[]
            {
                playerStorage.SlotItem1,
                playerStorage.SlotItem2,
                playerStorage.SlotItem3
            };

            for (int i = 0; i < this.boosterItemViews.Length; i++)
            {
                BoosterItemView.Params p = new BoosterItemView.Params();
                p.code = codes[i];
                p.amount = amounts[i];

                if (i == 0) p.mainIconPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemResource[5]);
                else if (i == 1)
                    p.mainIconPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemResource[6]);
                else if (i == 2)
                    p.mainIconPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemResource[7]);

                p.refresh = () => { OnRefreshUnlimited(); };
                if (GameStorage.PlayerStorage.IsUnlimitedState((PaymentItem)p.code))
                {
                    p.state = BoosterItemView.State.Unlimited;
                    p.timeFunc = () => { return SBTime.Instance.ServerTime; };

                    p.endTime = GameStorage.PlayerStorage.GetUnlimitedDateTime((PaymentItem)p.code);
                }
                else
                {
                    if (p.amount > 0)
                    {
                        p.state = BoosterItemView.State.Have;
                    }
                    else
                    {
                        p.state = BoosterItemView.State.NotHave;
                    }
                }
                // p.amount = 0;

                this.boosterItemViews[i].OnRefresh(p);
            }
        }

        public void OnRefreshUnlimited()
        {
            this.GetSlotItems();
        }

        private void InitLeaderCards()
        {
            MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>();
            var leaderCards = myCardStorage.LeaderCards;
            if (leaderCards == null) leaderCards = new List<MyCardStorage.CardItem>();

            //end test code

            if (leaderCards.Count == 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    this.cardSmallWithSkillViews[i].gameObject.SetActive(true);
                    PuzzleCard puzzleCard = this.cardSmallWithSkillViews[i];
                    puzzleCard.SetEmptyCard();
                }
            }
            else
            {
                for (int i = 0; i < leaderCards.Count; i++)
                {
                    this.cardSmallWithSkillViews[i].gameObject.SetActive(true);
                    PuzzleCard cardView = this.cardSmallWithSkillViews[i];
                    if (leaderCards[i] == null)
                    {
                        cardView.SetEmptyCard();
                    }
                    else
                    {
                        PuzzleCard.Params cardParam = new PuzzleCard.Params();

                        int cardID = leaderCards[i].CardData.Code;

                        List<CardSkillSetSon> cardSkillSet = SBDataSheet.Instance
                            .CardInfoSon[cardID].GetCardSkillSet();

                        CardSkillSetSon targetSkillSet = cardSkillSet.Find(
                            x => x.GradeType == 1
                        );

                        Snowballs.Sheets.Data.CardSkill cardSkill = targetSkillSet.GetCardSkillBySkillType();

                        CardSmallView.Params cardViewParam = ViewController.GetSmallCardView(leaderCards[i]);
                        cardParam.cardViewParams = cardViewParam;
                        cardParam.cardSkillCode = cardSkill.Code;
                        cardParam.cardSkillSetSon = targetSkillSet;
                        cardParam.showCardSkillIcon = true;

                        string localeAddress = SBDataSheet.Instance
                            .CardExtraResource[cardSkill.IconImage]
                            .Address;
                        string fileAddress = AssetPathController.PATH_FOLDER_ASSETS + localeAddress;
                        WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                            WWWFile.TYPE.Bytes, String.Empty, fileAddress);
                        TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                        {
                            if (boolRes)
                            {
                                cardParam.skillIconTexture = texture;
                            }
                            else
                            {
                                Debug.Log("Image를 찾을 수 없음. path : " + fileAddress);
                            }

                            cardView.OnRefresh(cardParam,true);
                        });
                    }
                }

                for (int i = leaderCards.Count; i < 3; i++)
                {
                    this.cardSmallWithSkillViews[i].gameObject.SetActive(true);
                    PuzzleCard cardView = this.cardSmallWithSkillViews[i];
                    cardView.SetEmptyCard();
                }
            }
        }

        private void InitStartButton(PuzzleLobbyView lobbyView)
        {
            PlayerStorage.LoadNextPlayInfoResult nextPlayInfo = null;
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

            //playerDto.stages = 스테이지 현재 진행 상황
            //[타이틀 -> 로비]로 진입한 상황이라면 현재 진행 상황으로 세팅한다!
            //[인게임 -> 로비]로 진입한 상황이라면 다음 스테이지를 찾는다!
            if (SceneController.previousSceneId == SceneController.Scene.InGame)
            {
                //[인게임 -> 로비]로 돌아온 상황
                //클리어를 하고 돌아온 경우 다음 스테이지를 찾아 세팅한다.
                //클리어가 아닌 경우 현재 스테이지를 찾아 세팅한다.
                if (playerStorage.prevIngameResult != null)
                {
                    if (playerStorage.newStageInfo != null)
                    {
                        //if (playerStorage.newStageInfo.mode == StageMode.INFINITE)
                        //{
                        //    playerStorage.OpenInfiniteModeOpenPopup();
                        //}
                        //else if (playerStorage.newStageInfo.mode == StageMode.CHALLENGE)
                        //{
                        //    playerStorage.OpenChallengeModeOpenPopup();
                        //}

                        nextPlayInfo = new PlayerStorage.LoadNextPlayInfoResult(
                            playerStorage.newStageInfo.mode,
                            playerStorage.newStageInfo.level
                        );
                    }
                }
                //로비로 중간에 빠져나간 경우
                else
                {
                    nextPlayInfo = playerStorage.LoadNextPlayInfo();
                }
            }
            else
            {
                //[타이틀 -> 로비]로 진입한 상황
                nextPlayInfo = playerStorage.LoadNextPlayInfo();
            }

            this._nextPlayInfo = nextPlayInfo;

            LobbyStageButtonView.Params buttonParam = new LobbyStageButtonView.Params();
            buttonParam.stageLevel = this._nextPlayInfo.stageLevel;
            buttonParam.stageMode = this._nextPlayInfo.stageMode;


            if (this._nextPlayInfo.stageMode == StageMode.INFINITE)
            {
                playerStorage.OpenInfiniteModeOpenPopup();
            }
            else if (this._nextPlayInfo.stageMode == StageMode.CHALLENGE)
            {
                playerStorage.OpenChallengeModeOpenPopup();
            }


            if (this._nextPlayInfo.stageMode == StageMode.NORMAL)
            {
                buttonParam.stageDifficult =
                    SBDataSheet.Instance.StageInfo[this._nextPlayInfo.stageLevel].StageDifficult;
            }

            if (nextPlayInfo.stageMode == StageMode.INFINITE)
            {
                lobbyView.infiniteModeButtonView
                    .UpdateGauge(playerStorage.InfiniteModeTicket);
            }

            playerStorage.prevIngameResult = null;
            playerStorage.newStageInfo = null;

            this.StateChange(STATE.AckCheck);
        }

        private Coroutine _requestUnReceivedRewardsCoroutine;

        public void RequestUnreceivedRewards()
        {
            if (this._requestUnReceivedRewardsCoroutine != null)
                CoroutineTaskManager.RemoveTask(this._requestUnReceivedRewardsCoroutine);
            this._requestUnReceivedRewardsCoroutine = CoroutineTaskManager.AddTask(Task());

            IEnumerator Task()
            {
                yield return RequestUnreceivedStageRewardTask();
                yield return RequestUnreceivedDailyRewards();
                yield return RequestUnreceivedPassRewards();
                yield return RequestUnreceivedADRewards();
                yield return RequestUnreceivedCardGachaRewards();

                // 사용가능 한 부분이지만 QA가 필요한 부분이라 일단 주석.
                /*
                yield return RequestUnreceivedEtcRewards();
                */
                this.StateChange(STATE.CheckTutorialVideo);
            }

            IEnumerator RequestUnreceivedStageRewardTask()
            {
                if (GameScene.unreceivedStageReward == null) yield break;

                //deep copy queue
                List<InvokeDto> copiedList = new List<InvokeDto>(GameScene.unreceivedStageReward);

                foreach (var invokeDto in copiedList)
                {
                    bool isFinished = false;
                    SBDebug.Log("[INVOKE] Dequeue unreceivedStageReward : " + invokeDto.value);

                    HistoryDto dto = new HistoryDto("StageRewardInfo", invokeDto.value);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    GameHistory.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            SBDebug.Log("[INVOKE] RequestUnreceivedStageRewardTask finished : " + invokeDto.value);

                            GameHistory.Check(historyRequestDto, responseDto =>
                            {
                                if (responseDto != null && ((ResponseCode)responseDto.code == ResponseCode.OK))
                                {
                                    var targetItem =
                                        GameScene.unreceivedStageReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedStageReward.Remove(targetItem);

                                    GameStorage.ItemStorage.GetReward(responseDto.data);
                                    isFinished = true;

                                    SBDebug.Log("<color=red>[INVOKE] �ΰ��� �̼��� ���� ���� �Ϸ�</color>");
                                }
                                else
                                {
                                    isFinished = true;
                                }
                            });
                        }
                        else
                        {
                            isFinished = true;
                        }
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }

            IEnumerator RequestUnreceivedDailyRewards()
            {
                if (GameScene.unreceivedDailyBonusReward == null) yield break;

                //deep copy queue
                List<InvokeDto> copiedList = new List<InvokeDto>(GameScene.unreceivedDailyBonusReward);

                foreach (var invokeDto in copiedList)
                {
                    bool isFinished = false;
                    SBDebug.Log("[INVOKE] Dequeue unreceivedDailyReward : " + invokeDto.value);

                    HistoryDto dto = new HistoryDto("DailyBonusInfo", invokeDto.value);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    GameHistory.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            SBDebug.Log("[INVOKE] RequestUnreceivedDailyRewards finished : " + invokeDto.value);

                            GameHistory.Check(historyRequestDto, responseDto =>
                            {
                                if (responseDto != null && ((ResponseCode)responseDto.code == ResponseCode.OK))
                                {
                                    var targetItem =
                                        GameScene.unreceivedDailyBonusReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedDailyBonusReward.Remove(targetItem);

                                    GameStorage.ItemStorage.GetReward(responseDto.data);
                                    isFinished = true;

                                    SBDebug.Log("<color=red>[INVOKE] 인게임 미수령 보상 수령 완료</color>");
                                }
                                else
                                {
                                    isFinished = true;
                                }
                            });
                        }
                        else
                        {
                            isFinished = true;
                        }
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }

            IEnumerator RequestUnreceivedPassRewards()
            {
                if (GameScene.unreceivedPassReward == null) yield break;

                //deep copy queue
                List<InvokeDto> copiedList = new List<InvokeDto>(GameScene.unreceivedPassReward);

                foreach (var invokeDto in copiedList)
                {
                    bool isFinished = false;
                    SBDebug.Log("[INVOKE] Dequeue unreceivedPassReward : " + invokeDto.value);

                    HistoryDto dto = new HistoryDto("PassInfo", invokeDto.value);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    GameHistory.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            SBDebug.Log("[INVOKE] RequestUnreceivedPassRewards finished : " + invokeDto.value);

                            GameHistory.Check(historyRequestDto, responseDto =>
                            {
                                if (responseDto != null && ((ResponseCode)responseDto.code == ResponseCode.OK))
                                {
                                    var targetItem =
                                        GameScene.unreceivedPassReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedPassReward.Remove(targetItem);

                                    GameStorage.ItemStorage.GetReward(responseDto.data);
                                    isFinished = true;

                                    SBDebug.Log("<color=red>[INVOKE] 일일출석 미수령 보상 수령 완료</color>");
                                }
                                else
                                {
                                    isFinished = true;
                                }
                            });
                        }
                        else
                        {
                            isFinished = true;
                        }
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }

            IEnumerator RequestUnreceivedADRewards()
            {
                if (GameScene.unreceivedADReward == null) yield break;

                //deep copy queue
                List<InvokeDto> copiedList = new List<InvokeDto>(GameScene.unreceivedADReward);

                foreach (var invokeDto in copiedList)
                {
                    bool isFinished = false;
                    SBDebug.Log("[INVOKE] Dequeue unreceivedADReward : " + invokeDto.value);

                    HistoryDto dto = new HistoryDto("Advertisement", invokeDto.value);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    GameHistory.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            SBDebug.Log("[INVOKE] RequestUnreceivedADRewardTask finished : " + invokeDto.value);

                            GameHistory.Check(historyRequestDto, responseDto =>
                            {
                                if (responseDto != null && ((ResponseCode)responseDto.code == ResponseCode.OK))
                                {
                                    var targetItem = GameScene.unreceivedADReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedADReward.Remove(targetItem);

                                    GameStorage.ItemStorage.GetReward(responseDto.data);
                                    isFinished = true;

                                    SBDebug.Log("<color=red>[INVOKE] 패스 미수령 보상 수령 완료</color>");
                                }
                                else
                                {
                                    isFinished = true;
                                }
                            });
                        }
                        else
                        {
                            isFinished = true;
                        }
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }

            IEnumerator RequestUnreceivedCardGachaRewards()
            {
                if (GameScene.unreceivedCardGachaReward == null) yield break;

                //deep copy queue
                List<InvokeDto> copiedList = new List<InvokeDto>(GameScene.unreceivedCardGachaReward);

                foreach (var invokeDto in copiedList)
                {
                    bool isFinished = false;
                    SBDebug.Log("[INVOKE] Dequeue unreceivedCardGachaReward : " + invokeDto.value);

                    HistoryDto dto = new HistoryDto("CardGachaSon", invokeDto.value);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    GameHistory.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            SBDebug.Log("[INVOKE] RequestUnreceivedCardGachaRewardTask finished : " + invokeDto.value);

                            GameHistory.Check(historyRequestDto, responseDto =>
                            {
                                if (responseDto != null && ((ResponseCode)responseDto.code == ResponseCode.OK))
                                {
                                    var targetItem =
                                        GameScene.unreceivedCardGachaReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedCardGachaReward.Remove(targetItem);

                                    SBDebug.Log("<color=red>[INVOKE] 인게임 미수령 보상 수령 완료</color>");

                                    isFinished = true;
                                }
                                else
                                {
                                    isFinished = true;
                                }
                            });
                        }
                        else
                        {
                            isFinished = true;
                        }
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }

            IEnumerator RequestUnreceivedEtcRewards()
            {
                if (GameScene.unreceivedEtcReward == null) yield break;

                //deep copy queue
                List<InvokeDto> copiedList = new List<InvokeDto>(GameScene.unreceivedEtcReward);

                foreach (var invokeDto in copiedList)
                {
                    bool isFinished = false;
                    SBDebug.Log("[INVOKE] Dequeue unreceivedEtcReward : " + invokeDto.value);

                    HistoryDto dto = new HistoryDto(invokeDto.resource, invokeDto.value);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    GameHistory.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            SBDebug.Log("[INVOKE] RequestunreceivedEtcRewardTask finished : " + invokeDto.value);

                            GameHistory.Check(historyRequestDto, responseDto =>
                            {
                                if (responseDto != null && ((ResponseCode)responseDto.code == ResponseCode.OK))
                                {
                                    var targetItem = GameScene.unreceivedEtcReward.Find(x =>
                                        x.resource == invokeDto.resource && x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedEtcReward.Remove(targetItem);

                                    SBDebug.Log("<color=red>[INVOKE] 인게임 미수령 보상 수령 완료</color>");

                                    isFinished = true;
                                }
                                else
                                {
                                    isFinished = true;
                                }
                            });
                        }
                        else
                        {
                            isFinished = true;
                        }
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }
        }

        public void OnAutoEquipButton()
        {
            if (GameStorage.MyCardStorage.GetLeaderCardEmptyIndex() == -1 || GameStorage.MyCardStorage.MyCardCount == 0)
                return;

            GameStorage.MyCardStorage.PreAutoEuqip();

            var networkManager = GameScene.Instance.NetworkManager;

            var delegateList = GameStorage.MyCardStorage.GetCurrnetDelegateListDto();
            List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
            for (int i = 0; i < delegateList.list.Length; i++)
            {
                CodeIndexDto valueDto = new CodeIndexDto(delegateList.list[i].code, delegateList.list[i].index);
                valueDtoList.Add(valueDto);
            }

            SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.NORMAL_CARD_DECK, EquipKind.NORMAL_CARD,
                valueDtoList.ToArray());

            RequestDto<SonPlayerEquipDto> requestDto =
                new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();

            networkManager.Equip(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    LoadingIndicator.Hide();

                    GameStorage.MyCardStorage.AutoEquip();
                    Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);

                    this.InitLeaderCards();
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요.
                    // 팝업을 띄우던가
                }
            });
        }
        //일반 모드//

        private void CheckTutorial()
        {
            // GameScene.Instance.TutorialManager.PlayTutorial(1);
        }

        private void CheckTutorialVideo()
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            var targetStageInfo = playerStorage.PlayerDto.stages.ToList()
                .Find(x => x.mode == StageMode.NORMAL);

            if (targetStageInfo != null)
            {
                //SB_TUTORIAL 레벨이 1이고 Code 50의 튜토리얼 영상을 안본 상태 -> 튜토리얼 재생
                if (targetStageInfo.level == 1)
                {
                    if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(50))
                    {
                        GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(50, () =>
                        {
                            Debug.Log("50 Video Finished");
                            this.StateChange(STATE.Done);
                        });
                    }
                    else this.StateChange(STATE.Done);
                }
                //SB_TUTORIAL 레벨이 2이고 Code 51 튜토리얼 영상을 안본 상태 -> 튜토리얼 재생
                else if (targetStageInfo.level == 2)
                {
                    if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(51))
                    {
                        GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(51, () =>
                        {
                            Debug.Log("51 Video Finished");
                            this.StateChange(STATE.Done);
                        });
                    }
                    else this.StateChange(STATE.Done);
                }
                else this.StateChange(STATE.Done);
            }
            else this.StateChange(STATE.Done);
        }


        //스코어 모드//
        private void SetSeasonData()
        {

            //안전장치.
            //if (SBDataSheet.Instance.GameConfig.ContainsCode(18))
            //{
            //    int state = SBDataSheet.Instance.GameConfig[18].integerValue;
            //    //신규 모드 활성화 / 비활성화
            //    //(1 - 활성화 / 2 - 잠금 / 3 - 제거)

            //    if (state == 2 || state == 3)
            //    {
            //        return;
            //    }
            //}

            var pB = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;

            int seasonCount = (GameStorage.ScoreModeStorage.LastExpiredSeason != null) ? 2 : 1;

            this.isFirstSeason = (seasonCount == 1) ? true : false;

            if (seasonCount == 1)
            {
                this.arrowObj.gameObject.SetActive(false);
            }
            else
            {
                this.arrowObj.gameObject.SetActive(true);
                this.CheckArrowButton(currentInfoDataIndex);
            }

            this.seasonInfoScrollView.SetData(seasonCount, 940,
                (cell, dataIndex) => { return this.GetSeasonInfoParam(dataIndex); },
                (cell, dataIndex) => { this.OnClickSeasonReward(); }, (cell, dataIndex) =>
                {
                    ScoreModeStorage scoreModeStorage = GameStorage.Instance.GetStorage<ScoreModeStorage>();

                    ScoreModeInfoSon scoreModeInfoSon = scoreModeStorage.NotExpiredSeasons.Find(x => x.Code == pB);
                    OnClickSeasonDetailButton(scoreModeInfoSon);
                }, (dataIndex) =>
                {
                    currentInfoDataIndex = dataIndex;
                    this.CheckArrowButton(currentInfoDataIndex);
                    //this.RefreshSeasonInfo(currentInfoDataIndex);
                });

            var networkManager = GameScene.Instance.NetworkManager;
            CodeDto dto = new CodeDto(pB);
            RequestDto<CodeDto> requestDto =
               new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
            networkManager.GetScoreRank100(requestDto, (response) =>
            {
                LoadingIndicator.Hide();
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    GameStorage.ScoreModeStorage.SeasonRank100 = response.data;                    
                }
            });

            this.CheckArrowButton(currentInfoDataIndex);


            StartCoroutine(JumpIndex());
        }
       
        private IEnumerator JumpIndex()
        {
            yield return null;

            if (!isFirstSeason)
            {
                this.seasonInfoScrollView.Scroller.JumpToDataIndex(1, 0, 0, false);

                currentInfoDataIndex = 1;
                this.CheckArrowButton(currentInfoDataIndex);
            }
        }

        private void CheckArrowButton(int index)
        {
            if (index == 0)
            {
                this.leftButton.gameObject.SetActive(false);
                this.rightButton.gameObject.SetActive(true);
            }
            else
            {
                this.leftButton.gameObject.SetActive(true);
                this.rightButton.gameObject.SetActive(false);
            }

            if (!isFirstSeason)
            {
                if (index == 0)
                {
                    this.stageObj.gameObject.SetActive(false);
                    this.footerObj.gameObject.SetActive(false);
                    this.finishText.gameObject.SetActive(true);

                }
                else
                {
                    this.stageObj.gameObject.SetActive(true);
                    this.footerObj.gameObject.SetActive(true);
                    this.finishText.gameObject.SetActive(false);
                }
            }
            else
            {
                this.stageObj.gameObject.SetActive(true);
                this.footerObj.gameObject.SetActive(true);
                this.finishText.gameObject.SetActive(false);
            }
        }

        SeasonInfoCellView.Params GetSeasonInfoParam(int dataIndex)
        {
            //Params pB = this.paramBuffer as Params;

            SeasonInfoCellView.Params param = new SeasonInfoCellView.Params();

            int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
            var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);

            if (GameStorage.ScoreModeStorage.LastExpiredSeason != null)
            {
                if (dataIndex == 0)
                {
                    param.viewState = SeasonInfoCellView.ViewState.Finish;
                    code = GameStorage.ScoreModeStorage.LastExpiredSeason.Code;
                    data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);
                }
                else
                {
                    if (SBTime.Instance.ServerTime > data.DT_StartAt && SBTime.Instance.ServerTime < data.DT_EndAt)
                    {
                        param.viewState = SeasonInfoCellView.ViewState.Playing;

                        // 이전시즌 보상 받았는지 체크해서 Reward 상태로 추가 구현 필요.
                        // 3시즌부터 시작한사람은 어떻게 처리 되지?

                        var lastRankingData =
                            GameStorage.ScoreModeStorage.GetSeasonScoreRankData(GameStorage.ScoreModeStorage
                                .LastExpiredSeason.Code);

                        if (!GameStorage.ScoreModeStorage.CheckSeasonReward(GameStorage.ScoreModeStorage
                                .LastExpiredSeason.Code) && (lastRankingData != null && lastRankingData.rank != -1))
                        {
                            param.viewState = SeasonInfoCellView.ViewState.Reward;
                        }
                    }
                    else if (SBTime.Instance.ServerTime > data.DT_StartAt &&
                             SBTime.Instance.ServerTime < data.DT_AdjustEndAt)
                    {
                        param.viewState = SeasonInfoCellView.ViewState.Adjust;
                    }
                }
            }
            else
            {
                if (SBTime.Instance.ServerTime > data.DT_StartAt && SBTime.Instance.ServerTime < data.DT_EndAt)
                {
                    param.viewState = SeasonInfoCellView.ViewState.Playing;
                }
                else if (SBTime.Instance.ServerTime > data.DT_StartAt &&
                         SBTime.Instance.ServerTime < data.DT_AdjustEndAt)
                {
                    param.viewState = SeasonInfoCellView.ViewState.Adjust;
                }
                else
                {
                    param.viewState = SeasonInfoCellView.ViewState.Finish;
                }
            }


            param.background = TextureController.GetTexturePath(data.GetEventResourceByTitleImage());

            param.seasonTitle = LocaleController.GetLocale(data.GetEventLocaleByNameLocale());

            param.playPeriod = LocaleController.GetSystemLocale(401) + data.DT_StartAt.ToString("yyyy.MM.dd HH:mm") +
                               " ~ " + data.DT_EndAt.ToString("yyyy.MM.dd HH:mm");
            param.adjustPeriod = LocaleController.GetSystemLocale(402) + data.DT_EndAt.ToString("yyyy.MM.dd HH:mm") +
                                 " ~ " + data.DT_AdjustEndAt.ToString("yyyy.MM.dd HH:mm");

            param.adjustText = LocaleController.GetSystemLocale(407);
            param.receiveText = LocaleController.GetSystemLocale(404);
            param.finishText = LocaleController.GetSystemLocale(406);
            param.infoText = LocaleController.GetSystemLocale(403);

            return param;
        }

        public void OnClickSeasonReward()
        {
            //Params param = this.paramBuffer as Params;

            var data = GameStorage.ScoreModeStorage.LastExpiredSeason;

            LoadingIndicator.Show();

            var networkManager = GameScene.Instance.NetworkManager;

            CodeDto dto = new CodeDto(data.Code);

            RequestDto<CodeDto> requestDto =
                new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
            networkManager.SeasonReward(requestDto, (response) =>
            {
                LoadingIndicator.Hide();
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    //this.Hide();
                    ViewController.OpenRewardPopup(response.data, () =>
                    {
                        //this.Show();
                        GameStorage.ItemStorage.GetReward(response.data);
                    });

                    GameStorage.ScoreModeStorage.AddSeasonReward(data.Code);

                    this.seasonInfoScrollView.Scroller.RefreshActiveCellViews();
                }
                else
                {

                }
            });
        }

        private void OnClickSeasonDetailButton(ScoreModeInfoSon scoreModeInfo)
        {
            int eventResourceCode = scoreModeInfo.TitleImage;
            string resourceFilePath = AssetPathController.PATH_FOLDER_ASSETS +
                                      LocaleController.GetEventResource(eventResourceCode);

            WWWFile.DownloadPath seasonBackgroundTextureDownloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes,
                String.Empty,
                resourceFilePath
            );

            string bannerTexture = GameStorage.ScoreModeStorage.GetBannerTexturePath(scoreModeInfo.Code);
            WWWFile.DownloadPath bannerTextureFilePath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes,
                String.Empty,
                bannerTexture
            );

            var networkManager = GameScene.Instance.NetworkManager;

            CodeDto dto = new CodeDto(scoreModeInfo.Code);

            LoadingIndicator.Show();
            RequestDto<CodeDto> requestDto =
                new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
            //this.Hide();
            networkManager.GetScoreRank100(requestDto, (response) =>
            {
                LoadingIndicator.Hide();
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    GameStorage.ScoreModeStorage.SeasonRank100 = response.data;

                    SeasonDetailPopup.Params p = new SeasonDetailPopup.Params();
                    p.scoreModeInfoCode = scoreModeInfo.Code;
                    p.data = scoreModeInfo;
                    //p.parentPopup = mainSceneView.gameObject;
                    p.seasonBackgroundTextureDownloadPath = seasonBackgroundTextureDownloadPath;
                    p.rewardBannerTextureDownloadPath = bannerTextureFilePath;

                    Popup.Load("Ingame/SeasonDetail/SeasonDetailPopup", p, (popup, result) =>
                    {
                    //this.Show();
                });
                }
            });
        }

        public void SeasonInfoLeft()
        {
            if (this.isTween)
                return;

            if (seasonInfoScrollView.Scroller.IsTweening)
                return;

            if (currentInfoDataIndex == 0)
            {
                return;
            }

            currentInfoDataIndex = 0;
            this.isTween = true;
            seasonInfoScrollView.Scroller.JumpToDataIndex(0, 0, 0, false, EnhancedScroller.TweenType.easeInQuad, 0.2f, loopJumpDirection: EnhancedScroller.LoopJumpDirectionEnum.Up, jumpComplete: () =>
            {
                StartCoroutine(ScorllEnd());
            });

            this.CheckArrowButton(currentInfoDataIndex);
            //this.RefreshSeasonInfo(currentInfoDataIndex);
            CommonProcessController.PlayButtonSound();
        }

        IEnumerator ScorllEnd()
        {
            yield return new WaitForSeconds(0.1f);
            this.isTween = false;
        }

        public void SeasonInfoRight()
        {
            if (this.isTween)
                return;

            if (seasonInfoScrollView.Scroller.IsTweening)
                return;

            if (currentInfoDataIndex == 1)
            {
                return;
            }

            currentInfoDataIndex = 1;
            this.isTween = true;
            seasonInfoScrollView.Scroller.JumpToDataIndex(1, 0, 0, false, EnhancedScroller.TweenType.easeInQuad, 0.2f, loopJumpDirection: EnhancedScroller.LoopJumpDirectionEnum.Down, jumpComplete: () =>
            {
                StartCoroutine(ScorllEnd());
            });

            this.CheckArrowButton(currentInfoDataIndex);
            //this.RefreshSeasonInfo(currentInfoDataIndex);
            CommonProcessController.PlayButtonSound();
        }

        //public void RefreshSeasonInfo(int index)
        //{
        //    if (!isFirstSeason)
        //    {
        //        if (index == 0)
        //        {
        //            Params param = new Params();
        //            param.scoreModeInfoCode = GameStorage.ScoreModeStorage.LastExpiredSeason.Code;
        //            this.RefreshUserInfoView(param);
        //        }
        //        else
        //        {
        //            Params param = this.paramBuffer as Params;
        //            this.RefreshUserInfoView(param);
        //        }
        //    }
        //}

        public void OnClickAllClearReward()
        {
            CommonProcessController.PlayButtonSound();
            //Params param = this.paramBuffer as Params;

            LoadingIndicator.Show();

            var networkManager = GameScene.Instance.NetworkManager;
            var param = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
            CodeDto dto = new CodeDto(param);

            RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
            networkManager.AllClearReward(requestDto, (response) =>
            {
                LoadingIndicator.Hide();
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                //this.Hide();
                ViewController.OpenRewardPopup(response.data, () =>
                    {
                    //this.Show();
                    GameStorage.ItemStorage.GetReward(response.data);
                    });

                    GameStorage.ScoreModeStorage.AddAllClearReward(param);
                    this.SetRewardButton(param);
                }
                else
                {

                }
            });
        }

        public void SetRewardButton(int p)
        {
            var stageDataList = SBDataSheet.Instance.ScoreModeInfoSon[p].GetSeasonStage();

            var stageScoreData = GameStorage.ScoreModeStorage.GetSeasonScoreRankData(p);

            bool isAllClearReward = true;

            if (stageScoreData != null && stageScoreData.stages != null)
            {
                for (int i = 0; i < stageDataList.Count; i++)
                {
                    var stage = stageScoreData.stages.FirstOrDefault(x => x.stage == i + 1);
                    if (stage == null)
                    {
                        isAllClearReward = false;
                        break;
                    }
                    else
                    {
                        if (stage.score <= 0)
                        {
                            isAllClearReward = false;
                            break;
                        }
                    }
                }
            }
            else
            {
                isAllClearReward = false;
            }

            if (isAllClearReward)
            {
                if (GameStorage.ScoreModeStorage.CheckAllClearReward(p))
                {
                    this.allClearRewardButton.gameObject.SetActive(false);
                    this.allClearReceivedButton.gameObject.SetActive(true);
                }
                else
                {
                    this.allClearRewardButton.gameObject.SetActive(true);
                    this.allClearRewardButton.interactable = true;

                    this.allClearReceivedButton.gameObject.SetActive(false);
                }
            }
            else
            {
                this.allClearRewardButton.gameObject.SetActive(true);
                this.allClearRewardButton.interactable = false;

                this.allClearReceivedButton.gameObject.SetActive(false);
            }
        }

        public void OnClickShowReward()
        {
            CommonProcessController.PlayButtonSound();
            RewardShowPopup.Params popup = new RewardShowPopup.Params();

            int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
            var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);

            popup.itemParam = new List<RewardItemView.Param>();

            bool isBoxItem = ((ItemDataItemType)data.GetItemProductionByAllClearReward().ItemType == ItemDataItemType.ItemBox || (ItemDataItemType)data.GetItemProductionByAllClearReward().ItemType == ItemDataItemType.ItemRandomBox);

            if (isBoxItem)
            {
                var boxItems = data.GetItemProductionByAllClearReward().GetBoxBundle();

                for (int i = 0; i < boxItems.Count; i++)
                {
                    var item = boxItems[i].GetItemProductionByItemProduction();

                    RewardItemView.Param itemParam = new RewardItemView.Param();
                    itemParam.itemPath = TextureController.GetTexturePath(item.GetItemResourceByIconImage());
                    itemParam.itemName = LocaleController.GetLocale(item.GetItemLocaleByNameLocale());
                    itemParam.count = string.Format("X{0}", boxItems[i].ItemQuantity);

                    popup.itemParam.Add(itemParam);
                }
            }
            else
            {
                RewardItemView.Param itemParam = new RewardItemView.Param();
                itemParam.itemPath = TextureController.GetTexturePath(data.GetItemProductionByAllClearReward().GetItemResourceByIconImage());
                itemParam.itemName = LocaleController.GetLocale(data.GetItemProductionByAllClearReward().GetItemLocaleByNameLocale());
                itemParam.count = string.Format("X{0}", data.Value);

                popup.itemParam.Add(itemParam);
            }

            //popup.iconPath = TextureController.GetTexturePath(data.GetItemProductionByAllClearReward().GetItemResourceByIconImage());
            //popup.count = data.Value.ConvertCommaString();

            //GoodsView.Instance.Hide();
            Popup.Load("RewardShowPopup", popup, (pop, result) =>
            {
            // GoodsView.Instance.Show();
        });
        }

        private void InitLocales(int p)
        {
            this.rightTopHeaderText.text = LocaleController.GetSystemLocale(400);

            int eventLocaleCode = GameStorage.ScoreModeStorage.GetScoreModeInfo(p).AllClearLocale;
            this.footerMissionText.text = LocaleController.GetEventLocale(eventLocaleCode);
            this.footerMissionButtonText.text = LocaleController.GetSystemLocale(416);
            this.finishText.text = LocaleController.GetSystemLocale(406);
        }

        public void PlayTutorialVideo()
        {

            if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(58) && SBDataSheet.Instance.TutorialResource.ContainsCode(58))
            {
                GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(58, () =>
                {

                });
            }

            //switch (CommonProcessController.GetNameString())
            //{
            //    case CommonProcessController.KWONEUNBIINFO:

            //        break;

            //    default:
            //        break;
            //}
        }

        private void SetStageData(int pB)
        {
            int seasonStageBundle = SBDataSheet.Instance.ScoreModeInfoSon[pB].SeasonStage;

            var stageDataList = SBDataSheet.Instance.ScoreModeStageSon.Values
                .ToList()
                .FindAll(x => x.Bundle == seasonStageBundle)        //TODO pB.ScoreMode로 변경
                .ToList();

            List<BeforeStartScroeModeStageScroller.Data> data = new List<BeforeStartScroeModeStageScroller.Data>();

            for (int i = 0; i < stageDataList.Count; i++)
            {
                string fileFullPath = AssetPathController.PATH_FOLDER_ASSETS + stageDataList[i].CollectionAddress;
                SubTask(stageDataList[i], fileFullPath, i);
            }

            //this.stageViewScroller.scoreModePopup = this;
            PuzzleLobbyView puzzleLobbyView = this.mainSceneView as  PuzzleLobbyView;
            this.stageViewScroller.Refresh(data, this);

            void SubTask(ScoreModeStageSon stageData, string stageFullPath, int dataIndex)
            {
                System.IO.FileInfo fi = null;

                BeforeStartScroeModeStageScroller.Data newData = new BeforeStartScroeModeStageScroller.Data();
                newData.headerAreaStageNameHeaderText = LocaleController
                    .GetSystemLocale(411)
                    .Replace("{0}", (dataIndex + 1).ToString());

                var stageScoreData = GameStorage.ScoreModeStorage.GetSeasonScoreRankData(pB);

                int rank1Score = 0;
                int myScore = 0;
                long playtime = 0;
                bool isLock = false;

                if (stageScoreData != null && stageScoreData.stages != null)
                {
                    var stage = stageScoreData.stages.FirstOrDefault(x => x.stage == dataIndex + 1);

                    if (stage != null)
                    {
                        rank1Score = stage.top1Score;
                        myScore = stage.score;
                        playtime = stage.playtime;
                    }
                    else
                    {

                    }
                }

                if (dataIndex == 0)
                {
                    isLock = false;
                }
                else
                {
                    if (stageScoreData != null && stageScoreData.stages != null)
                    {
                        var stage = stageScoreData.stages.FirstOrDefault(x => x.stage == dataIndex);

                        if (stage != null)
                        {
                            if (stage.score <= 0)
                            {
                                isLock = true;
                            }
                            else
                            {
                                isLock = false;
                            }
                        }
                        else
                        {
                            isLock = true;
                        }
                    }
                }
                newData.rank1ScoreHeaderText = LocaleController.GetSystemLocale(413);
                newData.rank1ScoreText = rank1Score.ConvertCommaString();

                newData.myScoreHeaderText = LocaleController.GetSystemLocale(414);
                newData.myScoreText = myScore.ConvertCommaString();

                newData.startButtonText = LocaleController.GetSystemLocale(415);

                newData.missionValueText = string.Format(LocaleController.GetSystemLocale(412), (Math.Truncate(playtime / 1000d)));

                newData.tweenType = Ease.OutQuint;
                newData.collapsedSize = 140;
                newData.expandedSize = 500;

                newData.isExpanded = false;

                newData.stageData = stageData;

                newData.isNotStart = (GetSeasonInfoViewState() == SeasonInfoCellView.ViewState.Adjust);
                newData.isLock = isLock;

                try
                {
                    newData.stageJsonText = System.IO.File.ReadAllText(stageFullPath);

                    fi = new System.IO.FileInfo(stageFullPath);
                    var fileName = System.IO.Path.GetFileName(fi.FullName);

                    string imageFullPath = AssetPathController.PATH_FOLDER_ASSET_THUMBNAILE_IMAGES + System.IO.Path.GetFileNameWithoutExtension(fileName) + ".jpg";
                    if (System.IO.File.Exists(imageFullPath))
                    {
                        WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                            WWWFile.TYPE.Bytes,
                            String.Empty,
                            imageFullPath
                        );

                        TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                        {
                            newData.thumbnailTexture = texture;
                        });
                    }
                    else
                    {

                    }
                }
                catch (System.IO.FileNotFoundException e)
                {
                    SBDebug.LogWarning(e.Message);
                }

                data.Add(newData);
            }

        }

        SeasonInfoCellView.ViewState GetSeasonInfoViewState()
        {
            SeasonInfoCellView.ViewState state = SeasonInfoCellView.ViewState.Playing;

            int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
            var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);

            if (SBTime.Instance.ServerTime > data.DT_StartAt && SBTime.Instance.ServerTime < data.DT_EndAt)
            {
                state = SeasonInfoCellView.ViewState.Playing;
            }
            else if (SBTime.Instance.ServerTime > data.DT_StartAt && SBTime.Instance.ServerTime < data.DT_AdjustEndAt)
            {
                state = SeasonInfoCellView.ViewState.Adjust;
            }
            else
            {
                state = SeasonInfoCellView.ViewState.Finish;
            }

            return state;
        }

        public void OnStartButton(BeforeStartScroeModeStageScroller.Data data)
        {
            BeforeStartScoreModeDetailPopup.Params popupParam = new BeforeStartScoreModeDetailPopup.Params();
            popupParam.scoreModeCode = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
            popupParam.scoreModeStageSon = data.stageData;
            popupParam.thumbnailTexure = data.thumbnailTexture;
            popupParam.stageJsonData = data.stageJsonText;
            popupParam.myHighestScoreStrValue = data.myScoreText;
            popupParam.rank1HighestScoreStrValue = data.rank1ScoreText;

            //popupParam.parentPopup = this;

            Popup.Load("Ingame/BeforeScoreMode/BeforeStartScoreModeDetailPopup", popupParam, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    //popup.OnTriggerOk();
                    InGameController.prevRecordedScoreStrValue = data.myScoreText;
                    lobbyView.OnScoreModeStartBtn();
                }
            });
        }

        private void OnScoreModeStartBtnClicked(int arg, object selfObj)
        {
            if (GameStorage.ScoreModeStorage.NotExpiredSeasons == null || GameStorage.ScoreModeStorage.NotExpiredSeasons.Count < 1)
            {
                ViewController.OpenConfirmPopup("알림", "시즌 플레이 가능 시간이 지났습니다.", (isOk) =>
                {
                //진행중인 스코어모드 다시 계산하고 View Refresh.
                GameStorage.ScoreModeStorage.UpdateDisplayList();
                    this.CheckScoreModeButtonState();
                });
            }

            var data = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];

            if (SBTime.Instance.ServerTime >= data.DT_StartAt && SBTime.Instance.ServerTime <= data.DT_EndAt)
            {

            }
            else
            {
                ViewController.OpenConfirmPopup("알림", "시즌 플레이 가능 시간이 지났습니다.", (isOk) =>
                {
                //진행중인 스코어모드 다시 계산하고 View Refresh.
                GameStorage.ScoreModeStorage.UpdateDisplayList();
                    this.CheckScoreModeButtonState();
                });

                return;
            }

            GameScene.Instance.GoodsView.gameObject.SetActive(false);

            //인게임 진입시작...
            GameScene.Instance.MaskController.OnFadeIn(false, () =>
            {
                List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();
                int loadingImageIndex = UnityEngine.Random.Range(17, 20);
                var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);
                pathList.Add(imagePath);

                TextureController.PreloadTexture(pathList, (result) =>
                {
                //로비로 이동
                IngameDesPopup.Params p = new IngameDesPopup.Params();
                    p.interval = 2f;
                    p.stageLevel = this._nextPlayInfo.stageLevel;
                    p.imagePath = imagePath;

                    SceneController.OpenScene(SceneController.Scene.InGame, () =>
                    {
                        GameScene.Instance.MaskController.OffMask();
                        Popup.Load("Loading/IngameLoadingPopup", p, (popup, result) =>
                        {
                            GameScene.Instance.UnLockBackButton();

                            GameScene.Instance.sceneCam.enabled = false;
                            InGameController.IsInGameCameraOn = true;

                            GoodsView.Instance.canChangeView = true;
                        });
                    });
                });
            });
        }

        public void CheckScoreModeButtonState()
        {

            var lobbyView = this.mainSceneView as PuzzleLobbyView;

            if (SBDataSheet.Instance.GameConfig.ContainsCode(18))
            {
                int state = SBDataSheet.Instance.GameConfig[18].integerValue;
                //신규 모드 활성화 / 비활성화
                //(1 - 활성화 / 2 - 잠금 / 3 - 제거)

                // 안전하게 적용하려고 따로 코드적용. 나중에 정리필요.
                switch (state)
                {
                    case 1:

                        bool isSeasonExist = GameStorage.ScoreModeStorage.CanActivateScoreModeButton();

                        if (isSeasonExist)
                        {
                            var data = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];

                            //lobbyView.SetScoreModeButton(TextureController.GetTexturePath(data.GetEventResourceByButtonImage()));
                        }

                        //if (lobbyView != null)
                        //lobbyView.ScoreModeButtonObj.SetActive(isSeasonExist);

                        break;

                    case 2:

                        bool isExist = GameStorage.ScoreModeStorage.CanActivateScoreModeButton();

                        if (isExist)
                        {
                            var data = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];

                            //lobbyView.SetScoreModeButton(TextureController.GetTexturePath(data.GetEventResourceByButtonImage()));
                        }

                        //if (lobbyView != null)
                        //{
                        //lobbyView.ScoreModeButtonObj.SetActive(isExist);
                        //lobbyView.ScoreModeButtonObj.GetComponent<Button>().interactable = false;
                        //}

                        break;


                    case 3:

                        //if (lobbyView != null)
                        //lobbyView.ScoreModeButtonObj.SetActive(false);

                        break;
                }

            }
            else
            {
                bool isSeasonExist = GameStorage.ScoreModeStorage.CanActivateScoreModeButton();

                if (isSeasonExist)
                {
                    var data = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];

                    //lobbyView.SetScoreModeButton(TextureController.GetTexturePath(data.GetEventResourceByButtonImage()));
                }

                //if (lobbyView != null)
                //lobbyView.ScoreModeButtonObj.SetActive(isSeasonExist);

            }

        }
        //스코어 모드//

        public void LanguageRank(Language language)
        {
            if (language == Language.ko)
            {
                rank_img.sprite = rankImage[0];
            }
            else
            {
                rank_img.sprite = rankImage[1];
            }
        }

        private void OnProfileBtnClicked(int evt, object go)
        {
            //MyInfoPopup.Params p = new MyInfoPopup.Params();
            RenewMyinfoPopup.Params p = new RenewMyinfoPopup.Params();
            p.Code = 2;
            p.nickNameHeaderLocaleCode = 10101;
            p.uidHeaderLocaleCode = 10102;
            p.subPanelHeader1LocaleCode = 10103;
            p.subPanelHeader2LocaleCode = 10104;
            p.leaderCardHeaderLocaleCode = 10113;
            p.magazineHeaderLocaleCode = 10114;
            p.cardInvenHeaderLocaleCode = 10107;
            p.haveCardNumberTextLocaleCode = 10108;
            p.inventoryStatusTextLocaleCode = 10109;
            p.gameConfigButtonLocaleCode = 10110;
            //p.totalCardCode = 10208;
            p.profileChange = 10112;
            p.businessCardChange = 10111;

            p.cardParams = this.GetLeaderCardParam();

            int magazineDelegateCode = GameStorage.PlayerStorage.GetDelegatePicture;
            MagazineKind kind = GameStorage.PlayerStorage.GetDelegatePictureKind;

            if (magazineDelegateCode != 0)
            {
                if (kind == MagazineKind.STAGE)
                {
                    var magazineResource = SBDataSheet.Instance
                        .StageMagazinePicture[magazineDelegateCode]
                        .GetMagazineResourceBySmallImage();

                    p.magazinePath = TextureController.GetTexturePath(magazineResource);
                }
                else
                {
                    var magazineResource = SBDataSheet.Instance
                     .SpecialMagazinePicture[magazineDelegateCode]
                     .GetMagazineResourceBySmallImage();

                    p.magazinePath = TextureController.GetTexturePath(magazineResource);
                }
            }
            else
            {
                p.magazinePath = null;
            }

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_profile", 1);

            // 팝업 접근 
            // 테스트용 

            //Popup.Load("Profile/testProfile", p, (popup, result) => { });

            List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();
            ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            int equipedProfile = playerStorage.EquipedProfile;

            var profileImagePath = profileStorage.GetProfileImagePath(equipedProfile);
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, profileImagePath);
            if (profileImagePath != null)
            {

                // var imagePath = TextureController.GetTexturePath();
                pathList.Add(downloadPath);
            }
            LoadingIndicator.Show();
            TextureController.PreloadTexture(pathList, (result) =>
            {
                LoadingIndicator.Hide();
                Popup.Load("Profile/RenewMyinfoPopup", p, (popup, result) => {
                });
            });
        }

        List<MyCardMainLeaderView.Param> GetLeaderCardParam()
        {
            List<MyCardMainLeaderView.Param> param = new List<MyCardMainLeaderView.Param>();

            for (int i = 0; i < 9; i++)
            {
                MyCardMainLeaderView.Param leader = new MyCardMainLeaderView.Param();

                var cards = GameStorage.MyCardStorage.BestLeaderCards;

                if (i < cards.Count)
                {
                    if (cards[i] != null)
                    {
                        leader.isEquip = true;
                        leader.grade = cards[i].grade;
                        leader.cardParam = ViewController.GetSmallCardView(cards[i]);
                        leader.skillIcon = cards[i].GetSkillIconPath(cards[i].grade);
                    }
                    else
                    {
                        leader.isEquip = false;
                    }
                }
                else
                {
                    leader.isEquip = false;
                }

                param.Add(leader);
            }

            return param;
        }
    }
}
