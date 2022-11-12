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
        [SerializeField] private Button screenButton;

        private void Start()
        {
            this.screenButton.interactable = false;
            CoroutineTaskManager.AddTask(WaitSec());
        }

        public virtual void Open(){ }
        public virtual void Skip(){ }

        public virtual void OnClickToExit() { }
        
        protected const int countFPS = 30;

        private Coroutine textIncreaseEffectCoroutine;

        private IEnumerator WaitSec()
        {
            yield return new WaitForSeconds(1.5f);
            this.screenButton.interactable = true;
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
