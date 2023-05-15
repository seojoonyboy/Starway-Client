using Assets.Scripts.Particle;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionPopup : Popup, IEnhancedScrollerDelegate
{

    public float cellViewSize;

    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private MissionItemView AllMissionView;

    [SerializeField] private GameObject sceneAppearEffectImage;

    [SerializeField] private TextMeshProUGUI missionTitle;
    [SerializeField] private RawImage titleImage;
    [SerializeField] private TextMeshProUGUI missionTime;
    [SerializeField] private TextMeshProUGUI rewardTitle;
    [SerializeField] private TextMeshProUGUI rewardQuantity;
    [SerializeField] private TextMeshProUGUI rewardTopTitle;
    [SerializeField] private RawImage rewardImage;
    [SerializeField] private TextMeshProUGUI allCount;


    public GameObject sceneAppear => sceneAppearEffectImage;

    private List<Info> _data;

    


    public new class Params : Popup.Params
    {
        public string title;
        public WWWFile.DownloadPath titleImage;

        public Func<DateTime> timeFunc;
        public DateTime endTime;
        public string rewardTopTitle;
        public string rewardTitle;
        public string rewardTitleTop;
        public int rewardQuantity;
        public WWWFile.DownloadPath rewardIcon;
        public int allClearCount;
    }

    // Start is called before the first frame update
    void Start()
    {
        MoveEffect.PopupFadeEffect(sceneAppearEffectImage, 1f);
    }

    public override void OnOpen()
    {

        Params pB = this.paramBuffer as MissionPopup.Params;

        missionTitle.text = pB.title;
        titleImage.SetTexture(pB.titleImage);
        rewardTitle.text = pB.rewardTitle;
        rewardQuantity.text = "x" + pB.rewardQuantity.ToString();
        rewardImage.SetTexture(pB.rewardIcon);
        rewardTopTitle.text = pB.rewardTitleTop;

        var now = pB.timeFunc();
        var remainingTime = pB.endTime - now;

        if (remainingTime.TotalDays >= 1)
        {
            this.missionTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.DayHour), remainingTime.Days, remainingTime.Hours);
        }
        else
        {
            var signal = new CancellableSignal(() =>
            {
                return this == null;
            });

            CoroutineTaskManager.AddTask(this.RemainingTimeTask(signal, pB));
        }

        base.OnOpen();

        scroller.Delegate = this;

        this.LoadData();
    }

    IEnumerator RemainingTimeTask(CancellableSignal signal, Params param)
    {
        var wfef = new WaitForEndOfFrame();

        DateTime now;
        TimeSpan remainingTime;
        do
        {
            now = param.timeFunc();

            if (now <= param.endTime)
            {
                remainingTime = param.endTime - now;
                this.UpdateSeasonRemainingTime(remainingTime);
            }
            else
            {
                //this.SetEndTime();
            }
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= param.endTime);

        // this.SetEndTime();
    }

    void UpdateSeasonRemainingTime(TimeSpan time)
    {
        if (time.Hours >= 1)
        {
            this.missionTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.HourMinute), time.Hours, time.Minutes);
        }
        else
        {
            if (time.Minutes >= 1)
            {
                this.missionTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.MinuteSecond), time.Minutes, time.Seconds);
            }
            else
            {
                this.missionTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.Second), time.Seconds);
            }
        }
    }

    private void LoadData()
    {
        _data = new List<Info>();
        
        for(int i =0; i < 8; i++)
        {
            Info otherPlayerItem = new Info();
            _data.Add(otherPlayerItem);
        }
    }


    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        // first, we get a cell from the scroller by passing a prefab.
        // if the scroller finds one it can recycle it will do so, otherwise
        // it will create a new cell.
        MissionItemView cellView = scroller.GetCellView(cellViewPrefab) as MissionItemView;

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
        public string Title;
        public WWWFile.DownloadPath icon;
        public WWWFile.DownloadPath rewardIcon;
        public WWWFile.DownloadPath rewardImage;
        public string rewardinfo;
        public string progress;
        public Rewardstatus reward;
    }

    public enum Rewardstatus
    {
        Non = 1,
        Complete = 2,
        receive = 3,
    }
}
