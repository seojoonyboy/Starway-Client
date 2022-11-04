using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using UnityEngine;
using UnityEngine.UI;

using TMPro;

using com.snowballs.SWHJ.client.view;
using Snowballs.Sheets.Data;

public class SeasonDetailRewardView : View
{
    [SerializeField] private Image rewardBannerImage;
    
    [SerializeField] private SeasonDetailRewardScroller rewardScroller;

    [SerializeField] private Button panelToggleButton;
    
    [SerializeField] private TextMeshProUGUI activatedHeaderText;
    [SerializeField] private TextMeshProUGUI deActivatedHeaderText;

    [SerializeField] private Transform toggleOnUI, toggleOffUI;
    public class Param
    {
        public int scoreModeInfoCode;
        public Texture2D rewardBannerTexture;
    }
    
    public void InitLocales()
    {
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
        //test code
        p.scoreModeInfoCode = 1;
        //end test code
        
        this.InitRewards(p.scoreModeInfoCode);
        
        this.rewardBannerImage.sprite = Sprite.Create(
            p.rewardBannerTexture,
            new Rect(0.0f, 0.0f, p.rewardBannerTexture.width, p.rewardBannerTexture.height), 
            new Vector2(0.5f, 0.5f), 
            100.0f
        );
    }

    private void InitRewards(int scoreModeInfoCode)
    {
        SeasonDetailRewardScroller.Param scrollerParam = new SeasonDetailRewardScroller.Param();
        scrollerParam.scoreModeInfoCode = scoreModeInfoCode;
        this.rewardScroller.SetData(scrollerParam);
    }
}
