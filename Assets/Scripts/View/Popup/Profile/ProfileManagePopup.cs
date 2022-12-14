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
        public bool isLocked;
        public bool isEquipped;
        public bool isExist;
        public WWWFile.DownloadPath path;
        public int artistCode;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        param = (Params)this.paramBuffer;
        TextureController.SetTexture(this.profileImage, param.path, true);

        ViewController.ButtonImageSetting(com.snowballs.SWHJ.type.myinfoType.Profile, param, escButton, equipButton, equipLockButton);
    }
    
    public void OnEquip()
    {
        foreach (var dataInfo in ProfilePopup.instance.data)
        {
            dataInfo.isEquipped = false;
        }

        var targetIndex = ProfilePopup.instance.profilePools.FindIndex(a => a.Code.Equals(param.profileCode));
        GameStorage.PlayerStorage.PlayerDto.profile = ProfilePopup.instance.profilePools[targetIndex].Code;
        param.isEquipped = true;

        var dataIndex = ProfilePopup.instance.data.FindIndex(a => a.profileCode.Equals(param.profileCode));
        ProfilePopup.instance.data[dataIndex].isEquipped = true;

        ProfilePopup.instance._scroller.ReloadData();
    }
}
