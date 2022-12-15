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
    public class ProfileRowCellView : View
    {
        [SerializeField] private GameObject mainIcon;
        [SerializeField] private GameObject frame;
        [SerializeField] private GameObject lockObj;
        [SerializeField] private GameObject equipObj;

        [SerializeField] private Params _data;
        public enum EVENT
        {
            Click,
        }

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

        private void Start()
        {
            this.BindEvent(EVENT.Click, (evt, arg) => { ProfilePopup.instance.ClickProfile(_data); });
        }
        public void settingData()
        {

        }

        public void SetData(ProfilePopup.Params data)
        {
            this.mainIcon.SetActive(data != null);
            this.frame.SetActive(data != null);
            this.GetComponent<Button>().interactable = data != null;
            
            if (data != null)
            {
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
                ParamsToManageParams(data);
                ViewController.ButtonImageSetting(SettingType.Icon, viewBuffer);
                TextureController.SetTexture(this.mainIcon.GetComponent<RawImage>(), data.path, true);
            }
        }
        public void ParamsToManageParams(ProfilePopup.Params data)
        {
            viewBuffer.equip = equipObj;
            viewBuffer.equipLock = lockObj;

            viewBuffer.isLocked = data.isLocked;
            viewBuffer.isEquipped = data.isEquipped;
        }
        public void OnClick(GameObject go)
        {
            this.DoEvent(EVENT.Click,go);
        }
    }
}
