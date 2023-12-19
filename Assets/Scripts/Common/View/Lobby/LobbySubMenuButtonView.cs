using System;
using System.Collections;

using UnityEngine;
using UnityEngine.UI;
using TMPro;

using DG.Tweening;

using Snowballs.Client.Model;
using Snowballs.Client.Ext.Event;

using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using Snowballs.Client.Scene;
using Coffee.UIEffects;
using Snowballs.Client.Controller.Etc;
using Unity.VisualScripting;

namespace Snowballs.Client.View
{
    public class LobbySubMenuButtonView : View
    {
        [SerializeField] private Image gauge;
        [SerializeField] private RawImage bgImage;
        [SerializeField] private RawImage mainImage;
        [SerializeField] private RawImage timerImage;
        [SerializeField] private RawImage timerGaugeImage;
        [SerializeField] private GameObject particleEffectObj;
        [SerializeField] private TextMeshProUGUI remainTimeText;
        
        [SerializeField] private GameObject newMark;
        [SerializeField] private GameObject innerNewMark;
        [SerializeField] private TextMeshProUGUI newMarkNumberText;

        [SerializeField] private RawImage dummyTexture;

        private int code;
        private Action<int> callback = null;
        public LobbyIcon lobbyIconData;
        
        private int maxGaugeValue;

        private RedDotMarker redDotMarker;
        public class Params
        {
            public LobbyIcon lobbyIconData;
            
            //타이머가 존재한다면 담기는 값
            public Func<DateTime> timeFunc;
            public DateTime startAt;
            public DateTime endAt;

            public int maxGaugeValue;
            
            public Action<int> callback;
        }

        private void OnNewMarkAll(int arg) { }

        private void UpdateAttendancePopupNewMarks(int dailyID)
        {
            if(this.lobbyIconData.LobbyIconType != 3) return;
        }

        private void OffMailBoxNewMark(int lobbyIconCode)
        {
            if (lobbyIconData.LobbyIconType != 2) return;
            if (lobbyIconData.Code != lobbyIconCode) return;
            this.DeActiveNewMark();
        }

        public void AddListener()
        {
            BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.OnNewMarkAll", this.OnNewMarkAll);
            BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.OffMailBoxNewMark", this.OffMailBoxNewMark);
        }

        public void RemoveListener()
        {
            BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.OnNewMarkAll", this.OnNewMarkAll);
            BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.OffMailBoxNewMark", this.OffMailBoxNewMark);
        }
        public void Refresh(Params p)
        {
            this.maxGaugeValue = p.maxGaugeValue;
            this.callback = p.callback;
            this.lobbyIconData = p.lobbyIconData;
            particleEffectObj.SetActive(lobbyIconData.FxUseBool);
            
            this.SetBackground();
            this.SetMainIconImage();
            this.SetTimerIconImage();
            this.SetTimerBarImage();
            this.ToggleGauge();

            RedDotMarker.Param redDotParm = new RedDotMarker.Param(
                gameObject, 
                this.lobbyIconData.LobbyIconType, 
                CheckRedDotCondition);

            this.redDotMarker = GetComponent<RedDotMarker>();
            this.redDotMarker.RegisterConditionListener(redDotParm);
            
            //최초 한번 갱신
            this.CheckRedDotCondition(redDotParm);
            GameStorage.LobbyRedDotExist = 0;
        }

