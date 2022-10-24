using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using com.snowballs.SWHJ.client.model;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.view
{
    public class ProfileView : MonoBehaviour
    {
        [SerializeField]
        private RawImage mainImage;

        [SerializeField]
        private GameObject lockObj;

        [SerializeField]
        private GameObject equippedObj;

        private Data data;
        private Action<Data> onClick;
        public void Refresh(Params p, Action<Data> onClick)
        {
            bool isLocked = !p.isHave;
            bool isEquipped = p.isEquipped; // 장착처리된 정보 가져옴

            this.data = new Data();
            this.data.code = p.code;
            this.data.isLocked = isLocked;
            this.data.isEquipped = isEquipped;
            this.data.profileCode = p.profileCode;

            var imagePath = p.imagePath;

            this.lockObj.SetActive(isLocked);
            this.equippedObj.SetActive(isEquipped);

            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, imagePath);
            TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
            {
                if (boolRes)
                {
                    this.mainImage.texture = texture;
                    this.data.texture = texture;
                }
                else
                {
                    Debug.Log("Image를 찾을 수 없음. path : " + imagePath);
                }
            });

            this.onClick = onClick;
        }

        public void OnClick()
        {
            this.onClick?.Invoke(this.data);
        }

        // isEquipped 추가
        public class Params
        {
            public Int32 code;
            public bool isHave = false;
            public bool isEquipped = true; 
            public Int32? profileCode;
            public string imagePath;
        }

        public class Data
        {
            public Int32 code;
            public Int32? profileCode;
            public bool isLocked;
            public bool isEquipped;
            public Texture2D texture;
        }
    }
}
