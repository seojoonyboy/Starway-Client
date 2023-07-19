using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameMissionUIView : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        public Image IconImage => this.iconImage;

        private string iconType;
        public string IconType => this.iconType;
        
        [SerializeField] private TextMeshProUGUI amountValueText;

        public class Param
        {
            public string iconType;
            public Sprite iconSpriteImage;
            public int amount;
        }

        public void Refresh(Param p)
        {
            this.gameObject.SetActive(true);
            this.iconImage.sprite = p.iconSpriteImage;
            this.amountValueText.text = p.amount.ToString();
            this.iconType = p.iconType;
        }

        public void UpdateAmount(int amount)
        {
            this.amountValueText.text = amount.ToString();
        }
    }
}
