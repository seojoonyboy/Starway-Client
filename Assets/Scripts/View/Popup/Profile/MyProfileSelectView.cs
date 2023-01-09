using System;
using UnityEngine;
using UnityEngine.UI;
using com.snowballs.SWHJ.type;

public class MyProfileSelectView : Popup
{
    public enum EVENT
    {
        Equip,
    }

    [SerializeField] private RawImage profileImage;
    
    [SerializeField] private GameObject escButton;  
    [SerializeField] private GameObject equipButton;
    [SerializeField] private GameObject equipLockButton;

    private Params param;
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
        this.param = (Params)this.paramBuffer;
        this.ParamsToManageParams(param);

        MyProfileAssist.instance.SetSelectView(this);

        this.profileImage.SetTexture(this.param.path, true);
        ViewController.ButtonImageSetting(SettingType.Button,this.manageBuffer);
    }
    private void ParamsToManageParams(Params data)
    {
        this.manageBuffer.esc = this.escButton;
        this.manageBuffer.equip = this.equipButton;
        this.manageBuffer.equipLock = this.equipLockButton;

        this.manageBuffer.isLocked = data.isLocked;
        this.manageBuffer.isEquipped = data.isEquipped;
    }
    public void OnEquip(GameObject go)
    {
        this.DoEvent(EVENT.Equip, go);
    }
}