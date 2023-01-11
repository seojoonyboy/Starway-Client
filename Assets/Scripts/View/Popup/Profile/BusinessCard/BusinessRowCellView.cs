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

            this.lockObj.SetActive(data.isLocked);
            this.equipObj.SetActive(!data.isLocked);
            
            TextureController.GetTexture(data.path, false, (boolRes, texture) =>
            {
                p.tex = texture;
                this.mainIcon.GetComponent<RawImage>().texture = boolRes ? texture : null;
            });
            this._bData = p;
        }
        public void OnClick() => Popup.Load("Profile/BusinessCard/BusinessManagePopup", GetParams(), (_, _) => { });
    }
}
