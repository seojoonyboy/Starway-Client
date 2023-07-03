using com.snowballs.SWHJ.Foundation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class PackageSetProbabilityView : View
    {
        public class Param
        {
            public int index;
            public string setName;
            public string probability;
        }

        [SerializeField] private Image background;

        [SerializeField] private Color firstColor;
        [SerializeField] private Color secondColor;

        [SerializeField] private TMP_Text setName;
        [SerializeField] private TMP_Text probability;

        public void Refresh(Param param)
        {
            if(param.index % 2 == 0)
            {
                this.background.color = firstColor;
            }
            else
            {
                this.background.color = secondColor;
            }

            this.setName.text = param.setName;
            this.probability.text = param.probability;
        }
    }
}