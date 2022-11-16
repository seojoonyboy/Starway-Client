using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;
using com.snowballs.SWHJ.client.model;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets;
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
        this.profileImage.texture = param.texture;
        ViewController.ButtonImageSetting(com.snowballs.SWHJ.type.myinfoType.BusinessCard, param, escButton, equipButton, equipLockButton);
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
                        GameStorage.PlayerStorage.PlayerDto.idCard = BusinessPopup.instance._getData[i].profileCode;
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
                        GameStorage.PlayerStorage.PlayerDto.idCard = BusinessPopup.instance.data[i].profileCode;
                    }
                }
                break;
        }

        BusinessPopup.instance._scroller.ReloadData();
    }
}
