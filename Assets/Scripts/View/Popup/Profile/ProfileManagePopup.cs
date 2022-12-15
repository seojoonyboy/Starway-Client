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
using BestHTTP.SecureProtocol.Org.BouncyCastle.Tls.Crypto;
using com.snowballs.SWHJ.type;
using static ProfileManagePopup;

public class ProfileManagePopup : Popup
{
    public enum EVENT
    {
        Equip,
    }

    [SerializeField] private RawImage profileImage;
    [SerializeField] private GameObject lockObj;

    [SerializeField] private GameObject escButton;  
    [SerializeField] private GameObject equipButton;
    [SerializeField] private GameObject equipLockButton;

    public Params param;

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
        ParamsToManageParams(param);

        this.BindEvent(EVENT.Equip, (evt, arg) => { ProfilePopup.instance.EquipProfile(param); });
  
        TextureController.SetTexture(this.profileImage, param.path, true);
        ViewController.ButtonImageSetting(SettingType.Button,manageBuffer);
    }
    public void ParamsToManageParams(ProfileManagePopup.Params data)
    {
        manageBuffer.esc = escButton;
        manageBuffer.equip = equipButton;
        manageBuffer.equipLock = equipLockButton;

        manageBuffer.isLocked = data.isLocked;
        manageBuffer.isEquipped = data.isEquipped;
    }

    public void OnEquip(GameObject go)
    {
        this.DoEvent(EVENT.Equip, go);
    }
}
