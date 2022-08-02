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
        
        private Data data;
        private Action<Data> onClick;
        public void Refresh(Params p, Action<Data> onClick)
        {
            bool isLocked = !p.isHave;
            
            this.data = new Data();
            this.data.code = p.code;
            this.data.isLocked = isLocked;
            this.data.profileCode = p.profileCode;
            
            var imagePath = p.imagePath;

            this.lockObj.SetActive(isLocked);
            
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

        public class Params
        {
            public Int32 code;
            public bool isHave = false;
            public Int32? profileCode;
            public string imagePath;
        }

        public class Data
        {
            public Int32 code;
            public Int32? profileCode;
            public bool isLocked;
            public Texture2D texture;
        }
    }
}
