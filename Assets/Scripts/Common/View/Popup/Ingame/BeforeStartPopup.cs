using System;
using System.Collections.Generic;
using System.Linq;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using NaughtyAttributes;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BeforeStartPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("일반모드(하드,무한,스타웨이) 시작 전 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("여러가지의 프리팹이 사용되지만 기존 프리팹에서 변경이 되있어 그냥 다 바꾸시는게 괜찮을거 같습니다..\nSpriteMulti가 종종 사용됩니다." +
             "\n해상도 대응이 되어있어서 Rect 관련 수정 할 때는 물어보시면 좋을 것 같습니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private RectTransform stretchedFooterPanel;
    [SerializeField] private TextMeshProUGUI subHeaderText;
    [SerializeField] private TextMeshProUGUI levelHeaderText;
    [SerializeField] private TextMeshProUGUI missionHeaderText;
    [SerializeField] private RawImage[] missionIcons;
    [SerializeField] private BoosterItemView[] boosterItemViews;
    
    [Header("하단 버튼 관련")]
    [SerializeField] private Button confirmButton, adConfirmButton;
    [SerializeField] private TextMeshProUGUI normalButtonText, plusButtonText, plusButtonSubText, autoEquipText;

    [SerializeField] private CardSmallWithSkillView[] cardSmallWithSkillViews;
    [SerializeField] private GameObject hardIcon_kr;
    [SerializeField] private GameObject hardIcon_en;

    //[SerializeField] private Image background;
    //[SerializeField] private Sprite[] backgrounds;

    //---------------ATEEZINFO----------------------//
    [SerializeField] private Image headerIcon;
    [SerializeField] private Sprite[] headerIcons;

    [SerializeField] private Image headerImage;
    [SerializeField] private Sprite[] headers;

    [SerializeField] private Image missionBG;
    [SerializeField] private Sprite[] missions;

    [SerializeField] private Image BoosterBG;
    [SerializeField] private Sprite[] Boosters;

    [SerializeField] private GameObject hardImage;
    [SerializeField] private Image infiniteImage;
    //---------------ATEEZINFO----------------------//

    //------------------KWONEUNBIINFO---------------//
    
    [SerializeField] private Image hardHeaderIcon;
    [SerializeField] private TextMeshProUGUI hardHeaderText;

    //------------------KWONEUNBIINFO---------------//

    [SerializeField] private GameObject middle;

    [SerializeField] private GameObject blockPanel; //터치 방지용

    

    //public Ease ease; //하트 이동 테스트
    public new class Params : Popup.Params
    {
        public MissionData[] missionDatas;
        public int stageDifficult;

        public string playerLocale;
        public StageMode stageMode;

        public bool isADAvailable;        
    }

    public class MissionData
    {
        public Texture2D missionIconTexture;
        public int amount;

        public MissionData(Texture2D missionIconTexture, int amount)
        {
            this.missionIconTexture = missionIconTexture;
            this.amount = amount;
        }
    }

    public override void OnOpen()
    {
        this.InitLocalizeTextSettings();
        
        this.viewMode = GoodsView.ViewMode.HeartGoldDia;
        
        Input.multiTouchEnabled = false;

        base.OnOpen();

        missionHeaderText.text = LocaleController.GetSystemLocale(320);
        if (this.IsLocaleOpened())
        {
            subHeaderText.text = this.GetSystemLocale(12003);

            normalButtonText.text = this.GetSystemLocale(12004);
            plusButtonText.text = this.GetSystemLocale(12004);
            plusButtonSubText.text = this.GetSystemLocale(12005);
            autoEquipText.text = this.GetSystemLocale(12007);
        }

        this.GetSlotItems();
        this.InitLeaderCards();

        var pB = this.paramBuffer as Params;

        this.adConfirmButton.gameObject.SetActive(pB.isADAvailable);
        if(!this.adConfirmButton.gameObject.activeInHierarchy)
        {
            this.confirmButton.transform.localPosition = new Vector3(0f, this.confirmButton.transform.localPosition.y, 0f);
        }

        //int index = 0;
        for (int i = 0; i < pB.missionDatas.Length; i++)
        {
            if ((pB.missionDatas[i] == null) || (pB.missionDatas[i].missionIconTexture == null))
            {
                this.missionIcons[i].transform.parent
                    .gameObject.SetActive(false);
                continue;
            }

            this.missionIcons[i].texture = pB.missionDatas[i].missionIconTexture;
            this.missionIcons[i].transform.Find("Num")
                .GetComponent<TextMeshProUGUI>().text = pB.missionDatas[i].amount.ToString();
        }
        switch (pB.stageMode)
        {
            case StageMode.NORMAL:
                switch (CommonProcessController.GetNameString())
                {
                    case CommonProcessController.KWONEUNBIINFO:
                        EbNormal(pB);
                        break;
                    default:
                        AtNormal(pB);
                        break;
                }                
                break;
            case StageMode.INFINITE:
                switch (CommonProcessController.GetNameString())
                {
                    case CommonProcessController.KWONEUNBIINFO:
                        EbINFINITE();
                        break;
                    default:
                        AtINFINITE();
                        break;
                }
                break;
            case StageMode.HARD:
                switch (CommonProcessController.GetNameString())
                {
                    case CommonProcessController.KWONEUNBIINFO:
                        EbHARD();
                        break;
                    default:
                        AtHARD();
                        break;
                }
                break;
            case StageMode.CHALLENGE:
                switch (CommonProcessController.GetNameString())
                {
                    case CommonProcessController.KWONEUNBIINFO:
                        EbCHALLENGE();
                        break;
                    default:
                        AtCHALLENGE();
                        break;
                }
                break;
        }
    }

    private void InitLocalizeTextSettings()
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                if (GameStorage.PlayerStorage.Locale == "kr")
                {
                    this.levelHeaderText.GetComponent<RectTransform>().sizeDelta = new Vector2(
                        218.0f,
                        70.66f
                    );
                }
                break;
            
            default:
                this.levelHeaderText.GetComponent<RectTransform>().sizeDelta = new Vector2(
                    260.0f,
                    70.66f
                );
                break;
        }
    }

    void AtNormal(Params pB)
    {
        if (pB.stageDifficult.Equals(2))
        {
            var normalHardLocaleCode = 11997;
            this.levelHeaderText.text = LocaleController.GetSystemLocale(normalHardLocaleCode);
            this.headerIcon.gameObject.SetActive(true);
            this.infiniteImage.gameObject.SetActive(false);
            this.headerIcon.sprite = headerIcons[1];
            this.headerImage.sprite = headers[2];
            this.missionBG.sprite = missions[2];
            this.BoosterBG.sprite = Boosters[2];
        }
        else
        {
            var normalLocaleCode = 11996;
            this.levelHeaderText.text = LocaleController.GetSystemLocale(normalLocaleCode);
            this.headerIcon.gameObject.SetActive(true);
            this.infiniteImage.gameObject.SetActive(false);
            this.headerImage.sprite = headers[0];
            this.missionBG.sprite = missions[0];
            this.BoosterBG.sprite = Boosters[0];
        }
    }

    void EbNormal(Params pB)
    {
        if (pB.stageDifficult.Equals(2))
        {
            var hardLocaleCode = 12043;
            this.levelHeaderText.text = LocaleController.GetSystemLocale(hardLocaleCode);
            this.headerIcon.gameObject.SetActive(false);
            this.hardHeaderIcon.gameObject.SetActive(true);
            string localeHeaderText = this.GetLocaleHeaderText();
            this.hardHeaderText.text = !string.IsNullOrEmpty(localeHeaderText)
                ? (pB.headerArgs != null && pB.headerArgs.Length > 0) ? string.Format(localeHeaderText, pB.headerArgs) : localeHeaderText
                : pB.dummyHeaderText;
            this.hardHeaderText.gameObject.SetActive(true);
            this.headerText.gameObject.SetActive(false);
        }
        else
        {            
            this.headerIcon.gameObject.SetActive(true);
            this.hardHeaderIcon.gameObject.SetActive(false);
            this.hardHeaderText.gameObject.SetActive(false);
        }
    }

    void AtHARD()
    {
        var hardLocaleCode = 11997;
        this.levelHeaderText.text = LocaleController.GetSystemLocale(hardLocaleCode);
        this.headerIcon.gameObject.SetActive(true);
        this.infiniteImage.gameObject.SetActive(false);
        this.headerIcon.sprite = headerIcons[1];
        this.headerImage.sprite = headers[2];
        this.missionBG.sprite = missions[2];
        this.BoosterBG.sprite = Boosters[2];
    }

    void EbHARD()
    {
        var hardLocaleCode = 12043;
        this.levelHeaderText.text = LocaleController.GetSystemLocale(hardLocaleCode);
        this.headerIcon.gameObject.SetActive(false);
        this.hardHeaderIcon.gameObject.SetActive(true);                       
        this.hardHeaderText.text = this.headerText.text;
        this.hardHeaderText.gameObject.SetActive(true);
        this.headerText.gameObject.SetActive(false);

    }

    void AtCHALLENGE()
    {
        var starwayLocaleCode = 11998;
        this.levelHeaderText.text = LocaleController.GetSystemLocale(starwayLocaleCode);
        this.headerIcon.gameObject.SetActive(true);
        this.infiniteImage.gameObject.SetActive(false);
        this.headerIcon.sprite = headerIcons[2];
        this.headerImage.sprite = headers[3];
        this.missionBG.sprite = missions[3];
        this.BoosterBG.sprite = Boosters[3];
    }

    void EbCHALLENGE()
    {
        var starwayLocaleCode = 12044;
        this.levelHeaderText.text = LocaleController.GetSystemLocale(starwayLocaleCode);
        this.headerIcon.gameObject.SetActive(false);
        this.hardHeaderIcon.gameObject.SetActive(true);        
        this.hardHeaderText.gameObject.SetActive(true);
        this.hardHeaderText.text = this.headerText.text;
        this.headerText.gameObject.SetActive(false);

    }

    void AtINFINITE()
    {
        var infiniteLocaleCode = 11999;
        this.levelHeaderText.text = LocaleController.GetSystemLocale(infiniteLocaleCode);
        this.headerText.text = LocaleController.GetSystemLocale(12000).Replace("{0}", "").Trim();
        this.headerIcon.gameObject.SetActive(true);
        this.infiniteImage.gameObject.SetActive(true);
        //this.headerIcon.sprite = headerIcons[0];
        //this.headerImage.sprite = headers[1];
        //this.missionBG.sprite = missions[1];
        //this.BoosterBG.sprite = Boosters[1];
    }

    void EbINFINITE()
    {
        var infiniteLocaleCode = 12002;
        this.levelHeaderText.text = LocaleController.GetSystemLocale(infiniteLocaleCode);
        this.headerText.text = LocaleController.GetSystemLocale(12000).Replace("{0}", "").Trim();
        this.headerIcon.gameObject.SetActive(false);
        this.hardHeaderIcon.gameObject.SetActive(true);
        this.hardHeaderText.text = String.Empty;
        // this.hardHeaderText.text = this.headerText.text;
        this.headerText.gameObject.SetActive(false);
    }

    public override void OnTriggerOk()
    {
        bool[] isSelected = new bool[3]{ false, false, false };
        for (int i = 0; i < this.boosterItemViews.Length; i++)
        {
            isSelected[i] = this.boosterItemViews[i].IsSelected;
        }

        this.result.args = isSelected;
        base.OnTriggerOk();
    }

    public void OnRefreshUnlimited()
    {
        this.GetSlotItems();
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

            if(i == 0) p.mainIconPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemResource[5]);
            else if(i == 1) p.mainIconPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemResource[6]);
            else if(i == 2) p.mainIconPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemResource[7]);

            p.hideListPopup = new List<Popup>();
            p.hideListPopup.Add(this);

            p.refresh = () =>
            {
                OnRefreshUnlimited();
            };
            if(GameStorage.PlayerStorage.IsUnlimitedState((PaymentItem)p.code))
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
                if(p.amount > 0)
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
                CardSmallWithSkillView cardView =  this.cardSmallWithSkillViews[i];
                cardView.SetEmptySlot();
            }
        }
        else
        {
            for (int i = 0; i < leaderCards.Count; i++)
            {
                this.cardSmallWithSkillViews[i].gameObject.SetActive(true);
                CardSmallWithSkillView cardView =  this.cardSmallWithSkillViews[i];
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

                    //해당 CardID의 SkillSet을 찾는다.
                    List<CardSkillSetSon> cardSkillSet = SBDataSheet.Instance
                        .CardInfoSon[cardID].GetCardSkillSet();

                    //SkillSet에서 내 등급에 해당하는 Skill 정보를 찾는다.
                    CardSkillSetSon targetSkillSet = cardSkillSet.Find(
                        x => x.GradeType == (int)leaderCards[i].grade
                    );

                    CardSkill cardSkill = targetSkillSet.GetCardSkillBySkillType();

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
                            Debug.Log("Image를 찾을 수 없음. path : " + fileAddress);
                        }
                        cardView.Refresh(cardParam);
                    });
                }
            }

            for (int i = leaderCards.Count; i < 3; i++)
            {
                this.cardSmallWithSkillViews[i].gameObject.SetActive(true);
                CardSmallWithSkillView cardView =  this.cardSmallWithSkillViews[i];
                cardView.SetEmptySlot();
            }
        }
    }

    private void FooterPanelResizing()
    {
        Vector2 refResolution = GetComponentInParent<CanvasScaler>().referenceResolution;
        if (Screen.width < 1080) stretchedFooterPanel.sizeDelta = new Vector2(953f, stretchedFooterPanel.sizeDelta.y);
        else stretchedFooterPanel.sizeDelta = new Vector2(refResolution.x, stretchedFooterPanel.sizeDelta.y);
        
        //stretchedFooterPanel.pivot = new Vector2(0.5f, 1.0f);
        stretchedFooterPanel.pivot = new Vector2(0.5f, 0.5f);

        Vector2 bottomPos = PopupRoot.Instance.transform.Find("Bottom").localPosition;        
        
        stretchedFooterPanel.localPosition = new Vector3(
            bottomPos.x,
            bottomPos.y + stretchedFooterPanel.sizeDelta.y
        );                
    }

    public void OnClickADConfirmButton()
    {
        ItemDto heartUnlimitedItem = GameStorage.Instance.GetStorage<PlayerStorage>()
         .GetHeartUnlimitedItems();

        if (heartUnlimitedItem == null && GameStorage.PlayerStorage.Heart < 1)
        {
            this.Hide();
            ViewController.OpenBuyHeartPopup(() =>
            {
                this.Show();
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
                        //게임 하트가 없어 게임 플레이가 불가 팝업 띄운다.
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

                                    SBDebug.Log("광고 보상 완료!!!!!!");

                                    // 얻은 상품을 셋팅한다.
                                    GameStorage.ItemStorage.GetReward(response.data);

                                    GameStorage.StageStorage.IsADMoveCount = true;
                                    this.OnClickNormalConfirmBtn();
                                }
                                else
                                {
                                    // 보상 Ack 실패.
                                    SBDebug.Log("ADReward Ack Fail.");
                                }
                            });
                        }
                        else
                        {
                            // 보상 요청 실패.
                            SBDebug.Log("ADReward Fail.");
                        }
                    });
                }
            }, this);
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

    public void OnClickNormalConfirmBtn()
    {
        CommonProcessController.PlayButtonSound();
        
        GoodsEffects goodsEffects = GameScene.Instance.GoodsEffects;
        Transform from = GameScene.Instance.GoodsView.HeartIconPos;
        Transform to = confirmButton.transform;

        Transform fromto = middle.transform;

        Transform toAD = adConfirmButton.transform;

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        var targetStageInfo = playerStorage.PlayerDto.stages.ToList().Find(x => x.mode == StageMode.NORMAL);

        //무제한 하트도 없고 하트도 부족한 상황
        ItemDto heartUnlimitedItem = GameStorage.Instance.GetStorage<PlayerStorage>()
            .GetHeartUnlimitedItems();
        if ((heartUnlimitedItem == null) && (playerStorage.Heart <= 0))
        {
            this.Hide();
            ViewController.OpenBuyHeartPopup(() =>
            {
                this.Show();
                this.blockPanel.SetActive(false);
            });
            return;
        }

        if (!GameStorage.StageStorage.IsADMoveCount && GameStorage.PlayerStorage.MoveTicket > 0)
        {
            this.Hide();
            ViewController.OpenConfirmPopup(98, (isOk) =>
            {
                this.Show();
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
                           var sheetItem =  SBDataSheet.Instance.ItemProduction.Values.ToList().Find(x => x.ItemType == (int)ItemDataItemType.ActiveItem && x.ConnectCode == (int)ActiveItemType.SlotItem1);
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
                            this.result.needSound = false;
                            base.OnTriggerOk();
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
                            OnTriggerX();
                        }
                        else
                        {
                            OnTriggerX();
                        }
                    });
                }
                else
                {
                    LoadingIndicator.Hide();
                    this.OnTriggerX();
                }
            });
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
        for(int i = 0; i < delegateList.list.Length; i++)
        {
            CodeIndexDto valueDto = new CodeIndexDto(delegateList.list[i].code, delegateList.list[i].index);
            valueDtoList.Add(valueDto);
        }
        SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.NORMAL_CARD_DECK, EquipKind.NORMAL_CARD, valueDtoList.ToArray());

        RequestDto <SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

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

    private void OnDestroy()
    {
        Input.multiTouchEnabled = true;
    }

    public override void OnTriggerX()
    {
        GameScene.Instance.UnLockBackButton();
        base.OnTriggerX();
    }

    private void Update()
    {
        //게임 시작 시 하트 이동 테스트
        //if(Input.GetKeyDown(KeyCode.Alpha7))
        //{

        //    GoodsEffects goodsEffects = GameScene.Instance.GoodsEffects;

        //    Transform from = GameScene.Instance.GoodsView.HeartIconPos;
        //    Transform to = confirmButton.transform;

        //    Transform fromto = middle.transform;

        //    goodsEffects.StageHeartUseEffect(
        //                1,
        //                PaymentItem.Heart,
        //                100,
        //                ease,
        //                from.position,
        //                to.position,
        //                true);
        //}
    }
}
