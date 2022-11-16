using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class PopupRoot : View
    {
        public static PopupRoot Instance;

        [SerializeField] private List<Popup> popupList = new List<Popup>();
        [SerializeField] private Image canvasBG;
        public Camera cam;
        
        public Transform popupInstantiateRoot;
        private void Awake()
        {
            if (PopupRoot.Instance != null) return;

            DontDestroyOnLoad(gameObject);
            PopupRoot.Instance = this;
        }

        public void AddPopup(Popup popup)
        {
            canvasBG.enabled = true;
            this.popupList.Add(popup);
        }

        public void RemovePopup(Popup popup)
        {
            this.popupList.Remove(popup);
            if (this.popupList.Count == 0)
            {
                canvasBG.enabled = false;
            }
            Destroy(popup.gameObject);
        }

        public bool IsPopupExist()
        {
            return (this.popupList.Count > 0);
        }

        public Popup LastPopup
        {
            get
            {
                return (this.popupList[this.popupList.Count - 1]);
            }
        }

        public GameObject FindPopup(string popupName)
        {
            foreach (Popup popup in popupList)
            {
                if (popup.name.Contains(popupName))
                    return popup.gameObject;
            }

            return null;
        }

        public void CloseAllPopup()
        {
            foreach (Popup popup in popupList)
            {
                popup.Close();
                this.popupList.Remove(popup);
            }
        }
        
        public void CloseForcedAllPopup(GameObject except, Popup popup)
        {
            foreach (Transform popupTf in popupInstantiateRoot)
            {
                if(popupTf.gameObject == except) continue;
                
                Destroy(popupTf.gameObject);
            }
            
            popupList.Clear();
            popupList.Add(popup);
        }

        public void CloseForcedAllPopup()
        {
            if(popupList.Count > 0)
            {
                popupList[popupList.Count - 1].ForcedClose();
                CloseForcedAllPopup();
            }
            else
            {

            }
           /* for (int i = popupList.Count; i >= 0; i--)
            {
                popupList[i - 1].ForcedClose();

                this.popupList.Remove(popupList[i - 1]);
            }*/
            popupList.Clear();
            /*foreach (Popup popup in popupList)
            {
                popup.ForcedClose();
                this.popupList.Remove(popup);
            }*/
            /*foreach (Popup popup in popupList)
            {
                popup.ForcedClose();
            }
            popupList.Clear();*/
        }

        public float GetWidth()
        {
            return this.GetComponent<RectTransform>().rect.width;
        }
        public float GetHeight()
        {
            return this.GetComponent<RectTransform>().rect.height;
        }
    }
}
