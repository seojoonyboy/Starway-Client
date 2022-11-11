using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class TestPopupScene : MonoBehaviour
{
    [SerializeField] 
    private PopupRootResolutionController popupRootResolutionController;

    [SerializeField] 
    private ResolutionControllerBase resolutionController;
    
    private void Start()
    {
        popupRootResolutionController.Open();
        resolutionController.Open();
    }

    /// <summary>
    /// 닉네임 입력 모달
    /// </summary>
    public void OpenNicknameInput()
    {
        Popup.Params p = new Popup.Params();
        Popup.Load("NickName/TextInputPopup", p, (popup, result) =>
        {
            
        });
    }
    public void OpenBirthDateInputPopup()
    {
        Popup.Params p = new Popup.Params();
        Popup.Load("BirthDateInputPopup", p, (popup, result) =>
        {

        });
    }

    public void OpenMailBox()
    {
        MailBoxPopup.Params p = new MailBoxPopup.Params();
        Popup.Load("MailBox/MailBoxPopup", p,  (popup, result) =>
        {
            
        });
    }

    public void OpenEventAlarm()
    {
        EventAlarmPopup.Params p = new EventAlarmPopup.Params();
        Popup.Load("EventAlarm/EventAlarmPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenMyInfo()
    {
        MyInfoPopup.Params p = new MyInfoPopup.Params();
        Popup.Load("Profile/MyInfoPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenConfirmPopup()
    {
        ConfirmPopup.Params p = new ConfirmPopup.Params();
        p.headerText = "Header Text";
        p.context = "This is context.\nThis is context.\nThis is context.\n";
        Popup.Load("System/ConfirmPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenYesOrNoPopup()
    {
        YesNoPopup.Params p = new YesNoPopup.Params();
        // p.headerText = "Header Text";
        // p.context = "This is context.\nThis is context.\nThis is context.\n";
        // Popup.Load("System/YesNoPopup", p, (popup, result) =>
        // {
        //     
        // });
    }

    public void OpenProfileManagePopup()
    {
        
    }

    public void OpenGameConfigPopup()
    {
        // GameConfigPopup.Params p = new GameConfigPopup.Params();
        // p.headerText = "Header Text";
        // p.context = "This is context.\nThis is context.\nThis is context.\n";
        // Popup.Load("GameConfigPopup", p, (popup, result) =>
        // {
        //     
        // });
    }

    public void OpenLanguageSelectPopup()
    {
        LanguageSettingsPopup.Params p = new LanguageSettingsPopup.Params();
        Popup.Load("LanguageSettingsPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenPassBuyResultPopup()
    {
        PassBuyResultPopup.Params p = new PassBuyResultPopup.Params();
        Popup.Load("Store/Pass/PassBuyResultPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenResourceBuyPopup()
    {
        ResourceBuyPopup.Params p = new ResourceBuyPopup.Params();
        Popup.Load("Store/ResourceBuyPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenCardsGatchaPopup()
    {
        CardsGatchaPopup.Params p = new CardsGatchaPopup.Params();
        Popup.Load("Cards/CardsGatchaPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenIngameBeforeStartPopup()
    {
        BeforeStartPopup.Params p = new BeforeStartPopup.Params();
        Popup.Load("Ingame/BeforeStartPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenIngameResultFailPopup()
    {
        ResultFailPopup.Params p = new ResultFailPopup.Params();
        Popup.Load("Ingame/ResultFailPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenIngameResultSuccessPopup()
    {
        ResultSuccessPopup.Params p = new ResultSuccessPopup.Params();
        Popup.Load("Ingame/ResultSuccessPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenIngameRewardReceivePopup()
    {
        RewardReceivePopup.Params p = new RewardReceivePopup.Params();
        Popup.Load("Ingame/RewardReceivePopup", p, (popup, result) =>
        {

        });
    }

    public void OpenGoldBundleBuyPopup()
    {
        GoldBundleBuyPopup.Params p = new GoldBundleBuyPopup.Params();
        Popup.Load("Store/Bundle/GoldBundleBuyPopup", p, (popup, result) =>
        {

        });
    }

    public void OpenChallengePopup()
    {
        ChallengePopup.Params p = new ChallengePopup.Params();
        Popup.Load("ChallengePopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenRankingPopup()
    {
        RankingPopup.Params p = new RankingPopup.Params();
        Popup.Load("Ranking/RankingPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenAlbumReceivePopup()
    {
        PictureReceivePopup.Params p = new PictureReceivePopup.Params();
        Popup.Load("Album/PictureReceivePopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenMagazineReceivePopup()
    {
        MagazineReceivePopup.Params p = new MagazineReceivePopup.Params();
        Popup.Load("Album/MagazineReceivePopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenApplicationQuitPopup()
    {
        ApplicationQuitPopup.Params p = new ApplicationQuitPopup.Params();
        Popup.Load("System/AppQuitPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenDebugErrorPopup()
    {
        DebugErrorPopup.Params p = new DebugErrorPopup.Params();

        p.debugHeaderText = "Debug Error";
        p.debugContext =
            "Error Messageeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee\n" +
            "Error Message\nError Message\nError Message\nError Message\nError Message\nError Message\nError Message\nError Message\n";
        
        Popup.Load("System/DebugErrorPopup", p, (popup, result) =>
        {
            
        });
    }

    public void OpenScoreModePopup()
    {
        BeforeStartScoreModePopup.Params p = new BeforeStartScoreModePopup.Params();

        Popup.Load("Ingame/BeforeScoreMode/BeforeStartScoreModePopup", p, (popup, result) =>
        {
            
        });
    }
}
