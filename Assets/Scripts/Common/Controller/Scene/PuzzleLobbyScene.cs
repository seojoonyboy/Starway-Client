using Artistar.Puzzle.Core;
using com.snowballs.SWHJ.client.model;
using Snowballs.Client.view;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.Foundation;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Client.view;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleLobbyScene : Scene
{
    [SerializeField] private PuzzleLobbyResolutionController resolutionController;

    [SerializeField] private RoundPortraitView portraitView;

    [SerializeField] private RawImage lobbyBackground;

    [SerializeField] private InfiniteBoxKeyEffect infiniteBoxKey;
    public InfiniteBoxKeyEffect InfiniteBoxKey => this.infiniteBoxKey;

    [SerializeField] private GameObject gameStart;

    [SerializeField] private GameObject box;

    public GameObject keyEnd => this.box;

    public static PuzzleLobbyScene instance = null;

    public static bool lobbySceneGoldEffect = false;

    private PlayerStorage.LoadNextPlayInfoResult _nextPlayInfo;

    [Header("°ÔÀÓ ÁøÀÔ µ¥ÀÌÅÍ")]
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
    [SerializeField] private TextMeshProUGUI hardHeaderText;
    [SerializeField] protected TextMeshProUGUI headerText;
    [SerializeField] private Image headerIcon;
    [SerializeField] private Image hardHeaderIcon;
    [SerializeField] private CardSmallWithSkillView[] cardSmallWithSkillViews;
    [SerializeField] private BoosterItemView[] boosterItemViews;
    [SerializeField] private RawImage[] missionIcons;    

    public enum STATE
    {
        None = 0,
        ResizingCanvas = 1,             //runtime Äµï¿½ï¿½ï¿½ï¿½ ï¿½Ø»ï¿½ ï¿½ï¿½ï¿½ï¿½
        ResizingCanvasFinished = 2,     //ï¿½Ø»ï¿½ ï¿½ï¿½ï¿½ï¿½ ï¿½Ï·ï¿½
        UpdatePlayerInfo = 3,           //ï¿½Ã·ï¿½ï¿½Ì¾ï¿½ ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½Æ®        
        CheckStageModeChangeEvent = 4,
        DateCheck = 5,                  //³¯Â¥°¡ ¹Ù²î¾ú´ÂÁö È®ÀÎ
        UpdateStageButton = 6,
        AckCheck = 7,                   //¹ÌÈ¹µæ º¸»ó Ã³¸®
        CheckTutorialVideo = 8,         //Æ©Åä¸®¾ó ¿µ»ó Ã¼Å©
        Done = 9,                      //¸ðµç Ã³¸® ¿Ï·á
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
        GameScene.Instance.GoodsView.gameObject.SetActive(true);
        this.BindMainViewEvents();

        PuzzleLobbyView lobbyView = mainSceneView as PuzzleLobbyView;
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
        //this.mainSceneView.BindEvent(LobbyView.EVENT.ProfileBtnClicked, this.OnProfileBtnClicked);
        this.mainSceneView.BindEvent(PuzzleLobbyView.EVENT.RankingBtnClicked, this.OnRankingBtnClicked);
        //this.mainSceneView.BindEvent(LobbyView.EVENT.PackageBtnClicked, this.OnPackageBtnClicked);
        //this.mainSceneView.BindEvent(LobbyView.EVENT.PassIconInit, this.OnPassIconInitialized);
        //this.mainSceneView.BindEvent(LobbyView.EVENT.ScoreModeBtnClicked, this.OnScoreModeBtnClicked);
        //this.mainSceneView.BindEvent(LobbyView.EVENT.ScoreModeStartBtnClicked, this.OnScoreModeStartBtnClicked);
        //this.mainSceneView.BindEvent(LobbyView.EVENT.NormalMissionBtnClicked, this.OnNormalMissionBtnClicked);
        //this.mainSceneView.BindEvent(LobbyView.EVENT.EventMissionBtnClicked, this.OnEventMissionBtnClicked);
    }


    private void OnRankingBtnClicked(int arg1, object arg2)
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
                Popup.Load("Ranking/RankingPopup", p, (popup, result) =>
                {

                });
            }
        });
    }

    // ÇÁ·ÎÇÊ Á¤º¸ ÃÊ±âÈ­
    private void ProfileInit()
    {
        GameStorage.Instance.OpenSubStorage(new ProfileStorage());
        GameStorage.Instance.OpenSubStorage(new ProfileSonStorage());
        GameStorage.Instance.OpenSubStorage(new IDCardInfoStorage());

        RoundPortraitView.Params portraitViewParams = new RoundPortraitView.Params();

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();

        int equipedProfile = playerStorage.EquipedProfile;

        LobbyView lobbyView = this.mainSceneView as LobbyView;
        portraitViewParams.onClickCallback = () =>
        {
            lobbyView.OnProfileBtn();
        };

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
                resolutionController.Open((() =>
                {
                    this.StateChange(STATE.ResizingCanvasFinished);
                }));

                if(Screen.height > 2700)
                {
                    this.BeforeStart.GetComponent<RectTransform>().sizeDelta = new Vector2(this.BeforeStart.GetComponent<RectTransform>().sizeDelta.x, -1000);
                }

                this.InitStartButton(lobbyView);
                BeforeStartDate();                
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
                this.CheckTutorialVideo();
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


                lobbySceneGoldEffect = SceneController.previousSceneId == SceneController.Scene.InGame ? false : true;
                //GoodsView ï¿½ï¿½ï¿½ï¿½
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

    //ï¿½ï¿½Æ® È¹ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½Æ®
    IEnumerator ShowHeartIngameGainEffect()
    {
        yield return new WaitForSeconds(0.8f);
        while (true)
        {
            if (!PopupRoot.Instance.IsPopupExist()) { break; }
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
            from.position,
            to.position,
            () =>
            {
                GameStorage.PlayerStorage.StageClearHeartCount = 0;
            });
    }

    // ï¿½ï¿½ï¿½ È¹ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½Æ®
    IEnumerator ShowCoinEffect()
    {
        yield return new WaitForSeconds(1.0f);
        while (true)
        {
            if (!PopupRoot.Instance.IsPopupExist()) { break; }
            yield return new WaitForSeconds(0.2f);
        }
        string countString = string.Format("+{0}", GameStorage.PlayerStorage.StageClearGoldCount.ConvertCommaString());

        GameScene.Instance.GoodsView.ShowGetGold(countString);

        int count = GameStorage.PlayerStorage.StageClearGoldCount / 100;

        if (GameStorage.PlayerStorage.StageClearGoldCount < 1000 && GameStorage.PlayerStorage.StageClearGoldCount > 0)
        {
            count = 5;
        }
        else if (GameStorage.PlayerStorage.StageClearGoldCount < 10000 && GameStorage.PlayerStorage.StageClearGoldCount > 1000)
        {
            count = 10;
        }

        GameScene.Instance.GoodsEffects.GoodsAnimate(
            count,
            TailEffectType.Gold,
            2.0f,
            GameScene.Instance.GoodsView.NormalButtonPos.position,
            GameScene.Instance.GoodsView.GoldIconPos,
             () =>
             {
                 GameStorage.PlayerStorage.StageClearGoldCount = 0;
             }
        );
        GameStorage.PlayerStorage.StageClearGoldCount = 0;
    }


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

        //ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½Æ®ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½Æ®ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½È²
        ItemDto heartUnlimitedItem = GameStorage.Instance.GetStorage<PlayerStorage>()
            .GetHeartUnlimitedItems();
        if ((heartUnlimitedItem == null) && (playerStorage.Heart <= 0))
        {            
            ViewController.OpenBuyHeartPopup(() =>
            {                
                this.blockPanel.SetActive(false);
            });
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
            //ï¿½Î°ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ ï¿½Ãµï¿½...
            CommonProcessController.PlayVoice(AudioController.VoiceBundle.StageStart);

            //ï¿½ï¿½Ä¡ ï¿½ï¿½ï¿½ï¿½...
            LoadingIndicator.Show();

            //ï¿½ï¿½ï¿½ Ã³ï¿½ï¿½
            this.blockPanel.SetActive(true);
            var nextPlayInfo = playerStorage.LoadNextPlayInfo();

            StageStartDto stageStartDto;
            //ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½Æ®ï¿½ï¿½ ï¿½Ö´ï¿½ ï¿½ï¿½ï¿½...
            if (heartUnlimitedItem != null)
            {
                stageStartDto = new StageStartDto(
                    nextPlayInfo.stageMode,
                    nextPlayInfo.stageLevel,
                    StartKind.HEART_INFINITE,
                    (Int32)playerStorage.Heart
                );
            }
            //ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½Æ®ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ ï¿½Ï¹ï¿½ï¿½ï¿½Æ® ï¿½Ò¸ï¿½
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

            //ï¿½Òºï¿½ ï¿½ï¿½ ï¿½ï¿½È­ ï¿½ï¿½ï¿½ï¿½Æ®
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
                        var data = GameStorage.PlayerStorage.PlayerSubDto.items.ToList().Find(x => x.type == (int)ItemDataItemType.ActiveItem && x.connectCode == (int)ActiveItemType.SlotItem1);

                        if (data != null)
                        {
                            StageItemDto dtd = new StageItemDto(data.code, true);
                            usedItems.Add(dtd);
                        }
                        else
                        {
                            var sheetItem = SBDataSheet.Instance.ItemProduction.Values.ToList().Find(x => x.ItemType == (int)ItemDataItemType.ActiveItem && x.ConnectCode == (int)ActiveItemType.SlotItem1);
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
                        var data = GameStorage.PlayerStorage.PlayerSubDto.items.ToList().Find(x => x.type == (int)ItemDataItemType.ActiveItem && x.connectCode == (int)ActiveItemType.SlotItem2);

                        if (data != null)
                        {
                            StageItemDto dtd = new StageItemDto(data.code, true);
                            usedItems.Add(dtd);
                        }
                        else
                        {
                            var sheetItem = SBDataSheet.Instance.ItemProduction.Values.ToList().Find(x => x.ItemType == (int)ItemDataItemType.ActiveItem && x.ConnectCode == (int)ActiveItemType.SlotItem2);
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
                        var data = GameStorage.PlayerStorage.PlayerSubDto.items.ToList().Find(x => x.type == (int)ItemDataItemType.ActiveItem && x.connectCode == (int)ActiveItemType.SlotItem3);

                        if (data != null)
                        {
                            StageItemDto dtd = new StageItemDto(data.code, true);
                            usedItems.Add(dtd);
                        }
                        else
                        {
                            var sheetItem = SBDataSheet.Instance.ItemProduction.Values.ToList().Find(x => x.ItemType == (int)ItemDataItemType.ActiveItem && x.ConnectCode == (int)ActiveItemType.SlotItem3);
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

            //ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½Î½ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ï¿½ Request ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½Ô½ï¿½Å²ï¿½ï¿½.
            requestDto.data.items = usedItems.ToArray();

            List<Int32> skillCodes = new List<Int32>();
            List<MyCardStorage.CardItem> leaderCards = GameStorage.MyCardStorage.LeaderCards;
            foreach (MyCardStorage.CardItem cardItem in leaderCards)
            {
                if (cardItem == null) continue;
                skillCodes.Add(cardItem.cardID);
            }
            //ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½Å³ Ä«ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ï¿½ Request ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½Ô½ï¿½Å²ï¿½ï¿½.
            requestDto.data.skillCards = skillCodes.ToArray();

            //ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½Ã»...
            GameStage.Start(requestDto, respDto =>
            {
                //ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½
                if (respDto.code == (int)ResponseCode.OK)
                {
                    //playerStorageï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½Å³ ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ï¿½Ñ´ï¿½.
                    playerStorage.SetIngameSelectedItems(paymentItems);
                    //IngameController¿¡ ¼±ÅÃÇÑ ½ºÅ×ÀÌÁö Á¤º¸¸¦ Àü´ÞÇÑ´Ù.
                    InGameController.selectedStageNo = respDto.data.stageStartNo;
                    InGameController.selectedStageDto = respDto.data.stage;

                    for (int i = 0; i < consumePayment.Count; i++)
                    {
                        // ï¿½ï¿½È­ ï¿½Òºï¿½.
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
                                CommonProcessController.TrackEvent("StageItem", "stage_useitem", "Normal", stageStartDto.level.ToString(), 1);
                                break;

                            case StageMode.CHALLENGE:
                                CommonProcessController.TrackEvent("StageItem", "stage_useitem", "Challenge", stageStartDto.level.ToString(), 1);
                                break;

                            case StageMode.INFINITE:
                                CommonProcessController.TrackEvent("StageItem", "stage_useitem", "Infinite", stageStartDto.level.ToString(), 1);
                                break;
                            case StageMode.HARD:
                                CommonProcessController.TrackEvent("StageItem", "stage_useitem", "Hard", stageStartDto.level.ToString(), 1);
                                break;
                            case StageMode.STARWAY:
                                CommonProcessController.TrackEvent("StageItem", "stage_useitem", "Starway", stageStartDto.level.ToString(), 1);
                                break;
                        }
                    }

                    CommonProcessController.TrackEvent("StagePlay", "try_stage", CommonProcessController.GetModeString(stageStartDto.mode), stageStartDto.level.ToString(), 1);

                    //ï¿½ï¿½Æ® ï¿½ï¿½ï¿½ï¿½ï¿½Ö±ï¿½ï¿½ Å¬ï¿½ï¿½ Ã³ï¿½ï¿½...
                    if (playerStorage.Heart == ((GameStorage.PlayerStorage.IsSubscription) ? SBDataSheet.Instance.SubscribeBuff[1].GetBuffByBuff().Value + SBDataSheet.Instance.TimeChargeItemInfo[1].ChargeMaxValue : SBDataSheet.Instance.TimeChargeItemInfo[1].ChargeMaxValue))
                    {
                        int heartItemProductionCode = (int)PaymentItem.Heart;
                        int timeChargeInfoCode = SBDataSheet.Instance.UsableItemInfo[heartItemProductionCode].TimeChargeInfo;
                        int chargeTime = SBDataSheet.Instance.TimeChargeItemInfo[timeChargeInfoCode].ChargeTime;
                        string dtoServerTime = SBTime.Instance.ISOServerTime;
                        //DateTime nextDateTime = SBTime.Instance
                        //      .stringToDateTime(dtoServerTime);
                        playerStorage.HeartDto.chargeReferenceTime = SBTime.Instance.UTCServerTime.ToString("o");
                        GameScene.Instance.HeartAutoCharger.CheckCondition();
                    }

                    CommonProcessController.TrackEvent("Economy", "use_heart", "StartPopup", value: 1);


                    GameStorage.PlayerStorage.UpdateItem(respDto.data.item.items);
                    //ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ response ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½Æ®ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½ï¿½Ñ´ï¿½.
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
                        SBDebug.LogWarning("GameStage Start ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ Response ï¿½ï¿½ ï¿½ï¿½Æ®ï¿½ï¿½ï¿½ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½ï¿½!!!");
                    }*/

                    Vector3 goal = (GameStorage.StageStorage.IsADMoveCount) ? toAD.position : to.position;

                    goodsEffects.GoodsAnimate(
                        1,
                        TailEffectType.Heart,
                        2.0f,
                        from.position,
                        goal,
                        () =>
                        {
                            this.blockPanel.SetActive(false);
                            //this.result.needSound = false;
                            //base.OnTriggerOk();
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
                //ï¿½ï¿½È­ ï¿½ï¿½ï¿½ï¿½ Response Codeï¿½ï¿½ ï¿½ï¿½ï¿½Þ¹ï¿½ï¿½ï¿½ ï¿½ï¿½ï¿½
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
                else
                {                                        
                }
            });            
        }

        if (blockPanel.activeSelf)
        {
            LoadingIndicator.Hide();
            GameScene.Instance.GoodsView.gameObject.SetActive(false);
            GameScene.Instance.MaskController.OnFadeIn(false, () =>
            {
                List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                int loadingImageIndex = UnityEngine.Random.Range(1, 16);
                var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);
                pathList.Add(imagePath);

                TextureController.PreloadTexture(pathList, (result) =>
                {
                    //·Îºñ·Î ÀÌµ¿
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
    }

    public void OnClickADConfirmButton()
    {
        ItemDto heartUnlimitedItem = GameStorage.Instance.GetStorage<PlayerStorage>()
         .GetHeartUnlimitedItems();

        if (heartUnlimitedItem == null && GameStorage.PlayerStorage.Heart < 1)
        {            
            ViewController.OpenBuyHeartPopup(() =>
            {                
            });
        }
        else
        {
            CommonProcessController.ShowRewardVideo(ADType.Move, (isRewarded) =>
            {
                if (isRewarded)
                {
                    if (heartUnlimitedItem == null && GameStorage.PlayerStorage.Heart < 1)
                    {
                        //°ÔÀÓ ÇÏÆ®°¡ ¾ø¾î °ÔÀÓ ÇÃ·¹ÀÌ°¡ ºÒ°¡ ÆË¾÷ ¶ç¿î´Ù.
                        return;

                    }

                    var networkManager = GameScene.Instance.NetworkManager;

                    SBDebug.Log("CurrentUUID = " + IronSourceManager.Instance.CurrentUUID);

                    ADDto dto = new ADDto((int)ADType.Move, IronSourceManager.Instance.CurrentUUID);
                    RequestDto<ADDto> requestDto = new RequestDto<ADDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    networkManager.ADReward(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            GameStorage.PlayerStorage.UpdateADInfoCount((int)ADType.Move);

                            HistoryDto dto = new HistoryDto("Advertisement", (int)ADType.Move);

                            RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                            var networkManager = GameScene.Instance.NetworkManager;
                            networkManager.Ack(requestDto, ackResponse =>
                            {
                                if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                                {
                                    if (SceneController.currentSceneSceneId == SceneController.Scene.SelectLobby)
                                    {
                                        GameScene.unreceivedADReward.Clear();
                                    }

                                    SBDebug.Log("±¤°í º¸»ó ¿Ï·á!!!!!!");

                                    // ¾òÀº »óÇ°À» ¼ÂÆÃÇÑ´Ù.
                                    GameStorage.ItemStorage.GetReward(response.data);

                                    GameStorage.StageStorage.IsADMoveCount = true;
                                    this.OnClickNormalConfirmBtn();
                                }
                                else
                                {
                                    // º¸»ó Ack ½ÇÆÐ.
                                    SBDebug.Log("ADReward Ack Fail.");
                                }
                            });
                        }
                        else
                        {
                            // º¸»ó ¿äÃ» ½ÇÆÐ.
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
            //¹«ÇÑ¸ðµå´Â µµÀü ¸ðµå Áß ¹«ÀÛÀ§ ½ºÅ×ÀÌÁö ÇÏ³ª¸¦ ÇÃ·¹ÀÌÇÑ´Ù.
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
                    this.headerIcon.gameObject.SetActive(false);
                    this.hardHeaderIcon.gameObject.SetActive(true);                                        
                    this.levelHeaderText.text = LocaleController.GetSystemLocale(hardLocaleCode);

                    this.hardHeaderText.text = !string.IsNullOrEmpty(localeHeaderText)
                        ? (headerArgs != null && headerArgs.Length > 0) ? string.Format(localeHeaderText, headerArgs) : localeHeaderText
                        : dummyHeaderText;
                    this.hardHeaderText.gameObject.SetActive(true);
                    this.headerText.gameObject.SetActive(false);
                }
                else
                {
                    this.headerIcon.gameObject.SetActive(true);
                    this.hardHeaderIcon.gameObject.SetActive(false);
                    this.hardHeaderText.gameObject.SetActive(false);
                    this.headerText.text = !string.IsNullOrEmpty(localeHeaderText)
                        ? (headerArgs != null && headerArgs.Length > 0) ? string.Format(localeHeaderText, headerArgs) : localeHeaderText
                        : dummyHeaderText;
                }
                break;
            case StageMode.INFINITE:
                var infiniteLocaleCode = 12002;
                this.levelHeaderText.text = LocaleController.GetSystemLocale(infiniteLocaleCode);
                this.headerText.text = LocaleController.GetSystemLocale(12000).Replace("{0}", "").Trim();
                this.headerIcon.gameObject.SetActive(false);
                this.hardHeaderIcon.gameObject.SetActive(true);
                this.hardHeaderText.text = String.Empty;                
                this.headerText.gameObject.SetActive(false);
                break;
            case StageMode.HARD:                
                this.levelHeaderText.text = LocaleController.GetSystemLocale(hardLocaleCode);
                this.headerIcon.gameObject.SetActive(false);
                this.hardHeaderIcon.gameObject.SetActive(true);
                this.hardHeaderText.text = this.headerText.text;
                this.hardHeaderText.gameObject.SetActive(true);
                this.headerText.gameObject.SetActive(false);
                break;
            case StageMode.CHALLENGE:
                var starwayLocaleCode = 12044;
                this.levelHeaderText.text = LocaleController.GetSystemLocale(starwayLocaleCode);
                this.headerIcon.gameObject.SetActive(false);
                this.hardHeaderIcon.gameObject.SetActive(true);
                this.hardHeaderText.gameObject.SetActive(true);
                this.hardHeaderText.text = this.headerText.text;
                this.headerText.gameObject.SetActive(false);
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
            else if (i == 1) p.mainIconPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemResource[6]);
            else if (i == 2) p.mainIconPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemResource[7]);
            
            p.refresh = () =>
            {
                OnRefreshUnlimited();
            };
            if (GameStorage.PlayerStorage.IsUnlimitedState((PaymentItem)p.code))
            {
                p.state = BoosterItemView.State.Unlimited;
                p.timeFunc = () =>
                {
                    return SBTime.Instance.ServerTime;
                };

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
                CardSmallWithSkillView cardView = this.cardSmallWithSkillViews[i];
                cardView.SetEmptySlot();
            }
        }
        else
        {
            for (int i = 0; i < leaderCards.Count; i++)
            {
                this.cardSmallWithSkillViews[i].gameObject.SetActive(true);
                CardSmallWithSkillView cardView = this.cardSmallWithSkillViews[i];
                if (leaderCards[i] == null)
                {
                    cardView.SetEmptySlot();
                }
                else
                {
                    cardView.Reset();

                    MyCardStorage.CardItem cardItem = new MyCardStorage.CardItem(leaderCards[i].Raw);
                    var cardViewParam = ViewController.GetSmallCardView(cardItem);

                    cardView.Refresh(cardViewParam);

                    CardSmallWithSkillView.Params cardParam = new CardSmallWithSkillView.Params();

                    int cardID = leaderCards[i].CardData.Code;

                    //ÇØ´ç CardIDÀÇ SkillSetÀ» Ã£´Â´Ù.
                    List<CardSkillSetSon> cardSkillSet = SBDataSheet.Instance
                        .CardInfoSon[cardID].GetCardSkillSet();

                    //SkillSet¿¡¼­ ³» µî±Þ¿¡ ÇØ´çÇÏ´Â Skill Á¤º¸¸¦ Ã£´Â´Ù.
                    CardSkillSetSon targetSkillSet = cardSkillSet.Find(
                        x => x.GradeType == (int)leaderCards[i].grade
                    );

                    Snowballs.Sheets.Data.CardSkill cardSkill = targetSkillSet.GetCardSkillBySkillType();

                    cardParam.skillCode = cardSkill.Code;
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
                            Debug.Log("Image¸¦ Ã£À» ¼ö ¾øÀ½. path : " + fileAddress);
                        }
                        cardView.Refresh(cardParam);
                    });
                }
            }

            for (int i = leaderCards.Count; i < 3; i++)
            {
                this.cardSmallWithSkillViews[i].gameObject.SetActive(true);
                CardSmallWithSkillView cardView = this.cardSmallWithSkillViews[i];
                cardView.SetEmptySlot();
            }
        }
    }
    
    private void InitStartButton(PuzzleLobbyView lobbyView)
    {
        PlayerStorage.LoadNextPlayInfoResult nextPlayInfo = null;
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

        //playerDto.stages = ½ºÅ×ÀÌÁö ÇöÀç ÁøÇà »óÈ²
        //[Å¸ÀÌÆ² -> ·Îºñ]·Î ÁøÀÔÇÑ »óÈ²ÀÌ¶ó¸é ÇöÀç ÁøÇà »óÈ²À¸·Î ¼¼ÆÃÇÑ´Ù!
        //[ÀÎ°ÔÀÓ -> ·Îºñ]·Î ÁøÀÔÇÑ »óÈ²ÀÌ¶ó¸é ´ÙÀ½ ½ºÅ×ÀÌÁö¸¦ Ã£´Â´Ù!
        if (SceneController.previousSceneId == SceneController.Scene.InGame)
        {
            //[ÀÎ°ÔÀÓ -> ·Îºñ]·Î µ¹¾Æ¿Â »óÈ²
            //Å¬¸®¾î¸¦ ÇÏ°í µ¹¾Æ¿Â °æ¿ì ´ÙÀ½ ½ºÅ×ÀÌÁö¸¦ Ã£¾Æ ¼¼ÆÃÇÑ´Ù.
            //Å¬¸®¾î°¡ ¾Æ´Ñ °æ¿ì ÇöÀç ½ºÅ×ÀÌÁö¸¦ Ã£¾Æ ¼¼ÆÃÇÑ´Ù.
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
            //·Îºñ·Î Áß°£¿¡ ºüÁ®³ª°£ °æ¿ì
            else
            {
                nextPlayInfo = playerStorage.LoadNextPlayInfo();
            }
        }
        else
        {
            //[Å¸ÀÌÆ² -> ·Îºñ]·Î ÁøÀÔÇÑ »óÈ²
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
            buttonParam.stageDifficult = SBDataSheet.Instance.StageInfo[this._nextPlayInfo.stageLevel].StageDifficult;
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
        if (this._requestUnReceivedRewardsCoroutine != null) CoroutineTaskManager.RemoveTask(this._requestUnReceivedRewardsCoroutine);
        this._requestUnReceivedRewardsCoroutine = CoroutineTaskManager.AddTask(Task());

        IEnumerator Task()
        {
            yield return RequestUnreceivedStageRewardTask();
            yield return RequestUnreceivedDailyRewards();
            yield return RequestUnreceivedPassRewards();
            yield return RequestUnreceivedADRewards();
            yield return RequestUnreceivedCardGachaRewards();

            // »ç¿ë°¡´É ÇÑ ºÎºÐÀÌÁö¸¸ QA°¡ ÇÊ¿äÇÑ ºÎºÐÀÌ¶ó ÀÏ´Ü ÁÖ¼®.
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
                                var targetItem = GameScene.unreceivedStageReward.Find(x => x.value == invokeDto.value);
                                if (targetItem != null) GameScene.unreceivedStageReward.Remove(targetItem);

                                GameStorage.ItemStorage.GetReward(responseDto.data);
                                isFinished = true;

                                SBDebug.Log("<color=red>[INVOKE] ÀÎ°ÔÀÓ ¹Ì¼ö·É º¸»ó ¼ö·É ¿Ï·á</color>");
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
                                var targetItem = GameScene.unreceivedDailyBonusReward.Find(x => x.value == invokeDto.value);
                                if (targetItem != null) GameScene.unreceivedDailyBonusReward.Remove(targetItem);

                                GameStorage.ItemStorage.GetReward(responseDto.data);
                                isFinished = true;

                                SBDebug.Log("<color=red>[INVOKE] ÀÏÀÏÃâ¼® ¹Ì¼ö·É º¸»ó ¼ö·É ¿Ï·á</color>");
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
                                var targetItem = GameScene.unreceivedPassReward.Find(x => x.value == invokeDto.value);
                                if (targetItem != null) GameScene.unreceivedPassReward.Remove(targetItem);

                                GameStorage.ItemStorage.GetReward(responseDto.data);
                                isFinished = true;

                                SBDebug.Log("<color=red>[INVOKE] ÆÐ½º ¹Ì¼ö·É º¸»ó ¼ö·É ¿Ï·á</color>");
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

                                SBDebug.Log("<color=red>[INVOKE] ÀÎ°ÔÀÓ ¹Ì¼ö·É º¸»ó ¼ö·É ¿Ï·á</color>");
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
                                var targetItem = GameScene.unreceivedCardGachaReward.Find(x => x.value == invokeDto.value);
                                if (targetItem != null) GameScene.unreceivedCardGachaReward.Remove(targetItem);

                                SBDebug.Log("<color=red>[INVOKE] ÀÎ°ÔÀÓ ¹Ì¼ö·É º¸»ó ¼ö·É ¿Ï·á</color>");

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
                                var targetItem = GameScene.unreceivedEtcReward.Find(x => x.resource == invokeDto.resource && x.value == invokeDto.value);
                                if (targetItem != null) GameScene.unreceivedEtcReward.Remove(targetItem);

                                SBDebug.Log("<color=red>[INVOKE] ÀÎ°ÔÀÓ ¹Ì¼ö·É º¸»ó ¼ö·É ¿Ï·á</color>");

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
        SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.NORMAL_CARD_DECK, EquipKind.NORMAL_CARD, valueDtoList.ToArray());

        RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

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
                // ¿¹¿Ü Ã³¸® ÇÊ¿ä.
                // ÆË¾÷À» ¶ç¿ì´ø°¡
            }
        });
    }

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
            //SB_TUTORIAL ·¹º§ÀÌ 1ÀÌ°í Code 50ÀÇ Æ©Åä¸®¾ó ¿µ»óÀ» ¾Èº» »óÅÂ -> Æ©Åä¸®¾ó Àç»ý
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
            //SB_TUTORIAL ·¹º§ÀÌ 2ÀÌ°í Code 51 Æ©Åä¸®¾ó ¿µ»óÀ» ¾Èº» »óÅÂ -> Æ©Åä¸®¾ó Àç»ý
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
}
