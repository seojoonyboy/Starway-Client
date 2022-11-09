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

    [SerializeField] private GameObject escButton;  // ����
    [SerializeField] private GameObject equipButton;// �����ȹ�ư
    [SerializeField] private GameObject equipLockButton;// �����ȹ�ư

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

        // �ؽ�Ʈ �ҷ�����

        TextSetting();
        ViewController.ButtonImageSetting(com.snowballs.SWHJ.type.myinfoType.BusinessCard, param, escButton, equipButton, equipLockButton);
        // ���� ��ư �ؽ�Ʈ���� �ϱ����� �ּ�ó��
        //if (pB.buttonTextcode.HasValue)
        //{
        //    this.buttonText.text = this.GetSystemLocale(pB.buttonTextcode.Value);
        //}
    }
    private void TextSetting()
    {
        // �ؽ�Ʈ �ҷ�����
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
        //context.text = localeDescText;

        // ���� �ؽ�Ʈ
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

        // �����ؽ�Ʈ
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

        // �������ؽ�Ʈ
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

        // �����ؽ�Ʈ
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
