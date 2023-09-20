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
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EventNoticePopup : Popup, IEnhancedScrollerDelegate
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("로그인씬에서 로비씬으로 넘어갈때 이벤트가 존재한다면 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("이벤트 배너 이미지는 에셋에서 가져옵니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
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

    private LobbyView lobbyView;
    public new class Params : Popup.Params
    {
        public LobbyView lobbyView;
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
        
        this.lobbyView = param.lobbyView;
        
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
                
                if (data.LobbyBanner.URI.Contains("Pass")) 
                    this.ClickEventIcon(data.LobbyBanner.URI, 4);
                else if (data.LobbyBanner.URI.Contains("DailyBonus")) 
                    this.ClickEventIcon(data.LobbyBanner.URI, 3);
                else if(data.LobbyBanner.URI.Contains("ScoreMode"))
                    ClickScoreMode();
                this.Close();
            }
        };

        noticeList = GameStorage.EventStorage.EventNoticeDisplayList;

        this.cellHeight = 346;

        this.maxCount = noticeList.Count;

        this.scroller.ReloadData();
    }
    
    
    private void ClickScoreMode()
    {
        if(lobbyView != null) lobbyView.OnScoreModeBtn();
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

    void ClickEventIcon(string uri, int lobbyIconType)
    {
        if(this.lobbyView == null) return;
        
        string[] subs = uri.Split(":");

        if ((subs != null) && (subs.Length > 1))
        {
            if (lobbyIconType == 3)
            {
                int dailyBonusID = -1;
                int.TryParse(subs[1], out dailyBonusID);

                if (dailyBonusID != -1)
                {
                    var targetIconObj = lobbyView.GetDailyEventObj(dailyBonusID);
                    if(targetIconObj == null) return;
                            
                    var buttonView = targetIconObj.GetComponent<LobbySubMenuButtonView>();
                    if (buttonView != null)
                    {
                        buttonView.OnClick();
                    }
                }
            }
            else if (lobbyIconType == 4)
            {
                int passID = -1;
                int.TryParse(subs[1], out passID);

                if (passID != -1)
                {
                    var targetIconObj = lobbyView.GetPassIconObj(passID);
                    if(targetIconObj == null) return;
                            
                    var buttonView = targetIconObj.GetComponent<LobbySubMenuButtonView>();
                    if (buttonView != null)
                    {
                        buttonView.OnClick();
                    }
                }
            }
        }
    }

}
