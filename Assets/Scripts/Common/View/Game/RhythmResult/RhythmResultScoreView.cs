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

        [SerializeField]
        private GameObject scoreTitle;

        [SerializeField]
        private GameObject NewRecordTitle;

        private bool isComplete;


        public bool IsComplete
        {
            get
            {
               return this.isComplete;
            }
        }

        public class Param
        {
           // public string score;
            public int score;
            public int grade;
            public bool isNew;
        }

        public void Refresh(Param param)
        {
            this.score.text ="0";
            this.grade.sprite = this.gradeSprites.GetSprite(param.grade - 1);

            this.scoreTitle.SetActive(!param.isNew); 
            this.NewRecordTitle.SetActive(param.isNew);

            StartCoroutine(StartScoreTween(param.score));
        }

        IEnumerator StartScoreTween(int score)
        {
            yield return new WaitForSeconds(1f);

            DOVirtual.Int(0, score, 2, value => 
            { 
                this.score.text = value.ConvertCommaString(); 
            }).SetEase(Ease.Linear).OnComplete(() =>
            {
                CommonProcessController.PlayEffectSound("Ingame", 28);
                SBDebug.Log("DOVirtual OnComplete!");
                isComplete = true;

            }).OnStart(() =>
            {
                CommonProcessController.PlayEffectSound("Ingame", 26);
            });
        }
    }
}
