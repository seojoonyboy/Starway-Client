using com.snowballs.SWHJ.Foundation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class DecoPackageInfoItemView : View
    {
        public class Param
        {
            public WWWFile.DownloadPath itemPath;
            public string itemName;
        }

        [SerializeField] private RawImage itemIcon;
        [SerializeField] private TMP_Text itemName;

        public void Refresh(Param param)
        {
            this.itemIcon.SetTexture(param.itemPath, true);
            this.itemName.text = param.itemName;
        }
    }
}