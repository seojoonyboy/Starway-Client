using Snowballs.Client.View;
using Snowballs.Sheets;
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

        this.InitLocales();
    }

    private void InitLocales()
    {
        this.rewardView.InitLocales();
        descText.text = LocaleController.GetSystemLocale(40687);
        rewardText.text = LocaleController.GetSystemLocale(40686);
        noticeText.text = LocaleController.GetSystemLocale(40685);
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
