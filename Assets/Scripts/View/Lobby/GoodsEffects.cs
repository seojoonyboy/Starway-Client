using System;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using com.snowballs.SWHJ.type;
using Assets.Scripts.Particle;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.presenter;

using Random = UnityEngine.Random;
using Sequence = DG.Tweening.Sequence;

public class GoodsEffects : MonoBehaviour
{
    public static GoodsEffects instance;
    
    [SerializeField] private GameObject[] goldPrefab;
    [SerializeField] private GameObject[] heartPrefab;
    [SerializeField] private GameObject[] diamondPrefab;
    [SerializeField] private GameObject[] passEffectPrefab;
    [SerializeField] private GameObject[] cloverEffectPrefab;

    private Queue<GameObject> goldsQueue = new ();
    private Queue<GameObject> heartQueue = new ();
    private Queue<GameObject> diamondQueue = new ();
    private Queue<GameObject> cloverEffectQueue = new ();
    private Queue<GameObject> passEffectQueue = new ();
    
    private void Awake()
    {
        if(GoodsEffects.instance != null) return;
        
        GoodsEffects.instance = this;
        this.PrepareAll();
    }
    private void PrepareAll()
    {
        this.PrepareGold();
        this.PrepareHeart();
        this.PrepareDiamond();
        this.PrepareClover();
        this.PreparePassKey();
    }
    private void PrepareGold()
    {
        foreach (var goldObj in this.goldPrefab)
        {
            goldObj.transform.localPosition = Vector3.zero;
            goldObj.SetActive(false);
            this.goldsQueue.Enqueue(goldObj);            
        }
    }
    private void PrepareHeart()
    {
        foreach (var heartObj in this.heartPrefab)
        {
            heartObj.transform.localPosition = Vector3.zero;
            heartObj.SetActive(false);
            this.heartQueue.Enqueue(heartObj);            
        }
    }
    private void PrepareDiamond()
    {
        foreach (var diamondObj in this.diamondPrefab)
        {
            diamondObj.transform.localPosition = Vector3.zero;
            diamondObj.SetActive(false);
            this.diamondQueue.Enqueue(diamondObj);            
        }
    }
    //패스 획득시 Tail 이펙트 초기화
    private void PreparePassKey()
    {
        foreach (var passEffectObj in this.passEffectPrefab)
        {
            passEffectObj.transform.localPosition = Vector3.zero;
            passEffectObj.SetActive(false);
            this.passEffectQueue.Enqueue(passEffectObj);
        }
    }
    //클로버 획득시 Tail 이펙트 초기화
    private void PrepareClover()
    {
        foreach (var cloverEffectObj in this.cloverEffectPrefab)
        {
            cloverEffectObj.transform.localPosition = Vector3.zero;
            cloverEffectObj.SetActive(false);
            this.cloverEffectQueue.Enqueue(cloverEffectObj);
        }
    }
    
