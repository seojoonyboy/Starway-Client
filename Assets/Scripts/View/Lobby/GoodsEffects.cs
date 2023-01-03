using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using com.snowballs.SWHJ.type;
using Assets.Scripts.Particle;

using com.snowballs.SWHJ.client.view;

using com.snowballs.SWHJ.presenter;

using Random = UnityEngine.Random;

using TMPro;
using static EffectsTest;
using Unity.VisualScripting;
using Sequence = DG.Tweening.Sequence;
using com.snowballs.SWHJ.client.model;
using UnityEngine.UIElements;
using BestHTTP.Extensions;
using System.Net.PeerToPeer.Collaboration;
using System.Reflection;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Asn1.X509;
using Time = UnityEngine.Time;
using UnityEngine.Purchasing;

public class GoodsEffects : MonoBehaviour
{
    [SerializeField] GameObject[] goldPrefab;

    [SerializeField] GameObject[] heartPrefab;
    [SerializeField] private GameObject[] heartGetPrefab;
    
    [SerializeField] GameObject[] diamondPrefab;
    [SerializeField] private GameObject[] cloverEffectPrefab;

    [SerializeField] Vector3[] wayPoints;

    Queue<GameObject> goldsQueue = new Queue<GameObject>();
    Queue<GameObject> heartQueue = new Queue<GameObject>();
    Queue<GameObject> DiamondQueue = new Queue<GameObject>();

    [Space]
    [Header("Animation settings")]
    [SerializeField][Range(0.1f, 5f)] float MinAnimDuration;
    [SerializeField][Range(0.1f, 5f)] float MaxAnimDuration;
    
    public static GoodsEffects Instance = null;

