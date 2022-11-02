using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using TMPro;
using EnhancedUI.EnhancedScroller;

using com.snowballs.SWHJ.client.view;

public class SeasonDetailRankingScroller : View, IEnhancedScrollerDelegate
{
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    
    private MyCardCellView.OnEventListener onEventListener;
    
    // 한줄에 아이템 개수.
    [SerializeField] private int numberOfCellsPerRow = 5;
    
    // 기본 Cell의 높이 값.
    [SerializeField] private float cellHeight;
    
    // 총 아이템 개수.
    private int maxCount;
    
    public void Start()
    {
        this.scroller.Delegate = this;
        this.InitLocales();
    }

    private void InitLocales()
    {
        
    }
    
    public void SetData(int maxCount, MyCardCellView.OnEventListener eventListener)
    {
        this.maxCount = maxCount;
        this.onEventListener = eventListener;
        this.scroller.ReloadData();
    }

    
    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return Mathf.CeilToInt(((float)this.maxCount / (float)numberOfCellsPerRow));
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return this.cellHeight;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        throw new System.NotImplementedException();
    }
}
