using System;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class CardView : View
    {
        public class Params
        {
            public WWWFile.DownloadPath backgroundPath;
            public WWWFile.DownloadPath artistPath;

            public WWWFile.DownloadPath decorationPath;

            public WWWFile.DownloadPath backgroundSubPath;

            public WWWFile.DownloadPath LTPath;
            public WWWFile.DownloadPath RTPath;

            public WWWFile.DownloadPath LBPath;
            public WWWFile.DownloadPath RBPath;
        }

        protected Params paramBuffer = null;

        [SerializeField] protected RawImage background;
        [SerializeField] protected RawImage artist;

        [SerializeField] protected RawImage backgroundSub;
        [SerializeField] protected RawImage decoration;

        [SerializeField] protected RawImage LT;
        [SerializeField] protected RawImage RT;
        [SerializeField] protected RawImage LB;
        [SerializeField] protected RawImage RB;

        [SerializeField] private Texture2D noneBackground;              //배경을 지정하지 않은 상태에서 Default 배경

        public void Refresh(Params p)
        {
            this.paramBuffer = p;
            this.OnRefresh();
        }
        protected virtual void OnRefresh()
        {
            var p = this.paramBuffer;

            if(p != null)
            {
                if (p.artistPath != null)
                {
                    this.artist.SetTexture(p.artistPath, true);
                }

                if (p.backgroundPath != null)
                {
                    this.background.SetTexture(p.backgroundPath, true);
                }
                else
                {
                    this.background.texture = this.noneBackground;
                }

                if (p.backgroundSubPath != null)
                {
                    this.backgroundSub.gameObject.SetActive(true);
                    this.backgroundSub.SetTexture(p.backgroundSubPath, true);
                }
                else
                {
                    this.backgroundSub.gameObject.SetActive(false);
                }

                if (p.decorationPath != null)
                {
                    this.decoration.gameObject.SetActive(true);
                    this.decoration.SetTexture(p.decorationPath, true);
                }
                else
                {
                    this.decoration.gameObject.SetActive(false);
                }

                if (p.LTPath != null)
                {
                    this.LT.gameObject.SetActive(true);
                    this.LT.SetTexture(p.LTPath, true);
                }
                else
                {
                    this.LT.gameObject.SetActive(false);
                }

                if (p.RTPath != null)
                {
                    this.RT.gameObject.SetActive(true);
                    this.RT.SetTexture(p.RTPath, true);
                }
                else
                {
                    this.RT.gameObject.SetActive(false);
                }

                if (p.LBPath != null)
                {
                    this.LB.gameObject.SetActive(true);
                    this.LB.SetTexture(p.LBPath, true);
                }
                else
                {
                    this.LB.gameObject.SetActive(false);
                }

                if (p.RBPath != null)
                {
                    this.RB.gameObject.SetActive(true);
                    this.RB.SetTexture(p.RBPath, true);
                }
                else
                {
                    this.RB.gameObject.SetActive(false);
                }
            }
        }

        public void SetEmptyCardFormat()
        {
            this.artist.enabled = false;
            this.backgroundSub.enabled = false;
            this.decoration.enabled = false;
            this.LT.enabled = false;
            this.RT.enabled = false;
            this.LB.enabled = false;
            this.RB.enabled = false;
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

