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
using com.snowballs.SWHJ.type;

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
    public void settingData(BusinessManagePopup.Params data)
    {
        manageBuffer.esc = escButton;
        manageBuffer.equip = equipButton;
        manageBuffer.equipLock = equipLockButton;

        manageBuffer.isLocked = data.isLocked;
        manageBuffer.isEquipped = data.isEquipped;
    }


    public override void OnOpen()
    {
        base.OnOpen();

        param = (Params)this.paramBuffer;

        settingData(param);

        // �ؽ�Ʈ �ҷ�����
        this.profileImage.texture = param.texture;
        // 버튼 활성화
        ViewController.ButtonImageSetting(SettingType.Button,manageBuffer);
    }

    public void OnEquip()
    {
        equipOn = true;
        // 초기화
        foreach (var data in BusinessPopup.instance.data)
        {
            data.isEquipped = false;
        }
        // 장착 여부 및 장착이미지 변경
        var targetIndex = BusinessPopup.instance.idCardPools.FindIndex(a => a.Code.Equals(param.idCode));
        GameStorage.PlayerStorage.PlayerDto.idCard = BusinessPopup.instance.idCardPools[targetIndex].Code;
        param.isEquipped = true;
        var dataIndex = BusinessPopup.instance.data.FindIndex(a => a.idCode == param.idCode);
        BusinessPopup.instance.data[dataIndex].isEquipped = true;
         
        BusinessPopup.instance._scroller.ReloadData();
    }
}
