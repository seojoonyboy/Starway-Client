using System;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Snowballs.Client.Type;
using Assets.Scripts.Particle;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Scene;
using GameObject = UnityEngine.GameObject;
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
    [SerializeField] private GameObject[] rhythmTicketEffectPrefab;
    [SerializeField] private GameObject[] starEffectPrefab;

    private Queue<GameObject> goldsQueue = new ();
    private Queue<GameObject> heartQueue = new ();
    private Queue<GameObject> diamondQueue = new ();
    private Queue<GameObject> cloverEffectQueue = new ();
    private Queue<GameObject> passEffectQueue = new ();
    private Queue<GameObject> rhythmTicketEffectQueue = new ();
    private Queue<GameObject> starEffectQueue = new ();

    private void Awake()
    {
        if(GoodsEffects.instance != null) return;
        
        GoodsEffects.instance = this;
        this.PrepareAll();
    }
    private void PrepareAll()
    {
        List<Tuple<GameObject[],Queue<GameObject>>> goodsList = new ()
        {
            new (goldPrefab,goldsQueue),
            new (heartPrefab,heartQueue),
            new (diamondPrefab,diamondQueue),
            new (cloverEffectPrefab,cloverEffectQueue),
            new(passEffectPrefab,passEffectQueue),
            new(rhythmTicketEffectPrefab,rhythmTicketEffectQueue),
            new(starEffectPrefab, starEffectQueue)
        };

        foreach (var goods in goodsList)
        {
            foreach (var goodsObj in goods.Item1)
            {
                goodsObj.transform.localPosition = Vector3.zero;
                goodsObj.SetActive(false);
                goods.Item2.Enqueue(goodsObj);
            }
        }
    }
    
    /// <param name="amount"></param>
    /// <param name="goods"></param>
    /// <param name="duration"></param>
    /// <param name="start">시작점 world position 위치</param>
    /// <param name="end">도착점 world position 위치</param>
    /// <param name="onFinished"></param>
    public void GoodsAnimate(
        int amount, 
        TailEffectType goods,
        float duration, 
        Transform start, 
        Transform end, 
        Action onFinished = null)
    {
        canEffect = true;
        
        duration /= 2;
        if (duration < 1) duration = 1;
        
        for (var i = 0; i < amount; i++)
        {
            //순서 중요함
            List<Tuple<GameObject,Queue<GameObject>>> goodsList = new ()
            {
                new (GameScene.Instance._goldHitEffect, goldsQueue),
                new (GameScene.Instance._heartHitEffect, heartQueue),
                new (GameScene.Instance._diaHitEffect, diamondQueue),
                new (null, cloverEffectQueue),
                new(null, passEffectQueue),
                new(null, rhythmTicketEffectQueue),
                new (GameScene.Instance._starTailEffect, starEffectQueue)
            };
            
            // boxing..
            var goodsNum = (int)goods-1;
            var (hitEffectObj, queue) = goodsList[goodsNum];

            if (queue.Count > 0)
            {
                Sequence sequence = DOTween.Sequence();
                GameObject targetObj = queue.Dequeue();
                
                Transform prevParent = targetObj.transform.parent;
                
                targetObj.transform.SetParent(GoodsEffects.instance.transform);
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

                bool isStartTfInGameScene = start.root.GetComponent<GameScene>() != null;
                Camera startTfCamera = isStartTfInGameScene ? 
                    GameScene.Instance.sceneCam : 
                    GameObject.Find("Main Camera").GetComponent<Camera>();
                
                Vector3 startWorldPosition = start.position;
                Vector3 screenStartPosition = RectTransformUtility.WorldToScreenPoint(
                    startTfCamera, 
                    startWorldPosition
                );
                
                Vector3 targetStartPos = Vector3.zero;
                RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    dummyRectStart.GetComponent<RectTransform>(), 
                    screenStartPosition,
                    GameScene.Instance.sceneCam, 
                    out targetStartPos
                );
                dummyRectStart.transform.position = targetStartPos;
                
                bool isEndTfInGameScene = end.root.GetComponent<GameScene>() != null;
                Camera endTfCamera = isEndTfInGameScene ? 
                    GameScene.Instance.sceneCam : 
                    GameObject.Find("Main Camera").GetComponent<Camera>();
                
                Vector3 toWorldPosition = end.position;
                Vector3 screenToPosition = RectTransformUtility.WorldToScreenPoint(
                    endTfCamera, 
                    toWorldPosition
                );
                
                Vector3 targetToPos = Vector3.zero;
                RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    dummyRectEnd.GetComponent<RectTransform>(), 
                    screenToPosition,
                    GameScene.Instance.sceneCam, 
                    out targetToPos
                );
                dummyRectEnd.transform.position = targetToPos;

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
                targetObj.transform.position = dummyRectStart.transform.position;
                var localPosition = dummyRectStart.transform.localPosition;
                targetObj.transform.localPosition = new Vector3(
                    localPosition.x + Random.Range(-15.0f, 15.0f), 
                    localPosition.y + Random.Range(-15.0f, 15.0f)
                );
                
                targetObj.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 100);
                
                DOTween.Init(false, false, LogBehaviour.ErrorsOnly);

                // 다이아,하트 위치 조절
                const float diaGap = 0.0f;
                const float hitEffectSize = 100f;
                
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
                    .OnUpdate(() =>
                    {
                        if (!targetObj.activeSelf) { targetObj.SetActive(true); }
                        if (!canEffect)
                        {
                            sequence.Complete();
                        }
                    })
                    .OnComplete(() =>
                    {
                        Destroy(dummyRectStart);
                        Destroy(dummyRectEnd);
                        Destroy(middleRect);
                        if (hitEffectObj != null)
                        {
                            StartCoroutine(GoodsMove.ShowHitEffect(
                                hitEffectObj, new Vector3(
                                    targetObj.transform.position.x, 
                                    targetObj.transform.position.y, 
                                    0
                                ),
                                () =>
                                {
                                    onFinished?.Invoke();
                                }
                            ));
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
                        DOTween.Kill(sequence.id);

                        if (hitEffectObj == null) { onFinished?.Invoke(); }
                    });
            }
        }
    }

    private bool canEffect = true;
    public void StopGoodsEffect()
    {
        canEffect = false;
    }
}
