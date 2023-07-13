using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AirplaneBlockEffect : MonoBehaviour
{
    //[SerializeField] private Animation createAnimation;
    [SerializeField] private GameObject explosionObj;

    [SerializeField] private Canvas secondObj;
    [SerializeField] private Canvas thirdObj;
    //[SerializeField] private GameObject createObj;
    //[SerializeField] private Image mainImage;

    //public Image MainImage => this.mainImage;
    
    public void OffAll()
    {
        //createAnimation.Stop();
        //createAnimation.enabled = false;
        this.explosionObj.SetActive(false);
        //this.createObj.SetActive(false);
    }
    
    public void OnCreate(Action cb)
    {
        //createAnimation.Stop();
        SetCanvas();
        
        //this.createObj.SetActive(true);
        StartCoroutine(this._create(() =>
        {
            cb?.Invoke();
        }));
    }

    public void SetCanvas()
    {
        //secondObj.sortingLayerName = "ParticleEffect";
        //thirdObj.sortingLayerName = "ParticleEffect";
    }

    public void OnExplosion(Action cb)
    {
        //mainImage.enabled = false;
        
        //this.createObj.SetActive(false);
        this.explosionObj.SetActive(true);
        SetCanvas();

        StartCoroutine(this._explode(() =>
        {
            cb?.Invoke();
        }));
    }

    IEnumerator _create(Action animFinished)
    {
        yield return new WaitForSeconds(0.5f);
        //yield return new WaitUntil(() => createAnimation.isPlaying);
        animFinished?.Invoke();
    }

    IEnumerator _explode(Action animFinished)
    {
        yield return new WaitForSeconds(0.5f);
        animFinished?.Invoke();
    }
}
