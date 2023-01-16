using System;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using com.snowballs.SWHJ.type;
using Assets.Scripts.Particle;
using com.snowballs.SWHJ.presenter;

using Random = UnityEngine.Random;
using Sequence = DG.Tweening.Sequence;

public class GoodsEffects : MonoBehaviour
{
    [SerializeField] GameObject[] goldPrefab;

    [SerializeField] private GameObject[] heartPrefab;
    
    [SerializeField] private GameObject[] diamondPrefab;
    [SerializeField] private GameObject[] passEffectPrefab;
    [SerializeField] private GameObject[] cloverEffectPrefab;

    private Queue<GameObject> goldsQueue = new Queue<GameObject>();
    private Queue<GameObject> heartQueue = new Queue<GameObject>();
    private Queue<GameObject> diamondQueue = new Queue<GameObject>();
    private Queue<GameObject> cloverEffectQueue = new Queue<GameObject>();
    private Queue<GameObject> passEffectQueue = new Queue<GameObject>();

    [Space]
    [Header("Animation settings")]
    [SerializeField][Range(0.1f, 5f)] float MinAnimDuration;
    [SerializeField][Range(0.1f, 5f)] float MaxAnimDuration;
    
    public static GoodsEffects Instance = null;

    // 재화 획득 카운트 변수
    [SerializeField] private int goldsCount;
    [SerializeField] private int heartCount;
    [SerializeField] private int diaCount;
    [SerializeField] private int passEffectCount;
    [SerializeField] private int cloverEffectCount;

    // 복사될 오브젝트를 담아주는 변수
    GameObject copyGoldPoint;
    GameObject copyHeartPoint;
    GameObject copyDiaPoint;

    public Vector3 plus;
    public float hspeed;

    // 복사할 오브젝트를 한개만 관리할수있도록 해주는 변수
    static bool goldLive = false;
    static bool heartLive = false;
    static bool diaLive = false;

    public static bool tailCheck = false;
    // Start is called before the first frame update

    private void Awake()
    {
        if(GoodsEffects.Instance != null) return;
        
        GoodsEffects.Instance = this;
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
        goldsCount = 1;
        GameObject gold;
        for (int i = 0; i < goldPrefab.Length; i++)
        {
            gold = goldPrefab[i];
            gold.transform.localPosition = Vector3.zero;
            gold.SetActive(false);
            goldsQueue.Enqueue(gold);         
        }
    }

    private void PrepareHeart()
    {
        this.heartCount = 1;
        GameObject heart;
        for (int i = 0; i < heartPrefab.Length; i++)
        { 
            heart = heartPrefab[i];
            heart.transform.localPosition = Vector3.zero;
            heart.SetActive(false);
            heartQueue.Enqueue(heart);           
        }
    }

    private void PrepareDiamond()
    {
        this.diaCount = 1;
        GameObject diamond;
        for (int i = 0; i < diamondPrefab.Length; i++)
        { 
            diamond = diamondPrefab[i];
            diamond.transform.localPosition = Vector3.zero;
            diamond.SetActive(false);
            diamondQueue.Enqueue(diamond);            
        }
    }

    //패스 획득시 Tail 이펙트 초기화
    private void PreparePassKey()
    {
        this.passEffectCount = 1;
        GameObject passEffectObj;
        for (int i = 0; i < this.passEffectPrefab.Length; i++)
        { 
            passEffectObj = this.passEffectPrefab[i];
            passEffectObj.transform.localPosition = Vector3.zero;
            passEffectObj.SetActive(false);
            this.passEffectQueue.Enqueue(passEffectObj);            
        }
    }

    //클로버 획득시 Tail 이펙트 초기화
    private void PrepareClover()
    {
        this.cloverEffectCount = 1;
        GameObject cloverEffectObj;
        for (int i = 0; i < this.cloverEffectPrefab.Length; i++)
        { 
            cloverEffectObj = this.cloverEffectPrefab[i];
            cloverEffectObj.transform.localPosition = Vector3.zero;
            cloverEffectObj.SetActive(false);
            this.cloverEffectQueue.Enqueue(cloverEffectObj);            
        }
    }

