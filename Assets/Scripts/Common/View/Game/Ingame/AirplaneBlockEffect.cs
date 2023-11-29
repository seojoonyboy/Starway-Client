using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AirplaneBlockEffect : MonoBehaviour
{
    // CreateEffect가 Prefab안에 적용 되면서 기존 오브젝트 변수 제거
    // Animation 불필요해지면서 제거
    
    [SerializeField] private Animation createAnimation;
    [SerializeField] private GameObject explosionObj;
    [SerializeField] private List<GameObject> idleImage;
    [SerializeField] private GameObject mainObj;
    [SerializeField] private GameObject blockEffect;
    
    [SerializeField] private GameObject createObj;
    [SerializeField] private Image mainImage;
    public Image MainImage => this.mainImage;
    
    public void OffAll()
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                this.explosionObj.SetActive(false);
                break;
            default:
                OffAllAteez();
                break;
        }
    }

    public void OffAllAteez()
    {
        createAnimation.Stop();
        createAnimation.enabled = false;
        this.explosionObj.SetActive(false);
        this.createObj.SetActive(false);
    }
    
    public void OnCreate(Action cb)
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                break;
            default:
                OnCreateAteez();
                break;
        }
        
        StartCoroutine(this._create(() =>
        {
            cb?.Invoke();
        }));
    }

    public void OnCreateAteez()
    {
        createAnimation.Stop();
        this.createObj.SetActive(true);
    }

    public void ChangeImage()
    {
        // 날아가는동안 이미지 변경을 위해
        for(int i=0; i<3; i++)
            idleImage[i].SetActive(false);
        
        blockEffect.transform.localScale = new Vector3(75.0f, 75.0f, 75.0f);
        idleImage[3].SetActive(true);
    }

    public void ResetImage()
    {
        for(int i=0; i<3; i++)
            idleImage[i].SetActive(true);

        blockEffect.transform.localScale = new Vector3(100.0f, 100.0f, 100.0f);
        idleImage[3].SetActive(false);
    }

    public void OnExplosion(Action cb)
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                mainObj.SetActive(false);
                break;
            default:
                OnExplosionAteez();
                break;
        }
        this.explosionObj.SetActive(true);
        StartCoroutine(this._explode(() =>
        {
            cb?.Invoke();
        }));
    }

    public void OnExplosionAteez()
    {
        mainImage.enabled = false;
        this.createObj.SetActive(false);
    }

    IEnumerator _create(Action animFinished)
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                yield return new WaitForSeconds(0.5f);
                break;
            default:
                yield return new WaitUntil(() => createAnimation.isPlaying);
                break;
        }
        
        animFinished?.Invoke();
    }

    IEnumerator _explode(Action animFinished)
    {
        CommonProcessController.MuteEffectSound("Ingame", 0);
        CommonProcessController.PlayEffectSound("Ingame", 11);
        
        float explodeTime;
        
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                explodeTime = 0.4f;
                break;
            default:
                explodeTime = 1.0f;
                break;
        }
        yield return new WaitForSeconds(explodeTime);
        
        animFinished?.Invoke();
    }
}
