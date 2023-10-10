using System;
using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.Controller.IdCard;

using NaughtyAttributes;

namespace Snowballs.Client.View.IdCard
{
    public class IdCardManagePopup : Popup
    {
        public enum EVENT
        {
            Equip,
        }

        #region Info

        [Space(10)]
        [Header("팝업 설명")]
        [Space(10)]
        [InfoBox("로비-> 내정보 -> 명함 오른쪽 아이콘 클릭 -> 명함 클릭 // 명함 장착 팝업입니다.")]
        [HorizontalLine(color: EColor.Red)]
        [Space(20)]

        #endregion

        [SerializeField]
        private RawImage idCardImage;

        [SerializeField] private GameObject escButton;
        [SerializeField] private GameObject equipButton;
        [SerializeField] private GameObject equipLockButton;

        public new class Params : Popup.Params
        {
            public Int32 idCode;
            public Int32 desLocale;
            public int orderIndex;
            public bool isLocked;
            public bool isEquipped;
            public WWWFile.DownloadPath path;
        }

        public override void OnOpen()
        {
            base.OnOpen();
            var param = (Params)this.paramBuffer;
            this.Refresh(param);

            IdCardController.Instance().SetSelectView(this);

            this.idCardImage.SetTexture(param.path, true);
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
