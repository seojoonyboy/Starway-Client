using BestHTTP.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View.MyCard
{
    public class MyCardBorderRowCellView : View
    {
        public enum EVENT
        {
            Click,
        }
        
        [SerializeField] private GameObject equipIcon;
        [SerializeField] private GameObject mainIcon;
        [SerializeField] private GameObject nameBg;
        [SerializeField] private Button button;
        
        [SerializeField] private TextMeshProUGUI count;
        [SerializeField] private TextMeshProUGUI name;
        
        [SerializeField] private RawImage icon;
        
        private Params data;
        public Params Data => data;
        
        public class Params
        {
            public int code;
            public double frameShieldRatio;
            public string name;
            public string resourceAddress;
            public WWWFile.DownloadPath iconImageAddress;
            public int frameBounsScore;

            public long count;
            public string updateAt;

            public bool isEquip;
            public bool isSame;
        }

        public void Refresh(MyCardBorderRowCellView.Params param,int equipCode)
        {
            this.mainIcon.SetActive(param != null);
            this.nameBg.SetActive(param != null);
            this.button.enabled = (param != null);
            
            if (param == null)
            {
                return;
            }

            data = param;

            name.text = data.name;
            
            TextureController.SetTexture(this.icon,param.iconImageAddress);
            
            this.equipIcon.SetActive(data.code == equipCode);
            
            this.count.text = param.count.ToString();
        }

        public void IsEquip(bool isEquip)
        {
            this.equipIcon.SetActive(isEquip);
        }
        
        public void OnClick(GameObject go)
        {
            this.DoEvent(EVENT.Click, go);
        }
    }
}

