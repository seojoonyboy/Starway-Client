using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AirplaneBlockEffect : MonoBehaviour
{
    //[SerializeField] private Animation createAnimation;
    [SerializeField] private GameObject explosionObj;

    [SerializeField] private List<GameObject> idleImage;
    
    //[SerializeField] private GameObject createObj;
    [SerializeField] private GameObject mainImage;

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
        idleImage[3].SetActive(false);

        //this.createObj.SetActive(true);
        StartCoroutine(this._create(() =>
        {
            cb?.Invoke();
        }));
    }

    public void ChangeImage()
    {
        for(int i=0; i<3; i++)
            idleImage[i].SetActive(false);
        
        idleImage[3].SetActive(true);
    }

    public void OnExplosion(Action cb)
    {
        //mainImage.enabled = false;
        
        //this.createObj.SetActive(false);
        mainImage.SetActive(false);
        this.explosionObj.SetActive(true);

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
        yield return new WaitForSeconds(0.4f);
        animFinished?.Invoke();
    }
}
