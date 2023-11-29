using System;
using System.Collections;
using System.Collections.Generic;
using Artistar.Puzzle.Core;
using Snowballs.Client.Model;
using DG.Tweening;
using Snowballs.Sheets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View.ingame
{
    public class IngameNormalModeResultView : IngameResultView
    {
        [SerializeField] private TextMeshProUGUI achieveStarTtitle;
        [SerializeField] private TextMeshProUGUI achieveStarText;

        [SerializeField] private TextMeshProUGUI touchToExitText;
        
        [SerializeField] private GameObject normalClearAnimObj;
        [SerializeField] private Animator normalClearAnimator;

        [SerializeField] private RawImage bgImage;                              //SWEB
        [SerializeField] private RectTransform bgRect;
        [SerializeField] private List<Canvas> sortingImageCanvasList;           //SWEB
        
        private const float bgWidth = 1661.0f;
        private const float bgHeight = 1920.0f;
        
        private Action onClickToExitCallback;

        private Coroutine animCoroutine;
        
        public class Params
        {
            public Action onClickToExitCallback;
            public double normalBlockScore;
            public string achieveStarTitle;
            public string achieveStarText;

        }
        
        public void Refresh(Params p)
        {
            this.onClickToExitCallback = p.onClickToExitCallback;
            this.InitLocales();
            this.InitScores(p);
            this.InitBg();

            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO:                    
                    this.InitSortingLayer();
                    break;
            }

            touchToExitText
                .DOColor(
                    new Color32(255, 255, 255, 0), 1.0f)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Yoyo);

            //achieveStarText.text = p.achieveStarText;
            this.achieveStarTtitle.text = p.achieveStarTitle;
            achieveStarText.DOText(p.achieveStarText, 2);
        }

        private void InitBg()
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    int systemResourceCode = 50;

                    var downloadPath = TextureController
                        .GetTexturePath(SBDataSheet.Instance.SystemResource[systemResourceCode]);
            
                    this.bgImage.SetTexture(downloadPath);
                    break;
                
                default:
                    break;
            }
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

            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    break;
                
                default:
                    normalClearAnimObj.SetActive(true);
                    break;
            }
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
