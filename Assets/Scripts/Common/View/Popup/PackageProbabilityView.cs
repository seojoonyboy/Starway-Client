using com.snowballs.SWHJ.Foundation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class PackageProbabilityView : View
    {
        public class Param
        {
            public int index;
            public string partsType;
            public string partsName;
            public string probability;
        }

        [SerializeField] private Image background;

        [SerializeField] private Color firstColor;
        [SerializeField] private Color secondColor;

        [SerializeField] private TMP_Text partsType;
        [SerializeField] private TMP_Text partsName;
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

            this.partsType.text = param.partsType;
            this.partsName.text = param.partsName;
            this.probability.text = param.probability;
        }
    }
}