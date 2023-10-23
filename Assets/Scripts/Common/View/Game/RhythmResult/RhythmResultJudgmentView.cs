using Snowballs.Client.Scene;
using EnhancedScrollerDemos.GridSelection;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class RhythmResultJudgmentView : View
    {

        [SerializeField]
        private TMP_Text perfectText;

        [SerializeField]
        private TMP_Text greatText;

        [SerializeField]
        private TMP_Text goodText;

        [SerializeField]
        private TMP_Text badText;

        [SerializeField]
        private TMP_Text missText;

        [SerializeField]
        private TMP_Text maxComboText;

        public class Param
        {
            public string perfect;
            public string great;
            public string good;
            public string bad;
            public string miss;

            public string maxCombo;
        }


        public void Refresh(Param param)
        {
            this.perfectText.text = param.perfect;
            this.greatText.text = param.great;
            this.goodText.text = param.good;
            this.badText.text = param.bad;
            this.missText.text = param.miss;
            this.maxComboText.text = param.maxCombo;
        }
    }
}
