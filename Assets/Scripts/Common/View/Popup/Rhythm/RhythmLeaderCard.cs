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
            public bool isEquip;
            public CardGradeType grade;
            public CardSmallView.Params cardParam;            
            public string level;
        }

        [SerializeField] private GameObject on;
        [SerializeField] private GameObject off;

        [SerializeField] private CardSmallView card;
        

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
    }
}
