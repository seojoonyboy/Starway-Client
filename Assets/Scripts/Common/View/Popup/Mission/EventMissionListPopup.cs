using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Network.Dto;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Snowballs.Client.Foundation.UIExtention;
using static MissionPopup;
using MissionType = Snowballs.Client.Type.MissionType;
using Snowballs.Client.Foundation;

public class EventMissionListPopup : Popup, IEnhancedScrollerDelegate
{

    private List<Info> _data;
    public float cellViewSize;

    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("로비 -> 이벤트미션아이콘클릭  -> 이벤트 배너 클릭 // 이벤트 미션 관리 창 입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("EventMissionList를 사용하지만 안에 있는 EventMissionList은 따로 수정 하셔야 합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private RawImage titleImage;

    [SerializeField] private TextMeshProUGUI bottomText;
    [SerializeField] private TextMeshProUGUI missionTitle;
    [SerializeField] private TextMeshProUGUI progress;
    [SerializeField] private TextMeshProUGUI missionRewardTitle;
    [SerializeField] private TextMeshProUGUI missionRewardQuantity;

    [SerializeField] private TextMeshProUGUI missionTime;

    [SerializeField] private GameObject missionList;
    
    [SerializeField] private GameObject newMark;

    [SerializeField] private RawImage rewardTitleImage;
    [SerializeField] private RawImage rewardImage;

    [SerializeField] private GameObject receivableButton, notAchieveButton, completButton;
    [SerializeField] private TextMeshProUGUI receivableText, notAchieveText;

    [SerializeField] private Image MissionScroll_Image;                     //SWAT

    [SerializeField] private Sprite[] missionScrollImage;                   //SWAT

    EventMissionInfoPopup _eventMissionInfoPopup;
    
    float scrollPosition;

    int index;

    Coroutine co;

    public new class Params : Popup.Params
    {
        public List<MissionStorage.MissionBundleData> datas;
        public string _helpLocale;
        public WWWFile.DownloadPath titleImage;
        public string _bottomLocale;
        public string _missionTitle;
        public WWWFile.DownloadPath _missionRewardTitleImage;
        public string _missionClear;        
        public string _missionAllClear;
        public WWWFile.DownloadPath _missionRewardImage;
        public string _missionRewardTitle;
        public string _missionRewardQuantity;
        public bool IsClearRewardBoxItem;
        public List<ItemBox> ClearRewardBoxItems;

        public MissionStatusType rewardstatus;
        public int missionCode;
        public int bundileCode;
        public MissionType missionType;

        public Func<DateTime> timeFunc;
        public DateTime endTime;

        public EventMissionInfoPopup eventMissionInfoPopup;

        public int index;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }


    // Update is called once per frame
    public override void OnOpen()
    {
        base.OnOpen();
        
        scroller.Delegate = this;
        Params pB = this.paramBuffer as EventMissionListPopup.Params;

        _eventMissionInfoPopup = pB.eventMissionInfoPopup;
        
        titleImage.SetTexture(pB.titleImage);
        bottomText.text = pB._bottomLocale;        

        if(null == pB._missionTitle)
        {
            missionList.SetActive(false);
            this.scroller.GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    this.scroller.GetComponent<RectTransform>().offsetMax = new Vector2(0, 120);
                    break;
                
                default:
                    this.scroller.GetComponent<RectTransform>().offsetMax = new Vector2(0, 200);
                    break;
            }
        }
        else
        {
            missionTitle.text = pB._missionTitle;
            missionTitle.ForceMeshUpdate();
            if (missionTitle.textInfo.lineCount > 1)
            {
                missionTitle.lineSpacing = -40f;
            }
            
            rewardTitleImage.SetTexture(pB._missionRewardTitleImage);

            progress.text = pB._missionClear + " / " + pB._missionAllClear;
            progress.ForceMeshUpdate();
            if (progress.textInfo.lineCount > 1)
            {
                progress.text = pB._missionClear + "\n" + "/" + pB._missionAllClear;
                progress.lineSpacing = -40f;
            }
            
            rewardImage.SetTexture(pB._missionRewardImage);
            missionRewardTitle.text = pB._missionRewardTitle;
            missionRewardQuantity.text = "X" + pB._missionRewardQuantity;
        }

        receivableText.text = LocaleController.GetMissionLocale(13);
        notAchieveText.text = LocaleController.GetMissionLocale(13);
        
        bool isIkon = CommonProcessController.GetNameString() == CommonProcessController.IKONINFO;
        
        switch (pB.rewardstatus)
        {
            case MissionStatusType.NotAchieve:
                if(!isIkon){ MissionScroll_Image.sprite = missionScrollImage[1]; }
                ToggleButton(notAchieveButton);
                break;
            case MissionStatusType.Receivable:
                if(!isIkon){ MissionScroll_Image.sprite = missionScrollImage[0]; }
                ToggleButton(receivableButton);
                break;
            case MissionStatusType.Complete:
                if(!isIkon){ MissionScroll_Image.sprite = missionScrollImage[2]; }
                ToggleButton(completButton);
                break;
            default:
                if(!isIkon){ MissionScroll_Image.sprite = missionScrollImage[1]; }
                ToggleButton(notAchieveButton);
                break;
        }

        if(pB.rewardstatus == MissionStatusType.Receivable)
        {
            newMark.SetActive(true);
        }
        else
        {
            newMark.SetActive(false);
        }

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

            co = CoroutineTaskManager.AddTask(this.RemainingTimeTask(signal, pB));
        }

