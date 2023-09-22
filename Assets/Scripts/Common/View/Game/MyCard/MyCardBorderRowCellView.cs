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

        [SerializeField] private GameObject lockIcon;
        [SerializeField] private GameObject equipIcon;
        [SerializeField] private TextMeshProUGUI count;
        [SerializeField] private GameObject mainIcon;

        public Texture myBorder;

        public class Params
        {
            public bool isEquip;
            public bool isLock;
            public int count;
        }

        public void Refresh(MyCardBorderRowCellView.Params param, int selectNum)
        {
            if (param == null) return;

            myBorder = this.mainIcon.GetComponent<RawImage>().mainTexture;

            this.lockIcon.SetActive(param.isLock);
            this.equipIcon.SetActive(param.isEquip);

            this.count.text = param.count.ToString();

            SelectUI(selectNum);
        }

        public void SelectUI(int selectNum)
        {
            if (this.name.ToInt32().Equals(selectNum))
            {
                this.lockIcon.SetActive(false);
                this.equipIcon.SetActive(true);
            }
        }

        public void OnClick(GameObject go)
        {
            this.DoEvent(EVENT.Click, go);
        }
    }
}

