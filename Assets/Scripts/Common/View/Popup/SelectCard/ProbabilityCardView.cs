using com.snowballs.SWHJ.Foundation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class ProbabilityCardView : View
    {
        [SerializeField] private GameObject backgroundObj, background_roundedObj;
        
        [SerializeField] private Image backgroundImage, backgroundRoundedImage;

        [SerializeField] private TMP_Text artistName;
        [SerializeField] private TMP_Text theme;
        [SerializeField] private TMP_Text percentage;

        public class Params
        {
            public Color color;
            public string artistName;
            public string theme;
            public string percentage;

            public int index;
            public bool isEnd = false;
        }

        public void Refresh(Params param)
        {
            if (param.index == 0)
            {
                this.background_roundedObj.SetActive(true);
                this.backgroundObj.SetActive(false);

                RectTransform rect = this.background_roundedObj.GetComponent<RectTransform>();
                rect.localScale = new Vector3(1, -1, 1);
                rect.localPosition = new Vector2(5.2f, 0.0f);
                this.backgroundRoundedImage.color = param.color;
            }
            else
            {
                if (param.isEnd)
                {
                    this.background_roundedObj.SetActive(true);
                    this.backgroundObj.SetActive(false);
                    
                    RectTransform rect = this.background_roundedObj.GetComponent<RectTransform>();
                    rect.localScale = new Vector3(1, 1, 1);
                    rect.localPosition = new Vector2(5.6f, -6.13f);
                    rect.sizeDelta = new Vector2(910.4f, 80f);
                    this.backgroundRoundedImage.color = param.color;
                }
                else
                {
                    this.background_roundedObj.SetActive(false);
                    this.backgroundObj.SetActive(true);
                    this.backgroundImage.color = param.color;
                }
            }
            
            this.artistName.text = param.artistName;
            this.theme.text = param.theme;
            this.percentage.text = param.percentage;      
        }
    }
}
