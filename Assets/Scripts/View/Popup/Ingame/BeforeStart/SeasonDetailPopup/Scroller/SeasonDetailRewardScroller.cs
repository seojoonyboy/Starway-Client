using System;
using System.Collections.Generic;
using UnityEngine;

using EnhancedUI.EnhancedScroller;
using TMPro;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using Snowballs.Sheets.Data;

public class SeasonDetailRewardScroller : View, IEnhancedScrollerDelegate
{
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    
    public class Param
    {
        public int scoreModeInfoCode;
    }

    private List<RowData> data;

    public class RowData
    {
        public ScoreRewardSon rewardData;
        public List<Reward> rewards;
    }
    
    public class Reward
    {
        public ItemProduction type;
        public int amount;

        public Reward(ItemProduction type, int amount)
        {
            this.type = type;
            this.amount = amount;
        }
    }

    private void Start()
    {
        scroller.Delegate = this;
    }

    public void SetData(Param p)
    {
        var totalRewards = GameStorage.ScoreModeStorage.GetTotalRewardInfo(p.scoreModeInfoCode);
        this.data = new List<RowData>();
        
        for (int i = 0; i < totalRewards.Count; i++)
        {
            RowData rowData = new RowData();
            rowData.rewards = new List<Reward>();
            rowData.rewardData = totalRewards[i];
            
            var item1 = totalRewards[i].GetItemProductionByItem1();
            if(item1 != null) rowData.rewards.Add(new Reward(item1, totalRewards[i].Value1));
            
            var item2 = totalRewards[i].GetItemProductionByItem2();
            if(item2 != null) rowData.rewards.Add(new Reward(item2, totalRewards[i].Value2));
            
            var item3 = totalRewards[i].GetItemProductionByItem3();
            if(item3 != null) rowData.rewards.Add(new Reward(item3, totalRewards[i].Value3));
            
            this.data.Add(rowData);
        }
        
        this.scroller.ReloadData();
    }
    
    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return this.data.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return 120.0f;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        SeasonDetailRewardCellView cellView = scroller.GetCellView(cellViewPrefab) as SeasonDetailRewardCellView;
        cellView.name = "Cell " + dataIndex;
        cellView.dataIndex = dataIndex;
        cellView.cellIndex = cellIndex;
        
        cellView.SetData(data[dataIndex]);
        
        return cellView;
    }
}
