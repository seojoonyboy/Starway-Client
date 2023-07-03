using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using DG.Tweening;
using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Sequence = DG.Tweening.Sequence;
using Image = UnityEngine.UI.Image;
using System.Runtime.InteropServices;
using Assets.Scripts.Particle;

namespace com.snowballs.SWHJ.client.view
{
    public class SelectEventCardRowCellView : View
    {
        public enum EVENT
        {
            Item,
        }


        [Header("Base")]
        [SerializeField] private CardSmallView card;

        [SerializeField] private GameObject selected;

        [SerializeField] private GameObject count;
        [SerializeField] private TMP_Text countText;

        [SerializeField] private TMP_Text infoNameText;

        public class Params
        {
            public CardSmallView.Params cardParam;

            public bool isSelected;

            public bool isCount;
            public string countText;

            public string nameText;

        }


        public void refresh(SelectEventCardRowCellView.Params param)
        {
            if (param != null)
            {
                if (param.cardParam != null)
                {
                    this.gameObject.SetActive(true);

                    this.card.gameObject.SetActive(true);
                    this.card.Refresh(param.cardParam);

                    if (param.isSelected)
                    {
                        this.selected.gameObject.SetActive(true);
                    }
                    else
                    {
                        this.selected.gameObject.SetActive(false);
                    }

                    if (param.isCount)
                    {
                        this.count.gameObject.SetActive(true);
                        this.countText.text = param.countText;
                    }
                    else
                    {
                        this.count.gameObject.SetActive(false);
                    }

                    this.infoNameText.text = param.nameText;
                }
            }
            else
            {
                this.gameObject.SetActive(false);
            }
        }

        public void OnCard(GameObject go)
        {
            Debug.Log("######### OnCard #########");
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Item, go);
        }
    }
}
