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
    [SerializeField] private RawImage profileImage;

    [SerializeField] private GameObject escButton;  // ����
    [SerializeField] private GameObject equipButton;// �����ȹ�ư
    [SerializeField] private GameObject equipLockButton;// �����ȹ�ư

    Params param;

    public static bool equipOn=false;

    public new class Params : Popup.Params
    {
        public Int32 idCode;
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
        // 버튼 활성화
        ViewController.ButtonImageSetting(com.snowballs.SWHJ.type.myinfoType.BusinessCard, param, escButton, equipButton, equipLockButton);
    }

    public void OnEquip()
    {
        equipOn = true;
        // 초기화
        foreach(var getData in BusinessPopup.instance._getData)
        {
            getData.isEquipped = false;
        }
        foreach (var data in BusinessPopup.instance.data)
        {
            data.isEquipped = false;
        }
        // 장착 여부 및 장착이미지 변경
        foreach(var idCard in BusinessPopup.instance.idCardPools)
        {
            if(idCard.Code==param.idCode)
            {
                param.isEquipped = true;
                GameStorage.PlayerStorage.PlayerDto.idCard = idCard.Code;
                switch (BusinessPopup.sortCount)
                {
                    case (int)BusinessPopup.SortType.Get:
                        var getIndex = BusinessPopup.instance._getData.FindIndex(a => a.idCode == param.idCode);
                        BusinessPopup.instance._getData[getIndex].isEquipped = true;
                        break;
                    default:
                        var dataIndex = BusinessPopup.instance.data.FindIndex(a => a.idCode == param.idCode);
                        BusinessPopup.instance.data[dataIndex].isEquipped = true;
                        break;

                }
            }
        }

        BusinessPopup.instance._scroller.ReloadData();
    }
}
