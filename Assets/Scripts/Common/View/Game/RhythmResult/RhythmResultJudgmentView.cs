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
        private TMP_Text perfectTitle;

        [SerializeField]
        private TMP_Text greatTitle;

        [SerializeField]
        private TMP_Text goodTitle;

        [SerializeField]
        private TMP_Text badTitle;

        [SerializeField]
        private TMP_Text missTitle;

        [SerializeField]
        private TMP_Text maxComboTitle;

        [SerializeField]
        private TMP_Text retryTitle;

        [SerializeField]
        private TMP_Text lobbyTitle;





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
            public string perfectTitle;
            public string greatTitle;
            public string goodTitle;
            public string badTitle;
            public string missTitle;
            public string maxComboTitle;

            public string retryTitle;
            public string lobbyTitle;

            public string perfect;
            public string great;
            public string good;
            public string bad;
            public string miss;
            public string maxCombo;
        }


        public void Refresh(Param param)
        {
            this.perfectTitle.text = param.perfectTitle;
            this.greatTitle.text = param.greatTitle;
            this.goodTitle.text = param.goodTitle;
            this.badTitle.text = param.badTitle;
            this.missTitle.text = param.missTitle;
            this.maxComboTitle.text = param.maxComboTitle;

            this.retryTitle.text = param.retryTitle;
            this.lobbyTitle.text = param.lobbyTitle;

            this.perfectText.text = param.perfect;
            this.greatText.text = param.great;
            this.goodText.text = param.good;
            this.badText.text = param.bad;
            this.missText.text = param.miss;
            this.maxComboText.text = param.maxCombo;
        }
    }
}
