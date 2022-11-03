using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using TMPro;

using com.snowballs.SWHJ.client.view;

public class SeasonDetailRewardView : View
{
    [SerializeField] private SeasonDetailRewardScroller rewardScroller;

    [SerializeField] private Button panelToggleButton;
    
    [SerializeField] private TextMeshProUGUI activatedHeaderText;
    [SerializeField] private TextMeshProUGUI deActivatedHeaderText;

    [SerializeField] private Transform toggleOnUI, toggleOffUI;
    public class Param
    {
        public int scoreModeInfoCode;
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
        
    }
}
