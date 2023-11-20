using Snowballs.Client.Model;
using Snowballs.Client.View;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RhythmRewardView : View
{
    [SerializeField] private RhythmRewardScroller rewardScroller;

    [SerializeField] private TextMeshProUGUI activatedHeaderText;

    // Start is called before the first frame update

    public class Param
    {
        public int scoreModeInfoCode;
    }

    private void InitLocalizeTextSettings()
    {
        if (GameStorage.PlayerStorage.Locale == "jp")
        {
            this.activatedHeaderText.enableAutoSizing = true;            
        }
    }
    public void InitLocales()
    {
        InitLocalizeTextSettings();
        this.activatedHeaderText.text = LocaleController.GetSystemLocale(452);
    }

    public void InitScroller(Param p)
    {
        this.InitRewards(p.scoreModeInfoCode);
    }

    private void InitRewards(int scoreModeInfoCode)
    {
        //SeasonDetailRewardScroller.Param scrollerParam = new SeasonDetailRewardScroller.Param();
        RhythmRewardScroller.Param scrollerParam = new RhythmRewardScroller.Param();
        scrollerParam.scoreModeInfoCode = scoreModeInfoCode;
        this.rewardScroller.SetData(scrollerParam);
    }
}
