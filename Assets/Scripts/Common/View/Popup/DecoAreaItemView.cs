using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class DecoAreaItemView : View
    {
        public enum State
        {
            Off = 1,  // 등급이 안돼서 못낌. 안나오면 됨.
            On = 2,  // 사용할수 있는 영역이지만 파츠 장착이 안되어있음.
            Equip =3, // 파츠 장착 되어있음.
        }

        public class Param
        {
            public State state;
            public string title;
            public WWWFile.DownloadPath itemPath;
            public string itemName;

        }

        [SerializeField] private TMP_Text title;
        [SerializeField] private RawImage itemIcon;

        [SerializeField] private GameObject onObj;
        [SerializeField] private TMP_Text itemName;

        [SerializeField] private GameObject noneObj;
        [SerializeField] private TMP_Text noneItemName;

        public void Refresh(Param param)
        {
            switch(param.state)
            {
                case State.Off:
                    this.gameObject.SetActive(false);
                    break;

                case State.On:
                    this.gameObject.SetActive(true);

                    this.title.text = param.title;

                    this.itemIcon.gameObject.SetActive(false);

                    this.noneObj.gameObject.SetActive(true);
                    this.onObj.gameObject.SetActive(false);
                    this.itemName.text = this.noneItemName.text = param.itemName;
                    break;

                case State.Equip:
                    this.gameObject.SetActive(true);

                    this.title.text = param.title;

                    this.itemIcon.gameObject.SetActive(true);

                    this.noneObj.gameObject.SetActive(false);
                    this.onObj.gameObject.SetActive(true);

                    this.itemIcon.SetTexture(param.itemPath);
                    this.itemName.text = this.noneItemName.text = param.itemName;
                    break;
            }
        }
    }
}