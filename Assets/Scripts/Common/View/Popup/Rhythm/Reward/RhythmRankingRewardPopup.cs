using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Sheets;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RhythmRankingRewardPopup : Popup
{

    [SerializeField] private RhythmRewardView rewardView;

    [SerializeField] private TextMeshProUGUI descText;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private TextMeshProUGUI noticeText;
    [SerializeField] private TextMeshProUGUI rewardTimeText;

    // Start is called before the first frame update

    public new class Params : Popup.Params
    {
        public int rhythmCode;
    }
    public override void OnOpen()
    {
        this.viewMode = GoodsView.ViewMode.RhythmTicketGoldDia;
        base.OnOpen();

        Params pB = this.paramBuffer as Params;

        RhythmRewardView.Param rewardViewParam = new RhythmRewardView.Param();
        rewardViewParam.scoreModeInfoCode = pB.rhythmCode;
        //rewardViewParam.rewardBannerTexture = pB.rewardBannerTextureDownloadPath;
        this.rewardView.InitScroller(rewardViewParam);

        GameStorage.RhythmGameStorage.rhythmSong.UpdateWeeklyRhythmSongData(pB.rhythmCode);
        StartCoroutine(UpdateWeeklyRhythmSongData(pB.rhythmCode));
        this.InitLocales();
    }

    IEnumerator UpdateWeeklyRhythmSongData(int code)
    {
        yield return new WaitForSeconds(3);
        GameStorage.RhythmGameStorage.rhythmSong.UpdateWeeklyRhythmSongData(code);        
    }

    private void InitLocales()
    {
        this.rewardView.InitLocales();
        descText.text = LocaleController.GetSystemLocale(40687);
        rewardText.text = LocaleController.GetSystemLocale(40686);
        noticeText.text = LocaleController.GetSystemLocale(40685);

        var hearder = LocaleController.GetSystemLocale(40684);
        var endTime = GameStorage.RhythmGameStorage.rhythmSong.rankingEndTime;
        var resetTime = GameStorage.RhythmGameStorage.rhythmSong.resetTime;        
        var nowTime = SBTime.Instance.ServerTime;        
        var remainingTime = endTime - nowTime;        
        if (remainingTime.TotalDays >= 1)
        {
            var time = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.DayHour), remainingTime.Days, remainingTime.Hours);
            rewardTimeText.text = hearder.Replace("{0}", time);
        }
        else if(remainingTime.TotalHours >= 1)
        {
            //var rankingResetTime = GameStorage.RhythmGameStorage.rhythmSong.resetTime;
            //remainingTime = rankingResetTime - nowTime;

            var time = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.HourMinute), remainingTime.Hours, remainingTime.Minutes);
            rewardTimeText.text = hearder.Replace("{0}", time);
        }
        else if(remainingTime.TotalMinutes >= 1)
        {
            var time = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.MinuteSecond), remainingTime.Minutes, remainingTime.Seconds);
            rewardTimeText.text = hearder.Replace("{0}", time);
        }
        
    }


    public void OnClickHelp()
    {
        HelpPopup.Params param = new HelpPopup.Params();

        param.Code = 121;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
        param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());

        Params pB = this.paramBuffer as Params;
        //pB.parentPopup.Hide();
        this.Hide();
        var popup = Popup.Load("HelpPopup", param, (popup, result) =>
        {
            //pB.parentPopup.Show();
            this.Show();
        });
    }

    public void OnClickHome()
    {
        PopupRoot.Instance.CloseForcedAllPopup();
    }
}
