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
using System.Web.Configuration;

namespace com.snowballs.SWHJ.client.view
{
    public class ProfileRowCellView : MonoBehaviour
    {
        private const string profileManagePath = "Profile/ProfileSetting/ProfileManagePopup";

        [SerializeField] private GameObject mainIcon;
        [SerializeField] private GameObject frame;
        [SerializeField] private GameObject lockObj;
        [SerializeField] private GameObject equipObj;

        private Params _data;

        public new class Params : Popup.Params
        {
            public Int32 profileCode;
            public Int32 desLocale;
            public int profileIndex;
            public bool isLocked;
            public bool isEquipped;
            public bool isExist;
            public WWWFile.DownloadPath path;
            public int artistCode;
        }
        public void SetData(ProfilePopup.Params data)
        {
            this.mainIcon.SetActive(data != null);
            this.frame.SetActive(data != null);
            this.GetComponent<Button>().interactable = data != null;
            
            if (data != null)
            {
                //ProfileRowCellView.Params p = new Params();
                _data = new Params();
                _data.profileCode = data.profileCode;
                _data.desLocale = data.desLocale;
                _data.profileIndex = data.profileIndex;
                _data.isLocked = data.isLocked;
                _data.isEquipped = data.isEquipped;
                _data.isExist = data.isExist;
                _data.path = data.path;
                _data.artistCode = data.artistCode;
                // 각각의 칸 마다 잠금,장착 이미지 판단
                ViewController.iconStateCheck(myinfoType.Profile, lockObj, equipObj,data);
                TextureController.SetTexture(this.mainIcon.GetComponent<RawImage>(), data.path, true);
            }
        }
        public void OnClick()
        {
            var param = new ProfileManagePopup.Params();
            param = (ProfileManagePopup.Params)ViewController.LoadParam(myinfoType.Profile, param, _data);

            Popup.Load(profileManagePath, param, (popup, result) => { });

        }
    }
}
