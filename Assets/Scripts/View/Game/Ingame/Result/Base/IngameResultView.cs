using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameResultView : View
    {
        [SerializeField] protected Button screenButton;
        [SerializeField] protected GameObject uiParentObj;

        private void Start()
        {
            this.screenButton.interactable = false;
        }

        public virtual void Open(){ }
        public virtual void Skip(){ }

        public virtual void OnClickToExit() { }
        
        protected const int countFPS = 30;

        private Coroutine textIncreaseEffectCoroutine;
        
        public void EnableScreenButton()
        {
            this.screenButton.interactable = true;
        }

        public void DisableScreenButton()
        {
            this.screenButton.interactable = false;
        }

        public static Sequence effectSequence;
        protected virtual void TextIncreaseEffect(
            int prev, 
            int next, 
            float duration, 
            Action<int> onUpdate,
            Action onComplete)
        {
            int val = prev;
            effectSequence = DOTween
                .Sequence()
                .Append(
                    DOTween.To(
                    () => val,
                    x => val = x,
                    next,
                    duration)
                .OnUpdate(() => onUpdate?.Invoke(val))
                .OnComplete(() => onComplete?.Invoke())
                .SetEase(Ease.OutQuint)
            );
        }

        private void OnDestroy()
        {
            effectSequence.Kill();
        }
        
        public virtual void PlayAnim() { }
    }
}
