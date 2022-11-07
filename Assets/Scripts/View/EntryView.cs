using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class EntryView : View
    {
        [SerializeField] private TextMeshProUGUI loadingText;
        [SerializeField] private GameObject selectServerModal;
        
        public enum EVENT
        {
            OnSelectServer
        }

        public void UpdateLoadingText(string newMsg)
        {
            this.loadingText.text = newMsg;
        }

        public void ActiveSelectServerModal()
        {
            this.selectServerModal.SetActive(true);
        }

        public void DeActiveSelectServerModal()
        {
            this.selectServerModal.SetActive(false);
        }

        public void OnTriggerSelectServerEvent(string url)
        {
            this.DoEvent(EVENT.OnSelectServer, url);
        }
    }
}

