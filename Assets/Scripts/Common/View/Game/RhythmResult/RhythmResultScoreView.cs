using Snowballs.Client.Scene;
using EnhancedScrollerDemos.GridSelection;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Snowballs.Client.Foundation;
using DG.Tweening;

namespace Snowballs.Client.View
{
    public class RhythmResultScoreView : View
    {
        [SerializeField]
        private Image grade;

        [SerializeField]
        private SpriteMulti gradeSprites;

        [SerializeField]
        private TMP_Text score;

        public class Param
        {
           // public string score;
            public int score;
            public string grade;
            public bool isNew;
        }

        public void Refresh(Param param)
        {
          //  this.grade.text = param.grade;
            this.score.text ="0";

            /*  this.score.DOCounter(0, 100000, 3f)
                  .SetEase(Ease.Linear)
                  .SetDelay(0.5f);*/

            StartCoroutine(StartScoreTween(param.score));
        }

        IEnumerator StartScoreTween(int score)
        {
            yield return new WaitForSeconds(1f);

            CommonProcessController.PlayEffectSound("Ingame", 26);

            DOVirtual.Int(0, score, 2, value => 
            { 
                this.score.text = value.ConvertCommaString(); 
            }).SetEase(Ease.Linear).OnComplete(() =>
            {
                SBDebug.Log("DOVirtual OnComplete!");
            });
        }
    }
}
