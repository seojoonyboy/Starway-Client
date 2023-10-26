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
        }

        protected Params paramBuffer = null;
        
        [SerializeField] protected RawImage artist;

        [SerializeField] protected RawImage border;
        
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
            }
        }

        public void SetEmptyCardFormat()
        {
            this.artist.gameObject.SetActive(false);
            this.border.gameObject.SetActive(false);
        }

        public void SetEmptyCardFormat(Texture2D emptySprite)
        {
            this.SetEmptyCardFormat();
        }
    }
}

