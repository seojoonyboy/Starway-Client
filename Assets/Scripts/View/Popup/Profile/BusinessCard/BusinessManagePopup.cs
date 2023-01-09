using System;
using UnityEngine;
using UnityEngine.UI;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.type;

public class BusinessManagePopup : Popup
{
    [SerializeField] private RawImage profileImage;

    [SerializeField] private GameObject escButton;  
    [SerializeField] private GameObject equipButton;
    [SerializeField] private GameObject equipLockButton;

    private Params param;
    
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
    private void SettingData(Params data)
    {
        this.manageBuffer.esc = this.escButton;
        this.manageBuffer.equip = this.equipButton;
        this.manageBuffer.equipLock = this.equipLockButton;

        this.manageBuffer.isLocked = data.isLocked;
        this.manageBuffer.isEquipped = data.isEquipped;
    }
    public override void OnOpen()
    {
        base.OnOpen();

        this.param = (Params)paramBuffer;

        this.SettingData(param);
        
        this.profileImage.texture = this.param.texture;
        // 버튼 활성화
        ViewController.ButtonImageSetting(SettingType.Button,this.manageBuffer);
    }
    public void OnEquip()
    {
        // 초기화
        foreach (var data in BusinessPopup.instance.data)
        {
            data.isEquipped = false;
        }
        // 장착 여부 및 장착이미지 변경
        var targetIndex = BusinessPopup.instance.idCardPools.FindIndex(a => a.Code.Equals(this.param.idCode));
        GameStorage.PlayerStorage.PlayerDto.idCard = BusinessPopup.instance.idCardPools[targetIndex].Code;
        this.param.isEquipped = true;
        var dataIndex = BusinessPopup.instance.data.FindIndex(a => a.idCode == this.param.idCode);
        BusinessPopup.instance.data[dataIndex].isEquipped = true;
         
        BusinessPopup.instance._scroller.ReloadData();
    }
}
