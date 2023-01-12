using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NoBlockToSwapEffectView : MonoBehaviour
{
    [SerializeField] private Sprite[] mainImages;
    [SerializeField] private Image targetImage;
    [SerializeField] private Animator animator;
    [SerializeField] private AnimationEventController animEventController;
    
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
