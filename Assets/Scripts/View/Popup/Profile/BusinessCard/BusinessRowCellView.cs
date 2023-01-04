using com.snowballs.SWHJ.type;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class BusinessRowCellView : View
    {
        [SerializeField] GameObject slot;
        [SerializeField] GameObject mainIcon;
        [SerializeField] GameObject lockObj;
        [SerializeField] GameObject equipObj;

        public static BusinessRowCellView instance = null;

        private Params _bData;
        
        private new class Params : Popup.Params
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

            param.isLocked = _bData.isLocked;
            param.isEquipped = _bData.isEquipped;
            param.index = _bData.index;
            param.idCode = _bData.idCode;
            param.desLocale = _bData.desLocale;
            param.texture = _bData.tex;

            param = (BusinessManagePopup.Params)ViewController.LoadParam(myinfoType.BusinessCard, param,_bData);
            
            return param;
        }
        public void SetData(BusinessPopup.Params data)
        {
            slot.GetComponent<Button>().interactable=(data != null);
            mainIcon.SetActive(data != null);
            
            if (data != null)
            {
                var p = new Params();
                
                p.idCode = data.idCode;
                p.desLocale = data.desLocale;
                p.isEquipped = data.isEquipped;
                p.isLocked = data.isLocked;
                p.index = data.idIndex;
                p.tex = data.tex;
                p.lockObj = lockObj;
                p.equipObj = equipObj;
                ParamsToManageParams(data);
                ViewController.ButtonImageSetting(SettingType.Icon, viewBuffer);
                TextureController.GetTexture(data.path, false, (boolRes, texture) =>
                {
                    p.tex = texture;
                    this.mainIcon.GetComponent<RawImage>().texture = boolRes ? texture : null;
                });
                _bData = p;
            }
        }
        private void ParamsToManageParams(BusinessPopup.Params data)
        {
            viewBuffer.equip = equipObj;
            viewBuffer.equipLock = lockObj;
            viewBuffer.isLocked = data.isLocked;
            viewBuffer.isEquipped = data.isEquipped;
        }
        public void OnClick()
        {
            var info = new BusinessManagePopup.Params();

            info = GetParams();

            Popup.Load("Profile/BusinessCard/BusinessManagePopup", info, (popup, result) => { });
        }
    }
}
