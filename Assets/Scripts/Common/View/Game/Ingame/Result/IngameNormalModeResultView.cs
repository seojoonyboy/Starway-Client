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
        [SerializeField] private RectTransform bgRect;
        [SerializeField] private List<Canvas> sortingImageCanvasList;
        
        private const float bgWidth = 1984.0f;
        private const float bgHeight = 2806.0f;
        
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
            this.InitBg();
            this.InitSortingLayer();
            
            touchToExitText
                .DOColor(
                    new Color32(255, 255, 255, 0), 1.0f)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Yoyo);
        }

        private void InitBg()
        {
            float screenHeight = PopupRoot.Instance.GetHeight();
            float textureRatio = bgHeight / bgWidth;

            float targetWidth = screenHeight / textureRatio;
            this.bgRect.sizeDelta = new Vector2(targetWidth, screenHeight);
        }

        private void InitSortingLayer()
        {
            foreach (var image in sortingImageCanvasList)
            {
                image.sortingLayerName = "IngameModal";
            }
        }

        public override void PlayAnim()
        {
            this.animCoroutine = StartCoroutine(Task());
        }

        IEnumerator Task()
        {
            yield return new WaitForSeconds(2.0f);
            this.EnableScreenButton();
            //normalClearAnimObj.SetActive(true);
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
