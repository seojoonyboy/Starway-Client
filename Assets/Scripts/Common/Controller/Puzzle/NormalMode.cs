using Artistar.Puzzle.Core;
using Newtonsoft.Json.Linq;
using Snowballs.Client.Controller;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Client.View;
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

namespace Snowballs.Client.View.Puzzle
{
    public class NormalMode : View
    {
        public PlayerStorage.LoadNextPlayInfoResult _nextPlayInfo;
        public GameObject gameStart;
        public GameObject middle;
        public GameObject adConfirmButton;
        [SerializeField] private GameObject blockPanel;
        [SerializeField] private TextMeshProUGUI missionHeaderText; // 나중에 삭제 사용안함
        [SerializeField] private TextMeshProUGUI subHeaderText;
        [SerializeField] private TextMeshProUGUI normalButtonText; // 이제 사용안함 나중에 삭제
        [SerializeField] private TextMeshProUGUI plusButtonSubText; // 나중에 삭제 사용안함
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
     

        [Header("StarBox")]
        [SerializeField] private GameObject starBox;
        [SerializeField] private GameObject starBoxRedDot;
        [SerializeField] private TextMeshProUGUI starBoxRedCount;
        [SerializeField] private TextMeshProUGUI starBoxGaugeCount;
        [SerializeField] private Image starBoxGauge;
        [SerializeField] private GameObject starBoxEffect;


        public class StarBoxParam
        {
            public string gaugeText;
            public float gaugeValue;
            public bool isOpenAvaliable;
            public string redDotNumber;
            public bool isEffect;
        }

        public void BeforeStartDate()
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
                    this.hardHeaderText.text = String.Empty;
                    this.headerText.gameObject.SetActive(false);
                    this.infiniteBox.SetActive(true);
                    break;
                case StageMode.HARD:
                    this.levelHeaderText.text = stageModeOnText.text = stageModeOffText.text = LocaleController.GetSystemLocale(hardLocaleCode);
                    this.hardHeaderText.text = this.headerText.text;
                    this.headerText.gameObject.SetActive(false);
                    this.infiniteBox.SetActive(false);
                    break;
                case StageMode.CHALLENGE:
                    var starwayLocaleCode = 12044;
                    this.levelHeaderText.text = stageModeOnText.text = stageModeOffText.text = LocaleController.GetSystemLocale(starwayLocaleCode);
                    this.headerText.gameObject.SetActive(false);
                    this.infiniteBox.SetActive(false);
                    break;
            }

        }


        public void RefreshStarBoxButton(StarBoxParam param)
        {
            this.starBoxRedDot.SetActive(param.isOpenAvaliable);
            this.starBoxRedCount.text = param.redDotNumber;

            this.starBoxGauge.fillAmount = param.gaugeValue;
            this.starBoxGaugeCount.text = param.gaugeText;

            this.starBoxEffect.SetActive(param.isEffect);
        }

        //일반 모드 시작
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
                                    //this.CheckTutorial();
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
        //일반 모드 시작


        //일반 모드 광고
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
        //일반 모드 광고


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

        public void InitLeaderCards()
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
                        PuzzleCard.Params cardParam = new PuzzleCard.Params();
                        cardView.OnRefresh(cardParam, true);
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

                            cardView.OnRefresh(cardParam, true);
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

                    InitLeaderCards();
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요.
                    // 팝업을 띄우던가
                }
            });
        }

    }
}

