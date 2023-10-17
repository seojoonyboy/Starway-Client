using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class TutorialVoiceSelectItemView : MonoBehaviour
    {
        [SerializeField] 
        private RawImage mainImage;

        [SerializeField] 
        private GameObject selectedMark;
        
        private int itemResourceCode;
        public int ItemResourceCode => this.itemResourceCode;
        
        private Action<int> onSelected;
        
        public class Params
        {
            public int itemResourceCode;
            public WWWFile.DownloadPath tutorialProfileDownloadPath;
            public Action<int> onSelected;

            public Params(int code, WWWFile.DownloadPath downloadPath, Action<int> onSelected)
            {
                this.itemResourceCode = code;
                this.onSelected = onSelected;
                this.tutorialProfileDownloadPath = downloadPath;
            }
        }
        
        public void OnRefresh(Params p)
        {
            this.itemResourceCode = p.itemResourceCode;
            this.onSelected = p.onSelected;
            this.InitImage(p.tutorialProfileDownloadPath);
        }

        private void InitImage(WWWFile.DownloadPath downloadPath)
        {
            this.mainImage.SetTexture(downloadPath);
        }

        public void InvokeAction()
        {
            this.onSelected?.Invoke(this.itemResourceCode);
        }

        public void OnSelected()
        {
            this.selectedMark.SetActive(true);
        }

        public void OnDeselected()
        {
            this.selectedMark.SetActive(false);
        }
    }
}
