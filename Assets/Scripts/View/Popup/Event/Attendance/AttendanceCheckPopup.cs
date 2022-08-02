using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.presenter;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;

public class AttendanceCheckPopup : Popup
{
    [SerializeField] private AttendanceItem[] gridItems;
    [SerializeField] private TextMeshProUGUI remainTimeText;
    [SerializeField] private Image background;
    [SerializeField] private AccumulateRewardItemView[] accumulateRewardItemViews;

    [SerializeField] private TextMeshProUGUI remainTime;
    [SerializeField] private TextMeshProUGUI totalRewardReceivedCount;

    [SerializeField] private TextMeshProUGUI bottomHeaderText, bottomContext;
    //팝업이 초기화된 상태인가?
    private bool _isOpened = false;
    public bool IsOpened => this._isOpened;

    //현재 팝업 상태
    private STATE _currentState = STATE.None;
    public STATE CurrentState => this._currentState;

    //보상 획득 이펙트 중인가?
    private bool _isEffectDoing = false;
    public bool IsEffectDoing => this._isEffectDoing;

    private int eventCode;
    
    private Coroutine remainTimeCoroutine = null;
    private int totalAccumulateCount;
    public override void OnOpen()
    {
        base.OnOpen();
        
        this.LoadingData();
        this._isOpened = true;
    }

    public new class Params : Popup.Params
    {
        public int eventCode;
        
        public List<DailyReward> dailyRewardData;               //DailyReward 시트 데이터
        public DailyBonusInfo dailyBonusInfoData;               //DailyBonusInfo 시트 데이터
        public List<DailyCumReward> dailyCumRewardData;         //DailyCumReward 시트 데이터

        public Int32? eventHeaderTextLocale;
        public Int32? bottomContextLocale;
        public Int32? bottomHeaderLocale;
    }
    
    private void LoadingData()
    {
        this.SetState(STATE.LoadingData);
    }

    private void Init()
    {
        Params pB = this.paramBuffer as Params;
        this.eventCode = pB.eventCode;
        
        this.SetWeightDict(pB.dailyRewardData);
        
        int bgIndex = pB.dailyBonusInfoData.BGRes;
        int cardFrontImageIndex = pB.dailyBonusInfoData.CardFrontRes;
        int cardBackImageIndex = pB.dailyBonusInfoData.CardBackRes;
        
        string bgLocaleAddress = string.Empty;
        string cardFrontImageLocaleAddress = string.Empty;
        string cardBackImageLocaleAddress = string.Empty;
        
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        if (playerStorage.Locale == "ko")
        {
            bgLocaleAddress = SBDataSheet.Instance.EventResource[bgIndex].KoKRAddress;
            cardFrontImageLocaleAddress = SBDataSheet.Instance.EventResource[cardFrontImageIndex].KoKRAddress;
            cardBackImageLocaleAddress = SBDataSheet.Instance.EventResource[cardBackImageIndex].KoKRAddress;
        }
        else if (playerStorage.Locale == "en")
        {
            bgLocaleAddress = SBDataSheet.Instance.EventResource[bgIndex].EnUSAddress;
            cardFrontImageLocaleAddress = SBDataSheet.Instance.EventResource[cardFrontImageIndex].EnUSAddress;
            cardBackImageLocaleAddress = SBDataSheet.Instance.EventResource[cardBackImageIndex].EnUSAddress;
        }
        else
        {
            bgLocaleAddress = SBDataSheet.Instance.EventResource[bgIndex].KoKRAddress;
            cardFrontImageLocaleAddress = SBDataSheet.Instance.EventResource[cardFrontImageIndex].KoKRAddress;
            cardBackImageLocaleAddress = SBDataSheet.Instance.EventResource[cardBackImageIndex].KoKRAddress;
        }

        this.InitBackground(bgLocaleAddress);
        this.InitAccumulateRewardImage(pB.dailyCumRewardData, playerStorage.Locale);
        
        this.RequestDailyRewardInfo(eventCode, (dailyDto) =>
        {
            ResponseCode responseCode = (ResponseCode)dailyDto.code;

            if (responseCode == ResponseCode.OK)
            {
                //받은 누적 보상 리스트 (DailyReward 테이블의 Code 값임)
                int[] receivedList = dailyDto.data.receivedCumRewards;
                this.totalAccumulateCount = receivedList.Length;
                
                //받은 보상 수
                int receiveCount = dailyDto.data.count;
                this.totalRewardReceivedCount.text = receiveCount + "회";
                
                //오늘 받은 보상의 오픈 위치 (0이면 default)
                int receivedPos = dailyDto.data.todayReceivedPos;

                //오늘 받은 보상 (DailyReward 테이블의 Code 값임)
                int toadyReceivedReward = dailyDto.data.todayReceivedReward;
                
                //오늘 받은 보상의 보상 시트 코드 (0이면 오늘 보상 받지 않음)
                int todayReceivedReward = dailyDto.data.todayReceivedPos;

                for (int i = 0; i < this.gridItems.Length; i++)
                {
                    AttendanceItem.Params itemParam = new AttendanceItem.Params();
                    itemParam.frontCardTexture = GetCardImage(cardFrontImageLocaleAddress);
                    itemParam.backCardTexture = GetCardImage(cardBackImageLocaleAddress);
                    itemParam.slotIndex = i;

                    bool isAlreadyReceived = (todayReceivedReward != 0) && (receivedPos == i);
                    itemParam.onClick = this.OnClickReward;
                    
                    this.gridItems[i].Refresh(itemParam);
                    if (isAlreadyReceived)
                    {
                        //보상 표시
                        DailyReward select = pB.dailyRewardData.Find(x => x.Code == todayReceivedReward);
                        if (select != null)
                        {
                            Texture2D rewardIconTexture = GameScene.Instance.IconResource.GetIcon(select.Code);

                            int amount = SBDataSheet.Instance.DailyReward[toadyReceivedReward].Value;
                            this.gridItems[i].SetOpenState(rewardIconTexture, amount);
                        }
                    }
                }
            }
            else
            {
                if (dailyDto.error.needPrint) { }
                if (dailyDto.error.needRestart) { }
            }
            
            this.SetState(STATE.LoadingDataDone);
        });

        this.remainTimeCoroutine =
            StartCoroutine(this.UpdateRemainTime(pB.dailyBonusInfoData.DT_EndAt));
        
        this.SetLocales();
    }
    
