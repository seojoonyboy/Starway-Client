using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EnhancedUI.EnhancedScroller;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using Snowballs.Sheets;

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


    // 꾸미기 선택 카드.
    [HideInInspector]
    public MyCardStorage.CardItem decoCard = null;


    // 내 정보 베스트 카드 리스트.
    [HideInInspector]
    public List<MyCardStorage.CardItem> bestCardList = new List<MyCardStorage.CardItem>();

    public enum PopupType
    {
        NoramlMode, // 일반모드 리더 선택.
        BattleMode,  // 배틀모드 리더 선택.
        Decoration,   // 꾸미기 선택.
        BestCard,   // 내정보 베스트 카드 선택.
    }


    // 스크롤
    [SerializeField] private EnhancedScroller scroller;

    // 스크롤에서 생성되어지는 프리팹
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    // 한줄에 아이템 개수.
    [SerializeField] private int numberOfCellsPerRow = 5;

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

    MyCardCellView.OnEventListener onEventListener;

    PopupType popupType = PopupType.NoramlMode;

    public new class Params : Popup.Params
    {
        public PopupType type;
        public int artistCount;

        public MyCardStorage.CardItem decoCard;
    }

    public override void OnOpen()
    {
        this.scroller.Delegate = this;

        base.OnOpen();

        Params param = (Params)this.paramBuffer;

        this.popupType = param.type;

        this.InitLeader(param);

        this.SetData(param);
    }

    void InitLeader(Params param)
    {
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

                break;
        }
    }

    MyCardRowCellView.Params GetCardParam(int dataIndex, PopupType type)
    {
        MyCardRowCellView.Params param = new MyCardRowCellView.Params();

        var Cards = GameStorage.MyCardStorage.MyCardSortFilterResource;

        if (dataIndex >= Cards.Count)
        {
            param.cardParam = null;
        }
        else
        {
            CardSmallView.Params card = ViewController.GetSmallCardView(Cards[dataIndex]);

            param.grade = Cards[dataIndex].grade;

            param.cardParam = card;

            param.expParam = new ExpGaugeView.Params();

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


            param.showSkillIcon = false;

            switch(type)
            {
                case PopupType.NoramlMode:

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

                    if (decoCard == null)
                    {
                        param.isEquip = false;
                    }
                    else
                    {
                        param.isEquip = (decoCard == Cards[dataIndex]);

                        param.equipIndex = 0;
                    }

                    break;

                case PopupType.BestCard:

                    // 베스트 카드 장비 여부 데이터 셋팅 필요.

                    break;
            }

   
        }

        return param;
    }

    public void SetData(Params param)
    {
        var Cards = GameStorage.MyCardStorage.MyCardSortFilterResource;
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

        var Cards = GameStorage.MyCardStorage.MyCardSortFilterResource;

        switch (popupType)
        {
            case PopupType.NoramlMode:

                if (this.normalLeaderList.Contains(Cards[dataIndex]))
                {
                    for (int i = 0; i < this.normalLeaderList.Count; i++)
                    {
                        if (this.normalLeaderList[i] == Cards[dataIndex])
                        {
                            this.normalLeaderList[i] = null;
                            break;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < this.normalLeaderList.Count; i++)
                    {
                        if (this.normalLeaderList[i] == null)
                        {
                            this.normalLeaderList[i] = Cards[dataIndex];
                            break;
                        }
                    }
                }

                break;

            case PopupType.BattleMode:

                if (this.battleLeaderList.Contains(Cards[dataIndex]))
                {
                    for (int i = 0; i < this.battleLeaderList.Count; i++)
                    {
                        if (this.battleLeaderList[i] == Cards[dataIndex])
                        {
                            this.battleLeaderList[i] = null;
                            break;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < this.battleLeaderList.Count; i++)
                    {
                        if (this.battleLeaderList[i] == null)
                        {
                            this.battleLeaderList[i] = Cards[dataIndex];
                            break;
                        }
                    }
                }

                break;


            case PopupType.Decoration:

                if(this.decoCard == null)
                {
                    this.decoCard = Cards[dataIndex];
                }
                else
                {
                    if(this.decoCard == Cards[dataIndex])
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

                break;
        }

        this.scroller.RefreshActiveCellViews();
    }


    public void OnMyCardFilter(GameObject go)
    {
        MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();

        param = ViewController.GetMyCardFilterParam();

        this.Hide();

        var popup = Popup.Load("MyCardFilterPopup", param, (popup, result) =>
        {
            this.Show();

            if (result.isOnOk)
            {
                var filterPopup = (MyCardFilterPopup)popup;

                var param = filterPopup.GetParam();

                GameStorage.MyCardStorage.SetMySortCardDataList();

                ViewController.SetMyCardFilterData(param.selectedList);

                this.SetData((Params)this.paramBuffer);
            }
        });
    }

}
