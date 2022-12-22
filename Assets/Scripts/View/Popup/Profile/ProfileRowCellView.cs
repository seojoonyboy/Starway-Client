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
            this.BindEvent(ProfileRowCellView.EVENT.Click, (e, arg) => { MyProfileAssist.Instance.OpenProfileSelectPopup(_data); });
        }
       
        public void SetData(MyProfileAssist.Params data)
        {
            _data = data;

            this.mainIcon.SetActive(data != null);
            this.frame.SetActive(data != null);
            this.GetComponent<Button>().interactable = data != null;

            if (data != null)
            {
                ParamsToManageParams(data);
                ViewController.ButtonImageSetting(SettingType.Icon, viewBuffer);
                TextureController.SetTexture(this.mainIcon.GetComponent<RawImage>(), data.path, true);
            }
        }
        public void ParamsToManageParams(MyProfileAssist.Params data)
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
