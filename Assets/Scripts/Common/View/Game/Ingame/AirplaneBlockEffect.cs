using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AirplaneBlockEffect : MonoBehaviour
{
    // CreateEffect가 Prefab안에 적용 되면서 기존 오브젝트 변수 제거
    // Animation 불필요해지면서 제거
    
    [SerializeField] private GameObject explosionObj;
    [SerializeField] private List<GameObject> idleImage;
    [SerializeField] private GameObject mainImage;
    [SerializeField] private GameObject blockEffect;
    
    public void OffAll()
    {
        this.explosionObj.SetActive(false);
    }
    
    public void OnCreate(Action cb)
    {
        StartCoroutine(this._create(() =>
        {
            cb?.Invoke();
        }));
    }

    public void ChangeImage()
    {
        // 날아가는동안 이미지 변경을 위해
        for(int i=0; i<3; i++)
            idleImage[i].SetActive(false);
        
        blockEffect.transform.localScale = new Vector3(75.0f, 75.0f, 75.0f);
        idleImage[3].SetActive(true);
    }

    public void OnExplosion(Action cb)
    {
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
        animFinished?.Invoke();
    }

    IEnumerator _explode(Action animFinished)
    {
        yield return new WaitForSeconds(0.4f);
        animFinished?.Invoke();
    }
}