    // 재화 획득 카운트 변수
    [SerializeField] private int goldsCount;
    [SerializeField] private int heartCount;
    [SerializeField] private int diaCount;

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
    }

    public void Prepare(PaymentItem goods, Vector3 start)
    {
        switch (goods)
        {
            case PaymentItem.Gold:
                PrepareGold(start);
                break;

            case PaymentItem.Heart:
                PrepareHeart(start);
                break;

            case PaymentItem.FreeDiamond:
                PrepareDiamond(start);
                break;
        }
    }

    public void PrepareGold(Vector3 start)
    {
        goldsCount = 1;
        GameObject gold;
        for (int i = 0; i < goldPrefab.Length; i++)
        {            
            gold = goldPrefab[i];
            gold.transform.localPosition = start;
            gold.SetActive(false);
            goldsQueue.Enqueue(gold);         
        }
    }

    public void PrepareHeart(Vector3 start)
    {
        heartCount = 1;
        GameObject heart;
        for (int i = 0; i < heartPrefab.Length; i++)
        {           
                heart = heartPrefab[i];
                heart.transform.localPosition = start;
                heart.SetActive(false);
                heartQueue.Enqueue(heart);           
        }
    }

    public void PrepareDiamond(Vector3 start)
    {
        diaCount = 1;
        GameObject diamond;
        for (int i = 0; i < diamondPrefab.Length; i++)
        {                        
                diamond = diamondPrefab[i];
                diamond.transform.localPosition = start;
                diamond.SetActive(false);
                DiamondQueue.Enqueue(diamond);            
        }
    }

    public void CopyGoods(PaymentItem item)
    {
        switch (item)
        {
            case PaymentItem.Gold:
                copyGoldPoint = Instantiate(GameScene.Instance._point, GoodsView.Instance._gold.transform);
                copyGoldPoint.transform.localPosition = Vector3.zero;
                // 위치 조절
                copyGoldPoint.transform.localPosition = new Vector3(copyGoldPoint.transform.localPosition.x - 28.0f, copyGoldPoint.transform.localPosition.y + 25.0f, 0);
                // 정적변수로 한개만 만들고 활성/비활성
                goldLive = true;
                break;
            case PaymentItem.Heart:
                copyHeartPoint = Instantiate(GameScene.Instance._point, GoodsView.Instance._heart.transform);
                copyHeartPoint.transform.localPosition = Vector3.zero;
                // 위치 조절
                copyHeartPoint.transform.localPosition = new Vector3(copyHeartPoint.transform.localPosition.x - 28.0f, copyHeartPoint.transform.localPosition.y + 25.0f, 0);
                // 정적변수로 한개만 만들고 활성/비활성
                diaLive = true;
                break;
            case PaymentItem.FreeDiamond:
                copyDiaPoint = Instantiate(GameScene.Instance._point, GoodsView.Instance._dia.transform);
                copyDiaPoint.transform.localPosition = Vector3.zero;
                // 위치 조절
                copyDiaPoint.transform.localPosition = new Vector3(copyDiaPoint.transform.localPosition.x - 28.0f, copyDiaPoint.transform.localPosition.y + 25.0f, 0);
                // 정적변수로 한개만 만들고 활성/비활성
                diaLive = true;
                break;
        }
    }

    public void ModelAnimate(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, Vector3 middle, Vector3 end, bool effect, Action onFinished = null)
    {
        for (int i = 0; i < amount; i++)
        {
            switch (goods)
            {
                case PaymentItem.Gold:
                    if (goldsQueue.Count > 0)
                    {                        
                        GameObject gold = goldsQueue.Dequeue();
                        gold.SetActive(true);

                        //gold.transform.localPosition = start + new Vector3(Random.Range(-250, 250), 0, 0);
                        //gold.transform.localScale = Vector3.one * 0.45f;
                        //gold.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 100);

                        //float duration = Random.Range(MinAnimDuration, MaxAnimDuration);
                        
                        //wayPoints = new Vector3[3];
                        //wayPoints.SetValue(gold.transform.localPosition, 0);
                        //wayPoints.SetValue(middle, 1);
                        //wayPoints.SetValue(end, 2);
                        //if (effect)
                        //{
                        //    GoodsMove.ShowTailEffect(PaymentItem.Gold, GameScene.Instance._goodsTailEffect, gold, wayPoints[2]);
                        //}

                        Sequence goldSequence = DOTween.Sequence();
                        
                        DOTween.Init(false, false, LogBehaviour.ErrorsOnly);

                        GoodsView.Instance._goldCount.DOCounter((int)GameStorage.PlayerStorage.changeGoldCount, (int)GameStorage.PlayerStorage.Gold, 2.0f).OnComplete(()=>                            
                        {
                                GameStorage.PlayerStorage.changeGoldCount = (int)GameStorage.PlayerStorage.Gold;
                        });

                        goldSequence
                            .Join(gold.transform.DOLocalRotate(new Vector3(0, 1440, 0), 0.86f, RotateMode.FastBeyond360).SetEase(Ease.Linear))
                            .Join(gold.transform.DOMoveX(end.x, 3).SetEase(Ease.OutQuad))
                            .Join(gold.transform.DOMoveX(end.y, 3).SetEase(Ease.InQuad))
                            .OnComplete(() =>
                            {

                                goldsCount++;
                                if (effect)
                                {
                                    GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._goldHitEffect, GoodsView.Instance.GoldIconPos.position + new Vector3(-0.1f, 0, 0));
                                }

                                gold.SetActive(false);

                                // 점수를 프리팹으로 제작해 
                                // 해당 Goods 위치에 한개만 복사해 제작후
                                // 활성화 여부로 관리
                                if (goldsCount == amount)
                                {
                                    if (!goldLive)
                                    {
                                        //CopyGoods(PaymentItem.Gold);
                                    }
                                    //MoveEffect.MoveYEffect(MoveEffect.MOVETYPE.Points, copyGoldPoint, 0);

                                    onFinished?.Invoke();
                                    goldsQueue.Enqueue(gold);                                    
                                    goldSequence.Kill(gold);                                    
                                }

                            });
                    }
                    break;

                case PaymentItem.Heart:
                    if (heartQueue.Count > 0)
                    {
                        GameObject heart = heartQueue.Dequeue();
                        heart.SetActive(true);

                        heart.transform.localPosition = start;
                        
                        heart.transform.localScale = Vector3.one * 0.58f;

                        heart.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(84, 95.15f);

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(heart.transform.localPosition, 0);
                        wayPoints.SetValue(middle, 1);
                        wayPoints.SetValue(end, 2);

                        if(effect)
                        {
                            GoodsMove.ShowTailEffect(PaymentItem.Heart, GameScene.Instance._heartTailEffect, heart, wayPoints[2]);
                        }                        

                        Sequence heartSequence = DOTween.Sequence();
                        DOTween.Init(false, false, LogBehaviour.ErrorsOnly);

                        heartSequence
                           //.Append(heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))                           
                           //.Join(heart.transform.DOLocalMove(middle, 1.2f).SetEase(Ease.OutQuad))
                           //.Join(heart.transform.DOLocalMove(end, 1.2f).SetDelay(1.2f).SetEase(Ease.InQuad))
                           .Join(heart.transform.DOLocalMoveX(middle.x, speed).SetEase(Ease.OutQuad))
                           .Join(heart.transform.DOLocalMoveY(middle.y, speed).SetEase(Ease.InQuad))
                           .Insert(speed, heart.transform.DOLocalMoveX(end.x, speed).SetEase(Ease.InSine))
                           .Join(heart.transform.DOLocalMoveY(end.y, speed).SetEase(Ease.OutSine))
                           .OnComplete(() =>
                           {
                               heartCount++;
                               if (effect)
                               {
                                   GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._heartHitEffect, GoodsView.Instance.HeartIconPos.position);
                               }
                               heart.SetActive(false);

                               // 임시 상수 지정
                               if (heartCount == amount)
                               {
                                   if (!heartLive)
                                   {
                                       //CopyGoods(PaymentItem.Heart);
                                   }
                                   //MoveEffect.MoveYEffect(MoveEffect.MOVETYPE.Points, copyHeartPoint, 0);

                               }
                               heartQueue.Enqueue(heart);
                               heartSequence.Kill();
                               onFinished?.Invoke();
                           });
                    }
                    break;

                case PaymentItem.FreeDiamond:
                    if (DiamondQueue.Count > 0)
                    {
                        GameObject diamond = DiamondQueue.Dequeue();
                        diamond.SetActive(true);

                        diamond.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);

                        diamond.transform.localScale = Vector3.one * 0.5f;

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(diamond.transform.localPosition, 0);
                        wayPoints.SetValue(middle, 1);
                        wayPoints.SetValue(end, 2);

                        Sequence diamondSequence = DOTween.Sequence();
                        DOTween.Init(false, false, LogBehaviour.ErrorsOnly);
                        
                        if(effect)
                        {
                            GoodsMove.ShowTailEffect(PaymentItem.FreeDiamond, GameScene.Instance._goodsTailEffect, diamond, wayPoints[2]);
                        }

                        

                        diamondSequence
                            .Append(diamond.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))
                            .OnComplete(() =>
                            {
                                diaCount++;
                                if (effect)
                                {
                                    GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._diaHitEffect, GoodsView.Instance.FreeDiamondIconPos.position + new Vector3(-0.1f, 0, 0));
                                }
                                diamond.SetActive(false);

                                if (diaCount == amount)
                                {
                                    if (!diaLive)
                                    {
                                        //CopyGoods(PaymentItem.FreeDiamond);
                                    }
                                    //MoveEffect.MoveYEffect(MoveEffect.MOVETYPE.Points, copyDiaPoint, 0);

                                    DiamondQueue.Enqueue(diamond);
                                    diamondSequence.Kill(diamond);
                                    onFinished?.Invoke();
                                }                                                                
                            });                       

                    }
                    break;
            }
        }
    }

    public void StageAnimate(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, Vector3 middle, Vector3 end, bool effect, Action onFinished = null)
    {
        for (int i = 0; i < amount; i++)
        {
            switch (goods)
            {
                case PaymentItem.Heart:
                    if (heartQueue.Count > 0)
                    {
                        GameObject heart = heartQueue.Dequeue();
                        heart.SetActive(true);

                        heart.transform.localPosition = start;

                        heart.transform.localScale = Vector3.one;
                        heart.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 100);                            

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(heart.transform.localPosition, 0);
                        wayPoints.SetValue(middle, 1);
                        wayPoints.SetValue(end, 2);


                        Sequence heartSequence = DOTween.Sequence();
                        DOTween.Init(false, false, LogBehaviour.ErrorsOnly);

                        if (effect)
                        {
                            GoodsMove.ShowTailEffect(PaymentItem.Heart, GameScene.Instance._heartTailEffect, heart, heart.transform.position);
                            GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._heartHitEffect, GoodsView.Instance.HeartIconPos.position);

                            heartSequence
                            .Append(heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))
                            .OnComplete(() =>
                            {
                                GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._heartHitEffect, heart.transform.position);
                                heart.SetActive(false);
                                heartSequence.Kill(heart);
                                
                                onFinished?.Invoke();
                            });
                        }
                        else
                        {
                            heartSequence
                           .Append(heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))
                           .Join(heart.transform.DOScale(0.5f, 0.4f).SetEase(EaseType).SetDelay(0.2f))
                           .Join(heart.transform.DOScale(1.0f, 0.4f).SetEase(EaseType).SetDelay(0.2f))
                           .OnComplete(() =>
                           {
                               GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._heartHitEffect, GoodsView.Instance.HeartIconPos.position);
                               heart.SetActive(false);
                               heartSequence.Kill(heart);
                               
                               onFinished?.Invoke();
                           });
                        }
                    }
                    break;
                
                case PaymentItem.Clover:
                    
                    break;
            }
        }
    }

    public void GoodsAnimate(int amount, PaymentItem goods, CurveDirection curveDirection,CurveDegree curveDegree, float speed , Vector3 start , Vector3 end , Action onFinished = null)
    {
        for (int i = 0; i < amount; i++)
        {
            var Queue = goldsQueue;
            switch (goods)
            {
                case PaymentItem.Gold:
                    Queue = goldsQueue;
                    break;
                case PaymentItem.Heart:
                    Queue = heartQueue;
                    break;
                case PaymentItem.FreeDiamond:
                    Queue = DiamondQueue;
                    break;
                case PaymentItem.Clover:
                    break;
            }
            if (Queue.Count > 0)
            {
                var middlePointX = curveDirection == CurveDirection.Left ? -383.0f : 383.0f;
                var middlePointY = start.y<end.y ? end.y / 3 : start.y/3;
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
                    // X축을 OutQuad Y축을 InQuad로 하면 일반적인 골드 획득 포물선으로 바뀝니다.
                    // 현재상태는 패스쪽 꺾이는 방향으로 설정
                    .Prepend(heart.transform.DOLocalMoveX(middlePointX, speed).SetEase(Ease.InQuad))
                    .Join(heart.transform.DOLocalMoveY(middlePointY, speed).SetEase(Ease.OutQuad))
                    .Join(heart.transform.DOLocalRotate(new Vector3(0, 1440, 0), speed, RotateMode.FastBeyond360).SetEase(Ease.Linear))
                    .Append(heart.transform.DOLocalMoveX(end.x - 0.1f, speed).SetEase(Ease.OutQuad))
                    .Join(heart.transform.DOLocalMoveY(end.y, speed).SetEase(Ease.InQuad))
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

    public void PassAnimate(int amount, PaymentItem goods, CurveDirection curveDirection, CurveDegree curveDegree, float speed, Vector3 start, Vector3 end, Action onFinished = null)
    {
        for (int i = 0; i < amount; i++)
        {
            var Queue = goldsQueue;
            switch (goods)
            {
                case PaymentItem.Gold:
                    Queue = goldsQueue;
                    break;
                case PaymentItem.Heart:
                    Queue = heartQueue;
                    break;
                case PaymentItem.FreeDiamond:
                    Queue = DiamondQueue;
                    break;
                case PaymentItem.Clover:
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


    public void ModelGoods(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, Vector3 end, bool effect, Action onFinished = null)
    {        
        Vector3 middle = Vector3.zero;        

        //switch (goods)
        //{
        //    case PaymentItem.FreeDiamond:
        //        //end = new Vector3(293f, 894.5f, 0f);
        //        end = end + new Vector3(-0.1f, 0, 0);
        //        break;
        //    case PaymentItem.Heart:
        //        //end = new Vector3(-247.6f, 894f, 0f);
        //        end = GoodsView.Instance.HeartIconPos.position + new Vector3(-0.1f, 0, 0);
        //        break;
        //    case PaymentItem.Gold:
        //        //end = new Vector3(2, 894, 0f);
        //        //end = GoodsView.Instance.GoldIconPos.localPosition + new Vector3(80, 945, 0);
        //        end = GoodsView.Instance.GoldIconPos.position + new Vector3(-0.1f, 0, 0);
        //        break;                
        //}

        end = end + new Vector3(-0.11f, 0, 0);        

        GameObject startObj = new GameObject();
        startObj.name = "start";
        startObj.transform.SetParent(this.transform);
        startObj.transform.localScale = Vector3.one;

        RectTransform rectStart = startObj.AddComponent<RectTransform>();
        rectStart.transform.position = start;

        GameObject endObj = new GameObject();
        endObj.name = "end";
        endObj.transform.SetParent(this.transform);
        endObj.transform.localScale = Vector3.one;

        RectTransform rectEnd = endObj.AddComponent<RectTransform>();
        rectEnd.transform.position = end;


        middle = new Vector3((startObj.transform.localPosition.x + endObj.transform.localPosition.x) / 2, (startObj.transform.localPosition.y + endObj.transform.localPosition.y) / 2, 0);

        middle = middle + new Vector3(Random.Range(-250, 250), 0, 0);
                
        Prepare(goods, startObj.transform.localPosition);
        ModelAnimate(amount, goods, speed, EaseType, startObj.transform.localPosition, middle, endObj.transform.localPosition, effect, () =>
        {
            onFinished?.Invoke();
            Destroy(startObj);
            Destroy(endObj);
        });

        
    }
    public void moveGoods(PaymentItem goods,float speed, Transform from, Transform to,Transform startParent=null,Action onFinished = null)
    {
        CoroutineTaskManager.AddTask(MainTask(onFinished));

        IEnumerator MainTask(Action cb)
        {
            yield return TailEffect();
            cb?.Invoke();
        }

        IEnumerator TailEffect()
        {
            Transform parentPos;
            parentPos = startParent == null ? this.transform : startParent;

            GameObject copiedFromObj = new GameObject();
            copiedFromObj.name = "from";
            copiedFromObj.transform.SetParent(parentPos, false);
            copiedFromObj.transform.localScale = Vector3.one;

            RectTransform rectFromObj = copiedFromObj.AddComponent<RectTransform>();
            rectFromObj.transform.position = new Vector3(from.transform.position.x, from.transform.position.y, 0);

            GameObject copiedToObj = new GameObject();
            copiedToObj.name = "to";
            copiedToObj.transform.SetParent(parentPos);
            copiedToObj.transform.localScale = Vector3.one;

            RectTransform rectToObj = copiedToObj.AddComponent<RectTransform>();
            rectToObj.transform.position = new Vector3(to.transform.position.x, to.transform.position.y, 0);

            Prepare(goods, copiedFromObj.transform.localPosition);

            GoodsAnimate(10, goods, CurveDirection.Right, CurveDegree.Hard,
                speed, rectToObj.localPosition, rectFromObj.localPosition, () =>
                {
                    onFinished?.Invoke();
                    Destroy(copiedFromObj);
                    Destroy(copiedToObj);
                });

            yield return new WaitForSeconds(1.0f);
        }
    }



    public void StageHeartUseEffect(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, Vector3 end, bool effect, Action onFinished = null)
    {
        GameObject startObj = new GameObject();
        startObj.name = "start";
        startObj.transform.SetParent(this.transform);
        startObj.transform.localScale = Vector3.one;

        RectTransform rectStart = startObj.AddComponent<RectTransform>();
        rectStart.transform.position = start;
                
        GameObject endObj = new GameObject();
        endObj.name = "end";
        endObj.transform.SetParent(this.transform);
        endObj.transform.localScale = Vector3.one;

        RectTransform rectEnd = endObj.AddComponent<RectTransform>();
        rectEnd.transform.position = end;
        
        Vector3 middle = new Vector3((startObj.transform.localPosition.x + endObj.transform.localPosition.x) / 2, (startObj.transform.localPosition.y + endObj.transform.localPosition.y) / 2, 0);

        middle.x = middle.x + Random.Range(-speed, speed);     
        
        Prepare(goods, startObj.transform.localPosition);
        StageAnimate(amount, goods, speed, EaseType, startObj.transform.localPosition, middle, endObj.transform.localPosition, effect, () =>
            {
                onFinished?.Invoke();
                
                Destroy(startObj);
                Destroy(endObj);
            }
        );
    }

    public void StageCloverUseEffect(float speed, Transform from, Transform to, Ease EaseType, Action onFinished = null)
    {
        CoroutineTaskManager.AddTask(MainTask(onFinished));
        
        IEnumerator MainTask(Action cb)
        {
            yield return TailEffect();
            cb?.Invoke();
        }
        
        IEnumerator TailEffect()
        {
            float time = Time.deltaTime;
            float duration = 1.0f;
        
            GameObject copiedFromObj = new GameObject();
            copiedFromObj.name = "from";
            copiedFromObj.transform.SetParent(this.transform);
            copiedFromObj.transform.localScale = Vector3.one;
        
            RectTransform rectFromObj = copiedFromObj.AddComponent<RectTransform>();
            rectFromObj.transform.position = from.transform.position;

            GameObject copiedToObj = new GameObject();
            copiedToObj.name = "to";
            copiedToObj.transform.SetParent(this.transform);
            copiedToObj.transform.localScale = Vector3.one;
        
            RectTransform rectToObj = copiedToObj.AddComponent<RectTransform>();
            rectToObj.transform.position = to.transform.position;

            bool isToIconRightSide = to.transform.position.x > 0;

            GameObject selectedObj = this.cloverEffectPrefab[0];
            selectedObj.SetActive(true);
            
            Transform prevParentTf = selectedObj.transform.parent;
            selectedObj.transform.SetParent(this.transform);
            
            float rndOffsetX = 0;
            float rndOffsetY = 0;
            if (isToIconRightSide)
            {
                rndOffsetX = Random.Range(-500f, -200f);
                rndOffsetY = Random.Range(200f, 400f);
            }
            else
            {
                rndOffsetX = Random.Range(500f, 200f);
                rndOffsetY = Random.Range(200f, 400f);
            }
            
            Vector2 middleWay = new Vector2(
                rectToObj.localPosition.x + rndOffsetX, 
                rectToObj.localPosition.y + rndOffsetY
            );
            
            while (time < duration)
            {
                var targetPos = Bezier(time, rectFromObj.localPosition, middleWay, rectToObj.localPosition);
                selectedObj.transform.localPosition = new Vector3(targetPos.x, targetPos.y, 0);
            
                time += Time.deltaTime;
                yield return null;
            }
            
            // GameObject hitObj = selectedObj.transform.Find("Hit").gameObject;
            // hitObj.SetActive(true);
            yield return new WaitForSeconds(0.4f);
            // hitObj.SetActive(false);
            
            selectedObj.transform.SetParent(prevParentTf);
            selectedObj.SetActive(false);
            
            Destroy(copiedFromObj);
            Destroy(copiedToObj);

            yield return new WaitForSeconds(1.0f);
        }
    }

    public void StageHeartGetEffect(float duration, Transform from, Transform to, Ease EaseType, Action onFinished = null)
    {
        CoroutineTaskManager.AddTask(MainTask(onFinished));
        
        IEnumerator MainTask(Action cb)
        {
            var prevHeart = GameStorage.PlayerStorage.Heart - 1;
            if (prevHeart < 0) prevHeart = 0;
            
            SBDebug.Log("QQQ 02 prevHeart : " + prevHeart);
            GameScene.Instance.HeartAutoCharger.heartAmountText.text = prevHeart.ToString();
            
            yield return TailEffect();
            GameScene.Instance.HeartAutoCharger.heartAmountText.text = GameStorage.PlayerStorage.Heart.ToString();
            
            cb?.Invoke();
        }
        
        IEnumerator TailEffect()
        {
            float time = Time.deltaTime;
        
            GameObject copiedFromObj = new GameObject();
            
            RectTransform rectFromObj = copiedFromObj.AddComponent<RectTransform>();
            
            copiedFromObj.name = "from";
            copiedFromObj.transform.SetParent(this.transform);
            copiedFromObj.transform.localScale = Vector3.zero;
            
            rectFromObj.anchorMin = new Vector2(1, 0);
            rectFromObj.anchorMax = new Vector2(1, 0);
            rectFromObj.transform.position = from.position;

            GameObject copiedToObj = new GameObject();
            RectTransform rectToObj = copiedToObj.AddComponent<RectTransform>();
            copiedToObj.name = "to";
            copiedToObj.transform.SetParent(this.transform);
            copiedToObj.transform.localScale = Vector3.zero;
            //copiedToObj.transform.position = GoodsView.Instance.HeartIconPos2.position;
            copiedToObj.transform.position = to.position + new Vector3(-0.1f, 0, 0);
            
            GameObject selectedObj = this.heartGetPrefab[0];

            bool isToIconRightSide = to.transform.position.x > 0;

            selectedObj.SetActive(true);
            Transform prevParentTf = selectedObj.transform.parent;
            selectedObj.transform.SetParent(this.transform);
            selectedObj.transform.localPosition = copiedFromObj.transform.localPosition;
            selectedObj.transform.position = copiedFromObj.transform.position;
            
            float rndOffsetX = 0;
            float rndOffsetY = 0;
            if (isToIconRightSide)
            {
                rndOffsetX = Random.Range(-200f, -200f);
                rndOffsetY = 0;
            }
            else
            {
                rndOffsetX = Random.Range(200f, 200f);
                rndOffsetY = 0;
            }
            
            Vector2 middleWay = new Vector2(
                rectToObj.localPosition.x + rndOffsetX, 
                rectToObj.localPosition.y + rndOffsetY
            );
            
            while (time < duration)
            {
                var targetPos = Bezier(time, rectFromObj.localPosition, middleWay, rectToObj.localPosition);
                selectedObj.transform.localPosition = new Vector3(targetPos.x, targetPos.y, 0);
            
                time += Time.deltaTime;
                yield return null;
            }
            
            selectedObj.SetActive(false);

            yield return new WaitForSeconds(0.4f);

            selectedObj.transform.SetParent(prevParentTf);
            selectedObj.transform.localPosition = Vector3.zero;
            
            Destroy(copiedFromObj);
            Destroy(copiedToObj);
        }
    }
    
    private Vector2 Bezier(float t, Vector2 a, Vector2 b, Vector2 c)
    {
        var ab = Vector2.Lerp(a,b,t);
        var bc = Vector2.Lerp(b,c,t);
        return Vector2.Lerp(ab,bc,t);
    }
}
