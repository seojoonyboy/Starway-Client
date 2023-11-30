using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static MissionPopup;
using MissionType = Snowballs.Client.Type.MissionType;

public class EventMissionInfoPopup : Popup, IEnhancedScrollerDelegate
{

    private List<Info> _data;
    public float cellViewSize;

    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("로비 -> 이벤트미션아이콘클릭 // 이벤트 미션 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("EventMission 프리팹을 사용합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;

    [SerializeField] private TextMeshProUGUI Title;
    [SerializeField] private TextMeshProUGUI bottomTitle;    
    
    [SerializeField] private RawImage titleImage;    

    private List<MissionStorage.EventMissionInfoData> eventBannerList;

    public EventMissionListPopup.Params eventMissionList;

    public new class Params : Popup.Params
    {
        public string title;
        public List<MissionStorage.EventMissionInfoData> eventMissionsList;
        public string bottomTitle;
        public WWWFile.DownloadPath _titleImage;
        public MissionType missionType;
    }

    
    public override void OnOpen()
    {
        base.OnOpen();
        
        Params pB = this.paramBuffer as EventMissionInfoPopup.Params;
        Title.text = pB.title;
                
        bottomTitle.text = pB.bottomTitle;

        eventBannerList = pB.eventMissionsList;

        titleImage.SetTexture(pB._titleImage);
        

        scroller.Delegate = this;

        this.LoadData();
    }


    private void LoadData()
    {
        _data = new List<Info>();
        

        for (int i = 0; i < eventBannerList.Count; i++)
        {
            Info otherPlayerItem = new Info();
            otherPlayerItem.eventBannerImage = eventBannerList[i].BannerImage;
            otherPlayerItem.timeFunc = () =>
            {
                return SBTime.Instance.ServerTime;
            };
            otherPlayerItem.endTime = eventBannerList[i].MissionEndTime;
            otherPlayerItem.helpLocale = eventBannerList[i].HelpLocale;
            otherPlayerItem.index = i;
            otherPlayerItem.isMark = eventBannerList[i].IsRedDot;
            _data.Add(otherPlayerItem);
        }
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        // first, we get a cell from the scroller by passing a prefab.
        // if the scroller finds one it can recycle it will do so, otherwise
        // it will create a new cell.
        EventMissionItemView cellView = scroller.GetCellView(cellViewPrefab) as EventMissionItemView;

        // set the name of the game object to the cell's data index.
        // this is optional, but it helps up debug the objects in
        // the scene hierarchy.
        cellView.name = "Cell " + dataIndex.ToString();

        // in this example, we just pass the data to our cell's view which will update its UI        

        cellView.SetData(_data[dataIndex], this);

        // return the cell to the scroller
        return cellView;
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return _data.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return cellViewSize;
    }

    public void EventMissionListData(int index)
    {
        EventMissionListPopup.Params p = new EventMissionListPopup.Params();
        p.datas = eventBannerList[index].Missions;
        p._helpLocale = eventBannerList[index].HelpLocale;
        p.titleImage = eventBannerList[index].HeaderImage;
        p._bottomLocale = eventBannerList[index].BottomLocale;
        p.missionType = MissionType.Event;
        p.missionCode = eventBannerList[index].MissionInfoSheetData.Code;

        if (eventBannerList[index].IsClearReward)
        {
            p._missionTitle = LocaleController.GetMissionLocale(3);
            p._missionRewardTitleImage = TextureController.GetTexturePath(SBDataSheet.Instance.MissionResource[4]);
            p._missionClear = eventBannerList[index].ClearCount.ConvertCommaString();
            p._missionAllClear = eventBannerList[index].ClearAllCount.ConvertCommaString();
            p._missionRewardImage = eventBannerList[index].ClearRewardImage;
            p._missionRewardTitle = eventBannerList[index].ClearRewardTitle;
            p._missionRewardQuantity = eventBannerList[index].ClearRewardQuantity.ConvertCommaString();
            p.IsClearRewardBoxItem = eventBannerList[index].IsClearRewardBoxItem;
            p.ClearRewardBoxItems = eventBannerList[index].ClearRewardBoxItems;
            p.rewardstatus = eventBannerList[index].ClearStatus;
        }                                                                
        p.timeFunc = () =>
        {
            return SBTime.Instance.ServerTime;
        };
        p.endTime = eventBannerList[index].MissionEndTime;
        p.eventMissionInfoPopup = this;
        p.index = index;

        this.Hide();
        
        Popup.Load("Mission/EventMissionListPopup", p, (popup, result) =>
        {
            //PopupRoot.Instance.CloseNoneResultAllPopup();            
            if (result.args != null)
            {
                bool isOnX = (bool)result.args;
                if (isOnX)
                {
                    PopupRoot.Instance.CloseNoneResultAllPopup();
                }
            }

        });
    }

    public void EventMissionListRefresh(int index, EventMissionListPopup.Params param)
    {
        EventMissionListPopup.Params p = param as EventMissionListPopup.Params;
        p.datas = eventBannerList[index].Missions;
        p._helpLocale = eventBannerList[index].HelpLocale;
        p.titleImage = eventBannerList[index].HeaderImage;
        p._bottomLocale = eventBannerList[index].BottomLocale;
        p.missionType = MissionType.Event;
        p.missionCode = eventBannerList[index].MissionInfoSheetData.Code;

        if (eventBannerList[index].IsClearReward)
        {
            p._missionTitle = LocaleController.GetMissionLocale(3);
            p._missionRewardTitleImage = TextureController.GetTexturePath(SBDataSheet.Instance.MissionResource[4]);
            p._missionClear = eventBannerList[index].ClearCount.ConvertCommaString();
            p._missionAllClear = eventBannerList[index].ClearAllCount.ConvertCommaString();
            p._missionRewardImage = eventBannerList[index].ClearRewardImage;
            p._missionRewardTitle = eventBannerList[index].ClearRewardTitle;
            p._missionRewardQuantity = eventBannerList[index].ClearRewardQuantity.ConvertCommaString();
            p.IsClearRewardBoxItem = eventBannerList[index].IsClearRewardBoxItem;
            p.ClearRewardBoxItems = eventBannerList[index].ClearRewardBoxItems;
            p.rewardstatus = eventBannerList[index].ClearStatus;
        }
        p.timeFunc = () =>
        {
            return SBTime.Instance.ServerTime;
        };
        p.endTime = eventBannerList[index].MissionEndTime;
        p.eventMissionInfoPopup = this;
        p.index = index;        
    }

    public void OnEventDetail(int index)
    {
        EventDetailPopup.Params p = new EventDetailPopup.Params();
        p._Help = eventBannerList[index].HelpLocale;
        Popup.Load("Mission/EventDetailPopup", p, (popup, result) => { });
    }

    public void EventRefresh()
    {
        MissionStorage missionStorage = GameStorage.Instance.GetStorage<MissionStorage>();

        var eventMissionInfoDataList = missionStorage.EventMissionDisplayList;

        EventMissionInfoPopup.Params p = this.paramBuffer as EventMissionInfoPopup.Params;

        p.title = LocaleController.GetMissionLocale(6);
        p.eventMissionsList = eventMissionInfoDataList;
        p.bottomTitle = LocaleController.GetMissionLocale(7);
        p._titleImage = TextureController.GetTexturePath(SBDataSheet.Instance.MissionResource[1]);
        p.missionType = MissionType.Event;

        this.OnOpen();
    }

    public class Info
    {
        public WWWFile.DownloadPath eventBannerImage;
        public Func<DateTime> timeFunc;
        public DateTime endTime;
        public string helpLocale;       
        public bool isMark;
        public int index;
    }

    public void OnClick()
    {
        this.OnOpen();
    }
}
