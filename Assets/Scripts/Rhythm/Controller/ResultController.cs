using Artistar.Rhythm.Controller;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Artistar.Rhythm.Controller
{
    public class ResultController : BaseController
    {

        public TextMeshProUGUI textScore;
        public TextMeshProUGUI textCombo;
        public TextMeshProUGUI textRate;
        public TextMeshProUGUI textPerfect;
        public TextMeshProUGUI textGreat;
        public TextMeshProUGUI textGood;
        public TextMeshProUGUI textBad;
        public TextMeshProUGUI textMiss;

        // Start is called before the first frame update
        void Start()
        {
            textScore.text = $"{stage.score}";
            textCombo.text = $"{stage.maxCombo}";
            float percent = (float)stage.score / (float)stage.maxScore;
            textRate.text = $"{(percent * 100f): 0.0}%";
            textPerfect.text = $"{stage.perfectCount}";
            textGreat.text = $"{stage.greatCount}";
            textGood.text = $"{stage.goodCount}";
            textBad.text = $"{stage.badCount}";
            textMiss.text = $"{stage.missCount}";
        }

        public void OnClickRestart()
        {
            //BaseController.stageController.IntiKnot();
            stage.Restart();
            SceneManager.LoadScene("InGameLoading");
        }
    }
}
