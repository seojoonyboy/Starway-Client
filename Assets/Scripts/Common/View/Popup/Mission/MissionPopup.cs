using Assets.Scripts.Particle;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Client.Type;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MissionType = Snowballs.Client.Type.MissionType;
using Snowballs.Client.Scene;
using Snowballs.Network.Dto;
using Snowballs.Client.Foundation;
using EnhancedScrollerDemos.SelectionDemo;
using NaughtyAttributes;

public class MissionPopup : Popup, IEnhancedScrollerDelegate
{

    public float cellViewSize;

    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("로비->미션 버튼 클릭시 // 미션 관리 창 입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("Mission를 사용하지만 안에 있는 Mission은 따로 수정 하셔야 합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller Dailyscroller;
    [SerializeField] private EnhancedScroller Weeklyscroller;
    [SerializeField] private MissionItemView AllMissionView;

    [SerializeField] private GameObject sceneAppearEffectImage;

    [SerializeField] private TextMeshProUGUI missionTitle;

    [SerializeField] private RawImage titleImage;

    [SerializeField] private TextMeshProUGUI missionTime;
    [SerializeField] private TextMeshProUGUI rewardTitle;
    [SerializeField] private TextMeshProUGUI rewardQuantity;
    [SerializeField] private TextMeshProUGUI rewardTopTitle;

    [SerializeField] private RawImage rewardImage;
    [SerializeField] private RawImage rewardTitleImage;

    [SerializeField] private TextMeshProUGUI allClearCount;

    [SerializeField] private GameObject newMarkImage;

    [SerializeField] private Image dailyOn;
    [SerializeField] private Image dailyOff;
    [SerializeField] private Image weeklyOn;
    [SerializeField] private Image weeklyOff;

    [SerializeField] private GameObject DailyMission;
    [SerializeField] private GameObject WeeklyMission;

    [SerializeField] private GameObject DailyButton;
    [SerializeField] private GameObject WeeklyButton;

    [SerializeField] private TextMeshProUGUI dailyText;
    [SerializeField] private TextMeshProUGUI weeklyText;

    [SerializeField] private Image MissionScroll_Image;                         //SWAT

    [SerializeField] private Sprite[] missionScrollImage;                       //SWAT
    
    [SerializeField] private GameObject receivableButton, notAchieveButton, completButton;
    [SerializeField] private TextMeshProUGUI receivableText, notAchieveText;
    [SerializeField] private GameObject dailyNewMark, weeklyNewMark;

    [SerializeField] private Sprite[] headerImage;

    [SerializeField] private Image titleHeader;




    public GameObject sceneAppear => sceneAppearEffectImage;

    private List<Info> _data;

    float dailyScrollPosition;
    float weeklyScrollPosition;

    public int celIndex;


    Coroutine co;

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
        public WWWFile.DownloadPath rewardTitleIcon;
        public int allClearCount;
        public int clearCount;
        public List<MissionStorage.MissionBundleData> datas;
        public MissionStatusType rewardstatus;
        public int dailyCount;
        public int weeklyCount;
        public bool IsClearRewardBoxItem;
        public List<ItemBox> itemBoxes;
        public int missionCode;        
        public int bundileCode;
        public MissionType missionType;
        public DateTime SetDateTime;
        public string tap_daily;
        public string tap_weekly;
    }
    
    bool sad = false;
    
    public override void OnOpen()
    {        
        OnpenData();

        base.OnOpen();

        
        Dailyscroller.Delegate = this;
        Weeklyscroller.Delegate = this;


        this.LoadData();
        

    }

