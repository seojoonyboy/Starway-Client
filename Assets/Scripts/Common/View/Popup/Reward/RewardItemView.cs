using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class RewardItemView : View
    {

        [SerializeField] private RawImage itemIcon;
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private TMP_Text count;
        public class Param
        {
            public Int32 itemCode;
            public WWWFile.DownloadPath itemPath;
            public string itemName;
            public string count;
        }


        public void RefreshItem(Param param)
        {
            this.itemIcon.SetTexture(param.itemPath, true);
            this.itemName.text = param.itemName; 
            this.count.text = param.count;
        }
    }
}
