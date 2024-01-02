using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;

using TMPro;

using Random = System.Random;

using NaughtyAttributes;

public class AttendanceCheckPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("출석아이콘을 누르게되면 나타나는 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("대부분의 중요 이미지를 에셋에서 가져옵니다. Attendance 폴더에 있는 모든 프리팹을 다 사용합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private AttendanceItem attendanceItem;
    [SerializeField] private TextMeshProUGUI remainingTime;
    [SerializeField] private Image background;
    [SerializeField] private AccumulateRewardItemView[] accumulateRewardItemViews;

    [SerializeField] private TextMeshProUGUI totalRewardReceivedHeaderText;
    [SerializeField] private TextMeshProUGUI totalRewardReceivedCount;
    
    [SerializeField] private TextMeshProUGUI bottomHeaderText, bottomContext;

    [SerializeField] private AttendanceRewardDescriptionModal descriptionModal;
    [SerializeField] private GameObject rewardPopupDimmedObj;

    [SerializeField] private TextMeshProUGUI availableRewardItemExHeaderText;
    [SerializeField] private TextMeshProUGUI rewardCountHeaderText;
    
    [SerializeField] private GameObject availableRewardItemExObj;
    [SerializeField] private Transform availableRewardItemExObjParent;

    [SerializeField] private GameObject timerObj;

    //현재 팝업 상태
    private STATE _currentState = STATE.None;
    public STATE CurrentState => this._currentState;

    private int eventCode;

    private DailyDto dailyDto;
    private List<DailyReward> dailyRewards;
    private List<DailyCumReward> dailyCumRewards;
    
    private int totalAccumulateCount;
    private CodeValueDto[] todayReceivedRewards;

    public int lobbyIconCode;
    
    public override void OnOpen()
    {
        base.OnOpen();
        this.SetCanvasSorting();
        this.LoadingData();
    }

    public new class Params : Popup.Params
    {
        public int lobbyIconCode;
        public int eventCode;

        public DailyDto dailyDto;
        public DailyBonusInfo dailyBonusInfoData;               //DailyBonusInfo 시트 데이터
        public List<DailyReward> dailyRewardData;               //DailyReward 시트 데이터
        public List<DailyCumReward> dailyCumRewardData;         //DailyCumReward 시트 데이터

        public bool isTimerExist = true;
        
        public Int32? notReceiveRewardCommentLocale;
        public Int32? alreadyReceiveRewardCommentLocale;
        public Int32? bottomContextLocale;
        public Int32? bottomHeaderLocale;
    }
    
    private void LoadingData()
    {
        this.SetState(STATE.LoadingData);
    }

    //Note. 하루가 지나면 9칸 모두 초기화 된다. (다시 9개 중 무작위 1개를 선택하게 됨)
    private void Init()
    {
        Params pB = this.paramBuffer as Params;
        this.eventCode = pB.eventCode;
        this.dailyDto = pB.dailyDto;
        this.lobbyIconCode = pB.lobbyIconCode;
        this.dailyRewards = pB.dailyRewardData;
        this.dailyCumRewards = pB.dailyCumRewardData;
        
        SBDebug.Log(string.Format("DailyEvent Popup opened. code : {0}", this.eventCode));
        SBDebug.Log(string.Format("DailyEvent Popup opened. beginAt : {0}", pB.dailyBonusInfoData.DT_StartAt));
        SBDebug.Log(string.Format("DailyEvent Popup opened. endAt : {0}", pB.dailyBonusInfoData.DT_EndAt));
        
        this.SetWeightDict(pB.dailyRewardData);
        
        DailyDto dailyDto = pB.dailyDto;
        
        int[] receivedList = dailyDto.receivedCumRewards;
        this.totalAccumulateCount = receivedList.Length;
        
        int bgIndex = pB.dailyBonusInfoData.BGRes;
        int cardFrontImageIndex = pB.dailyBonusInfoData.CardFrontRes;
        int cardBackImageIndex = pB.dailyBonusInfoData.CardBackRes;
        
        string bgLocaleAddress = string.Empty;
        string cardFrontImageLocaleAddress = string.Empty;
        string cardBackImageLocaleAddress = string.Empty;
        
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

        bgLocaleAddress = LocaleController.GetEventResource(bgIndex);
        cardFrontImageLocaleAddress = LocaleController.GetEventResource(cardFrontImageIndex);
        cardBackImageLocaleAddress = LocaleController.GetEventResource(cardBackImageIndex);
        

        this.InitBackground(bgLocaleAddress);
        this.InitAccumulateRewardImage(pB.dailyCumRewardData, playerStorage.Locale);
        this.InitAvailableRewardExList(pB.dailyBonusInfoData);

        //Note. Server에서 하루가 지나면 todayReceivedPos 값, todayReceivedReward 값이 초기화 될 것이다.
        int receivedPos = dailyDto.todayReceivedPos;
        this.todayReceivedRewards = dailyDto.todayReceivedItems;
        
        var signal = new CancellableSignal(() => { return this == null; });
        
        this.timerObj.SetActive(pB.isTimerExist);
        if (pB.isTimerExist)
        {
            CoroutineTaskManager.AddTask(RemainingTimeTask(signal, pB.dailyBonusInfoData.DT_EndAt));
            this.headerText.GetComponent<RectTransform>().localPosition = new Vector3(0, 130f, 0);
        }
        else
        {
            this.remainingTime.text = string.Empty;
            CoroutineTaskManager.AddTask(RemainingTimeTask(signal));
            this.headerText.GetComponent<RectTransform>().localPosition = new Vector3(0, 110f, 0);
        }
        
        this.SetLocales();

        this.SetState(STATE.LoadingDataDone);

        string cardFrontImagePath = AssetPathController.PATH_FOLDER_ASSETS + cardFrontImageLocaleAddress;
        string cardBackImagePath = AssetPathController.PATH_FOLDER_ASSETS + cardBackImageLocaleAddress;
        
        var copiedIndex = 1;
        CoroutineTaskManager.AddTask(
            DownloadCardImages(
                (cardFrontTexture, cardBackTexture) =>
                {
                    AttendanceItem.Param itemParam = new AttendanceItem.Param();
                    itemParam.isEventPopup = pB.dailyBonusInfoData.EndAt != 0;
                    itemParam.dailyID = this.dailyDto.code;
                    itemParam.frontCardImageTexture = cardFrontTexture;
                    itemParam.backCardImageTexture = cardBackTexture;
                    itemParam.itemIndex = copiedIndex;

                    if (copiedIndex == receivedPos)
                    {
                        itemParam.isOpened = true;
                            
                        if(this.todayReceivedRewards != null)
                            itemParam.todayReceivedItems = this.todayReceivedRewards;
                    }
                    else
                    {
                        itemParam.isOpened = false;
                    }
                        
                    attendanceItem.Init(itemParam);
                }, cardFrontImagePath, cardBackImagePath
            )
        );
        
        //오늘 이미 보상을 받은 상태인 경우 하루가 지나기 전까지는 보상 요청을 할 수 없음
        attendanceItem.canOpen = this.todayReceivedRewards.Length == 0;

        IEnumerator DownloadCardImages(Action<Texture2D, Texture2D> cb, string cardFrontPath, string cardBackPath)
        {
            bool isFinished = false;

            Texture2D cardFrontTexture = null;
            Texture2D cardBackTexture = null;
            
            WWWFile.DownloadPath cardFrontDownloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes,
                String.Empty, 
                cardFrontPath
            );
            
            TextureController.GetTexture(cardFrontDownloadPath, false, (isSuccess, texture) =>
            {
                cardFrontTexture = texture;
                isFinished = true;
            });

            yield return new WaitUntil(() => isFinished);

            isFinished = false;

            WWWFile.DownloadPath cardBackDownloadPath = new WWWFile.DownloadPath(
                    WWWFile.TYPE.Bytes, 
                    String.Empty, 
                    cardBackPath
            );
            
            TextureController.GetTexture(cardBackDownloadPath, false, (isSuccess, texture) =>
            {
                cardBackTexture = texture;
                isFinished = true;
            });
            
            yield return new WaitUntil(() => isFinished);
            
            cb?.Invoke(cardFrontTexture, cardBackTexture);
        }
    }

    private Func<DateTime> timeFunc = () => { return SBTime.Instance.ServerTime; };

    IEnumerator RemainingTimeTask(CancellableSignal signal, DateTime endTime)
    {
        var wfef = new WaitForEndOfFrame();

        DateTime now;
        DateTime beginTime = this.timeFunc();
        TimeSpan remainingTime;
        do
        {
            now = this.timeFunc();

            //날짜 변경됨 (팝업 다시 오픈)
            if (!string.IsNullOrEmpty(GameStorage.DailyDtoUpdatedTime.ToString()))
            {
                if (GameStorage.DailyDtoUpdatedTime.Day < now.Day)
                {
                    SBDebug.Log("Day Changed");
                
                    EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
                    var dailyDto = eventStorage.GetDailyEventData(this.eventCode).dailyDto;
                    dailyDto.todayReceivedPos = 0;
                    dailyDto.todayReceivedReward = 0;
                             
                    this.OnDayChanged();
                    yield break;
                }
            }
            
            if (now <= endTime)
            {
                remainingTime = endTime - now;
                this.UpdateSeasonRemainingTime(remainingTime);
            }
            else
            {
                //이벤트 시간 만료
                this.OnEndTime();
            }
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= endTime);
    }

    IEnumerator RemainingTimeTask(CancellableSignal signal)
    {
        var wfef = new WaitForEndOfFrame();

        DateTime now;
        DateTime beginTime = this.timeFunc();
        TimeSpan remainingTime;
        
        do
        {
            now = this.timeFunc();

            //날짜 변경됨 (팝업 다시 오픈)
            if (GameStorage.DailyDtoUpdatedTime.Day < now.Day)
            {
                SBDebug.Log("Day Changed");
                
                EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
                var dailyDto = eventStorage.GetDailyEventData(this.eventCode).dailyDto;
                dailyDto.todayReceivedPos = 0;
                dailyDto.todayReceivedReward = 0;

                Params pB = this.paramBuffer as Params;
                bool repeatBool = pB.dailyBonusInfoData.RepeatBool;
                if (repeatBool)
                {
                    //최대 누적 보상 수령 이후 다시 0으로 초기화 시킨다.
                    if (dailyDto.receivedCumRewards.Length == this.dailyCumRewards.Count)
                    {
                        dailyDto.receivedCumRewards = new int[0];

                        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                        EventLocale countLocale = SBDataSheet.Instance.EventLocale[9999];
                        if (countLocale != null)
                        {
                            this.totalRewardReceivedCount.text = 0 + LocaleController.GetEventLocale(9999);
                        }
                        else
                            this.totalRewardReceivedCount.text = 0 + "";
                    }
                }

                this.OnDayChanged();
                
                yield break;
            }
            
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (true);
        
    }

    private void OnDayChanged()
    {
        BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.DayChanged", 0);
        StopAllCoroutines();
        
        ConfirmPopup.Params popup = new ConfirmPopup.Params();
        
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        if (playerStorage.Locale == "ko")
        {
            popup.dummyHeaderText = SBDataSheet.Instance.EventLocale[9993] != null
                ? SBDataSheet.Instance.EventLocale[9993].KoKR
                : "안내";

            popup.dummyContext = SBDataSheet.Instance.EventLocale[9994] != null
                ? SBDataSheet.Instance.EventLocale[9994].KoKR
                : "밤 12시가 지나 화면이 새로고침 됩니다.";
        }
        else
        {
            popup.dummyHeaderText = SBDataSheet.Instance.EventLocale[9993] != null
                ? SBDataSheet.Instance.EventLocale[9993].EnUS
                : "Notice";
            
            popup.dummyContext = SBDataSheet.Instance.EventLocale[9994] != null
                ? SBDataSheet.Instance.EventLocale[9994].EnUS
                : "Midnight KST has passed. Screen is being refreshed.";
        }

        popup.isCloseBtnNeed = true;

        this.Hide();
        Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
        {
            this.result.args = true;
            this.OnTriggerX();           
        });
        
        this.rewardPopupDimmedObj.SetActive(false);
    }

    /*public override void OnTriggerX()
    {
        base.OnTriggerX();
    }*/
   
    private void OnEndTime()
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        ConfirmPopup.Params popup = new ConfirmPopup.Params();

        if (playerStorage.Locale == "ko")
        {
            popup.dummyHeaderText = SBDataSheet.Instance.EventLocale[9993] != null
                ? SBDataSheet.Instance.EventLocale[9993].KoKR
                : "안내";
            
            popup.dummyContext = SBDataSheet.Instance.EventLocale[9995] != null
                ? SBDataSheet.Instance.EventLocale[9995].KoKR
                : "이벤트 기간이 종료되었습니다.";
        }
        else
        {
            popup.dummyHeaderText = SBDataSheet.Instance.EventLocale[9993] != null
                ? SBDataSheet.Instance.EventLocale[9993].EnUS
                : "안내";
            
            popup.dummyContext = SBDataSheet.Instance.EventLocale[9995] != null
                ? SBDataSheet.Instance.EventLocale[9995].EnUS
                : "Event period has ended.";
        }
        popup.isCloseBtnNeed = true;

        this.Hide();
        Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
        {
            base.OnTriggerX();
        });
    }

    //보상 획득시 다른 슬롯 모두 잠금
    private void LockItemView()
    {
        attendanceItem.canOpen = false;
    }

    private void UpdateSeasonRemainingTime(TimeSpan time)
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        string playerLocale = playerStorage.Locale;
        
        if (time.Days >= 1)
        {
            int targetLocaleCode = 301;
            string localeStr = string.Empty;
            
            localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
            
            localeStr = localeStr.Replace("{0}", time.Days.ToString());
            localeStr = localeStr.Replace("{1}", time.Hours.ToString());
            this.remainingTime.text = localeStr;
        }
        else if (time.Hours >= 1)
        {
            int targetLocaleCode = 302;
            string localeStr = string.Empty;
            
            localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
            
            localeStr = localeStr.Replace("{0}", time.Hours.ToString());
            localeStr = localeStr.Replace("{1}", time.Minutes.ToString());
            this.remainingTime.text = localeStr;
        }
        else
        {
            if (time.Minutes >= 1)
            {
                int targetLocaleCode = 304;
                string localeStr = string.Empty;
                
                localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                
                localeStr = localeStr.Replace("{0}", time.Minutes.ToString());
                localeStr = localeStr.Replace("{1}", time.Seconds.ToString());
                this.remainingTime.text = localeStr;
            }
            else
            {
                int targetLocaleCode = 305;
                string localeStr = string.Empty;
                
                localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                
                localeStr = localeStr.Replace("{0}", time.Seconds.ToString());
                this.remainingTime.text = localeStr;
            }
        }
    }

    private void SetLocales()
    {
        Params pB = this.paramBuffer as Params;
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
        if (this.todayReceivedRewards.Length == 0) this.headerText.text = LocaleController.GetEventLocale(9990);
        else { this.headerText.text = LocaleController.GetEventLocale(9997); }

        rewardCountHeaderText.text = LocaleController.GetEventLocale(9991);
        
        if (pB.bottomHeaderLocale.HasValue)
        {
            this.bottomHeaderText.text = LocaleController.GetEventLocale(pB.bottomHeaderLocale.Value);
        }

        if (pB.bottomContextLocale.HasValue)
        {
            this.bottomContext.text = this.GetSystemLocale(pB.bottomContextLocale.Value);
        }
        
        var countLocale = SBDataSheet.Instance.EventLocale[9999];
        
        this.totalRewardReceivedCount.text = countLocale!=null ? pB.dailyDto.count + LocaleController.GetEventLocale(9999) : pB.dailyDto.count.ToString();
        
    }

    //획득 가능 보상 목록
    private void InitAvailableRewardExList(DailyBonusInfo dailyBonusInfo)
    {
        var dailyRewardList = dailyBonusInfo.GetDailyReward();
        foreach (DailyReward dailyReward in dailyRewardList)
        {
            ItemProduction itemProduction = dailyReward.GetItemProductionByItem();
            var itemImagePath = TextureController.GetTexturePath(itemProduction.GetItemResourceByIconImage());
            var availableItemObj = Instantiate(this.availableRewardItemExObj, this.availableRewardItemExObjParent);

            AvailableAttendanceItemView itemView = availableItemObj.GetComponent<AvailableAttendanceItemView>();
            AvailableAttendanceItemView.Param itemViewParam = new AvailableAttendanceItemView.Param();
            itemViewParam.imagePath = itemImagePath;
            itemViewParam.amount = dailyReward.Value;
            itemViewParam.dailyReward = dailyReward;
            itemViewParam.OnClickAction = OnClickAvailableRewardItem;
            itemView.Refresh(itemViewParam);
        }
    }

    private void OnClickAvailableRewardItem(DailyReward dailyReward)
    {
        var targetItemProduction = SBDataSheet.Instance.ItemProduction[dailyReward.Item];
        bool isBoxItem = targetItemProduction.ItemType == 3 || targetItemProduction.ItemType == 4;
        if(!isBoxItem) return;
     
        AttendanceRewardDescriptionModal.Params modalParam = new AttendanceRewardDescriptionModal.Params();
        modalParam.rewardItems = new List<AttendanceRewardDescriptionModal.Item>();
        
        CoroutineTaskManager.AddTask(_DownloadTextures(() =>
        {
            this.descriptionModal.OnOpen(modalParam);
        }, targetItemProduction.ItemType));

        IEnumerator _DownloadTextures(Action cb, int itemType)
        {
            //랜덤 박스
            if (itemType == 4)
            {
                List<ItemRandomBox> randomBoxItems = targetItemProduction.GetRandomBoxBundle();
                
                foreach (ItemRandomBox randomBox in randomBoxItems)
                {
                    bool isFinished = false;
                    
                    var iconImage = randomBox.GetItemProductionByItemProduction().GetItemResourceByIconImage();
                    var downloadPath = TextureController.GetTexturePath(iconImage);
                    TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
                    {
                        modalParam.rewardItems.Add(
                            new AttendanceRewardDescriptionModal.Item(texture, dailyReward.Value)
                        );
                        
                        isFinished = true;
                    });
                    
                    yield return new WaitUntil(() => isFinished);

                    modalParam.isRandomBox = true;
                }

                cb?.Invoke();
            }
            //일반 박스
            else
            {
                var boxItems = SBDataSheet.Instance.ItemProduction[dailyReward.Item]
                    .GetBoxBundle();
                foreach (ItemBox boxItem in boxItems)
                {
                    bool isFinished = false;
                
                    ItemResource iconImage = SBDataSheet.Instance.ItemProduction[boxItem.ItemProduction].GetItemResourceByIconImage();
                    var downloadPath = TextureController.GetTexturePath(iconImage);
                    TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
                    {
                        modalParam.rewardItems.Add(
                            new AttendanceRewardDescriptionModal.Item(texture, boxItem.ItemQuantity)
                        );

                        isFinished = true;
                    });
                
                    yield return new WaitUntil(() => isFinished);
                }
            
                cb?.Invoke();
            }
        }
    }

    private void InitBackground(string localeAddress)
    {
        string filePath = AssetPathController.PATH_FOLDER_ASSETS + localeAddress;
        if (!File.Exists(filePath)) return;

        Texture2D texture = new Texture2D(1, 1);
        texture.LoadImage(File.ReadAllBytes(filePath));
        this.background.sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f), 100.0f);
        this.background.SetNativeSize();
    }

    private void InitAccumulateRewardImage(List<DailyCumReward> cumRewards, string playerLocale)
    {
        //순서대로 들어온다는 전제로..
        for (int i = 0; i < cumRewards.Count; i++)
        {
            DailyCumReward dailyReward = cumRewards[i];

            AccumulateRewardItemView.Params rewardItemViewParams = new AccumulateRewardItemView.Params();

            int rewardBoxResCode = dailyReward.RewardBoxRes;
            int rewardBoxOpenResCode = dailyReward.RewardBoxOpenRes;
            
            string rewardBoxPath = String.Empty;
            string rewardBoxOpenPath = String.Empty;

            rewardBoxPath = AssetPathController.PATH_FOLDER_ASSETS +
                            LocaleController.GetEventResource(rewardBoxResCode);
            rewardBoxOpenPath = AssetPathController.PATH_FOLDER_ASSETS +
                                LocaleController.GetEventResource(rewardBoxOpenResCode);
            
            if (File.Exists(rewardBoxPath))
            {
                var tex = new Texture2D(1, 1);
                tex.LoadImage(File.ReadAllBytes(rewardBoxPath));

                rewardItemViewParams.defaultImageTexture = tex;
            }

            if (File.Exists(rewardBoxOpenPath))
            {
                var tex = new Texture2D(1, 1);
                tex.LoadImage(File.ReadAllBytes(rewardBoxOpenPath));

                rewardItemViewParams.openImageTexture = tex;
            }
            rewardItemViewParams.number = dailyReward.DailyCumCount;
            rewardItemViewParams.playerLocale = playerLocale;
            rewardItemViewParams.isReceived = this.dailyCumRewards[i].DailyCumCount <= this.dailyDto.count;
            rewardItemViewParams.dailyCumReward = dailyReward;
            rewardItemViewParams.descriptionModal = this.descriptionModal;
            
            this.accumulateRewardItemViews[i].Refresh(rewardItemViewParams);
        }
    }

    private Dictionary<int, int> _weightDict = null;
    private void SetWeightDict(List<DailyReward> list)
    {
        _weightDict = new Dictionary<int, int>();

        foreach (DailyReward dailyReward in list)
        {
            _weightDict.Add(dailyReward.Code, dailyReward.Probability);
        }
    }

    private bool isRewardTask = false;
    /// <summary>
    /// 보상 요청을 위한 클릭
    /// </summary>
    public void OnClickReward(AttendanceItem attendanceItem)
    {
        //이미 다른 보상을 요청중이면 차단
        if(this.isRewardTask) return;
        if(!attendanceItem.CanClick()) return;
        
        this.isRewardTask = true;

        this.LockItemView();
        EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
        var eventData = eventStorage.GetDailyEventData(this.eventCode);
        
        attendanceItem.OnClick(
            this, 
            dailyDto, 
            dailyCumRewards, 
            eventData, 
            (slotIndex, acquiredItemDto) =>
        {
            eventData.dailyDto.todayReceivedPos = slotIndex;

            var targetReward = this.dailyRewards.Find(x => 
                (x.Bundle == eventData.dailyBonusInfo.DailyReward) && 
                (x.Item == acquiredItemDto.acquiredItems[0].code) && 
                ((x.Value == acquiredItemDto.acquiredItems[0].count)));
            
            if (targetReward != null)
            {
                //this.todayReceivedRewards = eventData.dailyDto.todayReceivedItems = targetReward.Code;
            }

            if (acquiredItemDto != null)
            {
                //Deep Copy to copiedAcquiredItemDto
                VariationItemDto[] copiedAcquiredItems = acquiredItemDto.acquiredItems != null ? 
                    new VariationItemDto[acquiredItemDto.acquiredItems.Length] : new VariationItemDto[0];
                VariationItemDto[] copiedNotReceivedItems = acquiredItemDto.notReceivedItems != null ?
                    new VariationItemDto[acquiredItemDto.notReceivedItems.Length] : new VariationItemDto[0];
                
                for (int i = 0; i < copiedAcquiredItems.Length; i++)
                {
                    copiedAcquiredItems[i] = acquiredItemDto.acquiredItems[i];
                }
                
                for (int i = 0; i < copiedNotReceivedItems.Length; i++)
                {
                    copiedNotReceivedItems[i] = acquiredItemDto.notReceivedItems[i];
                }
                
                AcquiredItemDto copiedAcquiredItemDto = new AcquiredItemDto(
                    copiedAcquiredItems, 
                    copiedNotReceivedItems
                );

                if (acquiredItemDto.cards == null)
                {
                    VariationItemDto[] tmp1 = new VariationItemDto[]{ acquiredItemDto.acquiredItems[0] };
                    copiedAcquiredItemDto.acquiredItems = tmp1;
                }
                //end Deep Copy

                this.rewardPopupDimmedObj.SetActive(true);
                
                CommonProcessController.PlayEffectSound("Common", 2);

                //1단계...보상 획득 팝업 처리
                this.Hide();
                ViewController.OpenRewardPopup(copiedAcquiredItemDto, () =>
                {
                    Int32[] tmp;
                    if (eventData.dailyDto.receivedCumRewards.Length == 0) { tmp = new Int32[0]; }
                    else { tmp = eventData.dailyDto.receivedCumRewards; }
                    var tmp2 = new Int32[tmp.Length + 1];
                    for (int i = 0; i < tmp.Length; i++) { tmp2[i] = tmp[i]; }
                    tmp2[tmp.Length] = copiedAcquiredItemDto.acquiredItems[0].code;

                    eventData.dailyDto.receivedCumRewards = tmp2;
                    eventData.dailyDto.count += 1;
                    
                    BroadcastTunnel<string, int>.Notify("Snowballs.Client.RefreshRedDot", 0);
            
                    //도달된 누적보상이 있다면, 해당 누적보상 index값을 찾는다.
                    if (this.dailyCumRewards != null)
                    {
                        bool isCloseBlack = true;
                        for (int i = 0; i < this.dailyCumRewards.Count; i++)
                        {
                            DailyCumReward dailyCumReward = this.dailyCumRewards[i];
                            bool isBoxItem = SBDataSheet.Instance.ItemProduction[dailyCumReward.Item].ItemType == 3;

                            //박스 보상인 경우
                            if (isBoxItem)
                            {
                                var boxItems = SBDataSheet.Instance.ItemProduction[dailyCumReward.Item].GetBoxBundle();
                                
                                //누적보상에 도달한 경우
                                if (dailyCumReward.DailyCumCount == eventData.dailyDto.count)
                                {
                                    VariationItemDto[] acquiredItems = new VariationItemDto[boxItems.Count];
                                    for (int j = 0; j < boxItems.Count; j++)
                                    {
                                        acquiredItems[j] = new VariationItemDto(boxItems[j].ItemProduction, boxItems[j].ItemQuantity);
                                    }
                                   
                                    VariationItemDto[] notReceivedItems = new VariationItemDto[0];

                                    AcquiredItemDto itemDto = new AcquiredItemDto(acquiredItems, notReceivedItems);
                                    
                                    //2단계...누적포상 팝업
                                    var i1 = i;
                                    
                                    copiedAcquiredItemDto.cards = acquiredItemDto.cards;
                                    itemDto.cards = copiedAcquiredItemDto.cards;

                                    isCloseBlack = false;
                                    ViewController.OpenRewardPopup(itemDto, () =>
                                    {
                                        this.Show();
                                        this.accumulateRewardItemViews[i1].SetStateOpen();
                                        this.rewardPopupDimmedObj.SetActive(false);
                                        
                                        ItemStorage itemStorage = GameStorage.Instance.GetStorage<ItemStorage>();
                                        itemStorage.GetReward(acquiredItemDto);
                                    });
                                }
                                else
                                {
                                    
                                }
                            }
                            //박스 보상이 아닌 경우
                            else
                            {
                                if (dailyCumReward.DailyCumCount == eventData.dailyDto.count)
                                {
                                    VariationItemDto[] acquiredItems = new VariationItemDto[1];
                                    acquiredItems[0] = new VariationItemDto(
                                        this.dailyCumRewards[i].Item, 
                                        this.dailyCumRewards[i].Value
                                    );
                                    VariationItemDto[] notReceivedItems = new VariationItemDto[0];
                                    AcquiredItemDto itemDto = new AcquiredItemDto(acquiredItems, notReceivedItems);
                                
                                    //2단계...누적포상 팝업
                                    var i1 = i;
                                    
                                    var itemProduction = dailyCumReward.GetItemProductionByItem();
                                    bool isCardItem = (ItemDataItemType)itemProduction.ItemType == ItemDataItemType.Card;
                                    if (isCardItem)
                                    {
                                        copiedAcquiredItemDto.cards = acquiredItemDto.cards;
                                        itemDto.cards = copiedAcquiredItemDto.cards;
                                    }

                                    isCloseBlack = false;
                                    ViewController.OpenRewardPopup(itemDto, () =>
                                    {
                                        this.Show();
                                        this.accumulateRewardItemViews[i1].SetStateOpen();
                                        this.rewardPopupDimmedObj.SetActive(false);
                                        
                                        ItemStorage itemStorage = GameStorage.Instance.GetStorage<ItemStorage>();
                                        itemStorage.GetReward(acquiredItemDto);
                                    });
                                }
                            }
                        }

                        if(isCloseBlack)
                        {
                            this.Show();
                            this.rewardPopupDimmedObj.SetActive(false);

                            ItemStorage itemStorage = GameStorage.Instance.GetStorage<ItemStorage>();
                            itemStorage.GetReward(acquiredItemDto);
                        }
                    }
                    else
                    {
                        this.Show();
                        this.rewardPopupDimmedObj.SetActive(false);
                        
                        ItemStorage itemStorage = GameStorage.Instance.GetStorage<ItemStorage>();
                        itemStorage.GetReward(acquiredItemDto);
                    }
                    
                    this.SetLocales();
                
                    this.isRewardTask = false;
                });
            }
        });
    }

    //보상 수령 요청 (보상 코드, 선택 포지션)
    public void RequestReward(int slotIndex, AttendanceItem attendanceItem, Action<ResponseDto<AcquiredItemDto>> cb)
    {
        UInt16 requestCount = 0;
        //code값은 DailyInfo의 Code값을 전달한다!
        DailyReceiveDto receiveDto = new DailyReceiveDto(this.eventCode, slotIndex);

        RequestDto<DailyReceiveDto> requestDto = new RequestDto<DailyReceiveDto>(
            requestCount,
            receiveDto,
            Guid.NewGuid().ToString(),
            SBTime.Instance.ISOServerTime
        );

        GameDaily.Receive(requestDto, (responseDto) =>
        {
            if (responseDto.code == (int)ResponseCode.OK)
            {
                HistoryDto dto = new HistoryDto("DailyBonusInfo", this.eventCode);
                RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                    Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                var networkManager = GameScene.Instance.NetworkManager;
                networkManager.Ack(historyRequestDto, (ackResponse) =>
                {
                    cb?.Invoke(responseDto);
                });

                GameStorage.DailyDtoUpdatedTime = SBTime.Instance.ServerTime;
            }
            else
            {
                SBDebug.Log("Reward Receive Request Error In AttendanceCheckPopup");
                cb?.Invoke(responseDto);
            }
        });
    }

    public void BlockCloseButton()
    {
        this.closeBtn.enabled = false;
    }

    public void UnBlockCloseButton()
    {
        this.closeBtn.enabled = true;
    }
    
    private void SetState(STATE newState)
    {
        if (this.CurrentState == newState)
        {
            Debug.Log("Same State!!");
            return;
        }
        
        switch (newState)
        {
            case STATE.LoadingData:
                LoadingIndicator.Show();
                this.Init();
                break;
            case STATE.LoadingDataDone:
                LoadingIndicator.Hide();
                break;
        }
        this._currentState = newState;
    }

    private void SetCanvasSorting()
    {
        descriptionModal.gameObject.SetActive(true);
        var canvas = descriptionModal.gameObject.GetComponent<Canvas>();
        canvas.overrideSorting = true;
        var sortingLayerID = SortingLayer.NameToID("IngameModal");
        canvas.sortingLayerID = sortingLayerID;
        canvas.sortingOrder = 210;
        descriptionModal.gameObject.SetActive(false);
    }
    
    public enum STATE
    {
        None = 0,
        LoadingData = 1,
        LoadingDataDone = 2,
        Done = 5
    }
}
