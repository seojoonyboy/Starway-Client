using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class BlackNormalFade : View
    {
        [SerializeField] private Image blackImage;

        public static BlackNormalFade instance;


        void Awake()
        {
            if (BlackNormalFade.instance == null)
            {
                BlackNormalFade.instance = this;
            }

            this.gameObject.SetActive(false);
        }

        public static void FadeOut(Action callback)
        {
            if (BlackNormalFade.instance != null)
                BlackNormalFade.instance.OnFadeOutNormal(callback);

        }

        public static void FadeIn(Action callback)
        {
            if (BlackNormalFade.instance != null)
                BlackNormalFade.instance.OnFadeInNormal(callback);
        }


        public void OnFadeOutNormal(Action callback = null)
        {
            this.gameObject.SetActive(true);

            DOTween.ToAlpha(
          () => blackImage.color,
          alpha => blackImage.color = alpha,
          1f, // :: Target Value
          1f) // :: Duration
          .SetEase(Ease.InQuart) // :: Set Animation Play Type
          .onComplete = () =>  // :: On Complete
          {
              callback(); // :: Call Back when this Action isn't null
          };
        }


        public void OnFadeInNormal(Action callback = null)
        {
            if (this.gameObject.activeInHierarchy)
            {
                DOTween.ToAlpha(
              () => blackImage.color,
              alpha => blackImage.color = alpha,
              0f, // :: Target Value
              0.5f) // :: Duration
              .SetEase(Ease.InQuart) // :: Set Animation Play Type
              .onComplete = () =>  // :: On Complete
              {
                  callback(); // :: Call Back when this Action isn't null
              this.blackImage.gameObject.SetActive(false);
              };
            }
            else
            {
                callback?.Invoke();
            }
        }
    }
}
