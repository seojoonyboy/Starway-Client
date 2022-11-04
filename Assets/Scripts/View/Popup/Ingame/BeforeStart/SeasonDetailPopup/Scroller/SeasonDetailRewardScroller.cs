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

    private List<ScoreRewardSon> totalRewards;
    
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
        this.totalRewards = totalRewards;
        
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
        
        cellView.SetData(data[dataIndex], this, dataIndex);
        
        return cellView;
    }

    public RankCalcResult GetRankRangeResult(int dataIndex)
    {
        RankCalcResult result = new RankCalcResult();

        var targetData = this.data[dataIndex];
        int minRank = targetData.rewardData.MinRank;
        int rankMaxPer = targetData.rewardData.RankMaxPer;

        if ((minRank > 0) && (rankMaxPer == 0))
        {
            int prevMinRank = 0;

            if (dataIndex > 0)
            {
                prevMinRank = this.data[dataIndex - 1].rewardData.MinRank;
            }

            int deltaMinRank = minRank - prevMinRank;
            if (deltaMinRank > 1)
            {
                //범위 순위
                result.isRange = true;
                result.from = prevMinRank + 1;
                result.to = minRank;
            }
            else
            {
                //고정 순위
                result.isRange = false;
                result.rank = minRank;
            }
        }
        else
        {
            if((minRank == 0) && (rankMaxPer > 0))
            {
                //상위 00%
                result.isRange = false;
                result.upper = rankMaxPer;
            }
        }
        return result;
    }

    public class RankCalcResult
    {
        public bool isRange;
        public int? rank;           //범위가 아닌 순위 고정인 경우
        public int? from;           //범위인 경우 범위 시작점
        public int? to;             //범위인 경우 범위 끝점
        public int? upper;          //상위 몇프로 표시인 경우
    }
}
