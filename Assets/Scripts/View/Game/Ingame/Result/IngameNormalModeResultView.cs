using System;
using System.Collections;
using System.Collections.Generic;
using Artistar.Puzzle.Core;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameNormalModeResultView : IngameResultView
    {
        [SerializeField] private TextMeshProUGUI touchToExitText;
        
        [SerializeField] private GameObject normalClearAnimObj;
        [SerializeField] private Animator normalClearAnimator;
        
        private Action onClickToExitCallback;

        private Coroutine animCoroutine;
        
        public class Params
        {
            public Action onClickToExitCallback;
            public double normalBlockScore;
        }
        
        public void Refresh(Params p)
        {
            this.onClickToExitCallback = p.onClickToExitCallback;
            this.InitLocales();
            this.InitScores(p);
            
            touchToExitText
                .DOColor(
                    new Color32(255, 255, 255, 0), 1.0f)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Yoyo);
        }

        public override void PlayAnim()
        {
            this.animCoroutine = StartCoroutine(ActiveAnimation());
        }

        IEnumerator ActiveAnimation()
        {
            yield return new WaitForSeconds(2.0f);
            normalClearAnimObj.SetActive(true);
        }
        
        public void InitLocales()
        {
            this.touchToExitText.text = LocaleController.GetSystemLocale(477);
        }

        public void InitScores(Params p) { }
        
        public override void OnClickToExit()
        {
            base.OnClickToExit();
            
            this.onClickToExitCallback?.Invoke();
        }
        
        private void OnDestroy()
        {
            touchToExitText.DOKill();
            
            if(this.animCoroutine != null) StopCoroutine(animCoroutine);
        }
    }
}
