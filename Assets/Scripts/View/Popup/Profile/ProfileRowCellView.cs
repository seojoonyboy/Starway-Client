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
using Snowballs.Sheets;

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
            // 장착되고 잠금 안됬을때
            if (param.isEquipped)
            {
                param.Code = 6;
                param.contextLocaleCode = 10305;
                param.contextArgs = new string[] { LocaleController.GetCardProfileLocale((int)param.desLocale) };

            }
            // 잠금일때
            else if (param.isLocked)
            {
                param.Code = 4;
                param.contextLocaleCode = 10301;
                param.contextArgs = new string[] { LocaleController.GetCardProfileLocale((int)param.desLocale) };
                param.yesBtnLocaleCode = 10306;
                param.noBtnLocaleCode = 10307;
            }
            else if (!param.isEquipped && !param.isLocked)
            {
                param.Code = 5;
                param.contextLocaleCode = 10303;
                param.contextArgs = new string[] { LocaleController.GetCardProfileLocale((int)param.desLocale) };
                param.yesBtnLocaleCode = 10306;
                param.noBtnLocaleCode = 10307;
            }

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
                ViewController.iconStateCheck(myinfoType.Profile, lockObj, equipObj,data);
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
            var param = GetParams();

            Popup.Load("Profile/ProfileSetting/ProfileManagePopup", param, (popup, result) => { });

        }
    }
}
