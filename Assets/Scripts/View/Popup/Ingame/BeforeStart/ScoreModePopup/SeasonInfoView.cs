using System;
using System.Collections;

using UnityEngine;
using UnityEngine.UI;

using TMPro;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using Snowballs.Sheets.Data;
using Snowballs.Util;

public class SeasonInfoView : MonoBehaviour
{
    [SerializeField] private GameObject dimmedObj;
    
    [SerializeField] private TextMeshProUGUI headerText;
    [SerializeField] private TextMeshProUGUI seasonTermText;
    [SerializeField] private TextMeshProUGUI seasonCalcTermText;
    [SerializeField] private TextMeshProUGUI remainTimeText;
    
    [SerializeField] private Button getRewardButton;
    [SerializeField] private Button seasonInfoDetailViewButton;
    [SerializeField] private Button seasonEndNotiButton, seasonCalcNotiButton;
    [SerializeField] private Button leftArrowButton, rightArrowButton;

    [SerializeField] private TextMeshProUGUI seasonInfoButtonText;
    [SerializeField] private TextMeshProUGUI rewardButtonText;
    [SerializeField] private TextMeshProUGUI seasonEndButtonText;
    [SerializeField] private TextMeshProUGUI calculateButtonText;

    [SerializeField] private RawImage seasonBannerImage;
    
    public Func<DateTime> timeFunc;

    private BeforeStartScoreModePopup parentPopup;
    private Action<int> onClickRewardButtonCallback;
    private ScoreModeInfoSon data;
    private State state;
    
    public class Param
    {
        public bool isDummyData = true;
        
        //TODO Asset Table에서 해당 BattleModeInfo의 값을 전달
        public int itemIndex = 0;

        public ScoreModeInfoSon data;
        public BeforeStartScoreModePopup parentPopup;
        
        public string headerText;
        public string seasonTerm;
        public string seasonCalcTerm;

        public Action<int> onClickRewardButtonCallback;
        
        public State state;
    }
    
