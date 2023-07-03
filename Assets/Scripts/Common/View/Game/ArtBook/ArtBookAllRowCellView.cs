using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class ArtBookAllRowCellView : View
    {
        public enum EVENT
        {
            Item,
        }
        [SerializeField] private Button selectButton;

        [SerializeField] private RawImage background;

        [SerializeField] private GameObject newObj;

        [SerializeField] private GameObject lobby;
        [SerializeField] private GameObject message;

        [SerializeField] private GameObject lockObj;
        [SerializeField] private TMP_Text lockDesc;

        [SerializeField] private Color eventColor;
        public class Params
        {
            public WWWFile.DownloadPath backgroundPath;

            public bool isNew;
            public bool isLobby;
            public bool isMessage;

            public bool isLock;

            public string lockDesc;

            public bool isEvent;
        }

        public void refresh(ArtBookAllRowCellView.Params param)
        {
            if (param != null)
            {
                this.gameObject.SetActive(true);

                this.background.SetTexture(param.backgroundPath, true);

                this.lockObj.SetActive(param.isLock);
                this.selectButton.interactable = !param.isLock;

                if(param.isLock)
                {
                    this.lockDesc.gameObject.SetActive(true);
                    this.lockDesc.text = param.lockDesc;

                    if(param.isEvent)
                    {
                        this.lockDesc.color = eventColor;
                    }
                    else
                    {
                        this.lockDesc.color = Color.white;
                    }

                    this.newObj.SetActive(false);
                    this.lobby.SetActive(false);
                    this.message.SetActive(false);
                }
                else
                {
                    this.lockDesc.gameObject.SetActive(false);
                    this.newObj.SetActive(param.isNew);
                    this.lobby.SetActive(param.isLobby);
                    this.message.SetActive(param.isMessage);
                }

            }
            else
            {
                this.gameObject.SetActive(false);
            }
        }

        public void OnPicture(GameObject go)
        {
            Debug.Log("######### OnPicture #########");
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Item, go);
        }
    }
}
