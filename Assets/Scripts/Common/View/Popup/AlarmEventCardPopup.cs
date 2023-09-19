using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EnhancedUI.EnhancedScroller;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using Snowballs.Sheets;
using com.snowballs.SWHJ.type;
using UnityEngine.UI;
using TMPro;
using com.snowballs.SWHJ.presenter;
using NaughtyAttributes;

public class AlarmEventCardPopup : Popup, IEnhancedScrollerDelegate
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("카드 뽑기씬에서 이벤트 뽑기 횟수를 다 채웠을때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("카드 자체는 에셋테이블에서 가져옵니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    // 스크롤
    [SerializeField] private EnhancedScroller scroller;

    // 스크롤에서 생성되어지는 프리팹
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    // 한줄에 아이템 개수.
    [SerializeField] private int numberOfCellsPerRow = 4;

    private int selectedIndex = -1;

    public int SelectedIndex
    {
        get
        {
            return this.selectedIndex;
        }
    }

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


    [SerializeField] private TMP_Text eventCardDesc;

    [SerializeField] private Button confirmButton;

    SelectEventCardCellView.OnEventListener onEventListener;


    public new class Params : Popup.Params
    {
        public List<SelectEventCardRowCellView.Params> items;
    }
    public void Start()
    { 
        this.scroller.Delegate = this;

        this.eventCardDesc.text = LocaleController.GetSystemLocale(545);
    }


    public override void OnOpen()
    {

        base.OnOpen();

        Params param = (Params)this.paramBuffer;

        //GameScene.Instance.GoodsView.Hide();

        this.SetData(param);
    }

  

    public void SetData(Params param)
    {
        //this.RefreshConfimButton();

        this.maxCount = param.items.Count;// Cards.Count;

        this.onEventListener = (cell, view, cellIndex, dataIndex) =>
        {
            int index = cell.Di + dataIndex;
            if (index >= param.items.Count)
            {
                return null;
            }
            else
            {
                return param.items[index];
            }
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
        SelectEventCardCellView cellView = scroller.GetCellView(cellViewPrefab) as SelectEventCardCellView;

        // data index of the first sub cell
        var di = dataIndex * this.numberOfCellsPerRow;

        cellView.name = "Cell " + (di).ToString() + " to " + ((di) + this.numberOfCellsPerRow - 1).ToString();
        cellView.dataIndex = dataIndex;
        cellView.cellIndex = cellIndex;

        // pass in a reference to our data set with the offset for this cell
        cellView.SetData(this.onEventListener, di, (rowCellView) =>
        {
            /*rowCellView.BindEvent(SelectEventCardRowCellView.EVENT.Item, (evt, arg) =>
            {
                CommonProcessController.PlayButtonSound();
                int index = int.Parse(((GameObject)arg).name);

                SBDebug.Log("index = " + index);

                ResetSelectedCard(index);
            });*/
        });

        // return the cell to the scroller
        return cellView;
    }

    /*void ResetSelectedCard(int index)
    {
        Params param = (Params)this.paramBuffer;

        for (int i = 0; i < param.items.Count; i++)
        {
            param.items[i].isSelected = false;
         }

        this.selectedIndex = index;
        param.items[index].isSelected = true;

        this.scroller.RefreshActiveCellViews();

        this.RefreshConfimButton();
    }

    void RefreshConfimButton()
    {
        if(this.selectedIndex < 0)
        {
            this.confirmButton.interactable = false;
        }
        else
        {
            this.confirmButton.interactable = true;
        }
    }*/
}