    //받아온 정보 연결하는 부분
    void OnpenData()
    {
        Params pB = this.paramBuffer as MissionPopup.Params;

        missionTitle.text = pB.title;
       
        titleImage.SetTexture(pB.titleImage);
        rewardTitle.text = pB.rewardTitle;
        rewardQuantity.text = "X" + pB.rewardQuantity.ConvertCommaString();
        rewardImage.SetTexture(pB.rewardIcon);

        rewardTopTitle.text = pB.rewardTitleTop;
        rewardTopTitle.ForceMeshUpdate();
        if (rewardTopTitle.textInfo.lineCount > 1)
        {
            rewardTopTitle.lineSpacing = -40f;
        }

        allClearCount.text = pB.clearCount.ConvertCommaString() + " / " + pB.allClearCount.ConvertCommaString();
        allClearCount.ForceMeshUpdate();        
        if(allClearCount.textInfo.lineCount > 1)
        {
            allClearCount.text = pB.clearCount.ConvertCommaString() + "\n" + "/" + pB.allClearCount.ConvertCommaString();
            allClearCount.lineSpacing = -40f;
            allClearCount.characterSpacing = -3;
        }
                
        rewardTitleImage.SetTexture(pB.rewardTitleIcon);

        receivableText.text = LocaleController.GetMissionLocale(13);
        notAchieveText.text = LocaleController.GetMissionLocale(13);

        dailyText.text = pB.tap_daily;
        weeklyText.text = pB.tap_weekly;

        bool isKwonEunbi = CommonProcessController.GetNameString() == CommonProcessController.KWONEUNBIINFO;

        switch (pB.rewardstatus)
        {
            case MissionStatusType.NotAchieve:
                if (!isKwonEunbi) { MissionScroll_Image.sprite = missionScrollImage[1]; }
                ToggleButton(notAchieveButton);
                break;
            case MissionStatusType.Receivable:
                if (!isKwonEunbi) { MissionScroll_Image.sprite = missionScrollImage[0]; }
                ToggleButton(receivableButton);
                break;
            case MissionStatusType.Complete:
                if (!isKwonEunbi) { MissionScroll_Image.sprite = missionScrollImage[2]; }
                ToggleButton(completButton);
                break;
            default:
                if (!isKwonEunbi) { MissionScroll_Image.sprite = missionScrollImage[1]; }
                ToggleButton(notAchieveButton);
                break;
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

        if (pB.rewardstatus == MissionStatusType.Receivable)
        {
            newMarkImage.SetActive(true);
        }
        else
        {
            newMarkImage.SetActive(false);
        }

        dailyNewMark.SetActive(pB.dailyCount > 0);
        weeklyNewMark.SetActive(pB.weeklyCount > 0);

        if(pB.IsClearRewardBoxItem)
        {
            OnClickShowReward();
        }
                
    }
    
    //상태에 따른 버튼 활성화
    private void ToggleButton(GameObject targetObj)
    {
        this.notAchieveButton.SetActive(this.notAchieveButton == targetObj);
        this.receivableButton.SetActive(this.receivableButton == targetObj);
        this.completButton.SetActive(this.completButton == targetObj);
    }

    //미션 남은 시간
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

        RefreshDailyWeeklyData();
    }

