using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using com.snowballs.SWHJ.Foundation;
using TMPro;
using static System.Net.Mime.MediaTypeNames;
using System.ComponentModel;
using EnhancedScrollerDemos.MultipleCellTypesDemo;
using static WWWFile;
using Mono.Cecil.Cil;


namespace com.snowballs.SWHJ.client.view
{
    public class BusinessRowCellView : View
    {
        [SerializeField] GameObject slot;
        [SerializeField] GameObject mainIcon;
        [SerializeField] RawImage texImage;
        [SerializeField] GameObject lockObj;
        [SerializeField] GameObject equipObj;

        public static BusinessRowCellView instance = null;

        private Params _bData;
        public Params bData => this._bData;

        
        public new class Params : Popup.Params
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

        BusinessManagePopup.Params GetParams()
        {
            BusinessManagePopup.Params param = new BusinessManagePopup.Params();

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
                BusinessRowCellView.Params p = new Params();
                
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
        public void ParamsToManageParams(BusinessPopup.Params data)
        {
            viewBuffer.equip = equipObj;
            viewBuffer.equipLock = lockObj;

            viewBuffer.isLocked = data.isLocked;
            viewBuffer.isEquipped = data.isEquipped;
        }
        public void OnClick()
        {
            BusinessManagePopup.Params param = new BusinessManagePopup.Params();

            param = GetParams();

            Popup.Load("Profile/BusinessCard/BusinessManagePopup", param, (popup, result) => { });
        }
    }
}
