using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.Model;
using UnityEngine;
using UnityEngine.UI;

using TMPro;

using Snowballs.Client.View;
using Snowballs.Sheets.Data;

public class SeasonDetailRewardView : View
{
    [SerializeField] private RawImage rewardBannerImage;
    
    [SerializeField] private SeasonDetailRewardScroller rewardScroller;

    [SerializeField] private Button panelToggleButton;
    
    [SerializeField] private TextMeshProUGUI activatedHeaderText;
    [SerializeField] private TextMeshProUGUI deActivatedHeaderText;

    [SerializeField] private Transform toggleOnUI, toggleOffUI;
    public class Param
    {
        public int scoreModeInfoCode;
        public WWWFile.DownloadPath rewardBannerTexture;
    }
    
    private void InitLocalizeTextSettings()
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                if (GameStorage.PlayerStorage.Locale == "jp")
                {
                    this.activatedHeaderText.enableAutoSizing = true;
                    this.deActivatedHeaderText.enableAutoSizing = true;
                }
                break;
            
            default:
                this.activatedHeaderText.enableAutoSizing = false;
                this.deActivatedHeaderText.enableAutoSizing = false;
                break;
        }
    }
    
    public void InitLocales()
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                this.InitLocalizeTextSettings();
                break;
        }
        
        this.activatedHeaderText.text = this.deActivatedHeaderText.text = LocaleController.GetSystemLocale(452);
    }

    public void ToggleUI(bool isOn)
    {
        this.gameObject.SetActive(isOn);
        
        if (isOn)
        {
            toggleOnUI.gameObject.SetActive(true);
            toggleOffUI.gameObject.SetActive(false);
        }
        else
        {
            toggleOnUI.gameObject.SetActive(false);
            toggleOffUI.gameObject.SetActive(true);
        }
    }

    public void InitScroller(Param p)
    {        
        this.InitRewards(p.scoreModeInfoCode);
        this.rewardBannerImage.SetTexture(p.rewardBannerTexture);
    }

    private void InitRewards(int scoreModeInfoCode)
    {
        SeasonDetailRewardScroller.Param scrollerParam = new SeasonDetailRewardScroller.Param();
        scrollerParam.scoreModeInfoCode = scoreModeInfoCode;
        this.rewardScroller.SetData(scrollerParam);
    }
}