        private void CheckRedDotCondition(RedDotMarker.Param p)
        {
            switch (p.lobbyIconType)
            {
                //출석
                case 3:
                    CheckAttendanceCondition();
                    break;
                
                //패스
                case 4:
                    CheckPassCondition();
                    break;
                
                //일일 미션, 주간 미션
                case 7:
                    CheckNormalMissionCondition();
                    break;
                
                //이벤트 미션
                case 8:
                    CheckEventMissionCondition();
                    break;
                
                //팝업 스토어
                case 9:
                    CheckPopupStoreCondition();
                    break;
            }


            void CheckAttendanceCondition()
            {
                EventStorage.DailyEventData targetEventData = GameStorage.EventStorage
                    .GetDailyEventData(this.lobbyIconData.DaillyBonusID);
                
                if (targetEventData != null)
                {
                    bool isReceivedItems = targetEventData.dailyDto.todayReceivedItems != null &&
                                           targetEventData.dailyDto.todayReceivedItems.Length > 0;
                    
                    
                    if (isReceivedItems)
                    {
                        this.DeActiveNewMark();
                        if (GameStorage.LobbyRedDotExist != 0) GameStorage.LobbyRedDotExist = 0;
                    }
                    else
                    {
                        this.ActiveNewMarkWithNoNumber();
                        if (GameStorage.LobbyRedDotExist != 1) GameStorage.LobbyRedDotExist = 1;
                    }
                }
            }

            void CheckNormalMissionCondition()
            {
                int rewardableCount = GameStorage.MissionStorage.RewardableNormalMissionCount;

                if (rewardableCount == 0)
                {
                    this.DeActiveNewMark();
                    if (GameStorage.LobbyRedDotExist != 0) GameStorage.LobbyRedDotExist = 0;
                }
                else
                {
                    this.ActiveNewMark(rewardableCount);
                    if (GameStorage.LobbyRedDotExist != 1) GameStorage.LobbyRedDotExist = 1;
                }
            }

            void CheckEventMissionCondition()
            {
                int rewardableCount = GameStorage.MissionStorage.RewardableEventMissionCount;

                if (rewardableCount == 0)
                {
                    this.DeActiveNewMark();
                    if (GameStorage.LobbyRedDotExist != 0) GameStorage.LobbyRedDotExist = 0;
                }
                else
                {
                    this.ActiveNewMark(rewardableCount);
                    if (GameStorage.LobbyRedDotExist != 1) GameStorage.LobbyRedDotExist = 1;
                }
            }

            void CheckPassCondition()
            {
                var passID = this.lobbyIconData.PassID;
                int receivableCount = GameStorage.EventStorage.GetPassUnReceivedRewardCount(passID);

                if (receivableCount == 0)
                {
                    this.DeActiveNewMark();
                    if (GameStorage.LobbyRedDotExist != 0) GameStorage.LobbyRedDotExist = 0;
                }
                else
                {
                    this.ActiveNewMark(receivableCount);
                    if (GameStorage.LobbyRedDotExist != 1) GameStorage.LobbyRedDotExist = 1;
                }
            }

            void CheckPopupStoreCondition()
            {
                bool needNewMark = GameStorage.PopupStoreStorage.IsActiveNewMark;
                if (needNewMark)
                {
                    this.ActiveNewMarkWithNoNumber();
                    if (GameStorage.LobbyRedDotExist != 1) GameStorage.LobbyRedDotExist = 1;
                }
                else
                {
                    this.DeActiveNewMark();
                    if (GameStorage.LobbyRedDotExist != 0) GameStorage.LobbyRedDotExist = 0;
                }
            }
        }

        public void ActiveNewMarkWithNoNumber()
        {
            if(this == null) return;
            this.newMark.SetActive(true);
            this.innerNewMark.SetActive(true);                                 
        }

        public void ActiveNewMark(int amount)
        {
            this.newMark.SetActive(true);
            this.innerNewMark.SetActive(false);

            // Canvas 삭제해서 사용하지 않아도 됨.
            /*Canvas canvas = this.newMark.GetComponent<Canvas>();
            canvas.overrideSorting = true;
            canvas.sortingLayerName = "ParticleEffect";
            canvas.sortingOrder = 10000;*/

            this.newMarkNumberText.text = amount.ToString();
        }

        public void DeActiveNewMark()
        {
            if(this == null) return;
            
            this.newMarkNumberText.text = String.Empty;
            this.newMark.SetActive(false);
            this.innerNewMark.SetActive(false);           
        }

        private void SetBackground()
        {
            int bgResCode = this.lobbyIconData.IconBgImage;
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            
            string bgResAddress = String.Empty;
            
            if (playerStorage.Locale == "ko")
                bgResAddress = SBDataSheet.Instance.LobbyIconResource[bgResCode].KoKRAddress;
            else 
                bgResAddress = SBDataSheet.Instance.LobbyIconResource[bgResCode].EnUSAddress;

            string filePath = AssetPathController.PATH_FOLDER_ASSETS + bgResAddress;
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, 
                String.Empty, 
                filePath
            );
            TextureController.GetTexture(downloadPath, true, ((isSuccess, texture) =>
            {
                if (isSuccess)
                {
                    this.bgImage.texture = texture;
                }
            }));
        }

