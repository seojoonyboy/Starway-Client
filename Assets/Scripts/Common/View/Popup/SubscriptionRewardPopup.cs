using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.presenter;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SubscriptionRewardPopup : Popup, IEnhancedScrollerDelegate
{
    // 스크롤
    [SerializeField] private EnhancedScroller scroller;

    // 스크롤에서 생성되어지는 프리팹
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    // 기본 Cell의 높이 값.
    [SerializeField] private float cellHeight;

    // 총 아이템 개수.
    private int maxCount;

    RewardCellView.OnGetParamDelegate onGetParamDelegate;

    List<MembershipCumReward> rewardList;

    int SubscriptionBundle = 0;
    public new class Params : Popup.Params
    {
        public int SubscriptionBundle;
    }

    public override void OnOpen()
    {
        scroller.Delegate = this;

        base.OnOpen();

        SetData();
    }

    public void SetData()
    {
        Params param = (Params)this.paramBuffer;

        SubscriptionBundle = param.SubscriptionBundle;

        this.onGetParamDelegate = (view, dataIndex) =>
        {
            return GetRewardParam(dataIndex);
        };

        rewardList = SBDataSheet.Instance.GetMembershipCumRewardListByBundle(SubscriptionBundle);

        this.cellHeight = 180;

        this.maxCount = rewardList.Count;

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
        RewardCellView cellView = scroller.GetCellView(cellViewPrefab) as RewardCellView;

        cellView.name = dataIndex.ToString();
        cellView.dataIndex = dataIndex;
        cellView.cellIndex = cellIndex;

       cellView.SetData(this.onGetParamDelegate);
        return cellView;
    }


    RewardCellView.Params GetRewardParam(int index)
    {
        RewardCellView.Params param = new RewardCellView.Params();

        param.iconPath = TextureController.GetTexturePath(rewardList[index].GetItemProductionByCumReward().GetItemResourceByIconImage());
        param.rewardTitle = LocaleController.GetLocale(rewardList[index].GetItemProductionByCumReward().GetItemLocaleByNameLocale());
        param.count = rewardList[index].RewardValue.ConvertCommaString();
        param.period = string.Format(LocaleController.GetSystemLocale(211), rewardList[index].CumMonth);
         
        return param;
    }



}
