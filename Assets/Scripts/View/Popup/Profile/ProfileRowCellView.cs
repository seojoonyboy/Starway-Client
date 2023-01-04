using com.snowballs.SWHJ.type;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class ProfileRowCellView : View
    {
        [SerializeField] private GameObject mainIcon;
        [SerializeField] private GameObject frame;
        [SerializeField] private GameObject lockObj;
        [SerializeField] private GameObject equipObj;

        private MyProfileAssist.Params _data;
        private enum EVENT
        {
            Click,
        }
        public class Params : Popup.Params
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
            BindEvent(EVENT.Click, (_, _) => { MyProfileAssist.instance.OpenProfileSelectPopup(_data); });
        }
        public void SetData(MyProfileAssist.Params data)
        {
            _data = data;

            mainIcon.SetActive(data is not null);
            frame.SetActive(data is not null);
            GetComponent<Button>().interactable = data is not null;

            if (data is null) return;
            ParamsToManageParams(data);
            ViewController.ButtonImageSetting(SettingType.Icon, viewBuffer);
            mainIcon.GetComponent<RawImage>().SetTexture(data.path, true);
        }
        private void ParamsToManageParams(MyProfileAssist.Params data)
        {
            viewBuffer.equip = equipObj;
            viewBuffer.equipLock = lockObj;

            viewBuffer.isLocked = data.isLocked;
            viewBuffer.isEquipped = data.isEquipped;
        }
        public void OnClick(GameObject go)
        {
            DoEvent(EVENT.Click,go);
        }
    }
}