using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.view;
using UnityEngine;
using UnityEngine.UI;

using DG.Tweening;

public class MaskController : MonoBehaviour
{
    [SerializeField] private Image maskImage;
    [SerializeField] private GameObject portrait;
    
    [HideInInspector] private Material material;

    private void Awake()
    {
        this.material = maskImage.material;
    }
    
    public void OnFadeIn(bool isAutoDeactive, Action callback = null)
    {
        StartCoroutine(_fadeIn(3.0f, isAutoDeactive, () =>
        {
            callback?.Invoke();
        }));
    }

    public void TestFadeIn()
    {
        OnFadeIn(true, () => { });
    }

    private IEnumerator _fadeIn(float duration, bool isAutoDeactive, Action callback)
    {
        this.maskImage.gameObject.SetActive(true);

        Texture2D rndTexture = LoadingIndicator.instance.GetRandomPortraitTexture();

        if (rndTexture != null)
        {
            Sprite sprite = Sprite.Create(rndTexture, new Rect( 0, 0, rndTexture.width, rndTexture.height), new Vector2(0.5f, 0.5f), 100f);
            this.portrait.GetComponent<Image>().sprite = sprite;
        }

        this.portrait.SetActive(true);
        
        bool isFinishedTextureScaling1 = false;
        bool isFinishedTextureScaling2 = false;
        
        float offsetAmount = 0.1f;
        float val = 0;
        DOTween.To(
            () => val, 
            x => val = x , 
            70,
            duration / 3
        ).OnUpdate(() =>
        {
            this.material.SetTextureScale("_MaskTex", new Vector2(1 + val * offsetAmount, 1 + val * offsetAmount));
            this.material.SetTextureOffset("_MaskTex", new Vector2(-0.5f * offsetAmount * val, -0.5f * offsetAmount * val));
        }).OnComplete(() =>
        {
            isFinishedTextureScaling1 = true;
        }).SetEase(Ease.OutCubic);

        yield return new WaitUntil(() => isFinishedTextureScaling1);
        this.portrait.transform
            .DOPunchScale(new Vector3(0.2f, 0.2f, 0.2f), 0.2f, 1, 0.1f)
            .SetEase(Ease.InBack);
        
        yield return new WaitForSeconds(1.0f);
        this.portrait.transform.SetSiblingIndex(0);
        
        DOTween.To(
            () => val,
            x => val = x,
            800,
            duration / 3
        ).SetEase(Ease.InCubic).OnComplete(() =>
        {
            this.material.SetTextureScale("_MaskTex", new Vector2(0, 0));
            isFinishedTextureScaling2 = true;
        }).OnUpdate(() =>
        {
            this.material.SetTextureScale("_MaskTex", new Vector2(1 + val * offsetAmount, 1 + val * offsetAmount));
            this.material.SetTextureOffset("_MaskTex", new Vector2(-0.5f * offsetAmount * val, -0.5f * offsetAmount * val));
        });
        
        yield return new WaitUntil(() => isFinishedTextureScaling2);
        yield return new WaitForSeconds(0.5f);

        if (isAutoDeactive)
        {
            this.OffMask();
        }
        callback();
    }

    public void OffMask()
    {
        this.portrait.transform.SetSiblingIndex(1);
        
        this.material.SetTextureScale("_MaskTex", Vector2.one);
        this.material.SetTextureOffset("_MaskTex", Vector2.zero);
        
        this.maskImage.gameObject.SetActive(false);
        this.portrait.SetActive(false);
    }

    public void OnFadeOut()
    {
        
    }
}
