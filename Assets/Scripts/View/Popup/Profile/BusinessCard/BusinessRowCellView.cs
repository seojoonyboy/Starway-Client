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
    public class BusinessRowCellView : MonoBehaviour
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

            if (param.isEquipped)
            {
                param.Code = 126;
                param.contextLocaleCode = 651;
                param.contextArgs = new string[] { LocaleController.GetIdCardLocale((int)param.desLocale) };

            }
            // 잠금일때
            else if (param.isLocked)
            {
                param.Code = 126;
                param.contextLocaleCode = 652;
                param.contextArgs = new string[] { LocaleController.GetIdCardLocale((int)param.desLocale) };
                param.yesBtnLocaleCode = 654;
                param.noBtnLocaleCode = 653;
                param.sideContextLocaleCode = 654;
            }
            else if (!param.isEquipped && !param.isLocked)
            {
                param.Code = 126;
                param.contextLocaleCode = 651;
                param.contextArgs = new string[] { LocaleController.GetIdCardLocale((int)param.desLocale) };
                param.yesBtnLocaleCode = 654;
                param.noBtnLocaleCode = 653;

            }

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

                

                ViewController.iconStateCheck(myinfoType.BusinessCard, lockObj, equipObj, data);
                TextureController.GetTexture(data.path, false, (boolRes, texture) =>
                {
                    p.tex = texture;
                    if (boolRes)
                    {
                        this.mainIcon.GetComponent<RawImage>().texture = texture;
                    }
                    else
                    {
                        this.mainIcon.GetComponent<RawImage>().texture = null;
                    }
                });
                _bData = p;
            }
        }
        public void OnClick()
        {
            BusinessManagePopup.Params param = new BusinessManagePopup.Params();

            param = GetParams();

            Popup.Load("Profile/BusinessCard/BusinessManagePopup", param, (popup, result) => { });

        }
    }
}