    void RefreshDailyWeeklyData()
    {
        ViewController.OpenConfirmPopup(129, (isOk) =>
        {
            MissionPopup.Params p = this.paramBuffer as MissionPopup.Params;
            if (p.missionType == MissionType.Daily)
            {
                GameStorage.MissionStorage.UpdateDailyMissionData();
            }
            else if(p.missionType == MissionType.Weekly)
            {
                GameStorage.MissionStorage.UpdateWeeklyMissionData();
            }

            CommonProcessController.UpdateDailyWeeklyMissionInfo(() =>
            {
                if(p.missionType == MissionType.Daily)
                {
                    Daily();
                }
                else if(p.missionType == MissionType.Weekly)
                {
                    Weekly();
                }
            }, true);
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

    //하위 미션
    private void LoadData()
    {
        _data = new List<Info>();
        Params pB = this.paramBuffer as MissionPopup.Params;

        for (int i =0; i < pB.datas.Count; i++)
        {
            Info otherPlayerItem = new Info();
            otherPlayerItem.Title = pB.datas[i].Title;
            otherPlayerItem.rewardTitle = pB.datas[i].RewardTitle;
            otherPlayerItem.rewardIcon = pB.datas[i].RewardImage;
            otherPlayerItem.Quantity = pB.datas[i].Quantity.ConvertCommaString();
            otherPlayerItem.progress = pB.datas[i].ProgressValue.ConvertCommaString() + " / " + pB.datas[i].MissionCount.ConvertCommaString();
            otherPlayerItem.rewardTitleImage = pB.datas[i].TitleImage;
            otherPlayerItem.status = pB.datas[i].status;
            otherPlayerItem.IsClearRewardBoxItem = pB.datas[i].IsRewardBoxItem;
            otherPlayerItem.itemBoxes = pB.datas[i].RewardBoxItems;
            otherPlayerItem.code = pB.missionCode;
            otherPlayerItem.bundileCode = pB.datas[i].MissionBundle.Code;
            otherPlayerItem.allCount = pB.datas[i].MissionCount.ConvertCommaString();
            otherPlayerItem.clearCount = pB.datas[i].ProgressValue.ConvertCommaString();
            _data.Add(otherPlayerItem);
        }

        if(DailyMission.activeSelf)
        {

            Dailyscroller.ReloadData(dailyScrollPosition);
            DailyButton.transform.SetSiblingIndex(-1);
            WeeklyButton.transform.SetSiblingIndex(0);
        }
        else
        {            
            Weeklyscroller.ReloadData(weeklyScrollPosition);
            DailyButton.transform.SetSiblingIndex(0);
            WeeklyButton.transform.SetSiblingIndex(-1);
        }                
    }

    // 주간 미션 정보
    public void Weekly()
    {        
        DailyMission.SetActive(false);
        WeeklyMission.SetActive(true);

        Dailyscroller.gameObject.SetActive(false);
        Weeklyscroller.gameObject.SetActive(true);

        dailyOn.gameObject.SetActive(false);
        dailyOff.gameObject.SetActive(true);
        dailyText.color = Color.white;

        weeklyOn.gameObject.SetActive(true);
        weeklyOff.gameObject.SetActive(false);
        weeklyText.color = new Color32(255, 129, 55,255);

        titleHeader.sprite = headerImage[1];


        MissionPopup.Params p = this.paramBuffer as MissionPopup.Params;

        MissionStorage mission = GameStorage.Instance.GetStorage<MissionStorage>();

        p.title = mission.WeeklyMissionData.TitleLocale;
        p.titleImage = mission.WeeklyMissionData.TitleImage;
        p.timeFunc = () =>
        {
            return SBTime.Instance.ServerTime;
        };
        p.endTime = mission.WeeklyMissionData.MissionEndTime;
        p.rewardTitle = mission.WeeklyMissionData.ClearRewardTitle;
        p.rewardQuantity = mission.WeeklyMissionData.ClearRewardQuantity;
        p.rewardIcon = mission.WeeklyMissionData.ClearRewardImage;
        p.rewardTitleTop = LocaleController.GetMissionLocale(2);
        p.allClearCount = mission.WeeklyMissionData.ClearAllCount;
        p.clearCount = mission.WeeklyMissionData.ClearCount;
        p.datas = mission.WeeklyMissionData.Missions;
        p.rewardTitleIcon = TextureController.GetTexturePath(SBDataSheet.Instance.MissionResource[3]);
        p.rewardstatus = mission.WeeklyMissionData.ClearStatus;
        p.dailyCount = mission.RewardableDailyMissionCount;
        p.weeklyCount = mission.RewardableWeeklyMissionCount;
        p.missionCode = mission.WeeklyMissionData.MissionInfoSheetData.Code;
        p.missionType = MissionType.Weekly;

        //this.LoadData();

        CoroutineTaskManager.RemoveTask(co);
        this.OnOpen();
        weeklyScrollPosition = 0;
    }

    // 일일 미션 정보
    public void Daily()
    {
        DailyMission.SetActive(true);
        WeeklyMission.SetActive(false);

        Dailyscroller.gameObject.SetActive(true);
        Weeklyscroller.gameObject.SetActive(false);

        dailyOn.gameObject.SetActive(true);
        dailyOff.gameObject.SetActive(false);
        dailyText.color = new Color32(255, 129, 55,255);

        weeklyOn.gameObject.SetActive(false);
        weeklyOff.gameObject.SetActive(true);
        weeklyText.color = Color.white;

        titleHeader.sprite = headerImage[0];

        MissionPopup.Params p = this.paramBuffer as MissionPopup.Params;

        MissionStorage mission = GameStorage.Instance.GetStorage<MissionStorage>();

        p.title = mission.DailyMissionData.TitleLocale;
        p.titleImage = mission.DailyMissionData.TitleImage;
        p.timeFunc = () =>
        {
            return SBTime.Instance.ServerTime;
        };
        p.endTime = mission.DailyMissionData.MissionEndTime;
        p.rewardTitle = mission.DailyMissionData.ClearRewardTitle;
        p.rewardQuantity = mission.DailyMissionData.ClearRewardQuantity;
        p.rewardIcon = mission.DailyMissionData.ClearRewardImage;
        p.rewardTitleTop = LocaleController.GetMissionLocale(1);
        p.allClearCount = mission.DailyMissionData.ClearAllCount;
        p.clearCount = mission.DailyMissionData.ClearCount;
        p.datas = mission.DailyMissionData.Missions;
        p.rewardTitleIcon = TextureController.GetTexturePath(SBDataSheet.Instance.MissionResource[2]);
        p.rewardstatus = mission.DailyMissionData.ClearStatus;
        p.dailyCount = mission.RewardableDailyMissionCount;
        p.weeklyCount = mission.RewardableWeeklyMissionCount;
        p.missionCode = mission.DailyMissionData.MissionInfoSheetData.Code;
        p.missionType = MissionType.Daily;
        CoroutineTaskManager.RemoveTask(co);

        this.OnOpen();
        dailyScrollPosition = 0;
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
        public string rewardTitle;        
        public WWWFile.DownloadPath rewardIcon;
        public WWWFile.DownloadPath rewardImage;
        public WWWFile.DownloadPath rewardTitleImage;
        public string Quantity;
        public string progress;
        public MissionStatusType status;
        public bool IsClearRewardBoxItem;
        public List<ItemBox> itemBoxes;        
        public int code;
        public int bundileCode;
        public string allCount;
        public string clearCount;
    }

    public enum Rewardstatus
    {
        Non = 1,
        receive = 2,
        Complete = 3,        
    }


    //박스 보상 상세 팝업
    public void OnClickShowReward()
    {
        CommonProcessController.PlayButtonSound();
        RewardShowPopup.Params popup = new RewardShowPopup.Params();

        Params pB = this.paramBuffer as MissionPopup.Params;

        popup.itemParam = new List<RewardItemView.Param>();
        
        
        if (pB.IsClearRewardBoxItem)
        {            

            for (int i = 0; i < pB.itemBoxes.Count; i++)
            {
                var item = pB.itemBoxes[i].GetItemProductionByItemProduction();

                RewardItemView.Param itemParam = new RewardItemView.Param();
                itemParam.itemPath = TextureController.GetTexturePath(item.GetItemResourceByIconImage());
                itemParam.itemName = LocaleController.GetLocale(item.GetItemLocaleByNameLocale());
                itemParam.count = string.Format("X{0}", pB.itemBoxes[i].ItemQuantity.ConvertCommaString());

                popup.itemParam.Add(itemParam);
            }

            Popup.Load("RewardShowPopup", popup, (pop, result) =>{});

        }        
    }

    // 미션 모두 클리어 보상 획득
    public void GetAllClear()
    {
        Params pB = this.paramBuffer as MissionPopup.Params;

        this.GetReward(MissionStatusType.Receivable, pB.missionCode, 0);        
    }

    // 미션 클리어 보상 획득
    public void GetReward(MissionStatusType missionStatusType, int missioncode, int bundilecode)
    {
        
        dailyScrollPosition = Dailyscroller.NormalizedScrollPosition;
        weeklyScrollPosition = Weeklyscroller.NormalizedScrollPosition;

        Params pB = this.paramBuffer as MissionPopup.Params;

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

                    GameStorage.ScoreModeStorage.AddSeasonReward(codeValue.code);

                    //  this.seasonInfoScrollView.Scroller.RefreshActiveCellViews();
                    gameStorage.SetMissionRewardComplete(pB.missionType, missioncode, bundilecode);

                    CoroutineTaskManager.RemoveTask(co);
                    
                    if(pB.missionType == MissionType.Daily)
                    {
                        this.Daily();
                    }                  
                    else if(pB.missionType == MissionType.Weekly)
                    {                        
                        this.Weekly();                     
                    }                    
                }
                else
                {

                }
            });
        }        
    }   
}