    IEnumerator UpdateRemainTime(DateTime endAt)
    {
        var startTime = SBTime.Instance.dtoTimeToServerTime(SBTime.Instance.ISOServerTime);
        while (true)
        {
            DateTime isoServerTime = SBTime.Instance.dtoTimeToServerTime(SBTime.Instance.ISOServerTime);
            TimeSpan remainTime = endAt.Subtract(isoServerTime);
            this.remainTimeText.text = remainTime.Days + "일 " + remainTime.Hours + "시간 " + remainTime.Minutes + "분 남음";
            yield return new WaitForSeconds(60f);
            
            //호출하고 하루가 지났는지 확인
            bool isDayChanged = isoServerTime.Day != startTime.Day;
            if (isDayChanged)
            {
                ConfirmPopup.Params p = new ConfirmPopup.Params();
                p.dummyHeaderText = "안내";
                p.dummyContext = "밤 12시가 지나 화면이 새로고침 됩니다.";
                p.isCloseBtnNeed = true;
                var popup = 
                    Popup.Load("System/ConfirmPopup", p, (popup, result) =>
                    {
                        base.OnTriggerX();
                    });
                yield break;
            }
        }
    }

    private void SetLocales()
    {
        Params pB = this.paramBuffer as Params;
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
        if (pB.eventHeaderTextLocale.HasValue)
        {
            if (playerStorage.Locale == "ko")
            {
                this.headerText.text = SBDataSheet.Instance.EventLocale[pB.eventHeaderTextLocale.Value].KoKR;
            }
            else if (playerStorage.Locale == "en")
            {
                this.headerText.text = SBDataSheet.Instance.EventLocale[pB.eventHeaderTextLocale.Value].EnUS;
            }
            else
            {
                this.headerText.text = SBDataSheet.Instance.EventLocale[pB.eventHeaderTextLocale.Value].KoKR;
            }
        }
        
        if (pB.bottomHeaderLocale.HasValue)
        {
            this.bottomHeaderText.text = this.GetSystemLocale(pB.bottomHeaderLocale.Value);
        }

        if (pB.bottomContextLocale.HasValue)
        {
            this.bottomContext.text = this.GetSystemLocale(pB.bottomContextLocale.Value);
        }
    }

