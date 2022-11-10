using com.snowballs.SWHJ.Foundation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class ProbabilityItemView : View
    {
        [SerializeField] private Image background;

        [SerializeField] private TMP_Text itemName;
        [SerializeField] private TMP_Text percentage;

        public class Params
        {
            public Color color;
            public string itemName;
            public string percentage;
        }

        public void Refresh(Params param)
        {
            this.background.color = param.color;
            this.itemName.text = param.itemName;
            this.percentage.text = param.percentage;
        }
    }
}