        private void SetMainIconImage()
        {
            int iconResCode = this.lobbyIconData.IconImage;
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

            string iconResAddress = String.Empty;
            if (playerStorage.Locale == "ko")
                iconResAddress = SBDataSheet.Instance.LobbyIconResource[iconResCode].KoKRAddress;
            else
                iconResAddress = SBDataSheet.Instance.LobbyIconResource[iconResCode].EnUSAddress;

            string filePath = AssetPathController.PATH_FOLDER_ASSETS + iconResAddress;
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes,
                String.Empty,
                filePath
            );
            TextureController.GetTexture(downloadPath, true, ((isSuccess, texture) =>
            {
                if (isSuccess)
                {
                    this.mainImage.gameObject.SetActive(true);
                    this.GetComponent<RawImage>().enabled = true;
                    this.mainImage.texture = texture;

                    this.mainImage.SetNativeSize();
                }
            }));
        }

        private void SetTimerBarImage()
        {
            int timerBarIconResCode = this.lobbyIconData.TimeBarImage;
            
            if(timerBarIconResCode == 0) return;
            
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            string iconResAddress = String.Empty;
            if (playerStorage.Locale == "ko")
                iconResAddress = SBDataSheet.Instance.LobbyIconResource[timerBarIconResCode].KoKRAddress;
            else
                iconResAddress = SBDataSheet.Instance.LobbyIconResource[timerBarIconResCode].EnUSAddress;

            string filePath = AssetPathController.PATH_FOLDER_ASSETS + iconResAddress;
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, 
                String.Empty, 
                filePath
            );
            
            TextureController.GetTexture(downloadPath, true, ((isSuccess, texture) =>
            {
                if (isSuccess)
                {
                    this.timerGaugeImage.texture = texture;
                }
            }));
        }
        
        private void SetTimerIconImage()
        {
            int timerIconResCode = this.lobbyIconData.TimerSideImage;

            //code 0은 없는 경우라고 생각하면 됨
            if(timerIconResCode == 0) return;
            
            this.timerImage.gameObject.SetActive(true);
            
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            string iconResAddress = String.Empty;
            if (playerStorage.Locale == "ko")
                iconResAddress = SBDataSheet.Instance.LobbyIconResource[timerIconResCode].KoKRAddress;
            else
                iconResAddress = SBDataSheet.Instance.LobbyIconResource[timerIconResCode].EnUSAddress;

            string filePath = AssetPathController.PATH_FOLDER_ASSETS + iconResAddress;
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, 
                String.Empty, 
                filePath
            );
            
            TextureController.GetTexture(downloadPath, true, ((isSuccess, texture) =>
            {
                if (isSuccess)
                {
                    this.timerImage.texture = texture;
                }
            }));
            
            var signal = new CancellableSignal(() =>
            {
                return this == null;
            });

            this.timerFunc = () =>
            {
                return SBTime.Instance.ServerTime;
            };

            //패스인 경우
            if (this.lobbyIconData.LobbyIconType == 4)
            {
                int passID = this.lobbyIconData.PassID;
                
                if(SBDataSheet.Instance.PassInfo[passID] == null) return;
                
                //종료시점부터 하루 더 유지한다.
                var endAt = SBDataSheet.Instance.PassInfo[passID].DT_EndAt;
                CoroutineTaskManager.AddTask(this.PassRemainTimeTask(signal, endAt));
            }
            //패키지인 경우
            else if (this.lobbyIconData.LobbyIconType == 6)
            {
                CoroutineTaskManager.AddTask(this.BuyablePackageExistTask(signal));
            }
            //출석인 경우
            else if (this.lobbyIconData.LobbyIconType == 3)
            {
                SBDebug.Log(string.Format("출석 활성화 DaillyBonusID : {0}", this.lobbyIconData.DaillyBonusID));
                int dailyBonusID = this.lobbyIconData.DaillyBonusID;
                
                if(SBDataSheet.Instance.DailyBonusInfo[dailyBonusID] == null) return;
                var endAt = SBDataSheet.Instance.DailyBonusInfo[dailyBonusID].DT_EndAt;
                
                //test code
                //endAt = DateTime.Now.AddSeconds(30);
                //end test code
                
                CoroutineTaskManager.AddTask(this.RemainingTimeTask(signal, endAt));
            }
            //팝업 상점 아이콘
            else if (this.lobbyIconData.LobbyIconType == 9)
            {
                var targetPackage = GameStorage.PopupStoreStorage.GetMinimumRemainTimeStoreData();
                if (targetPackage == null)
                {
                    this.gameObject.SetActive(false);
                }
                else
                {
                    this.SetPopupStoreTimerTask();
                    GameStorage.PopupStoreStorage.OnPopupStoreChanged += OnPopupStoreChanged;
                    this.GetComponent<RedDotMarker>().enabled = true;
                }
            }
        }
        
        private IEnumerator RemainingTimeTask(CancellableSignal signal, DateTime endAt)
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            
            var wfef = new WaitForEndOfFrame();

            DateTime now;
            TimeSpan remainingTime;
            
            do
            {
                now = this.timerFunc();

                if (now <= endAt)
                {
                    remainingTime = endAt - now;
                    this.UpdateSeasonRemainingTime(remainingTime, playerStorage.Locale);
                }
                else
                {
                    this.OnEndTime();
                }
                yield return wfef;
                if (CancellableSignal.IsCanceled(signal)) { yield break; }
            }
            while (now <= endAt);
        }

        private void OnPopupStoreChanged()
        {
            this.SetPopupStoreTimerTask();
        }

        private IEnumerator PopupStoreRemainTimeTask(int popupStoreCode, CancellableSignal signal, DateTime endAt)
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            
            var wfef = new WaitForEndOfFrame();

            DateTime now;
            TimeSpan remainingTime;
            
            do
            {
                now = SBTime.Instance.ServerTime;

                if (now <= endAt)
                {
                    remainingTime = endAt - now;
                    this.UpdateSeasonRemainingTime(remainingTime, playerStorage.Locale);
                }
                else
                {
                    GameStorage.PopupStoreStorage.RemoveAvailablePopupStore(popupStoreCode);
                    
                    var availableList = GameStorage.PopupStoreStorage.GetAvailablePopupStore();
                    if (availableList == null || availableList.Count == 0)
                    {
                        this.gameObject.SetActive(false);
                    }
                }
                yield return wfef;
                if (CancellableSignal.IsCanceled(signal)) { yield break; }
            }
            while (now <= endAt);
        }

        private Coroutine popupStoreRemainTimeTask;
        private void SetPopupStoreTimerTask()
        {
            var targetStoreData = GameStorage.PopupStoreStorage.GetMinimumRemainTimeStoreData();
            if (targetStoreData != null)
            {
                var signal = new CancellableSignal(() => { return this == null; });
                
                if(popupStoreRemainTimeTask != null) CoroutineTaskManager.RemoveTask(popupStoreRemainTimeTask);

                this.popupStoreRemainTimeTask =
                    CoroutineTaskManager.AddTask(this.PopupStoreRemainTimeTask(
                        targetStoreData.Code,    
                        signal, 
                        targetStoreData.EndTime
                    )
                );
            }
            else
            {
                this.gameObject.SetActive(false);
            }
        }

        private Func<DateTime> timerFunc;

        private void ToggleGauge()
        {
            //일일출석은 원형게이지가 아닌 남은시간으로 표기한다.
            if (this.lobbyIconData.LobbyIconType == 3)
            {
                this.gauge.gameObject
                    .SetActive(false);
            }
            else
            {
                this.gauge.gameObject
                    .SetActive(this.lobbyIconData.ExpUseBool);
            }
        }

        public void OnClick()
        {
            callback?.Invoke(this.lobbyIconData.LobbyIconType);
        }

        private IEnumerator BuyablePackageExistTask(CancellableSignal signal)
        {
            var wSec = new WaitForSeconds(1.0f);

            while (true)
            {
                yield return wSec;
                
                var displayRecommendStoreList = GameStorage.StoreStorage.RecommendStoreDisplayList;
                if(displayRecommendStoreList == null) yield break;
                if(displayRecommendStoreList.Count == 0) yield break;
                
                if (CancellableSignal.IsCanceled(signal)) { yield break; }
            }
        }

        private IEnumerator PassRemainTimeTask(CancellableSignal signal, DateTime endAt)
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            
            var wfef = new WaitForEndOfFrame();

            DateTime now;
            TimeSpan remainingTime;

            bool isPassEndTaskCalled = false;
            do
            {
                now = this.timerFunc();

                if (now <= endAt)
                {
                    remainingTime = endAt - now;
                    this.UpdateSeasonRemainingTime(remainingTime, playerStorage.Locale);
                }
                else
                {
                    
                    var lastTerm = now - endAt;
                    //하루 유예기간
                    if (lastTerm.TotalDays - 1 <= 0)
                    {
                        int targetLocaleCode = 9992;
                        string localeStr = string.Empty;

                        localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                        
                        this.remainTimeText.text = localeStr;
                    }
                    else
                    {
                        this.OnEndTime();
                    }
                }
                yield return wfef;
                if (CancellableSignal.IsCanceled(signal)) { yield break; }
            }
            while (now <= endAt);
        }
        
        private void UpdateSeasonRemainingTime(TimeSpan time, string playerLocale = "ko")
        {
            if (time.Days >= 1)
            {
                int targetLocaleCode = 309;
                string localeStr = string.Empty;
                
                localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                
                localeStr = localeStr.Replace("{0}", time.Days.ToString());
                localeStr = localeStr.Replace("{1}", time.Hours.ToString());
                this.remainTimeText.text = localeStr;
            }
            else if (time.Hours >= 1)
            {
                int targetLocaleCode = 310;
                string localeStr = string.Empty;
                
                localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                
                localeStr = localeStr.Replace("{0}", time.Hours.ToString());
                localeStr = localeStr.Replace("{1}", time.Minutes.ToString());
                this.remainTimeText.text = localeStr;
            }
            else
            {
                if (time.Minutes >= 1)
                {
                    int targetLocaleCode = 312;
                    string localeStr = string.Empty;
                    
                    localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                    
                    localeStr = localeStr.Replace("{0}", time.Minutes.ToString());
                    localeStr = localeStr.Replace("{1}", time.Seconds.ToString());
                    this.remainTimeText.text = localeStr;
                }
                else
                {
                    int targetLocaleCode = 313;
                    string localeStr = string.Empty;
                    
                    localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                    
                    localeStr = localeStr.Replace("{0}", time.Seconds.ToString());
                    this.remainTimeText.text = localeStr;
                }
            }
        }

        private void OnEndTime()
        {
            SBDebug.Log(string.Format("<color=orange>OnEndTime code : {0}</color>", this.lobbyIconData.Code));
            this.gameObject.SetActive(false);
        }

        public void UpdateGauge(float currExp)
        {
            float fillAmount = (float)currExp / this.maxGaugeValue + 0.3f;
            if (fillAmount > 1) fillAmount = 1;
            this.gauge.material.SetFloat("_main_wave_high", fillAmount);
        }

        public void UpdateGauge(int currExp, int maxExp)
        {
            float fillAmount = (float)currExp / maxExp + 0.3f;
            if (fillAmount > 1) fillAmount = 1;
            this.gauge.material.SetFloat("_main_wave_high", fillAmount);
        }

        public void TweenGauge(int fromExp, int toExp, float duration, Action cb)
        {
            bool isFinished = false;
            
            float val = fromExp;
            float endVal = toExp;

            DOTween
                .To(() => val, x => val = x, endVal, duration)
                .OnUpdate(() =>
                {
                    //SBDebug.Log("Gauge Update : " + val);
                    this.UpdateGauge(val);
                })
                .OnComplete(() =>
                {
                    //SBDebug.Log(val);
                    cb?.Invoke();
                }
            );
        }

        public void DoScaleBounce()
        {
            transform.DOPunchScale(
                new Vector3(0.2f, -0.2f, -0.2f), 
                0.1f, 
                1, 
                0.2f
            );
        }

        private void OnDestroy()
        {
            BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.OnNewMarkAll", this.OnNewMarkAll);
            BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.OffMailBoxNewMark", this.OffMailBoxNewMark);
        }

        private void OnDisable()
        {
            GameStorage.PopupStoreStorage.OnPopupStoreChanged -= OnPopupStoreChanged;
            if (this.redDotMarker != null)
            {
                this.redDotMarker.RemoveConditionListener(CheckRedDotCondition);
            }
            
            DOTween.Kill(this);
        }
    }
}