    private void OnClickReward(int slotIndex)
    {
        //가챠 가중치를 반영하여 Random Pick
        var pB = this.paramBuffer as Params;
        // var peekIndex = PeekRandomOne();
        int peekIndex = this.eventCode;
        
        this.RequestReward(peekIndex, slotIndex, (responseDto) =>
        {
            ResponseCode responseCode = (ResponseCode)responseDto.code;

            if (responseCode == ResponseCode.OK)
            {
                
            }
            else
            {
                if (responseDto.error.needPrint)
                {
                    ConfirmPopup.Params p = new ConfirmPopup.Params();
                    p.dummyHeaderText = "요청 에러";
                    p.dummyContext = "Response Error : " + responseDto.code;
                    var popup = 
                        Popup.Load("System/ConfirmPopup", p,  (popup, result) => { });
                }
                if (responseDto.error.needRestart) { }
            }
        });
        
        Debug.Log("peekIndex : " + peekIndex);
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

    private Texture2D GetCardImage(string cardLocaleAddress)
    {
        string cardPath = AssetPathController.PATH_FOLDER_ASSETS + cardLocaleAddress;
        if (!File.Exists(cardPath)) return null;
        
        Texture2D texture = new Texture2D(1, 1);
        texture.LoadImage(File.ReadAllBytes(cardPath));
        return texture;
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
            
            if (playerLocale == "ko")
            {
                rewardBoxPath = AssetPathController.PATH_FOLDER_ASSETS + 
                                SBDataSheet.Instance.EventResource[rewardBoxResCode].KoKRAddress;
                rewardBoxOpenPath = AssetPathController.PATH_FOLDER_ASSETS + 
                                    SBDataSheet.Instance.EventResource[rewardBoxOpenResCode].KoKRAddress;
            }
            else if (playerLocale == "en")
            {
                rewardBoxPath = AssetPathController.PATH_FOLDER_ASSETS + 
                                SBDataSheet.Instance.EventResource[rewardBoxResCode].EnUSAddress;
                rewardBoxOpenPath = AssetPathController.PATH_FOLDER_ASSETS + 
                                    SBDataSheet.Instance.EventResource[rewardBoxOpenResCode].EnUSAddress;
            }
            else
            {
                rewardBoxPath = AssetPathController.PATH_FOLDER_ASSETS + 
                                SBDataSheet.Instance.EventResource[rewardBoxResCode].KoKRAddress;
                rewardBoxOpenPath = AssetPathController.PATH_FOLDER_ASSETS + 
                                    SBDataSheet.Instance.EventResource[rewardBoxOpenResCode].KoKRAddress;
            }

            if (File.Exists(rewardBoxPath))
            {
                var tex = new Texture2D(1, 1);
                tex.LoadImage(File.ReadAllBytes(rewardBoxPath));

                rewardItemViewParams.openImageTexture = tex;
            }

            if (File.Exists(rewardBoxOpenPath))
            {
                var tex = new Texture2D(1, 1);
                tex.LoadImage(File.ReadAllBytes(rewardBoxPath));

                rewardItemViewParams.defaultImageTexture = tex;
            }
            rewardItemViewParams.number = dailyReward.DailyCumCount;
            rewardItemViewParams.isReceived = this.totalAccumulateCount >= dailyReward.DailyCumCount;
            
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

    private int PeekRandomOne()
    {
        Random random = new Random();
        
        int sum = 0;
        foreach (var keyValuePair in this._weightDict)
        {
            sum += keyValuePair.Value;
        }

        int selectedIndex = 0;
        int rndIndex = random.Next(0, sum);
        foreach (var keyValuePair in this._weightDict)
        {
            if (rndIndex < keyValuePair.Value)
            {
                selectedIndex = keyValuePair.Key;
                break;
            }
            rndIndex -= keyValuePair.Value;
        }
        return selectedIndex;
    }

    private void RequestDailyRewardInfo(Int32 eventCode, Action<ResponseDto<DailyDto>> cb)
    {
        UInt16 requestCount = 0;
        RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(
            requestCount, 
            new CodeDto(eventCode), 
            Guid.NewGuid().ToString(), 
            SBTime.Instance.ISOServerTime
        );
        
        GameDaily.GetDaily(requestDto, (dailyDto) =>
        {
            cb?.Invoke(dailyDto);
        });
    }

    //보상 수령 요청 (보상 코드, 선택 포지션)
    private void RequestReward(int targetCode, int slotIndex, Action<ResponseDto<AcquiredItemDto>> cb)
    {
        UInt16 requestCount = 0;
        DailyReceiveDto receiveDto = new DailyReceiveDto(targetCode, slotIndex);

        RequestDto<DailyReceiveDto> requestDto = new RequestDto<DailyReceiveDto>(
            requestCount,
            receiveDto,
            Guid.NewGuid().ToString(),
            SBTime.Instance.ISOServerTime
        );
        GameDaily.Receive(requestDto, (responseDto) =>
        {
            cb?.Invoke(responseDto);
        });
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
    
    public enum STATE
    {
        None = 0,
        LoadingData = 1,
        LoadingDataDone = 2,
        Done = 5
    }

    private void OnDestroy()
    {
        if(this.remainTimeCoroutine != null) 
            StopCoroutine(this.remainTimeCoroutine);
    }
}