        index = pB.index;

        this.LoadData();

        scroller.ReloadData(scrollPosition);
    }

    private void ToggleButton(GameObject targetObj)
    {
        this.notAchieveButton.SetActive(this.notAchieveButton == targetObj);
        this.receivableButton.SetActive(this.receivableButton == targetObj);
        this.completButton.SetActive(this.completButton == targetObj);
    }

    private void LoadData()
    {
        _data = new List<Info>();
        Params pB = this.paramBuffer as EventMissionListPopup.Params;
        for (int i = 0; i < pB.datas.Count; i++)
        {
            Info otherPlayerItem = new Info();
            otherPlayerItem.Title = pB.datas[i].Title;
            otherPlayerItem.rewardTitle = pB.datas[i].RewardTitle;
            otherPlayerItem.rewardIcon = pB.datas[i].RewardImage;
            otherPlayerItem.Quantity = pB.datas[i].Quantity.ToString();
            otherPlayerItem.progress = pB.datas[i].ProgressValue.ToString() + " / " + pB.datas[i].MissionCount.ToString();
            otherPlayerItem.rewardTitleImage = pB.datas[i].TitleImage;
            otherPlayerItem.status = pB.datas[i].status;
            otherPlayerItem.IsClearRewardBoxItem = pB.datas[i].IsRewardBoxItem;
            otherPlayerItem.ClearRewardBoxItems = pB.datas[i].RewardBoxItems;
            otherPlayerItem.code = pB.missionCode;
            otherPlayerItem.bundileCode = pB.datas[i].MissionBundle.Code;
            otherPlayerItem.allCount = pB.datas[i].MissionCount.ToString();
            otherPlayerItem.clearCount = pB.datas[i].ProgressValue.ToString();
            _data.Add(otherPlayerItem);
        }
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

        RefreshEventData();


    }

    void RefreshEventData()
    {
        ViewController.OpenConfirmPopup(129, (isOk) =>
        {
            GameStorage.MissionStorage.UpdateEventMissionDataList();

            if (GameStorage.MissionStorage.EventMissionDisplayList.Count > 0)
            {
                this.Close();
                _eventMissionInfoPopup.OnOpen();
            }
            else
            {
                this.AllClose();
            }

            CoroutineTaskManager.AddTask(CommonProcessController.UpdateEventMissionInfo(() =>
            {

            }, true));
        });        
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


    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        // first, we get a cell from the scroller by passing a prefab.
        // if the scroller finds one it can recycle it will do so, otherwise
        // it will create a new cell.
        EventMissionListItemView cellView = scroller.GetCellView(cellViewPrefab) as EventMissionListItemView;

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
        public string rewardTitle;
        public WWWFile.DownloadPath rewardIcon;
        public WWWFile.DownloadPath rewardImage;
        public WWWFile.DownloadPath rewardTitleImage;
        public string Quantity;
        public string progress;
        public MissionStatusType status;
        public bool IsClearRewardBoxItem;
        public List<ItemBox> ClearRewardBoxItems;
        public int code;
        public int bundileCode;
        public string allCount;
        public string clearCount;
    }

    public void AllClose()
    {
        this.result.args = true;
        this.OnTriggerX();        
    }

    public void RefreshEvent()
    {
        EventMissionInfoPopup.Params P = new EventMissionInfoPopup.Params();
        
    }
   
    public void Detail()
    {
        EventDetailPopup.Params p = new EventDetailPopup.Params();
        Params pB = this.paramBuffer as EventMissionListPopup.Params;
        p._Help = pB._helpLocale;
        Popup.Load("Mission/EventDetailPopup", p, (popup, result) => { });
    }

    // 미션 모두 클리어 보상 획득
    public void OnClickReward()
    {
        CommonProcessController.PlayButtonSound();
        RewardShowPopup.Params popup = new RewardShowPopup.Params();

        int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
        var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);

        Params pB = this.paramBuffer as EventMissionListPopup.Params;

        popup.itemParam = new List<RewardItemView.Param>();
        
        if (pB.IsClearRewardBoxItem)
        {

            for (int i = 0; i < pB.ClearRewardBoxItems.Count; i++)
            {
                var item = pB.ClearRewardBoxItems[i].GetItemProductionByItemProduction();

                RewardItemView.Param itemParam = new RewardItemView.Param();
                itemParam.itemPath = TextureController.GetTexturePath(item.GetItemResourceByIconImage());
                itemParam.itemName = LocaleController.GetLocale(item.GetItemLocaleByNameLocale());
                itemParam.count = string.Format("X{0}", pB.ClearRewardBoxItems[i].ItemQuantity.ConvertCommaString());

                popup.itemParam.Add(itemParam);
            }

            Popup.Load("RewardShowPopup", popup, (pop, result) => { });

        }
    }

    // 보상 획득 통신
    public void GetReward(MissionStatusType missionStatusType, int missioncode, int bundilecode)
    {
        
        scrollPosition = scroller.NormalizedScrollPosition;
        
        Params pB = this.paramBuffer as EventMissionListPopup.Params;

        

        if (missionStatusType == MissionStatusType.Receivable)
        {
            var networkManager = GameScene.Instance.NetworkManager;

            var gameStorage = GameStorage.Instance.GetStorage<MissionStorage>();

            CodeValueDto codeValue = new CodeValueDto(missioncode, bundilecode);
            
            RequestDto<CodeValueDto> requestDto = new RequestDto<CodeValueDto>(0, codeValue, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();
            networkManager.ReceiveMission(requestDto, (response) =>
            {
                LoadingIndicator.Hide();
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    //this.Hide();
                    if (response.data != null)
                    {

                        ViewController.OpenRewardPopup(response.data, () =>
                        {
                            //  this.Show();
                            GameStorage.ItemStorage.GetReward(response.data);
                        });
                    }
                    
                    //  this.seasonInfoScrollView.Scroller.RefreshActiveCellViews();
                    gameStorage.SetMissionRewardComplete(pB.missionType, missioncode, bundilecode);
                    _eventMissionInfoPopup.EventRefresh();

                    this.Refresh();
                    //this.OnOpen();
                    //_eventMissionItemView.Onclick();
                }
                else
                {

                }
            });
        }        
    }

    public void OnClickShowReward()
    {
        CommonProcessController.PlayButtonSound();
        RewardShowPopup.Params popup = new RewardShowPopup.Params();

        Params pB = this.paramBuffer as EventMissionListPopup.Params;

        popup.itemParam = new List<RewardItemView.Param>();


        if (pB.IsClearRewardBoxItem)
        {

            for (int i = 0; i < pB.ClearRewardBoxItems.Count; i++)
            {
                var item = pB.ClearRewardBoxItems[i].GetItemProductionByItemProduction();

                RewardItemView.Param itemParam = new RewardItemView.Param();
                itemParam.itemPath = TextureController.GetTexturePath(item.GetItemResourceByIconImage());
                itemParam.itemName = LocaleController.GetLocale(item.GetItemLocaleByNameLocale());
                itemParam.count = string.Format("X{0}", pB.ClearRewardBoxItems[i].ItemQuantity.ConvertCommaString());

                popup.itemParam.Add(itemParam);
            }

            Popup.Load("RewardShowPopup", popup, (pop, result) => { });

        }
    }

    void Refresh()
    {
        Params pB = this.paramBuffer as EventMissionListPopup.Params;
        _eventMissionInfoPopup.EventMissionListRefresh(index, pB);
        CoroutineTaskManager.RemoveTask(co);
        this.OnOpen();
    }

    public void GetAllClear()
    {
        Params pB = this.paramBuffer as EventMissionListPopup.Params;

        this.GetReward(MissionStatusType.Receivable, pB.missionCode, 0);
    }
    
    public override void OnBack()
    {
        if(_eventMissionInfoPopup!=null)
            _eventMissionInfoPopup.Show();
        base.OnBack();
    }
}
