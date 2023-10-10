using System;
using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.Controller.Profile;

namespace Snowballs.Client.View.Profile
{
    public class ProfileManagePopup : Popup
    {
        public enum EVENT
        {
            Equip,
        }

        [SerializeField] private RawImage profileImage;

        [SerializeField] private GameObject escButton;
        [SerializeField] private GameObject equipButton;
        [SerializeField] private GameObject equipLockButton;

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

        public override void OnOpen()
        {
            base.OnOpen();
            var param = (Params)this.paramBuffer;
            this.Refresh(param);

            ProfileController.Instance().SetSelectView(this);

            this.profileImage.SetTexture(param.path, true);
            ViewController.ButtonImageSetting(this.manageBuffer);
        }

        // idCard,Profile 공통으로 사용하기 위해
        private void Refresh(Params data)
        {
            this.manageBuffer.esc = this.escButton;
            this.manageBuffer.equip = this.equipButton;
            this.manageBuffer.equipLock = this.equipLockButton;

            this.manageBuffer.isLocked = data.isLocked;
            this.manageBuffer.isEquipped = data.isEquipped;
        }

        public void OnEquip(GameObject go) => this.DoEvent(EVENT.Equip, go);
    }
}