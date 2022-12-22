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
    [SerializeField] private GameObject lockObj;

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
        param = (Params)this.paramBuffer;
        ParamsToManageParams(param);

        MyProfileAssist.Instance.GetEquiptData(param, this);

        TextureController.SetTexture(this.profileImage, param.path, true);
        ViewController.ButtonImageSetting(SettingType.Button,manageBuffer);
    }
    public void ParamsToManageParams(MyProfileSelectView.Params data)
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