    public class TimerParam
    {
        public Func<DateTime> timeFunc;
        public DateTime endTime;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) OnEndTime();
    }

    private bool isInitTimer = false;
    
    public void Refresh(Param p)
    {
        this.data = p.data;
        this.parentPopup = p.parentPopup;
        this.state = p.state;
        this.onClickRewardButtonCallback = p.onClickRewardButtonCallback;
        
        if (p.isDummyData)
        {
            //텍스트 처리
            {
                this.headerText.text = p.headerText;
                this.seasonTermText.text = p.seasonTerm;
                this.seasonCalcTermText.text = p.seasonCalcTerm;
            }
        }
        else
        {
            this.SetLocales(p);
        }

        //화살표 처리
        {
            if (p.itemIndex == 0)
            {
                this.leftArrowButton.gameObject.SetActive(false);
                this.rightArrowButton.gameObject.SetActive(true);
            }
            else
            {
                this.leftArrowButton.gameObject.SetActive(true);
                this.rightArrowButton.gameObject.SetActive(false);
            }
        }
        
        seasonInfoDetailViewButton.onClick.RemoveAllListeners();
        seasonInfoDetailViewButton.onClick.AddListener(() => this.OnClickSeasonDetailButton(p.data));
        
        //버튼 활성화 유무 처리
        this.SetState();
        
        if(isInitTimer) this.InitTimer();
        
        this.InitBannerImage(p.data);
    }

    private Coroutine timerCoroutine;
    private void InitTimer()
    {
        this.isInitTimer = true;
        if(!this.IsCurrentSeason()) return;
        
        var signal = new CancellableSignal(() => { return this == null; });

        TimerParam timerParam = new TimerParam();
        var scoreModeInfo = GameStorage.ScoreModeStorage.GetScoreModeInfo(this.data.Code);
        
        timerParam.endTime = scoreModeInfo.DT_EndAt.AddMinutes(1);
        timerParam.timeFunc = () => { return SBTime.Instance.ServerTime; };
        
        this.timerCoroutine = CoroutineTaskManager.AddTask(this.SeasonRemainTimeTask(signal, timerParam));
    }

    private void InitBannerImage(ScoreModeInfoSon data)
    {
        int eventResourceCode = data.TitleImage;
        string resourceFilePath = AssetPathController.PATH_FOLDER_ASSETS +
                              LocaleController.GetEventResource(eventResourceCode);

        WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
            WWWFile.TYPE.Bytes, 
            String.Empty, 
            resourceFilePath
        );
        
        seasonBannerImage.SetTexture(downloadPath);
    }
    
    private IEnumerator SeasonRemainTimeTask(CancellableSignal signal, TimerParam timerParam)
    {
        var wfef = new WaitForEndOfFrame();
        
        DateTime now;
        TimeSpan remainingTime;
        
        do
        {
            now = timerParam.timeFunc();

            if (now <= timerParam.endTime)
            {
                remainingTime = timerParam.endTime - now;
                this.UpdateSeasonRemainingTime(remainingTime);
            }
            else
            {
                //end time
                this.OnEndTime();
            }
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= timerParam.endTime);
    }
    
    private void UpdateSeasonRemainingTime(TimeSpan time)
    {
        if (time.Days >= 1)
        {
            int targetLocaleCode = 301;
            string localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
            localeStr = localeStr
                .Replace("{0}", time.Days.ToString())
                .Replace("{1}", time.Hours.ToString());
            this.remainTimeText.text = localeStr;
        }
        else if (time.Hours >= 1)
        {
            int targetLocaleCode = 302;
            string localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
            localeStr = localeStr
                .Replace("{0}", time.Hours.ToString())
                .Replace("{1}", time.Minutes.ToString());
            this.remainTimeText.text = localeStr;
        }
        else
        {
            if (time.Minutes >= 1)
            {
                int targetLocaleCode = 304;
                string localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                localeStr = localeStr
                    .Replace("{0}", time.Minutes.ToString())
                    .Replace("{1}", time.Seconds.ToString());
                this.remainTimeText.text = localeStr;
            }
            else
            {
                int targetLocaleCode = 305;
                string localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                localeStr = localeStr.Replace("{0}", time.Seconds.ToString());
                this.remainTimeText.text = localeStr;
            }
        }
    }

    private void OnEndTime()
    {
        SBDebug.Log("On End time in SeasonInfoView");
        GameStorage.ScoreModeStorage.UpdateDisplayList();
        if(this.parentPopup != null) this.parentPopup.RefreshSeasonInfoView();
    }

    private void SetLocales(Param p)
    {
        int eventLocaleCode = p.data.NameLocale;
        string headerLocaleText = LocaleController.GetEventLocale(eventLocaleCode);
        this.headerText.text = headerLocaleText;
        
        this.seasonTermText.text = LocaleController.GetSystemLocale(401) + p.data.DT_StartAt + " - " + p.data.DT_EndAt;
        this.seasonCalcTermText.text = LocaleController.GetSystemLocale(402) + p.data.DT_EndAt + " - " + p.data.DT_AdjustEndAt;

        this.seasonInfoButtonText.text = LocaleController.GetSystemLocale(403);
        this.rewardButtonText.text = LocaleController.GetSystemLocale(404);
        this.seasonEndButtonText.text = LocaleController.GetSystemLocale(406);
        this.calculateButtonText.text = LocaleController.GetSystemLocale(407);
    }

    private void OnClickSeasonDetailButton(ScoreModeInfoSon scoreModeInfo)
    {
        
        int eventResourceCode = data.TitleImage;
        string resourceFilePath = AssetPathController.PATH_FOLDER_ASSETS +
                                  LocaleController.GetEventResource(eventResourceCode);

        WWWFile.DownloadPath seasonBackgroundTextureDownloadPath = new WWWFile.DownloadPath(
            WWWFile.TYPE.Bytes, 
            String.Empty, 
            resourceFilePath
        );
        
        string bannerTexture = GameStorage.ScoreModeStorage.GetBannerTexturePath(scoreModeInfo.Code);
        WWWFile.DownloadPath bannerTextureFilePath = new WWWFile.DownloadPath(
            WWWFile.TYPE.Bytes, 
            String.Empty, 
            bannerTexture
        );
        
        
        SeasonDetailPopup.Params p = new SeasonDetailPopup.Params();
        p.scoreModeInfoCode = scoreModeInfo.Code;
        p.data = scoreModeInfo;
        p.parentPopup = this.parentPopup;
        p.seasonBackgroundTextureDownloadPath = seasonBackgroundTextureDownloadPath;
        p.rewardBannerTextureDownloadPath = bannerTextureFilePath;
        
        Popup.Load("Ingame/SeasonDetail/SeasonDetailPopup", p, (popup, result) =>
        {
            GoodsView.Instance.Show();
        });
    }

    private void SetState()
    {
        this.Reset();
        
        switch (this.state)
        {
            case State.ACTIVE:
                this.seasonInfoDetailViewButton.gameObject.SetActive(true);
                break;
            case State.CALCULATE:
                this.seasonInfoDetailViewButton.gameObject.SetActive(true);
                this.seasonCalcNotiButton.gameObject.SetActive(true);
                break;
            case State.END:
                this.seasonInfoDetailViewButton.gameObject.SetActive(true);
                this.seasonEndNotiButton.gameObject.SetActive(true);
                this.dimmedObj.SetActive(true);
                break;
        }
        
        this.ToggleRewardButton();
    }

    bool isNotReceived = true;
    private void ToggleRewardButton()
    {
        if (this.IsCurrentSeason())
        {
            //TODO 아직 이전 시즌에 대한 보상을 받지 않은 상태인지?
            if (isNotReceived)
            {
                this.getRewardButton.gameObject.SetActive(true);
                this.getRewardButton.onClick.AddListener(() =>
                {
                    this.isNotReceived = false;
                    this.OnClickRewardRequestButton();
                });
            }
        }
    }

    private bool IsCurrentSeason()
    {
        var isCurrentSeason = GameStorage.ScoreModeStorage.IsCurrentSeason(this.data.Code);
        return isCurrentSeason;
    }

    private void Reset()
    {
        this.getRewardButton.onClick.RemoveAllListeners();
        this.getRewardButton.gameObject.SetActive(false);
        
        this.seasonInfoDetailViewButton.gameObject.SetActive(false);
        this.seasonCalcNotiButton.gameObject.SetActive(false);
        
        this.dimmedObj.SetActive(false);
    }

    public void OnClickRewardRequestButton()
    {
        this.onClickRewardButtonCallback?.Invoke(this.data.Code);
        
        this.Reset();
        this.ToggleRewardButton();
    }

    public enum State
    {
        ACTIVE,     //현재 진행중
        CALCULATE,  //정산중
        END,        //종료
    }

    private void OnDestroy()
    {
        if(this.timerCoroutine != null) 
            CoroutineTaskManager.RemoveTask(timerCoroutine);
    }
}
