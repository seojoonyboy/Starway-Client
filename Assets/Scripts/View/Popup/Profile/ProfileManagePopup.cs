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
        this.profileImage.texture = param.texture;
        ViewController.ButtonImageSetting(com.snowballs.SWHJ.type.myinfoType.Profile, param, escButton, equipButton, equipLockButton);
    }
    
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
