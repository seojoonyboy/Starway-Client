using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;
using com.snowballs.SWHJ.client.model;
using System.Web.UI.HtmlControls;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets;
using System.Runtime.Remoting.Contexts;
using static ProfilePopup;

public class BusinessManagePopup : Popup
{
    [SerializeField] private TextMeshProUGUI desText;
    [SerializeField] private TextMeshProUGUI nonEquipText;

    [SerializeField] private RawImage profileImage;
    [SerializeField] private GameObject lockObj;

    [SerializeField] private GameObject escButton;  // 취소
    [SerializeField] private GameObject equipButton;// 장착된버튼
    [SerializeField] private GameObject equipLockButton;// 장착된버튼

    Params param;

    public static bool equipOn=false;

    public new class Params : Popup.Params
    {
        public Int32 profileCode;
        public Int32 desLocale;
        public int index;
        public Texture2D texture;
        public bool isLocked;
        public bool isEquipped;
        public Int32? buttonTextcode;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        param = (Params)this.paramBuffer;

        // 텍스트 불러오기
      
        TextSetting();
        ViewController.ButtonImageSetting(com.snowballs.SWHJ.type.myinfoType.BusinessCard, param, escButton, equipButton, equipLockButton);
        // 취소 버튼 텍스트적용 하기위해 주석처리
        //if (pB.buttonTextcode.HasValue)
        //{
        //    this.buttonText.text = this.GetSystemLocale(pB.buttonTextcode.Value);
        //}
    }
    private void TextSetting()
    {
        // 텍스트 불러오기
        string localeDescText = String.Empty;

        //switch (LocaleController.GetPlayerLocale())
        //{
        //    case "ko":
        //        localeDescText = SBDataSheet.Instance.CardProfileLocale[(int)param.desLocale].KoKR;
        //        break;
        //    case "en":
        //        localeDescText = SBDataSheet.Instance.CardProfileLocale[(int)param.desLocale].EnUS;
        //        break;
        //    case "jp":
        //        localeDescText = SBDataSheet.Instance.CardProfileLocale[(int)param.desLocale].JaJP;
        //        break;
        //}
        this.profileImage.texture = param.texture;
        context.text = localeDescText;

        // 헤더 텍스트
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

        // 장착텍스트
        string equipText = String.Empty;
        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                equipText = SBDataSheet.Instance.SystemLocale[56].KoKR;
                break;
            case "en":
                equipText = SBDataSheet.Instance.SystemLocale[56].EnUS;
                break;
            case "jp":
                equipText = SBDataSheet.Instance.SystemLocale[56].JaJP;
                break;
        }
        yesBtnText.text = equipText;

        // 비장착텍스트
        string notEquipText = String.Empty;
        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                notEquipText = SBDataSheet.Instance.SystemLocale[56].KoKR;
                break;
            case "en":
                notEquipText = SBDataSheet.Instance.SystemLocale[56].EnUS;
                break;
            case "jp":
                notEquipText = SBDataSheet.Instance.SystemLocale[56].JaJP;
                break;
        }
        nonEquipText.text = notEquipText;

        // 취소텍스트
        string cancleText = String.Empty;
        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                cancleText = SBDataSheet.Instance.SystemLocale[10406].KoKR;
                break;
            case "en":
                cancleText = SBDataSheet.Instance.SystemLocale[10406].EnUS;
                break;
            case "jp":
                cancleText = SBDataSheet.Instance.SystemLocale[10406].JaJP;
                break;
        }
        noBtnText.text = cancleText;

    }
    public void OnEquip()
    {
        equipOn = true;
        switch (BusinessPopup.sortCount)
        {
            case (int)BusinessPopup.SortType.Get:
                for (int i = 0; i < BusinessPopup.instance._getData.Count; i++)
                {
                    BusinessPopup.instance._getData[i].isEquipped = false;
                    if (BusinessPopup.instance._getData[i].profileCode == param.profileCode)
                    {
                        BusinessPopup.instance._getData[i].isEquipped = true;
                        BusinessPopup.afterEquip = BusinessPopup.instance._getData[i].profileCode;
                    }
                }
                break;
            default:
                for (int i = 0; i < BusinessPopup.instance._maxCount; i++)
                {
                    BusinessPopup.instance.data[i].isEquipped = false;
                    if (BusinessPopup.instance.data[i].profileCode == param.profileCode)
                    {
                        BusinessPopup.instance.data[i].isEquipped = true;
                        BusinessPopup.afterEquip = BusinessPopup.instance.data[i].profileCode;
                    }
                }
                break;
        }

        BusinessPopup.instance._scroller.ReloadData();
    }
}
