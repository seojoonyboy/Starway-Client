using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EnhancedUI.EnhancedScroller;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Sheets;
using Snowballs.Client.Type;
using System.Globalization;
using TMPro;
using UnityEngine.UI;
using Snowballs.Client.Foundation;
using System.Linq;
using NaughtyAttributes;

public class MyCardSelectPopup : Popup, IEnhancedScrollerDelegate
{
    // 노말모드 리더카드 리스트.
    [HideInInspector]
    public List<MyCardStorage.CardItem> normalLeaderList = new List<MyCardStorage.CardItem>()
    {
        null, null, null
    };

    // 배틀 리더카드 리스트.
    [HideInInspector]
    public List<MyCardStorage.CardItem> battleLeaderList = new List<MyCardStorage.CardItem>();
    
    // 리듬 리더카드 리스트
    [HideInInspector]
    public List<MyCardStorage.CardItem> rhythmLeaderList = new List<MyCardStorage.CardItem>()
    {
        null, null, null,
        null, null, null
    };


    // 꾸미기 선택 카드.
    [HideInInspector]
    public MyCardStorage.CardItem decoCard = null;

    // 내 정보 베스트 카드 리스트.
    [HideInInspector]
    public List<MyCardStorage.CardItem> bestLeaderList = new List<MyCardStorage.CardItem>();