    /// <param name="amount"></param>
    /// <param name="goods"></param>
    /// <param name="duration"></param>
    /// <param name="start">시작점 world position 위치</param>
    /// <param name="end">도착점 world position 위치</param>
    /// <param name="onFinished"></param>
    public void GoodsAnimate(int amount, TailEffectType goods,float duration, Vector3 start , Vector3 end , Action onFinished = null)
    {
        duration /= 2;
        if (duration < 1) duration = 1;
        
        for (var i = 0; i < amount; i++)
        {
            GameObject hitEffectObj;
            Queue<GameObject> queue;
            switch (goods)
            {
                case TailEffectType.Gold:
                    queue = this.goldsQueue;
                    hitEffectObj = GameScene.Instance._goldHitEffect;
                    break;
                case TailEffectType.Heart:
                    queue = this.heartQueue;
                    hitEffectObj = GameScene.Instance._heartHitEffect;
                    break;
                case TailEffectType.FreeDiamond:
                    queue = this.diamondQueue;
                    hitEffectObj = GameScene.Instance._diaHitEffect;
                    break;
                case TailEffectType.Clover:
                    queue = this.cloverEffectQueue;
                    hitEffectObj = null;
                    break;
                case TailEffectType.PassKey:
                    queue = this.passEffectQueue;
                    hitEffectObj = null;
                    break;
                default:
                    queue = this.goldsQueue;
                    hitEffectObj = GameScene.Instance._goldHitEffect;
                    break;
            }

            if (queue.Count > 0)
            {
                Sequence sequence = DOTween.Sequence();
                GameObject targetObj = queue.Dequeue();
                
                Transform prevParent = targetObj.transform.parent;
                
                targetObj.transform.SetParent(GoodsEffects.instance.transform);
                targetObj.SetActive(true);
                targetObj.transform.localScale = new Vector3(0.6f, 0.6f);

                GameObject obj = new ();
                GameObject dummyRectStart = Instantiate(obj, GoodsEffects.instance.transform);
                dummyRectStart.AddComponent<RectTransform>();
                dummyRectStart.name = "start";
                GameObject dummyRectEnd = Instantiate(obj, GoodsEffects.instance.transform);
                dummyRectEnd.AddComponent<RectTransform>();
                dummyRectEnd.name = "end";
                GameObject middleRect = Instantiate(obj, GoodsEffects.instance.transform);
                middleRect.AddComponent<RectTransform>();
                middleRect.name = "middle";
                Destroy(obj);

                dummyRectStart.transform.position = start;
                dummyRectEnd.transform.position = end;

                var localPosStart = dummyRectStart.transform.localPosition;
                var localPosEnd = dummyRectEnd.transform.localPosition;

                var offsetXStrength = goods == TailEffectType.Gold ? 100.0f : 500.0f;
                var offsetYStrength = 100.0f;
                var offsetX = Random.Range(-offsetXStrength, offsetXStrength);
                var offsetY = Random.Range(-offsetYStrength, offsetYStrength);
                
                Vector3 lerpResult = localPosStart.y >= localPosEnd.y ? 
                    Vector3.Lerp(localPosStart, localPosEnd, 0.7f) : 
                    Vector3.Lerp(localPosEnd, localPosStart, 0.3f);

                Vector3 rowResult = new Vector3(lerpResult.x + offsetX, lerpResult.y + offsetY, 0);
                Vector3 standardResolution = new Vector3(1080, 1920); 
                if (rowResult.x > 0)
                {
                    if (rowResult.x > standardResolution.x / 2.0f - 100.0f)
                    {
                        rowResult.x = standardResolution.x / 2.0f - 100.0f;
                    }
                }
                else
                {
                    if (rowResult.x < -1 * (standardResolution.x / 2.0f) + 100.0f)
                    {
                        rowResult.x = -1 * (standardResolution.x / 2.0f) + 100.0f;
                    }
                }
                
                middleRect.transform.localPosition = rowResult;
                
                //시작 지점으로 위치
                targetObj.transform.position = Vector3.zero;
                var localPosition = dummyRectStart.transform.localPosition;
                targetObj.transform.localPosition = new Vector3(
                    localPosition.x + Random.Range(-15.0f, 15.0f), 
                    localPosition.y + Random.Range(-15.0f, 15.0f)
                );
                
                targetObj.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 100);
                
                DOTween.Init(false, false, LogBehaviour.ErrorsOnly);

                // 다이아,하트 위치 조절
                const float diaGap = 23.0f;
                const float hitEffectSize = 0.8f;
                
                var arrivalPos = dummyRectEnd.transform.localPosition;
                
                arrivalPos.x = goods == TailEffectType.FreeDiamond ? arrivalPos.x - diaGap : arrivalPos.x;
                arrivalPos.x = goods == TailEffectType.Heart ? arrivalPos.x - diaGap : arrivalPos.x;
                
                // hitEffect 크기조절
                if (hitEffectObj != null)
                {
                    hitEffectObj.transform.localScale = new Vector3(hitEffectSize, hitEffectSize);
                }
                
                sequence
                    .Append(targetObj.transform.DOLocalMoveX(middleRect.transform.localPosition.x, duration).SetEase(Ease.OutQuad))
                    .Join(targetObj.transform.DOLocalMoveY(middleRect.transform.localPosition.y, duration).SetEase(Ease.InQuad))
                    .Append(targetObj.transform.DOLocalMoveX(arrivalPos.x, 0.5f).SetEase(Ease.InQuad))
                    .Join(targetObj.transform.DOLocalMoveY(arrivalPos.y, 0.5f).SetEase(Ease.OutQuad))
                    .SetDelay(0.1f * i)
                    .OnComplete(() =>
                    {
                        Destroy(dummyRectStart);
                        Destroy(dummyRectEnd);
                        Destroy(middleRect);
                        if (hitEffectObj != null)
                        {
                            GoodsMove.ShowHitEffect(hitEffectObj, targetObj.transform.position);
                        }
                        targetObj.transform.SetParent(prevParent);
                        targetObj.transform.localPosition = Vector3.zero;
                        targetObj.transform.position = Vector3.zero;
                        targetObj.transform.localScale = new Vector3(1.0f, 1.0f);
                        
                        targetObj.SetActive(false);
                        
                        if (goods == TailEffectType.Gold)
                        {
                            GoodsView.Instance._goldCount.text = $"{GameStorage.PlayerStorage.Gold:#,0}";
                            GameStorage.PlayerStorage.changeGoldCount = (int)GameStorage.PlayerStorage.Gold;
                        }
                        
                        queue?.Enqueue(targetObj);
                        onFinished?.Invoke();
                    });
            }
        }
    }
}
