using com.snowballs.SWHJ.client.model;
using EnhancedUI.EnhancedScroller;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms.DataVisualization.Charting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static MissionPopup;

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

        //Debug.Log("banner : " + eventBannerList[0].BannerImage);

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
            
            if (eventBannerList[i].IsClearReward)
            {
                otherPlayerItem.missionRewardTitle = eventBannerList[i].ClearRewardTitle;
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
        public string missionRewardTitle;
    }
}
