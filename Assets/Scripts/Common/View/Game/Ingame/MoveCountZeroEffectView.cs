using System;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Sheets.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoveCountZeroEffectView : MonoBehaviour
{
    [SerializeField] private Sprite[] mainImages;
    [SerializeField] private Image targetImage;
    [SerializeField] private Animator animator;
    [SerializeField] private AnimationEventController animEventController;

    [SerializeField] private TextMeshProUGUI headerText;
    
    private bool animFinished = false;
    private void OnAnimEndEvent()
    {
        this.animFinished = true;
    }

    public class Params
    {
        public int ImageIndex;
    }

    public void Play(Params p, Action callback)
    {
        this.animFinished = false;
        this.gameObject.SetActive(true);
        this.animEventController.AddEndEventCallback(this.OnAnimEndEvent);
        this.targetImage.sprite = this.mainImages[p.ImageIndex];

        this.headerText.text = LocaleController.GetSystemLocale(20001);

        StartCoroutine(_Play(() =>
        {
            callback?.Invoke();
        }));
    }

    IEnumerator _Play(Action callback)
    {
        animator.Play("Move");
        
        yield return new WaitUntil(() => this.animFinished);
        callback?.Invoke();
        this.gameObject.SetActive(false);
    }
}