    public void GoodsAnimate(
        int amount, CurveDirection curveDirection, CurveDegree curveDegree, float duration,
        Vector3 start, Vector3 end, Action onFinished = null)
    {
        this.GoodsAnimate(amount, TailEffectType.None, curveDirection, curveDegree, duration, start, end, onFinished);
    }
    
    /// <param name="amount"></param>
    /// <param name="goods"></param>
    /// <param name="curveDirection"></param>
    /// <param name="curveDegree"></param>
    /// <param name="duration"></param>
    /// <param name="start">시작점 world position 위치</param>
    /// <param name="end">도착점 world position 위치</param>
    /// <param name="onFinished"></param>
    public void GoodsAnimate(int amount, TailEffectType goods, CurveDirection curveDirection,CurveDegree curveDegree, float duration, Vector3 start , Vector3 end , Action onFinished = null)
    {
        duration /= 2;
        if (duration < 1) duration = 1;
        
        for (int i = 0; i < amount; i++)
        {
            var queue = this.goldsQueue;
            switch (goods)
            {
                case TailEffectType.Gold:
                    queue = this.goldsQueue;
                    break;
                case TailEffectType.Heart:
                    queue = this.heartQueue;
                    break;
                case TailEffectType.FreeDiamond:
                    queue = this.diamondQueue;
                    break;
                
                case TailEffectType.Clover:
                    queue = this.cloverEffectQueue;
                    break;
                case TailEffectType.PassKey:
                    queue = this.passEffectQueue;
                    break;
            }
            
            if (queue.Count > 0)
            {
                Sequence sequence = DOTween.Sequence();
                GameObject targetObj = queue.Dequeue();
                
                Transform prevParent = targetObj.transform.parent;
                
                targetObj.transform.SetParent(GoodsEffects.Instance.transform);
                targetObj.SetActive(true);
                targetObj.transform.localScale = new Vector3(0.6f, 0.6f);

                GameObject obj = new GameObject();
                GameObject dummyRectStart = Instantiate(obj, GoodsEffects.Instance.transform);
                dummyRectStart.AddComponent<RectTransform>();
                dummyRectStart.name = "start";
                GameObject dummyRectEnd = Instantiate(obj, GoodsEffects.Instance.transform);
                dummyRectEnd.AddComponent<RectTransform>();
                dummyRectEnd.name = "end";
                GameObject middleRect = Instantiate(obj, GoodsEffects.Instance.transform);
                middleRect.AddComponent<RectTransform>();
                middleRect.name = "middle";
                Destroy(obj);

                dummyRectStart.transform.position = start;
                dummyRectEnd.transform.position = end;

                var localPosStart = dummyRectStart.transform.localPosition;
                var localPosEnd = dummyRectEnd.transform.localPosition;

                float offsetXStrength = goods == TailEffectType.Gold ? 100.0f : 500.0f;
                float offsetYStrength = 100.0f;
                float offsetX = Random.Range(-offsetXStrength, offsetXStrength);
                float offsetY = Random.Range(-offsetYStrength, offsetYStrength);
                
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
                // SBDebug.Log("SJW " + targetObj.name + ", start pos : " + dummyRectStart.transform.localPosition);
                
                //시작 지점으로 위치
                targetObj.transform.position = Vector3.zero;
                var localPosition = dummyRectStart.transform.localPosition;
                targetObj.transform.localPosition = new Vector3(
                    localPosition.x + Random.Range(-15.0f, 15.0f), 
                    localPosition.y + Random.Range(-15.0f, 15.0f)
                );
                
                targetObj.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 100);
                
                DOTween.Init(false, false, LogBehaviour.ErrorsOnly);
                
                sequence
                    .Append(targetObj.transform.DOLocalMoveX(middleRect.transform.localPosition.x, duration).SetEase(Ease.OutQuad))
                    .Join(targetObj.transform.DOLocalMoveY(middleRect.transform.localPosition.y, duration).SetEase(Ease.InQuad))
                    //.Join(targetObj.transform.DOLocalRotate(new Vector3(0, 1440, 0), duration, RotateMode.FastBeyond360).SetEase(Ease.Linear))
                    .Append(targetObj.transform.DOLocalMoveX(dummyRectEnd.transform.localPosition.x, 0.5f).SetEase(Ease.InQuad))
                    .Join(targetObj.transform.DOLocalMoveY(dummyRectEnd.transform.localPosition.y, 0.5f).SetEase(Ease.OutQuad))
                    //.Join(targetObj.transform.DOLocalRotate(new Vector3(0, 1440, 0), duration, RotateMode.FastBeyond360).SetEase(Ease.Linear))
                    .SetDelay(0.1f * i)
                    .OnComplete(() =>
                    {
                        Destroy(dummyRectStart);
                        Destroy(dummyRectEnd);
                        Destroy(middleRect);
                        
                        //GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._goldHitEffect, targetObj.transform.position);
                        targetObj.transform.SetParent(prevParent);
                        targetObj.transform.localPosition = Vector3.zero;
                        targetObj.transform.position = Vector3.zero;
                        targetObj.transform.localScale = new Vector3(1.0f, 1.0f);
                        
                        targetObj.SetActive(false);
                        
                        queue?.Enqueue(targetObj);
                        onFinished?.Invoke();
                    });
            }
        }
    }

    public void PassAnimate(int amount, TailEffectType goods, CurveDirection curveDirection, CurveDegree curveDegree, float speed, Vector3 start, Vector3 end, Action onFinished = null)
    {
        for (int i = 0; i < amount; i++)
        {
            var Queue = goldsQueue;
            switch (goods)
            {
                case TailEffectType.Gold:
                    Queue = goldsQueue;
                    break;
                case TailEffectType.Heart:
                    Queue = heartQueue;
                    break;
                case TailEffectType.FreeDiamond:
                    Queue = diamondQueue;
                    break;
                case TailEffectType.Clover:
                    break;
            }
            if (Queue.Count > 0)
            {
                var middlePointX = curveDirection == CurveDirection.Left ? -383.0f : 383.0f;
                var middlePointY = start.y < end.y ? end.y / 3 : start.y / 3;
                middlePointX = curveDegree == CurveDegree.Soft ? middlePointX / 2 : middlePointX;

                GameObject heart = Queue.Dequeue();
                heart.SetActive(true);

                heart.transform.localPosition = start;
                heart.transform.localScale = Vector3.one * 0.45f;
                heart.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 100);

                speed = Random.Range(0.5f, 1.0f);

                Sequence heartSequence = DOTween.Sequence();
                DOTween.Init(false, false, LogBehaviour.ErrorsOnly);

                GoodsMove.MoveTail(heart, heart.transform.position);

                heartSequence
                    .Prepend(heart.transform.DOLocalMoveX(middlePointX, speed).SetEase(Ease.OutQuad))
                    .Join(heart.transform.DOLocalMoveY(middlePointY, speed).SetEase(Ease.InQuad))
                    .Join(heart.transform.DOLocalRotate(new Vector3(0, 1440, 0), speed, RotateMode.FastBeyond360).SetEase(Ease.Linear))
                    .Append(heart.transform.DOLocalMoveX(end.x - 0.1f, speed).SetEase(Ease.InQuad))
                    .Join(heart.transform.DOLocalMoveY(end.y, speed).SetEase(Ease.OutQuad))
                    .Join(heart.transform.DOLocalRotate(new Vector3(0, 1440, 0), speed, RotateMode.FastBeyond360).SetEase(Ease.Linear))
                    .OnComplete(() =>
                    {
                        GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._goldHitEffect, heart.transform.position);
                        heart.SetActive(false);
                        heartSequence.Kill(heart);

                        onFinished?.Invoke();

                    });
            }
        }
    }
}
