using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.view;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

    [SerializeField] private GameObject BeforeStart;
    [SerializeField] private GameObject middle;
    [SerializeField] private GameObject adConfirmButton;
    [SerializeField] private GameObject blockPanel;
    [SerializeField] private BoosterItemView[] boosterItemViews;

    public enum STATE
    {
        None = 0,
        ResizingCanvas = 1,             //runtime 캔버스 해상도 대응
        ResizingCanvasFinished = 2,     //해상도 대응 완료
        UpdatePlayerInfo = 3,           //플레이어 정보 업데이트        
        CheckStageModeChangeEvent = 4,
        DateCheck = 5,                  //날짜가 바뀌었는지 확인
        UpdateStageButton = 6,        
        CheckTutorialVideo = 7,         //튜토리얼 영상 체크
        Done = 8,                      //모든 처리 완료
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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    // 프로필 정보 초기화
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
                    this.BeforeStart.GetComponent<RectTransform>().sizeDelta = new Vector2(this.BeforeStart.GetComponent<RectTransform>().sizeDelta.x, -600);
                }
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
                //this.InitStartButton(lobbyView);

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


                lobbySceneGoldEffect = SceneController.previousSceneId == SceneController.Scene.InGame ? false : true;
                //GoodsView 갱신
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

    //하트 획득 이펙트
    IEnumerator ShowHeartIngameGainEffect()
    {
        yield return new WaitForSeconds(1.0f);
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

    // 골드 획득 이펙트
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

        //무제한 하트도 없고 하트도 부족한 상황
        ItemDto heartUnlimitedItem = GameStorage.Instance.GetStorage<PlayerStorage>()
            .GetHeartUnlimitedItems();
        if ((heartUnlimitedItem == null) && (playerStorage.Heart <= 0))
        {
            LoadingIndicator.Hide();
            ViewController.OpenBuyHeartPopup(() =>
            {
                LoadingIndicator.Show();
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
            //인게임 진입 시도...
            CommonProcessController.PlayVoice(AudioController.VoiceBundle.StageStart);

            //터치 막고...
            LoadingIndicator.Show();

            //블록 처리
            this.blockPanel.SetActive(true);
            var nextPlayInfo = playerStorage.LoadNextPlayInfo();

            StageStartDto stageStartDto;
            //무제한 하트가 있는 경우...
            if (heartUnlimitedItem != null)
            {
                stageStartDto = new StageStartDto(
                    nextPlayInfo.stageMode,
                    nextPlayInfo.stageLevel,
                    StartKind.HEART_INFINITE,
                    (Int32)playerStorage.Heart
                );
            }
            //무제한 하트가 없는 일반하트 소모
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

            //소비 할 재화 리스트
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

            //사용할 부스터 아이템 목록을 Request 정보에 포함시킨다.
            requestDto.data.items = usedItems.ToArray();

            List<Int32> skillCodes = new List<Int32>();
            List<MyCardStorage.CardItem> leaderCards = GameStorage.MyCardStorage.LeaderCards;
            foreach (MyCardStorage.CardItem cardItem in leaderCards)
            {
                if (cardItem == null) continue;
                skillCodes.Add(cardItem.cardID);
            }
            //장착할 스킬 카드 목록을 Request 정보에 포함시킨다.
            requestDto.data.skillCards = skillCodes.ToArray();

            //시작 요청...
            GameStage.Start(requestDto, respDto =>
            {
                //정상 진입
                if (respDto.code == (int)ResponseCode.OK)
                {
                    //playerStorage에 사용할 스킬 목록 저장한다.
                    playerStorage.SetIngameSelectedItems(paymentItems);

                    LoadingIndicator.Hide();

                    //IngameController에 선택한 스테이지 정보를 전달한다.
                    InGameController.selectedStageNo = respDto.data.stageStartNo;
                    InGameController.selectedStageDto = respDto.data.stage;

                    for (int i = 0; i < consumePayment.Count; i++)
                    {
                        // 재화 소비.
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

                    //하트 보여주기용 클라 처리...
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
                    //프로토콜 response 값으로 하트를 갱신한다.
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
                        SBDebug.LogWarning("GameStage Start 프로토콜 Response 에 하트정보가 없음!!!");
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
                //재화 부족 Response Code를 전달받은 경우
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
                            //OnTriggerX();
                        }
                        else
                        {
                            //OnTriggerX();
                        }
                    });
                }
                else
                {
                    LoadingIndicator.Hide();
                    //this.OnTriggerX();
                }
            });
        }
    }
}
