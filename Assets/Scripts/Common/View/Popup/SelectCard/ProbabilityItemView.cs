using Snowballs.Client.Foundation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class ProbabilityItemView : View
    {
        [SerializeField] private Image background;      //SWAT
        
        [SerializeField] private GameObject backgroundObj, background_roundedObj;
        [SerializeField] private Image backgroundImage, backgroundRoundedImage;
        
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private TMP_Text percentage;

        public class Params
        {
            public string cardName;             //SWEB
            
            public Color color;
            public string itemName;
            public string percentage;
            
            public int index;                   //SWEB
            public bool isEnd = false;          //SWEB
        }

        public void Refresh(Params param)
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    if (param.index == 0)
                    {
                        this.background_roundedObj.SetActive(true);
                        this.backgroundObj.SetActive(false);

                        RectTransform rect = this.background_roundedObj.GetComponent<RectTransform>();
                        rect.localScale = new Vector3(1, -1, 1);
                        rect.localPosition = new Vector2(4.0f, 2.0f);
                        rect.sizeDelta = new Vector2(910.8f, 80f);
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
                            rect.localPosition = new Vector2(3.6f, -2.8f);
                            rect.sizeDelta = new Vector2(911f, 80f);
                            this.backgroundRoundedImage.color = param.color;
                        }
                        else
                        {
                            this.background_roundedObj.SetActive(false);
                            this.backgroundObj.SetActive(true);
                            this.backgroundImage.color = param.color;
                        }
                    }       
                    break;
                
                default:
                    this.background.color = param.color;
                    break;
            }

            this.itemName.text = param.itemName;
            this.percentage.text = param.percentage;
        }
    }
}
