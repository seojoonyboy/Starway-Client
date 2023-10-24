using System;
using System.Collections.Generic;
using Snowballs.Client.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class CardView : View
    {
        public class Params
        {
            public WWWFile.DownloadPath artistPath;
            
            public WWWFile.DownloadPath borderPath;

            public WWWFile.DownloadPath backPath;
            public WWWFile.DownloadPath logoPath;
        }

        protected Params paramBuffer = null;
        
        [SerializeField] protected RawImage artist;

        [SerializeField] protected RawImage border;
        
        [SerializeField] protected RawImage back;
        [SerializeField] protected RawImage logo;
        
        [SerializeField] protected RawImage background;
        
        public void Refresh(Params p)
        {
            this.paramBuffer = p;
            this.OnRefresh();
        }

        public void FrameRefresh(WWWFile.DownloadPath path)
        {
            if (path != null)
            {
                this.border.gameObject.SetActive(true);
                this.border.SetTexture(path, true);
            }
            else
            {
                WWWFile.DownloadPath downloadPath =new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, 
                    AssetPathController.PATH_FOLDER_ASSETS + GameStorage.PlayerStorage.dummyFrameParts[0].GetCardExtraResourceByIconImage().Address);
                this.border.SetTexture(downloadPath, true);
            }
        }
        
        protected virtual void OnRefresh()
        {
            var p = this.paramBuffer;

            if(p != null)
            {
                if (p.artistPath != null)
                {
                    this.artist.gameObject.SetActive(true);
                    this.artist.SetTexture(p.artistPath, true);
                }
                
                if (p.borderPath != null)
                {
                    this.border.gameObject.SetActive(true);
                    this.border.SetTexture(p.borderPath, true);
                }
                else
                {
                    // 임시
                    this.border.gameObject.SetActive(true);
                }

                if (p.backPath != null)
                {
                    this.back.gameObject.SetActive(true);
                    this.back.SetTexture(p.backPath, true);
                }
                else
                {
                    // 임시
                    this.back.gameObject.SetActive(true);
                }

                if (p.logoPath != null)
                {
                    this.logo.gameObject.SetActive(true);
                    this.logo.SetTexture(p.logoPath, true);
                }
                else
                {
                    // 임시
                    this.logo.gameObject.SetActive(true);
                }
            }
        }

        public void SetEmptyCardFormat()
        {
            this.artist.gameObject.SetActive(false);;
            this.border.gameObject.SetActive(false);
            this.back.gameObject.SetActive(false);
            this.logo.gameObject.SetActive(false);
        }

        public void SetEmptyCardFormat(Texture2D emptySprite)
        {
            this.SetEmptyCardFormat();
            this.ChangeBackground(emptySprite);
        }

        public void ChangeBackground(Texture2D texture)
        {
            this.background.texture = texture;
        }
    }
}

