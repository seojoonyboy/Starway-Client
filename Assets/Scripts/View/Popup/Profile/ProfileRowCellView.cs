using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class ProfileRowCellView : View
    {
        [SerializeField] private GameObject mainIcon;
        [SerializeField] private GameObject frame;
        [SerializeField] private GameObject lockObj;
        [SerializeField] private GameObject equipObj;

        [SerializeField] private RawImage mainIconImage;
        [SerializeField] private Button button;
        private MyProfileAssist.Params _data;

        private enum EVENT
        {
            Click,
        }
        private void Start() => this.BindEvent(EVENT.Click, (_, _) => MyProfileAssist.instance.OpenProfileSelectPopup(_data));
        public void SetData(MyProfileAssist.Params data)
        {
            this._data = data;

            var checkData = data is not null;
            
            this.mainIcon.SetActive(checkData);
            this.frame.SetActive(checkData);
            this.button.interactable = checkData;

            if (!checkData) return;

            this.lockObj.SetActive(data.isLocked);
            this.equipObj.SetActive(data.isEquipped);
            
            this.mainIconImage.SetTexture(data.path, true);
        }
        public void OnClick(GameObject go) => this.DoEvent(EVENT.Click,go);
    }
}