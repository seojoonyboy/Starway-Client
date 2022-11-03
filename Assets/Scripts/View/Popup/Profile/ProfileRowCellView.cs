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
using System.ComponentModel.Composition;

namespace com.snowballs.SWHJ.client.view
{
    public class ProfileRowCellView : MonoBehaviour
    {
        [SerializeField] GameObject mainIcon;
        [SerializeField] GameObject frame;
        [SerializeField] RawImage texImage;
        [SerializeField] GameObject lockObj;
        [SerializeField] GameObject equipObj;

        private Params _data;
        public Params data => this._data;

        public new class Params : Popup.Params
        {
            public Int32 profileCode;
            public Int32 desLocale;
            public int profileIndex;
            public Texture2D tex;
            public bool isLocked;
            public bool isEquipped;
        }
        ProfileManagePopup.Params GetParams()
        {
            ProfileManagePopup.Params param = new ProfileManagePopup.Params();

            param.isLocked = _data.isLocked;
            param.isEquipped = _data.isEquipped;
            param.profileIndex = _data.profileIndex;
            param.profileCode = _data.profileCode;
            param.desLocale = _data.desLocale;
            param.texture = _data.tex;

            return param;
        }

        public void SetData(ProfilePopup.Params data)
        {
            mainIcon.SetActive(data != null);
            frame.SetActive(data != null);
            
            if (data != null)
            {
                ProfileRowCellView.Params p = new Params();
                p.profileCode = data.profileCode;
                p.desLocale = data.desLocale;
                p.isEquipped = data.isEquipped;
                p.isLocked = data.isLocked;
                p.profileIndex = data.profileIndex;
                p.tex = data.tex;
                
                // 각각의 칸 마다 잠금,장착 이미지 판단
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
                _data = p;
            }
        }
        public void OnClick()
        {
            ProfileManagePopup.Params param = new ProfileManagePopup.Params();
           
            param = GetParams();

            Popup.Load("Profile/ProfileSetting/ProfileManagePopup", param, (popup, result) => { });

        }
    }
}
