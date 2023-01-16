using System;
using com.snowballs.SWHJ.client.view;
using UnityEngine;
using UnityEngine.UI;

public class IdCardManagePopup : Popup
{
    public enum EVENT
    {
        Equip,
    }
    
    [SerializeField] private RawImage idCardImage;

    [SerializeField] private GameObject escButton;  
    [SerializeField] private GameObject equipButton;
    [SerializeField] private GameObject equipLockButton;

    private Params param;
    
    public new class Params : Popup.Params
    {
        public Int32 idCode;
        public Int32 desLocale;
        public int idIndex;
        public bool isLocked;
        public bool isEquipped;
        public WWWFile.DownloadPath path;
    }
    public override void OnOpen()
    {
        base.OnOpen();

        this.param = (Params)this.paramBuffer;

        this.ParamsToManageParams(param);
        
        IdCardAssist.instance.SetSelectView(this);
        
        this.idCardImage.SetTexture(this.param.path, true);
        ViewController.ButtonImageSetting(this.manageBuffer);
    }
    // idCard,Profile 공통으로 사용하기 위해
    private void ParamsToManageParams(Params data)
    {
        this.manageBuffer.esc = this.escButton;
        this.manageBuffer.equip = this.equipButton;
        this.manageBuffer.equipLock = this.equipLockButton;

        this.manageBuffer.isLocked = data.isLocked;
        this.manageBuffer.isEquipped = data.isEquipped;
    }
    public void OnEquip(GameObject go) => this.DoEvent(EVENT.Equip, go);
}
