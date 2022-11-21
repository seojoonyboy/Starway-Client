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
using Unity.VisualScripting;

public class ProfileManagePopup : Popup
{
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
        foreach(var getInfo in ProfilePopup.instance.getData)
        {
            getInfo.isEquipped = false;
        }
        foreach (var dataInfo in ProfilePopup.instance.data)
        {
            dataInfo.isEquipped = false;
        }
        //foreach (var profileList in ProfilePopup.instance.profilePools)
        //{
        //    if (profileList.Code.Equals(param.profileCode))
        //    {
        //        GameStorage.PlayerStorage.PlayerDto.profile = profileList.Code;
        //        param.isEquipped = true;
        //    }
        //}
        var targetIndex = ProfilePopup.instance.profilePools.FindIndex(a => a.Code.Equals(param.profileCode));
        GameStorage.PlayerStorage.PlayerDto.profile = ProfilePopup.instance.profilePools[targetIndex].Code;
        param.isEquipped = true;

        switch (ProfilePopup.profileSortCount)
        {
            case (int)ProfileSortType.ProfileGet:
                var getIndex = ProfilePopup.instance.getData.FindIndex(a => a.profileCode.Equals(param.profileCode));
                ProfilePopup.instance.getData[getIndex].isEquipped = true;
                break;
            default:
                var dataIndex = ProfilePopup.instance.data.FindIndex(a => a.profileCode.Equals(param.profileCode));
                ProfilePopup.instance.data[dataIndex].isEquipped = true;
                break;
        }
        // ?????? ??????
        ProfilePopup.instance._scroller.ReloadData();
    }
}
