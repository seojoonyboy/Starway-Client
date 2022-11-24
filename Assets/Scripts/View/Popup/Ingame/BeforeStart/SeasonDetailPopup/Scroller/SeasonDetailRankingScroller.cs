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
    //[SerializeField] private int numberOfCellsPerRow = 5;
    
    // 기본 Cell의 높이 값.
    [SerializeField] private float cellHeight;

    // 총 아이템 개수.
    private int maxCount;

    SeasonRankingCellView.OnGetParamDelegate onGetParamDelegate;
    SeasonRankingCellView.OnClickInfoDelegate onClickInfoDelegate;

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
        //public List<SeasonRankingCellView.Params> rankingParams;
    }

    public void SetData(int maxCount, float height, SeasonRankingCellView.OnGetParamDelegate onGetParamDelegate, SeasonRankingCellView.OnClickInfoDelegate onClickInfoDelegate)
    {
        this.cellHeight = height;

        this.maxCount = maxCount;

        this.onGetParamDelegate = onGetParamDelegate;
        this.onClickInfoDelegate = onClickInfoDelegate;

        this.scroller.ReloadData();
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return this.maxCount;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return this.cellHeight;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        SeasonRankingCellView cellView = scroller.GetCellView(cellViewPrefab) as SeasonRankingCellView;
        cellView.name = dataIndex.ToString();
        cellView.dataIndex = dataIndex;
        cellView.cellIndex = cellIndex;

        cellView.SetData(this.onGetParamDelegate, onClickInfoDelegate);

        // return the cell to the scroller
        return cellView;
    }
}
