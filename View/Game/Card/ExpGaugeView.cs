using com.snowballs.SWHJ.Foundation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class ExpGaugeView : View
    {
        [SerializeField] private Image background;
        [SerializeField] private SpriteMulti backgroundSprites;

        [SerializeField] private Image value;
        [SerializeField] private SpriteMulti valueSprites;

        [SerializeField] private GameObject arrow;

        [SerializeField] private TMP_Text expText;

        [SerializeField] private TMP_Text maxText;

        const int BLUE = 0;
        const int GREEN = 1;

        public enum ExpStatus
        {
            None = 0,
            Basic = 1,
            Over = 2,
            Max = 3,
        }

        public class Params
        {
            // 현재 상태. 기본, 오버, 맥스
            public ExpStatus status;

            // 경험치 Text
            public string expString;

            // Fill Amount 값.
            public float expFillValue;

        }

        public void Refresh(ExpGaugeView.Params param)
        {
            switch(param.status)
            {
                case ExpStatus.Basic:
                    this.background.sprite = this.backgroundSprites.GetSprite(BLUE);
                    this.value.gameObject.SetActive(true);
                    this.value.sprite = this.valueSprites.GetSprite(BLUE);
                    this.value.fillAmount = param.expFillValue;

                    this.arrow.gameObject.SetActive(false);

                    this.expText.gameObject.SetActive(true);
                    this.expText.text = param.expString;

                    this.maxText.gameObject.SetActive(false);
                    break;

                case ExpStatus.Over:
                    this.background.sprite = this.backgroundSprites.GetSprite(GREEN);
                    this.value.gameObject.SetActive(true);
                    this.value.sprite = this.valueSprites.GetSprite(GREEN);

                    this.value.fillAmount = 1.0f;

                    this.arrow.gameObject.SetActive(true);

                    this.expText.gameObject.SetActive(true);
                    this.expText.text = param.expString;

                    this.maxText.gameObject.SetActive(false);
                    break;

                case ExpStatus.Max:
                    this.background.sprite = this.backgroundSprites.GetSprite(GREEN);
                    this.value.gameObject.SetActive(false);

                    this.arrow.gameObject.SetActive(false);

                    this.expText.gameObject.SetActive(false);

                    this.maxText.gameObject.SetActive(true);
                    break;
            }
        }
    }
}
