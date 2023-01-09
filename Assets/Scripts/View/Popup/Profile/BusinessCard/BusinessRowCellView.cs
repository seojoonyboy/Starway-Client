using com.snowballs.SWHJ.type;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class BusinessRowCellView : View
    {
        [SerializeField] private GameObject slot;
        [SerializeField] private GameObject mainIcon;
        [SerializeField] private GameObject lockObj;
        [SerializeField] private GameObject equipObj;

        public static BusinessRowCellView instance = null;

        private Params _bData;
        
        private class Params : Popup.Params
        {
            public Int32 idCode;
            public Int32 desLocale;
            public int index;
            public Texture2D tex;
            public bool isLocked;
            public bool isEquipped;
            public GameObject lockObj;
            public GameObject equipObj;
        }
        private BusinessManagePopup.Params GetParams()
        {
            var param = new BusinessManagePopup.Params();

            param.isLocked = this._bData.isLocked;
            param.isEquipped = this._bData.isEquipped;
            param.index = this._bData.index;
            param.idCode = this._bData.idCode;
            param.desLocale = this._bData.desLocale;
            param.texture = this._bData.tex;

            param = (BusinessManagePopup.Params)ViewController.LoadParam(myinfoType.BusinessCard, param,this._bData);
            
            return param;
        }
        public void SetData(BusinessPopup.Params data)
        {
            this.slot.GetComponent<Button>().interactable=data != null;
            this.mainIcon.SetActive(data != null);

            if (data == null) return;
            var p = new Params
            {
                idCode = data.idCode,
                desLocale = data.desLocale,
                isEquipped = data.isEquipped,
                isLocked = data.isLocked,
                index = data.idIndex,
                tex = data.tex,
                lockObj = lockObj,
                equipObj = equipObj
            };

            this.ParamsToManageParams(data);
            ViewController.ButtonImageSetting(SettingType.Icon, viewBuffer);
            TextureController.GetTexture(data.path, false, (boolRes, texture) =>
            {
                p.tex = texture;
                this.mainIcon.GetComponent<RawImage>().texture = boolRes ? texture : null;
            });
            this._bData = p;
        }
        private void ParamsToManageParams(BusinessPopup.Params data)
        {
            this.viewBuffer.equip = this.equipObj;
            this.viewBuffer.equipLock = this.lockObj;
            this.viewBuffer.isLocked = data.isLocked;
            this.viewBuffer.isEquipped = data.isEquipped;
        }
        public void OnClick()
        {
            var info = GetParams();

            Popup.Load("Profile/BusinessCard/BusinessManagePopup", info, (_, _) => { });
        }
    }
}