    public enum PopupType
    {
        NoramlMode, // 일반모드 리더 선택.
        BattleMode,  // 배틀모드 리더 선택.
        Decoration,   // 꾸미기 선택.
        BestCard,   // 내정보 베스트 카드 선택.
        RhythmMode, // 리듬모드 리더 선택.
    }

    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("스코어모드 덱확인, 내정보 내카드확인, 내카드 관리창에서 나타납니다. ")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("MyCardSelectCellViewItem 프리팹을 사용하고 있어서 같이 수정해야 합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    
    // 스크롤
    [SerializeField] private EnhancedScroller scroller;

    // 스크롤에서 생성되어지는 프리팹
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    // 한줄에 아이템 개수.
    [SerializeField] private int numberOfCellsPerRow = 5;


    Dictionary<FilterType, List<int>> selectedList = new Dictionary<FilterType, List<int>>();

    public int NumberOfCellsPerRow
    {
        get
        {
            return this.numberOfCellsPerRow;
        }
    }

    // 기본 Cell의 높이 값.
    [SerializeField] private float cellHeight;

    public float CellHeight
    {
        get
        {
            return this.cellHeight;
        }
    }

    // 총 아이템 개수.
    private int maxCount;

    [SerializeField] private Image filterImage;
    [SerializeField] private SpriteMulti filterSprites;

    [SerializeField] private TMP_Text sortText;

    // 스위치 토글
    [SerializeField] private SwitchToggle switchToggle;



    [SerializeField] private GameObject topMenus;
    [SerializeField] private GameObject cardView;

    [SerializeField] private TMP_Text noneText;

    [SerializeField] private TMP_Text filterText;

    [Header("리듬팝업 관련 오브젝트")] [Space(10)] 
    
    [SerializeField] private GameObject statObj;
    [SerializeField] private RectTransform cardRect;
    
    [Header("리듬팝업 관련 수치 데이터")] [Space(10)] 
    
    [SerializeField] private TMP_Text shieldText;
    [SerializeField] private TMP_Text shieldScoreText;
    
    [SerializeField] private TMP_Text criticalText;
    [SerializeField] private TMP_Text criticalScoreText;
    
    [SerializeField] private TMP_Text levelPerNoteText;
    [SerializeField] private TMP_Text levelPerNoteScoreText;


    MyCardCellView.OnEventListener onEventListener;

    PopupType popupType = PopupType.NoramlMode;

    List<MyCardStorage.CardItem> cardResource;

    OrderType orderType = OrderType.Desc;

    public new class Params : Popup.Params
    {
        public PopupType type;
        public int artistCount;

        public string noneText;

        public MyCardStorage.CardItem decoCard;
    }

    public override void OnOpen()
    {
        this.scroller.Delegate = this;

        base.OnOpen();

        cardResource = ViewController.GetFilterOrderCardItem(true, selectedList);

        Params param = (Params)this.paramBuffer;

        if (cardResource.Count == 0)
        {
            this.noneText.gameObject.SetActive(true);
            this.noneText.text = param.noneText;
            this.topMenus.gameObject.SetActive(false);
            this.cardView.gameObject.SetActive(false);
        }
        else
        {
            this.noneText.gameObject.SetActive(false);

            this.topMenus.gameObject.SetActive(true);
            this.cardView.gameObject.SetActive(true);
        }

        this.filterText.text = LocaleController.GetSystemLocale(144);

        this.popupType = param.type;

        this.InitLeader(param);
        
        if (orderType == OrderType.Desc)
        {
            this.switchToggle.RefreshToggle(false, true);
        }
        else
        {
            this.switchToggle.RefreshToggle(true, true);
        }

        this.RefreshSortText(this.GetSortText((SortType)GameStorage.MyCardSortType));

        this.SetData(param);
    }

    public override void OnTriggerOk()
    {
        CommonProcessController.PlayEffectSound("Common", 1);
        
        base.OnTriggerOk();
    }

    public override void OnTriggerX()
    {
        CommonProcessController.PlayEffectSound("Common", 1);
        
        base.OnTriggerX();
    }

    public void RefreshFilterIcon(bool isFilterSelected)
    {
        if (isFilterSelected)
        {
            filterImage.sprite = filterSprites.GetSprite(1);
        }
        else
        {
            filterImage.sprite = filterSprites.GetSprite(0);
        }
    }

    public void RefreshSortText(string text)
    {
        this.sortText.text = text;
    }

    void InitLeader(Params param)
    {
        this.OffRhythmData();
        
        switch (param.type)
        {
            case PopupType.NoramlMode:
                for (int i = 0; i < GameStorage.MyCardStorage.LeaderCards.Count; i++)
                {
                    if (GameStorage.MyCardStorage.LeaderCards[i] != null)
                    {
                        normalLeaderList[i] = GameStorage.MyCardStorage.LeaderCards[i];
                    }
                    else
                    {
                        normalLeaderList[i] = null;
                    }
                }
                break;

            case PopupType.BattleMode:
                // 초기화.
                for (int i = 0; i < param.artistCount; i++)
                {
                    this.battleLeaderList.Add(null);
                }

                for (int i = 0; i < GameStorage.MyCardStorage.BattleLeaderCards.Count; i++)
                {
                    if (GameStorage.MyCardStorage.BattleLeaderCards[i] != null)
                    {
                        battleLeaderList[i] = GameStorage.MyCardStorage.BattleLeaderCards[i];
                    }
                    else
                    {
                        battleLeaderList[i] = null;
                    }
                }

                break;


            case PopupType.Decoration:
                decoCard = param.decoCard;
                break;


            case PopupType.BestCard:
                // bestCardList 초기화 코드 추가 필요.

                for (int i = 0; i < param.artistCount; i++)
                {
                    this.bestLeaderList.Add(null);
                }

                for (int i = 0; i < GameStorage.MyCardStorage.BestLeaderCards.Count; i++)
                {
                    if (GameStorage.MyCardStorage.BestLeaderCards[i] != null)
                    {
                        bestLeaderList[i] = GameStorage.MyCardStorage.BestLeaderCards[i];
                    }
                    else
                    {
                        bestLeaderList[i] = null;
                    }
                }
                
                break;
            case PopupType.RhythmMode:
                this.statObj.SetActive(true);
                cardRect.offsetMax = new Vector2(514, -620); 
                
                for (int i = 0; i < GameStorage.MyCardStorage.RhythmLeaderCards.Count; i++)
                {
                    if (GameStorage.MyCardStorage.RhythmLeaderCards[i] != null)
                    {
                        rhythmLeaderList[i] = GameStorage.MyCardStorage.RhythmLeaderCards[i];
                    }
                    else
                    {
                        rhythmLeaderList[i] = null;
                    }
                }

                this.SetTotalInfo(rhythmLeaderList);
                
                break;
        }
    }

    private void OffRhythmData()
    {
        this.statObj.SetActive(false);
        cardRect.offsetMax = new Vector2(514, -330); 
    }

    MyCardRowCellView.Params GetCardParam(int dataIndex, PopupType type)
    {
        MyCardRowCellView.Params param = new MyCardRowCellView.Params();

        var Cards = cardResource;

        if (dataIndex >= Cards.Count)
        {
            param.cardParam = null;
        }
        else
        {
            CardSmallView.Params card = ViewController.GetSmallCardView(Cards[dataIndex]);

            param.grade = Cards[dataIndex].grade;

            param.cardParam = card;

            param.infoType = MyCardRowCellView.InfoType.Level;

            param.levelText = string.Format("{0}/{1}", Cards[dataIndex].Level, SBDataSheet.Instance.CardExpSon.Values.Last().CardLv);

            /*param.expParam = new ExpGaugeView.Params();

            int currentExp = Cards[dataIndex].Exp;
            int maxExp = SBDataSheet.Instance.CardGrade[(int)Cards[dataIndex].grade].NeedExp;

            // 임의로 골드 설정. GameConfig 같은곳에서 가져와야함.
            if (Cards[dataIndex].grade == GameStorage.MyCardStorage.HighestGrade)
            {
                param.expParam.status = ExpGaugeView.ExpStatus.Max;
            }
            else if (currentExp >= maxExp)
            {
                param.expParam.status = ExpGaugeView.ExpStatus.Over;
            }
            else
            {
                param.expParam.status = ExpGaugeView.ExpStatus.Basic;
            }

            param.expParam.expString = string.Format("{0}/{1}", currentExp, maxExp);
            param.expParam.expFillValue = (float)currentExp / (float)maxExp;

            param.isRedDot = Cards[dataIndex].IsRedDot;


            param.showSkillIcon = false;*/

            switch (type)
            {
                case PopupType.NoramlMode:
                    param.popupType = PopupType.NoramlMode;
                    param.isEquip = normalLeaderList.Contains(Cards[dataIndex]);

                    if (param.isEquip)
                    {
                        for (int i = 0; i < normalLeaderList.Count; i++)
                        {
                            if (normalLeaderList[i] != null)
                            {
                                if (normalLeaderList[i] == Cards[dataIndex])
                                {
                                    param.equipIndex = i;
                                }
                            }
                        }
                    }

                    break;

                case PopupType.BattleMode:
                    param.popupType = PopupType.BattleMode;
                    param.isEquip = battleLeaderList.Contains(Cards[dataIndex]);

                    if (param.isEquip)
                    {
                        for (int i = 0; i < battleLeaderList.Count; i++)
                        {
                            if (battleLeaderList[i] != null)
                            {
                                if (battleLeaderList[i] == Cards[dataIndex])
                                {
                                    param.equipIndex = i;
                                }
                            }
                        }
                    }

                    break;

                case PopupType.Decoration:
                    param.popupType = PopupType.Decoration;
                    if (Cards[dataIndex].CardData.IsFullPartsCard)
                    {
                        param.isFullDecoCard = true;
                        param.notSelectedText = LocaleController.GetSystemLocale(526);
                    }
                    else
                    {
                        param.isFullDecoCard = false;
                        param.isSelectedDeco = (decoCard == null) ? false : (decoCard == Cards[dataIndex]);
                    }

                    break;

                case PopupType.BestCard:
                    param.popupType = PopupType.BestCard;
                    // 베스트 카드 장비 여부 데이터 셋팅 필요.
                    param.isEquip = bestLeaderList.Contains(Cards[dataIndex]);

                    if (param.isEquip)
                    {
                        for (int i = 0; i < bestLeaderList.Count; i++)
                        {
                            if (bestLeaderList[i] != null)
                            {
                                if (bestLeaderList[i] == Cards[dataIndex])
                                {
                                    param.equipIndex = i;
                                }
                            }
                        }
                    }

                    break;
                
                case PopupType.RhythmMode:
                    param.popupType = PopupType.RhythmMode;
                    param.isEquip = rhythmLeaderList.Contains(Cards[dataIndex]);

                    if (param.isEquip)
                    {
                        for (int i = 0; i < rhythmLeaderList.Count; i++)
                        {
                            if (rhythmLeaderList[i] != null)
                            {
                                if (rhythmLeaderList[i] == Cards[dataIndex])
                                {
                                    param.equipIndex = i;
                                    
                                    param.shieldText = LocaleController.GetSystemLocale(40103);
                                    param.shieldScoreText = rhythmLeaderList[i].GetShieldRatio().ToString();
                                    
                                    param.criticalText = LocaleController.GetSystemLocale(40105);
                                    param.criticalScoreText = rhythmLeaderList[i].GetCriticalRatio().ToString();
                                    
                                    param.levelInfoText = LocaleController.GetSystemLocale(40107);
                                    param.levelInfoScoreText = rhythmLeaderList[i].GetLevelPerNoteScore.ToString();
                                }
                            }
                        }
                    }

                    break;
            }


        }

        return param;
    }

    public void SetData(Params param)
    {
        var Cards = cardResource;
        this.maxCount = Cards.Count;

        this.onEventListener = (cell, view, cellIndex, dataIndex) =>
        {
            int index = cell.Di + dataIndex;
            return GetCardParam(index, param.type);
        };

        this.scroller.ReloadData();
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return Mathf.CeilToInt((float)maxCount / (float)numberOfCellsPerRow);
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return this.cellHeight;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        MyCardCellView cellView = scroller.GetCellView(cellViewPrefab) as MyCardCellView;

        // data index of the first sub cell
        var di = dataIndex * this.numberOfCellsPerRow;

        cellView.name = "Cell " + (di).ToString() + " to " + ((di) + this.numberOfCellsPerRow - 1).ToString();
        cellView.dataIndex = dataIndex;
        cellView.cellIndex = cellIndex;

        // pass in a reference to our data set with the offset for this cell
        cellView.SetData(this.onEventListener, di, (rowCellView) =>
        {
            rowCellView.BindEvent(MyCardRowCellView.EVENT.Item, (evt, arg) =>
            {
                CommonProcessController.PlayButtonSound();

                int index = int.Parse(((GameObject)arg).name);
                this.SetLeader(index);
            });
        });

        // return the cell to the scroller
        return cellView;
    }

    void SetLeader(int dataIndex)
    {
        SBDebug.Log("dataIndex = " + dataIndex);

        var Cards = cardResource;

        switch (popupType)
        {
            case PopupType.NoramlMode:
                this.AddLeaderCard(this.normalLeaderList, Cards, dataIndex);
                this.SetTotalInfo(this.normalLeaderList);
                break;

            case PopupType.BattleMode:
                this.AddLeaderCard(this.battleLeaderList, Cards, dataIndex);
                this.SetTotalInfo(this.battleLeaderList);
                break;
            
            case PopupType.Decoration:

                if (this.decoCard == null)
                {
                    this.decoCard = Cards[dataIndex];
                }
                else
                {
                    if (this.decoCard == Cards[dataIndex])
                    {
                        this.decoCard = null;
                    }
                    else
                    {
                        this.decoCard = Cards[dataIndex];
                    }
                }

                break;

            case PopupType.BestCard:

                // bestCardList 데이터 셋팅 필요.

                if (this.bestLeaderList.Contains(Cards[dataIndex]))
                {
                    for (int i = 0; i < this.bestLeaderList.Count; i++)
                    {
                        if (this.bestLeaderList[i] == Cards[dataIndex])
                        {
                            this.bestLeaderList[i] = null;
                            break;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < this.bestLeaderList.Count; i++)
                    {
                        if (this.bestLeaderList[i] == null)
                        {
                            this.bestLeaderList[i] = Cards[dataIndex];
                            break;
                        }
                    }
                }

                break;
            
            case PopupType.RhythmMode:
                this.AddLeaderCard(this.rhythmLeaderList, Cards, dataIndex);
                this.SetTotalInfo(this.rhythmLeaderList);
                break;
        }

        this.scroller.RefreshActiveCellViews();
    }

    private void AddLeaderCard(List<MyCardStorage.CardItem> list, List<MyCardStorage.CardItem> Cards, int dataIndex)
    {
        if (list.Contains(Cards[dataIndex]))
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == Cards[dataIndex])
                {
                    list[i] = null;
                    break;
                }
            }
        }
        else
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == null)
                {
                    list[i] = Cards[dataIndex];
                    break;
                }
            }
        }
    }
    
    private void SetTotalInfo(List<MyCardStorage.CardItem> leaderList)
    {
        var totalThemeScore = GameStorage.MyCardStorage.GetThemeBounsScore(leaderList);
        int totalDecoScore = GameStorage.MyCardStorage.GetDecoScore(leaderList);
        double totalLevelScore = GameStorage.MyCardStorage.GetLevelScore(leaderList);

        double totalShieldScore = GameStorage.MyCardStorage.GetShieldScore(leaderList);
        double totalLevelPerNoteScore = GameStorage.MyCardStorage.GetNoteLevelScore(leaderList);
        double totalCriticalScore = GameStorage.MyCardStorage.GetCriticalScore(leaderList);

        this.shieldText.text = LocaleController.GetSystemLocale(40103);
        this.criticalText.text = LocaleController.GetSystemLocale(40105);
        this.levelPerNoteText.text = LocaleController.GetSystemLocale(40107);

        var shield = LocaleController.GetSystemLocale(40104);
        this.shieldScoreText.text = shield.Replace("{s}", totalShieldScore.ToString());
        
        var crits = LocaleController.GetSystemLocale(40106);
        this.criticalScoreText.text = crits.Replace("{c}", totalCriticalScore.ToString());
        
        var average = LocaleController.GetSystemLocale(40108);
        this.levelPerNoteScoreText.text = average.Replace("{v}", totalLevelPerNoteScore.ToString());
    }

    private void SetCardInfo(MyCardStorage.CardItem equipCard,ref Params param)
    {
        
    }

    public void OnMyCardFilter(GameObject go)
    {
        CommonProcessController.PlayEffectSound("Common", 1);
        
        MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();

        param = ViewController.GetMyCardFilterParam(this.selectedList);

        this.Hide();

        var popup = Popup.Load("MyCardFilterPopup", param, (popup, result) =>
        {
            this.Show();

            if (result.isOnOk)
            {
                var filterPopup = (MyCardFilterPopup)popup;

                var param = filterPopup.GetParam();

                this.selectedList = param.selectedList;

                cardResource = ViewController.GetFilterOrderCardItem(true, param.selectedList);
                ViewController.GetCardListSorting(cardResource, (SortType)GameStorage.MyCardSortType, orderType);

                this.RefreshFilterIcon(this.CheckMyCardFilter());
                //GameStorage.MyCardStorage.SetMySortCardDataList();

                // ViewController.SetMyCardFilterData(param.selectedList);
                //  GameStorage.MyCardStorage.OnSortMyFilterCard((SortType)GameStorage.MyCardSortType);

                this.SetData((Params)this.paramBuffer);
            }
        });
    }

    bool CheckMyCardFilter()
    {
        foreach (var list in this.selectedList)
        {
            if (list.Value.Count > 0)
            {
                return true;
            }
        }

        return false;
    }


    public void OnMyCardSort(GameObject go)
    {
        CommonProcessController.PlayEffectSound("Common", 1);
        
        MyCardSortPopup.Params param = new MyCardSortPopup.Params();

        param.Code = 107;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
        param.yesBtnLocaleCode = data[5].DesLocale;
        param.itemParams = this.GetMyCardSortItemParam();
        this.Hide();
        var popup = Popup.Load("MyCardSortPopup", param, (popup, result) =>
        {
            this.Show();
            if (result.isOnOk)
            {
                var sortPopup = (MyCardSortPopup)popup;

                GameStorage.MyCardSortType = (int)sortPopup.SelectedSortType;
                ViewController.GetCardListSorting(cardResource, sortPopup.SelectedSortType, orderType);

                this.RefreshSortText(this.GetSortText(sortPopup.SelectedSortType));

                this.SetData((Params)this.paramBuffer);

            }
        });
    }

    string GetSortText(SortType type)
    {
        string sortText = string.Empty;

        switch (type)
        {
            case SortType.Acquired:
                sortText = LocaleController.GetSystemLocale(172);
                break;

            case SortType.Update:
                sortText = LocaleController.GetSystemLocale(173);
                break;

            case SortType.Grade:
                sortText = LocaleController.GetSystemLocale(174);
                break;

            case SortType.Level:
                sortText = LocaleController.GetSystemLocale(175);
                break;

            case SortType.BattleModeScore:
                sortText = LocaleController.GetSystemLocale(176);
                break;

            case SortType.Complete:
                sortText = LocaleController.GetSystemLocale(601);
                break;
        }

        return sortText;
    }


    List<MyCardSortPopup.ItemParam> GetMyCardSortItemParam()
    {
        List<MyCardSortPopup.ItemParam> param = new List<MyCardSortPopup.ItemParam>();

        MyCardSortPopup.ItemParam item1 = new MyCardSortPopup.ItemParam();
        item1.title = LocaleController.GetSystemLocale(172);
        item1.type = SortType.Acquired;
        item1.isOn = GameStorage.MyCardSortType == (int)item1.type;
        param.Add(item1);

        MyCardSortPopup.ItemParam item2 = new MyCardSortPopup.ItemParam();
        item2.title = LocaleController.GetSystemLocale(173);
        item2.type = SortType.Update;
        item2.isOn = GameStorage.MyCardSortType == (int)item2.type; ;
        param.Add(item2);

        MyCardSortPopup.ItemParam item3 = new MyCardSortPopup.ItemParam();
        item3.title = LocaleController.GetSystemLocale(174);
        item3.type = SortType.Grade;
        item3.isOn = GameStorage.MyCardSortType == (int)item3.type; ;
        param.Add(item3);

        MyCardSortPopup.ItemParam item4 = new MyCardSortPopup.ItemParam();
        item4.title = LocaleController.GetSystemLocale(175);
        item4.type = SortType.Level;
        item4.isOn = GameStorage.MyCardSortType == (int)item4.type; ;
        param.Add(item4);

        MyCardSortPopup.ItemParam item5 = new MyCardSortPopup.ItemParam();
        item5.title = LocaleController.GetSystemLocale(176);
        item5.type = SortType.BattleModeScore;
        item5.isOn = GameStorage.MyCardSortType == (int)item5.type; ;
        param.Add(item5);

        return param;
    }


    public void OnMyCardOrder(SwitchToggle go)
    {
        CommonProcessController.PlayEffectSound("Common", 1);
        
        GameStorage.MyCardOrderType = (go.ToggleIsOn) ? (int)OrderType.Asc : (int)OrderType.Desc;

        orderType = (OrderType)GameStorage.MyCardOrderType;

        ViewController.GetCardListSorting(cardResource, (SortType)GameStorage.MyCardSortType, orderType);

        //  GameStorage.MyCardStorage.OnSortMyFilterCard((SortType)GameStorage.MyCardSortType);

        this.SetData((Params)this.paramBuffer);
    }


}
