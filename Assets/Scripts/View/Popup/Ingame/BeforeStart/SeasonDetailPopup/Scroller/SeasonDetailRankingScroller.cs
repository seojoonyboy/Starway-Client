using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using TMPro;
using EnhancedUI.EnhancedScroller;

using com.snowballs.SWHJ.client.view;
using Snowballs.Sheets.Data;

public class SeasonDetailRankingScroller : View, IEnhancedScrollerDelegate
{
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    // 한줄에 아이템 개수.
    [SerializeField] private int numberOfCellsPerRow = 5;
    
    // 기본 Cell의 높이 값.
    [SerializeField] private float cellHeight;

    public void Start()
    {
        this.scroller.Delegate = this;
        this.InitLocales();
    }

    private void InitLocales()
    {
        
    }

    public class Param
    {
        public int scoreModeInfoCode;
    }
    
    public void SetData(Param p)
    {
        this.scroller.ReloadData();
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return 0;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return this.cellHeight;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        SeasonDetailRewardCellView cellView = scroller.GetCellView(cellViewPrefab) as SeasonDetailRewardCellView;
        cellView.name = "Cell " + dataIndex;
        cellView.dataIndex = dataIndex;
        cellView.cellIndex = cellIndex;

        // return the cell to the scroller
        return cellView;
    }
}
