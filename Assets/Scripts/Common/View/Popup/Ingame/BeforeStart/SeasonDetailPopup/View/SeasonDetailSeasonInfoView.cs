using System;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Sheets.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SeasonDetailSeasonInfoView : MonoBehaviour
{
    [SerializeField] private RawImage backgroundImage;
    
    [SerializeField] private GameObject dimmedObj;
    
    [SerializeField] private TextMeshProUGUI headerText;
    [SerializeField] private TextMeshProUGUI seasonTermText;
    [SerializeField] private TextMeshProUGUI seasonCalcTermText;
    [SerializeField] private TextMeshProUGUI remainTimeText;
    
    public Func<DateTime> timeFunc;

    public class Param
    {
        public ScoreModeInfoSon data;
        public WWWFile.DownloadPath backgroundTexture;
    }

    public void Refresh(Param p)
    {
        this.SetLocales(p);
        this.backgroundImage.SetTexture(p.backgroundTexture);
    }

    private void SetLocales(Param p)
    {
        int eventLocaleCode = p.data.NameLocale;
        string headerLocaleText = LocaleController.GetEventLocale(eventLocaleCode);
        this.headerText.text = headerLocaleText;
        
        this.seasonTermText.text = LocaleController.GetSystemLocale(401) + p.data.DT_StartAt + " - " + p.data.DT_EndAt;
        this.seasonCalcTermText.text = LocaleController.GetSystemLocale(402) + p.data.DT_EndAt + " - " + p.data.DT_AdjustEndAt;
    }
    
    public class TimerParam
    {
        public Func<DateTime> timeFunc;
        public DateTime endTime;
    }
}
