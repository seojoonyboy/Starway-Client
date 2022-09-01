using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.presenter;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EventNoticePopup : Popup, IEnhancedScrollerDelegate
{
    // 스크롤
    [SerializeField] private EnhancedScroller scroller;

    // 스크롤에서 생성되어지는 프리팹
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    // 기본 Cell의 높이 값.
    [SerializeField] private float cellHeight;

    [SerializeField] private Toggle today;

    // 총 아이템 개수.
    private int maxCount;

    EventNoticeItemView.OnGetParamDelegate onGetParamDelegate;
    EventNoticeItemView.OnClickDelegate onClickDelegate;

    List<EventStorage.LobbyBannerData> noticeList;

    //url 이동을 수행하면서 닫히는가?
    private bool isUrlMoved;

    public new class Params : Popup.Params
    {
      
    }

    public override void OnOpen()
    {
        this.isUrlMoved = false;
        scroller.Delegate = this;

        base.OnOpen();

        SetData();
    }

    public override void Close()
    {
        result.args = this.isUrlMoved;
        base.Close();

        if(today.isOn)
        {
            GameStorage.EventNoticeTodayDate = SBTime.Instance.ServerTime.ToString("yyyyMMdd");
        }
    }

    public void SetData()
    {
        Params param = (Params)this.paramBuffer;

        this.onGetParamDelegate = (view, dataIndex) =>
        {
            return GetRewardParam(dataIndex);
        };

        this.onClickDelegate = (view, dataIndex) =>
        {
            var data = noticeList[dataIndex];

            CommonProcessController.OnOpenUri(data.LobbyBanner.URI);
  
            if (!string.IsNullOrEmpty(data.LobbyBanner.URI))
            {
                this.isUrlMoved = true;
                this.Close();
            }
        };

        noticeList = GameStorage.EventStorage.EventNoticeDisplayList;

        this.cellHeight = 298;

        this.maxCount = noticeList.Count;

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
        EventNoticeItemView cellView = scroller.GetCellView(cellViewPrefab) as EventNoticeItemView;

        cellView.name = dataIndex.ToString();
        cellView.dataIndex = dataIndex;
        cellView.cellIndex = cellIndex;

       cellView.SetData(this.onGetParamDelegate, this.onClickDelegate);
        return cellView;
    }


    EventNoticeItemView.Params GetRewardParam(int index)
    {
        EventNoticeItemView.Params param = new EventNoticeItemView.Params();

        param.itemPath = noticeList[index].BannerImagePath;
         
        return param;
    }

    

}
