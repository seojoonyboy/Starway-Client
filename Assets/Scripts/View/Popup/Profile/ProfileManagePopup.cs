using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;
using com.snowballs.SWHJ.client.model;
using EnhancedUI.EnhancedScroller;
using static MyCardSelectPopup;
using Snowballs.Sheets;
using com.snowballs.SWHJ.Ext.Event;
using static ProfilePopup;

public class ProfileManagePopup : Popup
{
    [SerializeField] private TextMeshProUGUI desText;
    [SerializeField] private TextMeshProUGUI nonEquipText;

    [SerializeField] private RawImage profileImage;
    [SerializeField] private GameObject lockObj;

    [SerializeField] private GameObject escButton;  // ????
    [SerializeField] private GameObject equipButton;// ??????????
    [SerializeField] private GameObject equipLockButton;// ??????????

    Params param;

    public new class Params : Popup.Params
    {
        public Int32 profileCode;
        public Int32 desLocale;
        public int profileIndex;
        public Texture2D texture;
        public bool isLocked;
        public bool isEquipped;
        public Int32? buttonTextcode;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        param = (Params)this.paramBuffer;

        TextSetting();
        ViewController.ButtonImageSetting(com.snowballs.SWHJ.type.myinfoType.Profile, param, escButton, equipButton, equipLockButton);
        //ButtonImageSetting(param);

        // ???? ???? ?????????? ???????? ????????
        //if (pB.buttonTextcode.HasValue)
        //{
        //    this.buttonText.text = this.GetSystemLocale(pB.buttonTextcode.Value);
        //}

    }
    public void TextSetting()
    {
        // ?????? ????????
        string localeDescText = String.Empty;
       
        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                localeDescText = SBDataSheet.Instance.CardProfileLocale[(int)param.desLocale].KoKR;
                break;
            case "en":
                localeDescText = SBDataSheet.Instance.CardProfileLocale[(int)param.desLocale].EnUS;
                break;
            case "jp":
                localeDescText = SBDataSheet.Instance.CardProfileLocale[(int)param.desLocale].JaJP;
                break;
        }
        this.profileImage.texture = param.texture;
        context.text = localeDescText;

        // ???? ??????
        string headerDescText = String.Empty;
        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                headerDescText = SBDataSheet.Instance.SystemLocale[10104].KoKR;
                break;
            case "en":
                headerDescText = SBDataSheet.Instance.SystemLocale[10104].EnUS;
                break;
            case "jp":
                headerDescText = SBDataSheet.Instance.SystemLocale[10104].JaJP;
                break;
        }
        headerText.text = headerDescText;

        // ??????????
        string equipText = String.Empty;
        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                equipText = SBDataSheet.Instance.SystemLocale[10306].KoKR;
                break;
            case "en":
                equipText = SBDataSheet.Instance.SystemLocale[10306].EnUS;
                break;
            case "jp":
                equipText = SBDataSheet.Instance.SystemLocale[10306].JaJP;
                break;
        }
        yesBtnText.text = equipText;

        // ????????????
        string notEquipText = String.Empty;
        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                notEquipText = SBDataSheet.Instance.SystemLocale[10306].KoKR;
                break;
            case "en":
                notEquipText = SBDataSheet.Instance.SystemLocale[10306].EnUS;
                break;
            case "jp":
                notEquipText = SBDataSheet.Instance.SystemLocale[10306].JaJP;
                break;
        }
        nonEquipText.text = notEquipText;

        // ??????????
        string cancleText = String.Empty;
        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                cancleText = SBDataSheet.Instance.SystemLocale[10307].KoKR;
                break;
            case "en":
                cancleText = SBDataSheet.Instance.SystemLocale[10307].EnUS;
                break;
            case "jp":
                cancleText = SBDataSheet.Instance.SystemLocale[10307].JaJP;
                break;
        }
        noBtnText.text = cancleText;

    }
    // ???????? ????/???? ?????? ???? ?????????? ??????
   
    public void OnEquip()
    {
        // ?????????? ?????? ?????? ???????? ????
        switch (ProfilePopup.profileSortCount)
        {
            case (int)ProfileSortType.ProfileGet:
                for (int i = 0; i < ProfilePopup.instance.getData.Count; i++)
                {
                    ProfilePopup.instance.getData[i].isEquipped = false;
                    if (ProfilePopup.instance.getData[i].profileCode == param.profileCode)
                    {
                        ProfilePopup.instance.getData[i].isEquipped = true;
                        GameStorage.PlayerStorage.PlayerDto.profile = ProfilePopup.instance.getData[i].profileCode;
                    }
                }
                break;
            default:
                for (int i = 0; i < ProfilePopup.instance._maxCount; i++)
                {
                    ProfilePopup.instance.data[i].isEquipped = false;
                    if (ProfilePopup.instance.data[i].profileCode == param.profileCode)
                    {
                        ProfilePopup.instance.data[i].isEquipped = true;
                        GameStorage.PlayerStorage.PlayerDto.profile = ProfilePopup.instance.data[i].profileCode;
                    }
                }
                break;
        }
            
        // ?????? ??????
        ProfilePopup.instance._scroller.ReloadData();
    }
}
