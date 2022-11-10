using com.snowballs.SWHJ.Foundation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class ProbabilityCardView : View
    {
        [SerializeField] private Image background;

        [SerializeField] private TMP_Text artistName;
        [SerializeField] private TMP_Text theme;
        [SerializeField] private TMP_Text percentage;

        public class Params
        {
            public Color color;
            public string artistName;
            public string theme;
            public string percentage;
        }

        public void Refresh(Params param)
        {
            this.background.color = param.color;
            this.artistName.text = param.artistName;
            this.theme.text = param.theme;
            this.percentage.text = param.percentage;
        }
    }
}
