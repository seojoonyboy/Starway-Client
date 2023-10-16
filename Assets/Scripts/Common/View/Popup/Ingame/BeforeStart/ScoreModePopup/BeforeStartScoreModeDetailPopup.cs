using System;
using System.Collections.Generic;
using System.Linq;
using Artistar.Puzzle.Core;
using TMPro;

using UnityEngine;

using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Client.Model;
using NaughtyAttributes;
using Newtonsoft.Json.Linq;
using Snowballs.Client.Controller;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Client.View;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine.UI;

public class BeforeStartScoreModeDetailPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("스코어 모드를 시도했을때 나타나는 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("해상도 대응이 되어있어서 Anchor는 물어보고 수정해주시기 바랍니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private Image thumbnailImage;

    [SerializeField] private TextMeshProUGUI battleModeHeaderText;
    [SerializeField] private TextMeshProUGUI levelHeaderText;
    
    [SerializeField] private TextMeshProUGUI totalTimeHeaderText;
    [SerializeField] private TextMeshProUGUI totalTimeMissionHeaderText;

    [SerializeField] private TextMeshProUGUI rank1ScoreHeaderText;
    [SerializeField] private TextMeshProUGUI rank1ScoreText;

    [SerializeField] private TextMeshProUGUI myScoreHeaderText;
    [SerializeField] private TextMeshProUGUI myScoreText;

    [SerializeField] private TextMeshProUGUI boosterItemHeaderText;

    [SerializeField] private TextMeshProUGUI timeAttackDashBoardHeaderValueText;

    [SerializeField] private Button startButton;
    [SerializeField] private TextMeshProUGUI startButtonText;
    
    [SerializeField] private TextMeshProUGUI autoEquipButtonText;

    [SerializeField] private GameObject timeAttackDashBoard;
    [SerializeField] private GameObject scoreModeDashBoard;
    [SerializeField] private Transform missionIconParent;

    [SerializeField] private BoosterItemView[] boosterItemViews;

    [SerializeField] private PuzzleCard[] puzzleCards;
    
    [SerializeField] private GameObject blockPanel; //터치 방지용
    
    private int stageCode;
    private string stageJsonData;
    private Popup parentPopup;
    
    public new class Params : Popup.Params
    {
        public int scoreModeCode;
        public ScoreModeStageSon scoreModeStageSon;

        public string myHighestScoreStrValue;
        public string rank1HighestScoreStrValue;
        
        public string stageJsonData;
        public Texture2D thumbnailTexure;

        public Popup parentPopup;
    }

    public override void OnOpen()
    {
        this.viewMode = GoodsView.ViewMode.CloverGoldDia;
        
        base.OnOpen();
        
        Params pB = this.paramBuffer as Params;
        this.stageCode = pB.scoreModeStageSon.Code;
        this.stageJsonData = pB.stageJsonData;
        this.parentPopup = pB.parentPopup;
        
        this.InitThumbnailImage(pB);
        this.InitLocales(pB);
        this.InitDashBoard(pB);
        this.InitBattleLeaderCards();
        
        this.GetSlotItems();
    }
    
    private void InitDashBoard(Params p)
    {
        JObject obj = JObject.Parse(p.stageJsonData);
        JObject header = obj["header"] as JObject;
        int stageMode = null != header["mode"] ? (int)header["mode"] : 0;
        JArray clears = obj["clears"] as JArray;
        
        var type = p.scoreModeStageSon.StageType;
        bool isTimeAttack = type == 1;
        if (isTimeAttack)
        {
            this.timeAttackDashBoard.SetActive(true);
            this.scoreModeDashBoard.SetActive(false);
            
            int totalSec = (int)clears[3]["total"];
            if (3 < clears.Count)
            {
                this.timeAttackDashBoardHeaderValueText.text = LocaleController
                    .GetSystemLocale(412)
                    .Replace("{0}", totalSec.ToString());
            }
        }
        else
        {
            this.timeAttackDashBoard.SetActive(false);
            this.scoreModeDashBoard.SetActive(true);

            int index = 0;
            foreach (var jToken in clears)
            {
                this.missionIconParent.GetChild(0).gameObject.SetActive(true);
                
                var o = (JObject)jToken;
                Clear clear = new Clear();
                clear.FromJObject(o);

                string iconPath = GameStorage.StageStorage.GetClearIconName(clear.type);
                
                if (!string.IsNullOrEmpty(iconPath) && (clear.total != 0))
                {
                    var texture = Resources.Load(
                        "Blocks/MissionIcon/" + GameStorage.StageStorage.GetClearIconName(clear.type), 
                        typeof(Texture2D)) as Texture2D;
                    if(texture == null) continue;
                    
                    Transform itemTf = this.missionIconParent.GetChild(index);
                    itemTf.gameObject.SetActive(true);
                    itemTf.Find("Icon").GetComponent<Image>().sprite = Sprite.Create(
                        texture, 
                        new Rect(0, 0, texture.width, texture.height), 
                        new Vector2(0, 0)
                    );
                    itemTf.Find("Amount").GetComponent<TextMeshProUGUI>().text = clear.total.ToString();
                }

                index++;
            }
        }

        this.myScoreText.text = p.myHighestScoreStrValue;
        this.rank1ScoreText.text = p.rank1HighestScoreStrValue;
    }
    
    private void InitBattleLeaderCards()
    {
        MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>();
        var battleLeaderCards = myCardStorage.BattleLeaderCards;
        if (battleLeaderCards == null) battleLeaderCards = new List<MyCardStorage.CardItem>();
        
        for (int i = 0; i < puzzleCards.Length; i++)
        {
            if (i > battleLeaderCards.Count - 1)
            {
                puzzleCards[i].SetEmptyCard();
                continue;
            }
            
            //카드 장착안됨
            if (battleLeaderCards[i] == null)
            {
                puzzleCards[i].SetEmptyCard();
            }
            else
            {
                var i1 = i;
                
                CardSmallView.Params cardViewParam = ViewController.GetSmallCardView(battleLeaderCards[i]);
                PuzzleCard.Params cardParam = new PuzzleCard.Params();
                this.puzzleCards[i1].OnRefresh(cardParam,true);
                
                int cardID = battleLeaderCards[i].CardData.Code;
                
                //해당 CardID의 SkillSet을 찾는다.
                List<CardSkillSetSon> cardSkillSet = SBDataSheet.Instance
                    .CardInfoSon[cardID].GetCardSkillSet();
                
                //SkillSet에서 내 등급에 해당하는 Skill 정보를 찾는다.
                CardSkillSetSon targetSkillSet = cardSkillSet.Find(
                    x => x.GradeType == (int)battleLeaderCards[i].grade
                );
                
                var cardSkill = targetSkillSet.GetCardSkillBySkillType();
                cardParam.cardSkillCode = cardSkill.Code;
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
                    
                    this.puzzleCards[i1].OnRefresh(cardParam,true);
                });
            }
        }
    }
    
    private void InitLocales(Params p)
    {
        this.battleModeHeaderText.text = LocaleController.GetSystemLocale(400);
        this.levelHeaderText.text = LocaleController.GetSystemLocale(411)
            .Replace("{0}", p.scoreModeStageSon.StageLevel.ToString());

        this.boosterItemHeaderText.text = LocaleController.GetSystemLocale(459);
        this.startButtonText.text = LocaleController.GetSystemLocale(415);
        this.autoEquipButtonText.text = LocaleController.GetSystemLocale(460);

        this.rank1ScoreHeaderText.text = LocaleController.GetSystemLocale(413);
        this.myScoreHeaderText.text = LocaleController.GetSystemLocale(414);
    }

    private void InitThumbnailImage(Params p)
    {
        float width = 515f;
        float height = 625f;
        this.thumbnailImage.sprite = Sprite.Create(
            p.thumbnailTexure, 
            new Rect(0.0f, 0.0f, width, height), 
            new Vector2(0.5f, 0.5f)
        );
    }
    
    List<PaymentItem> paymentItems = new List<PaymentItem>();
    List<StageItemDto> usedItems = new List<StageItemDto>();
    
    //소비 할 재화 리스트
    List<PaymentItem> consumePayment = new List<PaymentItem>();
    
    public void OnClickStartBtn()
    {   
        PlayerStorage playerStorage = GameStorage.PlayerStorage;
        if (playerStorage.Clover <= 0)
        {
            this.parentPopup.Hide();
            this.Hide();
            
            ViewController.OpenCloverBuyPopup((isOnOk) =>
            {
                if (isOnOk)
                {
                    
                }
                else
                {
                    
                }
                
                this.parentPopup.Show();
                this.Show();
            });
            
            return;
        }

        //CommonProcessController.PlayVoice(AudioController.VoiceBundle.StageStart);

        this.blockPanel.SetActive(true);
        GoodsView.Instance.canChangeView = false;
        
        GoodsEffects goodsEffects = GameScene.Instance.GoodsEffects;
        goodsEffects.GoodsAnimate(
            1,
            TailEffectType.Clover,
            2.0f,
            GoodsView.Instance.CloverIconPos.position,
            this.startButton.transform.position,
            () =>
            {
                var pB = paramBuffer as Params;
                Int32 scoreModeCode = pB.scoreModeCode;
                Int32 stageNumber = pB.scoreModeStageSon.StageLevel;
                Int32 cloverNumber = (Int32)GameStorage.PlayerStorage.Clover;

                StageScoreStartDto stageScoreStartDto = new StageScoreStartDto(scoreModeCode, stageNumber, cloverNumber);
                stageScoreStartDto.items = usedItems.ToArray();

                List<Int32> skillCodes = new List<Int32>();
                List<MyCardStorage.CardItem> battleLeaderCards = GameStorage.MyCardStorage.BattleLeaderCards;
                foreach (MyCardStorage.CardItem cardItem in battleLeaderCards)
                {
                    if (cardItem == null) continue;
                    skillCodes.Add(cardItem.cardID);
                }

                //장착할 스킬 카드 목록을 Request 정보에 포함시킨다.
                stageScoreStartDto.skillCards = skillCodes.ToArray();

                RequestDto<StageScoreStartDto> startRequestDto = new RequestDto<StageScoreStartDto>(
                    0,
                    stageScoreStartDto,
                    Guid.NewGuid().ToString(),
                    SBTime.Instance.ISOServerTime
                );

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

                //사용할 부스터 아이템 목록을 Request 정보에 포함시킨다.
                startRequestDto.data.items = usedItems.ToArray();

                LoadingIndicator.Show();
                GameStage.ScoreStart(startRequestDto, responseDto =>
                    {
                        playerStorage.SetIngameSelectedItems(paymentItems);
                        LoadingIndicator.Hide();

                        if (responseDto.code == (int)ResponseCode.OK)
                        {
                            InGameController.isScoreModeSelected = true;
                            InGameController.selectedScoreModeInfoCode = scoreModeCode;
                            InGameController.selectedDummyJsonData = JObject.Parse(pB.stageJsonData);
                            InGameController.selectedStageNo = responseDto.data.stageStartNo;
                            InGameController.selectedScoreStageDto = responseDto.data.stage;

                            //부스터 아이템 소비에 대한 Storage 단 갱신
                            for (int i = 0; i < consumePayment.Count; i++)
                            {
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

                            //TODO TrackEvent 구성
                            /*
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
                            */

                            GameStorage.PlayerStorage.UpdateItem(responseDto.data.item.items);
                            GameScene.Instance.CloverAutoCharger.CheckCondition();
                            this.blockPanel.SetActive(false);
                            this.OnTriggerOk();
                        }
                        //재화 부족 Response Code를 전달받은 경우
                        else if (responseDto.code == (int)ResponseCode.GameCurrencyNotEnough)
                        {
                            this.blockPanel.SetActive(false);
                            LoadingIndicator.Hide();

                            ConfirmWithIconPopup.Params cfP = new ConfirmWithIconPopup.Params();
                            cfP.Code = 99;
                            cfP.iconImage = GameScene.Instance.CloverIcon();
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
                            this.blockPanel.SetActive(false);
                            if (responseDto.code == (int)ResponseCode.GameNotPlayablePeriod)
                            {
                                //Note.
                                //아직 플레이가 불가능한 스테이지 요청시 GameNotPlayablePeriod 1401 에러 반환
                            }
                            this.OnTriggerX();
                        }
                    });
            }
        );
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

        var pB = paramBuffer as Params;
        
        for (int i = 0; i < this.boosterItemViews.Length; i++)
        {
            BoosterItemView.Params p = new BoosterItemView.Params();
            p.code = codes[i];
            p.amount = amounts[i];

            p.hideListPopup = new List<Popup>();
            p.hideListPopup.Add(pB.parentPopup);
            p.hideListPopup.Add(this);

            p.refresh = () =>
            {
                this.OnRefreshUnlimited();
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
    
    public void OnRefreshUnlimited()
    {
        this.GetSlotItems();
    }

    public void OnClickCloseBtn()
    {
        this.OnTriggerX();
    }

    public void OnAutoEquipButton()
    {
        if (GameStorage.MyCardStorage.GetBattleLeaderCardEmptyIndex() == -1 || GameStorage.MyCardStorage.MyCardCount == 0)
        {
            Toast.Active(LocaleController.GetSystemLocale(20), 0.5f);
            return;
        }

        GameStorage.MyCardStorage.PreAutoBattleEuqip();
        
        var networkManager = GameScene.Instance.NetworkManager;

        var delegateList = GameStorage.MyCardStorage.GetCurrnetBattleDelegateListDto();
        List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
        for (int i = 0; i < delegateList.list.Length; i++)
        {
            CodeIndexDto valueDto = new CodeIndexDto(delegateList.list[i].code, delegateList.list[i].index);
            valueDtoList.Add(valueDto);
        }
        SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.SCORE_CARD_DECK, EquipKind.SON_CARD, valueDtoList.ToArray());

        RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

        LoadingIndicator.Show();

        networkManager.Equip(requestDto, (response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                LoadingIndicator.Hide();

                GameStorage.MyCardStorage.AutoBattleEquip();
                this.InitBattleLeaderCards();
                Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);
            }
            else
            {
                LoadingIndicator.Hide();
                // 예외 처리 필요. 
                // 팝업을 띄우던가
            }
        });

        Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);
        this.InitBattleLeaderCards();
    }
}
