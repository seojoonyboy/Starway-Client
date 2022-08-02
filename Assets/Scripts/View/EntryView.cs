using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class EntryView : View
    {
        [SerializeField] private Text loadingText;
        
        public enum EVENT
        {
            
        }

        public void UpdateLoadingText(string newMsg)
        {
            this.loadingText.text = newMsg;
        }
    }
}

