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
        [SerializeField] GameObject mainIcon;
        [SerializeField] GameObject frame;
        [SerializeField] RawImage texImage;
        [SerializeField] GameObject lockObj;
        [SerializeField] GameObject equipObj;

        [SerializeField] private Int32 code;
        [SerializeField] private Int32 desCode;
        [SerializeField] private bool isEquip;
        public bool _isEquip => this.isEquip;
        [SerializeField] private bool isLock;
        [SerializeField] private Texture2D isTex;
        [SerializeField] private int index;

        public class Params
        {
            public Int32 profileCode;
            public string imagePath;
            public bool isLocked;
            public bool isEquipped;
        }

        public void SetData(BusinessPopup.Item data)
        {
            mainIcon.SetActive(data != null);
            frame.SetActive(data != null);

            if (data != null)
            {
                if (data.isLocked)
                {
                    lockObj.SetActive(true);
                }
                else if(!data.isLocked)
                {
                    lockObj.SetActive(false);
                }

                if (data.isEquipped)
                {
                    equipObj.SetActive(true);
                }
                else if (!data.isEquipped)
                {
                    equipObj.SetActive(false);
                }

                this.code = data.profileCode;
                this.isLock = data.isLocked;
                this.isEquip = data.isEquipped;
                this.index = data.profileIndex;
                this.desCode = data.desLocale;

                TextureController.GetTexture(data.path, false, (boolRes, texture) =>
                {
                    this.isTex = texture;
                    if (boolRes)
                    {
                        this.mainIcon.GetComponent<RawImage>().texture = texture;
                        
                    }
                    else
                    {
                        this.mainIcon.GetComponent<RawImage>().texture = null;
                    }
                });
            }
        }
        public void OnClick()
        {
            BusinessPopup.Params p = new BusinessPopup.Params();

            p.tex = this.isTex;
            p.Code = this.code;
            p.isEquip = this.isEquip;
            p.isLock = this.isLock;
            p.index = this.index;
            p.contextLocaleCode = this.desCode;


            Popup.Load("Profile/BusinessCard/BusinessManagePopup", p, (popup, result) => { });

        }
    }
}
