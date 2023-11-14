using System.Collections;
using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.Scene;

using TMPro;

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
        [SerializeField] private FlowTitleDotween flowTitle;
        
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

            public bool isOpen;
        }

        public void Refresh(Params param,int equipCode)
        {
            this.mainIcon.SetActive(param != null);
            this.nameBg.SetActive(param != null);
            this.button.enabled = (param != null);
            
            if (param == null)
            {
                return;
            }
            
            if (param.isOpen)
            {
                StartCoroutine(WaitSecond());
            }
            else
            {
                this.flowTitle.ReSet();
                this.name.transform.localPosition = new Vector3(0, 18.0f, 0.0f);
            }

            this.data = param;

            this.name.text = this.data.name;
            
            TextureController.SetTexture(this.icon,param.iconImageAddress);
            
            this.equipIcon.SetActive(this.data.code == equipCode);
            
            this.count.text = param.count.ToString();
        }
        
        private IEnumerator WaitSecond()
        {
            yield return new WaitForSeconds(3.0f);
            this.flowTitle.StartFlow();
        }
        
        public void OnClick(GameObject go)
        {
            this.DoEvent(EVENT.Click, go);
        }
    }
}

