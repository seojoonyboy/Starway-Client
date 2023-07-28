using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class IngameMissionBlockEffectController : MonoBehaviour
{
    [SerializeField] private GameObject tailObj;
    [SerializeField] private GameObject hitObj;
    [SerializeField] private SpriteRenderer mainImage;
    
    private Action onComplete;
    public class Params
    {
        public Sprite mainImage;
        
        public Transform parent;
        
        public Vector3 from;
        public Vector3 to;
        
        public bool isLeftSide = true;      //중앙 기준으로 타일 좌표 왼쪽인지

        public float backStepDuration = 0.3f;
        public float backStepStrength = 1.0f;

        public float moveDuration = 0.8f;

        public Action onComplete;
    }

    private Coroutine mainCoroutine = null;
    /// <summary>
    /// entry point
    /// </summary>
    public void BeginEffect(Params p)
    {
        this.mainImage.sprite = p.mainImage;
        this.onComplete = p.onComplete;
        this.transform.position = p.from;
        this.mainCoroutine = StartCoroutine(DoEffect(p));
    }

    IEnumerator DoEffect(Params p)
    {
        this.tailObj.SetActive(true);
        yield return this.BackStepTask(p.backStepDuration, p.isLeftSide);
        yield return this.MoveTask(p.moveDuration, p.to);
        yield return this.HitTask();
        
        this.onComplete?.Invoke();
        Destroy(gameObject);
    }

    IEnumerator BackStepTask(float duration, bool isLeftSide)
    {
        bool isTweenFinished = false;
        Vector2 moveTo;
        if (isLeftSide)
        {
            //좌측 하단으로 이동
            moveTo = new Vector2(
                this.transform.position.x - 50f, 
                this.transform.position.y - 100f
            );
        }
        else
        {
            //우측 하단으로 이동
            moveTo = new Vector2(
                this.transform.position.x + 50f, 
                this.transform.position.y + 100f
            );
        }
        transform
            .DOMove(moveTo, duration)
            .SetEase(Ease.OutQuart)
            .OnComplete(() =>
            {
                isTweenFinished = true;
            });
        yield return new WaitForSeconds(duration);
        yield return new WaitUntil(() => isTweenFinished);
    }

    IEnumerator MoveTask(float duration, Vector2 to)
    {
        CommonProcessController.MuteEffectSound("Ingame", 19);
        
        bool isTweenFinished = false;
        transform
            .DOMove(to, duration)
            .SetEase(Ease.OutQuint)
            .OnComplete(() =>
            {
                isTweenFinished = true;
            });
        
        yield return new WaitForSeconds(duration);
        yield return new WaitUntil(() => isTweenFinished);
    }

    IEnumerator HitTask(float duration = 0.1f)
    {
        this.hitObj.SetActive(true);
        yield return new WaitForSeconds(duration);
    }

    private void OnDestroy()
    {
        if (this.mainCoroutine != null)
            StopCoroutine(this.mainCoroutine);
    }
}
