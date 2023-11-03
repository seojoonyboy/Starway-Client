using Snowballs.Client.Type;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Snowballs.Client.Foundation;

namespace Snowballs.Client.View
{
    public class RhythmLeaderCard : View
    {
        public enum EVENT
        {
            Equip,
            Card,
        }

        public class Param
        {
            public string rearCardMessage;
            public bool isEquip;
            public CardGradeType grade;
            public CardSmallView.Params cardParam;            
            public string level;
        }

        [SerializeField] private GameObject on;
        [SerializeField] private GameObject off;

        [SerializeField] private CardSmallView card;
        [SerializeField] private GameObject rearCardImageObj;       //카드 뒷면 이미지
        [SerializeField] private TextMeshProUGUI rearCardMessage;
        [SerializeField] private RectTransform rearCardMessageBgRect;
        
        private string _rearCardMessage;
        private bool isFliped = false;
        public void Refresh(Param param)
        {
            if(param.isEquip)
            {
                this.on.SetActive(true);
                this.off.SetActive(false);                
                
                this.card.Refresh(param.cardParam);
            }
            else
            {
                this.on.SetActive(false);
                this.off.SetActive(true);
            }

            _rearCardMessage = param.rearCardMessage;
            this.rearCardMessage.text = _rearCardMessage;

            OnActivateFrontCard();
        }

        public void OnClickEquip(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Equip, go);
        }

        public void OnClickCard(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Card, go);
        }

        public void OnActivateRearCard()
        {
            if (this.isFliped)
            {
                this.OnActivateFrontCard();
            }
            else
            {
                this.isFliped = true;
                this.rearCardImageObj.SetActive(true);
            }
        }

        public void OnActivateFrontCard()
        {
            this.isFliped = false;
            this.rearCardImageObj.SetActive(false);
        }
    }
}
