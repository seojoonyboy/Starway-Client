using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Artistar.Puzzle.Core;
using TMPro;
using DG.Tweening;

using UnityEngine;
using UnityEngine.UI.Extensions;

using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using Newtonsoft.Json.Linq;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine.UI;

public class BeforeStartScoreModeDetailPopup : Popup
{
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

    [SerializeField] private CardSmallWithSkillView[] cardSmallViews;
    
    private int stageCode;
    private string stageJsonData;
    
    public new class Params : Popup.Params
    {
        public ScoreModeStageSon scoreModeStageSon;
        public string stageJsonData;
        public Texture2D thumbnailTexure;

        public Popup parentPopup;
    }

    public override void OnOpen()
    {
        base.OnOpen();
        
        Params pB = this.paramBuffer as Params;
        this.stageCode = pB.scoreModeStageSon.Code;
        this.stageJsonData = pB.stageJsonData;
        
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
    }
    
    private void InitBattleLeaderCards()
    {
        MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>();
        var battleLeaderCards = myCardStorage.BattleLeaderCards;
        if (battleLeaderCards == null) battleLeaderCards = new List<MyCardStorage.CardItem>();
        
        for (int i = 0; i < cardSmallViews.Length; i++)
        {
            cardSmallViews[i].Reset();
            if (i > battleLeaderCards.Count - 1)
            {
                cardSmallViews[i].SetEmptySlot();
                continue;
            }
            
            //카드 장착안됨
            if (battleLeaderCards[i] == null)
            {
                cardSmallViews[i].SetEmptySlot();
            }
            else
            {
                var i1 = i;
                
                CardSmallView.Params cardViewParam = ViewController.GetSmallCardView(battleLeaderCards[i]);
                CardSmallWithSkillView.Params cardParam = new CardSmallWithSkillView.Params();
                this.cardSmallViews[i1].Refresh(cardViewParam);
                
                int cardID = battleLeaderCards[i].CardData.Code;
                
                //해당 CardID의 SkillSet을 찾는다.
                List<CardSkillSetSon> cardSkillSet = SBDataSheet.Instance
                    .CardInfoSon[cardID].GetCardSkillSet();
                
                //SkillSet에서 내 등급에 해당하는 Skill 정보를 찾는다.
                CardSkillSetSon targetSkillSet = cardSkillSet.Find(
                    x => x.GradeType == (int)battleLeaderCards[i].grade
                );
                
                var cardSkill = targetSkillSet.GetCardSkillBySkillType();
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
                    
                    this.cardSmallViews[i1].Refresh(cardParam);
                });
            }
        }
    }
    
    private void InitLocales(Params p)
    {
        this.battleModeHeaderText.text = LocaleController.GetSystemLocale(400);
        this.levelHeaderText.text = LocaleController.GetSystemLocale(411)
            .Replace("{0}", p.scoreModeStageSon.Code.ToString());

        this.boosterItemHeaderText.text = LocaleController.GetSystemLocale(450);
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
        GoodsEffects goodsEffects = GameScene.Instance.GoodsEffects;
        goodsEffects.StageCloverUseEffect(
            1,
            GoodsView.Instance.CloverIconPos,
            this.startButton.transform,
            Ease.OutFlash,
            () =>
            {
                result.args = new StartResult(this.stageCode, this.stageJsonData);
                this.OnTriggerOk();
            }
        );
        
        for (int i = 0; i < boosterItemViews.Length; i++)
        {
            bool isSelected = boosterItemViews[i].IsSelected;
            if (!isSelected) continue;

            if (i == 0)
            {
                paymentItems.Add(PaymentItem.SlotItem1);

                if (boosterItemViews[i].CountState == BoosterItemView.State.Unlimited)
                {
                    StageItemDto dtd = new StageItemDto(GameStorage.PlayerStorage.GetActiveItemInfo(PaymentItem.SlotItem1).Code, true);
                    usedItems.Add(dtd);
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
                    StageItemDto dtd = new StageItemDto(GameStorage.PlayerStorage.GetActiveItemInfo(PaymentItem.SlotItem2).Code, true);
                    usedItems.Add(dtd);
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
                    StageItemDto dtd = new StageItemDto(GameStorage.PlayerStorage.GetActiveItemInfo(PaymentItem.SlotItem3).Code, true);
                    usedItems.Add(dtd);
                }
                else if (boosterItemViews[i].CountState != BoosterItemView.State.Unlimited)
                {
                    StageItemDto dtd = new StageItemDto((int)PaymentItem.SlotItem3, false);
                    usedItems.Add(dtd);

                    consumePayment.Add(PaymentItem.SlotItem3);
                }
            }
        }

        GoodsView.ShowParam showParam = new GoodsView.ShowParam();
        showParam.AddShowList(PaymentItem.Clover);
        showParam.AddShowList(PaymentItem.Gold);
        showParam.AddShowList(PaymentItem.FreeDiamond);
        GoodsView.Instance.MailBox.SetActive(false);
        GoodsView.Instance.Show(showParam);
    }

    public class StartResult
    {
        public int stageCode;
        public string stageJsonText;

        public StartResult(int stageCode, string stageJsonText)
        {
            this.stageCode = stageCode;
            this.stageJsonText = stageJsonText;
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
            Toast.Active("장착 가능한 카드가 없습니다.", 0.5f);
            return;
        }

        GameStorage.MyCardStorage.PreAutoBattleEuqip();
        GameStorage.MyCardStorage.AutoBattleEquip();

        // 임시임.
        string list = string.Empty;

        for (int i = 0; i < GameStorage.MyCardStorage.BattleLeaderCards.Count; i++)
        {
            if (GameStorage.MyCardStorage.BattleLeaderCards[i] != null)
            {
                if (string.IsNullOrEmpty(list))
                {
                    list += string.Format("{0}", GameStorage.MyCardStorage.BattleLeaderCards[i].cardID);
                }
                else
                {
                    list += string.Format("&{0}", GameStorage.MyCardStorage.BattleLeaderCards[i].cardID);
                }
            }
            else
            {
                if (string.IsNullOrEmpty(list))
                {
                    list += string.Format("{0}", "0");
                }
                else
                {
                    list += string.Format("&{0}", "0");
                }
            }
        }
        // 임시 여기까지.

        Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);
        this.InitBattleLeaderCards();
    }
}
