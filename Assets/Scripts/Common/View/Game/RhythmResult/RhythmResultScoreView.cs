using Snowballs.Client.Scene;
using EnhancedScrollerDemos.GridSelection;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class RhythmResultScoreView : View
    {
        [SerializeField]
        private TMP_Text grade;

        [SerializeField]
        private TMP_Text score;

        public class Param
        {
            public string score;
            public string grade;
            public bool isNew;
        }

        public void Refresh(Param param)
        {
            this.grade.text = param.grade;
            this.score.text = param.score;
        }
    }
}
