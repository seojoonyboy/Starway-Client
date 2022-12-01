using System;
using System.Collections;

using UnityEngine;
using UnityEngine.UI;
using TMPro;

using DG.Tweening;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.Ext.Event;

using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using com.snowballs.SWHJ.presenter;
using Coffee.UIEffects;

namespace com.snowballs.SWHJ.client.view
{
    public class LobbySubMenuButtonView : View
    {
        [SerializeField] private Image gauge;
        [SerializeField] private RawImage bgImage;
        [SerializeField] private RawImage mainImage;
        [SerializeField] private RawImage timerImage;
        [SerializeField] private GameObject particleEffectObj;
        [SerializeField] private TextMeshProUGUI remainTimeText;
        
        [SerializeField] private GameObject newMark;
        [SerializeField] private GameObject innerNewMark;
        [SerializeField] private TextMeshProUGUI newMarkNumberText;

        [SerializeField] private RawImage dummyTexture;

        private int code;
        private Action<int> callback = null;
        public LobbyIcon lobbyIconData;

        // 아이콘이펙트관련시퀀스
        DG.Tweening.Sequence showSequence;

        private int maxGaugeValue;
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

        private void OnNewMarkAll(int arg)
        {
            OnNewMark(this.lobbyIconData.Code);
        }

        private void OnNewMark(int lobbyIconCode)
        {
            if(lobbyIconData.LobbyIconType != 3) return;
            if(lobbyIconData.Code != lobbyIconCode) return;
            this.ActiveNewMarkWithNoNumber();
        }

        private void OffNewMark(int lobbyIconCode)
        {
            if(lobbyIconData.LobbyIconType != 3) return;
            if(lobbyIconData.Code != lobbyIconCode) return;
            this.DeActiveNewMark();
        }

        private void OffMailBoxNewMark(int lobbyIconCode)
        {
            if (lobbyIconData.LobbyIconType != 2) return;
            if (lobbyIconData.Code != lobbyIconCode) return;
            this.DeActiveNewMark();
        }


        public void AddListener()
        {
            BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.OnNewMark", this.OnNewMark);
            BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.OffNewMark", this.OffNewMark);
            BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.OnNewMarkAll", this.OnNewMarkAll);

            BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.OffMailBoxNewMark", this.OffMailBoxNewMark);
        }

        public void RemoveListener()
        {
            BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.OnNewMark", this.OnNewMark);
            BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.OffNewMark", this.OffNewMark);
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
            this.ToggleGauge();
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
            Canvas canvas = this.newMark.GetComponent<Canvas>();
            canvas.overrideSorting = true;
            canvas.sortingLayerName = "ParticleEffect";
            canvas.sortingOrder = 10000;
            this.newMarkNumberText.text = amount.ToString();
        }

        public void DeActiveNewMark()
        {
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
            TextureController.GetTexture(downloadPath, false, ((isSuccess, texture) =>
            {
                if (isSuccess)
                {
                    this.bgImage.texture = texture;
                }
            }));
        }

        private void SetMainIconImage()
        {
            if (lobbyIconData.IconImage.Equals(106))
            {
                lobbyIconData.IconImage = 113;
            }

            this.mainImage.GetComponent<UIShiny>().enabled = lobbyIconData.IconImage.Equals(102) || lobbyIconData.IconImage.Equals(103) ? true : false;
            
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
            TextureController.GetTexture(downloadPath, false, ((isSuccess, texture) =>
            {
                if (isSuccess)
                {
                    this.mainImage.gameObject.SetActive(true);
                    this.GetComponent<RawImage>().enabled = true;
                    this.mainImage.texture = texture;

                    this.mainImage.SetNativeSize();
                }
            }));
            
            if (lobbyIconData.IconImage.Equals(100) || lobbyIconData.IconImage.Equals(102))
            {
                this.mainImage.gameObject.transform.DORotate(new Vector3(0, 0, -30), 3.0f).SetLoops(-1, LoopType.Yoyo);
            }
            this.mainImage.gameObject.transform.DOScale(1.0f, 3.0f).SetLoops(-1,LoopType.Yoyo);

        }

