using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms.DataVisualization.Charting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static MissionPopup;
using MissionType = com.snowballs.SWHJ.type.MissionType;

public class EventMissionInfoPopup : Popup, IEnhancedScrollerDelegate
{

    private List<Info> _data;
    public float cellViewSize;

    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;

    [SerializeField] private TextMeshProUGUI Title;
    [SerializeField] private TextMeshProUGUI bottomTitle;    
    
    [SerializeField] private RawImage titleImage;    

    private List<MissionStorage.EventMissionInfoData> eventBannerList;

    public new class Params : Popup.Params
    {
        public string title;
        public List<MissionStorage.EventMissionInfoData> eventMissionsList;
        public string bottomTitle;
        public WWWFile.DownloadPath _titleImage;
        public MissionType missionType;
    }



    // Start is called before the first frame update
    void Start()
    {
       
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
            otherPlayerItem.datas = eventBannerList[i].Missions;
            otherPlayerItem.isMark = eventBannerList[i].IsRedDot;
            otherPlayerItem.titleImage = eventBannerList[i].HeaderImage;
            otherPlayerItem.bottomLocale = eventBannerList[i].BottomLocale;
            otherPlayerItem.missionType = MissionType.Event;
            otherPlayerItem.missionCode = eventBannerList[i].MissionInfoSheetData.Code;                  

            if (eventBannerList[i].IsClearReward)
            {
                otherPlayerItem.missionTitle = LocaleController.GetMissionLocale(3);
                otherPlayerItem.missionRewardTitleImage = TextureController.GetTexturePath(SBDataSheet.Instance.MissionResource[4]);
                otherPlayerItem.clearCount = eventBannerList[i].ClearCount;
                otherPlayerItem.allClearCount = eventBannerList[i].ClearAllCount;
                otherPlayerItem.missionRewardImage = eventBannerList[i].ClearRewardImage;
                otherPlayerItem.missionRewardTitle = eventBannerList[i].ClearRewardTitle;
                otherPlayerItem.missionRewardQuantity = eventBannerList[i].ClearRewardQuantity.ToString();
                otherPlayerItem.IsClearRewardBoxItem = eventBannerList[i].IsClearRewardBoxItem;
                otherPlayerItem.ClearRewardBoxItems = eventBannerList[i].ClearRewardBoxItems;
            }            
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

    public class Info
    {
        public WWWFile.DownloadPath eventBannerImage;
        public Func<DateTime> timeFunc;
        public DateTime endTime;
        public string helpLocale;
        public List<MissionStorage.MissionBundleData> datas;
        public bool isMark;
        public WWWFile.DownloadPath titleImage;
        public string bottomLocale;
        public string missionTitle;
        public WWWFile.DownloadPath missionRewardTitleImage;
        public int clearCount;
        public int allClearCount;
        public WWWFile.DownloadPath missionRewardImage;
        public string missionRewardTitle;
        public string missionRewardQuantity;
        public MissionType missionType;
        public int missionCode;
        public bool IsClearRewardBoxItem;
        public List<ItemBox> ClearRewardBoxItems;
    }
}
