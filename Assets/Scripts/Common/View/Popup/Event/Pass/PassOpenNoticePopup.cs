using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using NaughtyAttributes;
using Snowballs.Sheets;
using Snowballs.Util;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PassOpenNoticePopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("패스 홍보 팝업 입니다. 패스가 있을경우 로비에서만 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
    [SerializeField] private Toggle today;
    
    [SerializeField] private RawImage mainImage;
    [SerializeField] private TextMeshProUGUI confirmButtonText;
    [SerializeField] private TextMeshProUGUI remainTimeText;

    public Func<DateTime> timeFunc = () =>
    {
        return SBTime.Instance.ServerTime;
    };

    private string playerLocale;
    public new class Params : Popup.Params
    {
        public Int32? toggleContextLocaleCode;
        public Int32? eventLocaleCode;
        
        public Texture2D mainTexture;
        
        public DateTime endTime;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        this.playerLocale = GameStorage.Instance.GetStorage<PlayerStorage>().Locale;
        
        Params pB = this.paramBuffer as Params;
        mainImage.texture = pB.mainTexture;
        
        this.SetLocales(pB.toggleContextLocaleCode, pB.eventLocaleCode);
        
        var signal = new CancellableSignal(() =>
        {
            return this == null;
        });

        CoroutineTaskManager.AddTask(this.RemainingTimeTask(signal, pB.endTime));
    }

    private void SetLocales(Int32? toggleContextLocaleCode, Int32? eventLocaleCode)
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

        Int32 confirmButtonLocaleCode = 3;
        if (toggleContextLocaleCode.HasValue)
        {
            this.confirmButtonText.text = LocaleController.GetEventLocale(confirmButtonLocaleCode);
        }

        if (eventLocaleCode.HasValue)
        {
            this.headerText.text = LocaleController.GetEventLocale(eventLocaleCode.Value);
        }
    }
    
    IEnumerator RemainingTimeTask(CancellableSignal signal, DateTime endTime)
    {
        var wfef = new WaitForEndOfFrame();

        DateTime now;
        TimeSpan remainingTime;
        do
        {
            now = this.timeFunc();

            if (now <= endTime)
            {
                remainingTime = endTime - now;
                this.UpdateSeasonRemainingTime(remainingTime);
            }
            else
            {
                this.SetEndTime();
            }
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= endTime);

        // this.SetEndTime();
    }

    private void SetEndTime()
    {
        base.OnTriggerX();
    }
    
    private void UpdateSeasonRemainingTime(TimeSpan time)
    {
        if (time.Days >= 1)
        {
            int targetLocaleCode = 301;
            string localeStr = string.Empty;
            
            localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
            
            localeStr = localeStr.Replace("{0}", time.Days.ToString());
            localeStr = localeStr.Replace("{1}", time.Hours.ToString());
            this.remainTimeText.text = localeStr;
        }
        else if (time.Hours >= 1)
        {
            int targetLocaleCode = 302;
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
                int targetLocaleCode = 304;
                string localeStr = string.Empty;
                
                localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                
                localeStr = localeStr.Replace("{0}", time.Minutes.ToString());
                localeStr = localeStr.Replace("{1}", time.Seconds.ToString());
                this.remainTimeText.text = localeStr;
            }
            else
            {
                int targetLocaleCode = 305;
                string localeStr = string.Empty;
                
                localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                
                localeStr = localeStr.Replace("{0}", time.Seconds.ToString());
                this.remainTimeText.text = localeStr;
            }
        }
    }

    public void OnCloseBtn()
    {
        result.args = false;
        base.OnTriggerX();
    }

    public void OnUrlMove()
    {
        result.args = true;
        base.OnTriggerOk();
    }
}