        private void SetTimerIconImage()
        {
            int timerIconResCode = this.lobbyIconData.TimerImage;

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
            
            TextureController.GetTexture(downloadPath, false, ((isSuccess, texture) =>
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
                int packageID = this.lobbyIconData.ProductID;
                
                if(SBDataSheet.Instance.RecommendStore[packageID] == null) return;
                var endAt = SBDataSheet.Instance.RecommendStore[packageID].DT_SellEndAt;
                var beginAt = SBDataSheet.Instance.RecommendStore[packageID].DT_SellStartAt;
                
                CoroutineTaskManager.AddTask(this.PackageRemainTimeTask(signal, beginAt, endAt));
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
        }

        private Func<DateTime> timerFunc;

        private void ToggleGauge()
        {
            //일일출석, 패키지는 원형게이지가 아닌 남은시간으로 표기한다.
            if (this.lobbyIconData.LobbyIconType == 3 || this.lobbyIconData.LobbyIconType == 6)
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

        private IEnumerator PackageRemainTimeTask(CancellableSignal signal, DateTime beginAt, DateTime endAt)
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            
            var wfef = new WaitForEndOfFrame();

            DateTime now;
            TimeSpan remainingTime;

            bool isPassEndTaskCalled = false;
            do
            {
                now = this.timerFunc();

                if (now < beginAt)
                {
                    this.OnEndTime();
                    yield break;
                }
                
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
                        if (playerStorage.Locale == "ko")
                        {
                            localeStr = SBDataSheet.Instance.EventLocale[targetLocaleCode].KoKR;
                        }
                        else
                        {
                            localeStr = SBDataSheet.Instance.EventLocale[targetLocaleCode].EnUS;
                        }
                        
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
                if (playerLocale == "ko")
                {
                    localeStr = SBDataSheet.Instance.SystemLocale[targetLocaleCode].KoKR;
                }
                else
                {
                    localeStr = SBDataSheet.Instance.SystemLocale[targetLocaleCode].EnUS;
                }
                
                localeStr = localeStr.Replace("{0}", time.Days.ToString());
                localeStr = localeStr.Replace("{1}", time.Hours.ToString());
                this.remainTimeText.text = localeStr;
            }
            else if (time.Hours >= 1)
            {
                int targetLocaleCode = 310;
                string localeStr = string.Empty;
                if (playerLocale == "ko")
                {
                    localeStr = SBDataSheet.Instance.SystemLocale[targetLocaleCode].KoKR;
                }
                else
                {
                    localeStr = SBDataSheet.Instance.SystemLocale[targetLocaleCode].EnUS;
                }
                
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
                    if (playerLocale == "ko")
                    {
                        localeStr = SBDataSheet.Instance.SystemLocale[targetLocaleCode].KoKR;
                    }
                    else
                    {
                        localeStr = SBDataSheet.Instance.SystemLocale[targetLocaleCode].EnUS;
                    }
                    
                    localeStr = localeStr.Replace("{0}", time.Minutes.ToString());
                    localeStr = localeStr.Replace("{1}", time.Seconds.ToString());
                    this.remainTimeText.text = localeStr;
                }
                else
                {
                    int targetLocaleCode = 313;
                    string localeStr = string.Empty;
                    if (playerLocale == "ko")
                    {
                        localeStr = SBDataSheet.Instance.SystemLocale[targetLocaleCode].KoKR;
                    }
                    else
                    {
                        localeStr = SBDataSheet.Instance.SystemLocale[targetLocaleCode].EnUS;
                    }
                    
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
            this.gauge.fillAmount = (float)currExp / this.maxGaugeValue;
        }

        public void UpdateGauge(int currExp, int maxExp)
        {
            this.gauge.fillAmount = (float)currExp / maxExp;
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
            DOTween.Kill(this);
            
            BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.OnNewMark", this.OnNewMark);
            BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.OffNewMark", this.OffNewMark);
            BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.OnNewMarkAll", this.OnNewMarkAll);
            BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.OffMailBoxNewMark", this.OffMailBoxNewMark);
        }
    }
}

