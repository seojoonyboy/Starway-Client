using System;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using com.snowballs.SWHJ.type;
using Assets.Scripts.Particle;

using com.snowballs.SWHJ.client.view;

using com.snowballs.SWHJ.presenter;
using Random = UnityEngine.Random;

public class GoodsEffects : MonoBehaviour
{
    [SerializeField] GameObject[] goldPrefab;
    [SerializeField] GameObject[] heartPrefab;
    [SerializeField] GameObject[] diamondPrefab;

    [SerializeField] Vector3[] wayPoints;

    Queue<GameObject> goldsQueue = new Queue<GameObject>();
    Queue<GameObject> heartQueue = new Queue<GameObject>();
    Queue<GameObject> DiamondQueue = new Queue<GameObject>();

    [Space]
    [Header("Animation settings")]
    [SerializeField][Range(0.1f, 5f)] float MinAnimDuration;
    [SerializeField][Range(0.1f, 5f)] float MaxAnimDuration;
    
    
    
    public static GoodsEffects Instance = null;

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
        GameObject diamond;
        for (int i = 0; i < diamondPrefab.Length; i++)
        {                        
                diamond = diamondPrefab[i];
                diamond.transform.localPosition = start;
                diamond.SetActive(false);
                DiamondQueue.Enqueue(diamond);            
        }
    }

    // ��ȭ �����̴� �Լ�
    public void ModelAnimate(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, Vector3 middle, Vector3 end, bool effect)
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

                        gold.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(gold.transform.localPosition, 0);
                        wayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        wayPoints.SetValue(end, 2);
                        
                        Sequence goldSequence = DOTween.Sequence();
                        DOTween.Init(false, false, LogBehaviour.ErrorsOnly).SetCapacity(200, 100);

                        if(effect)
                        {
                            GoodsMove.ShowTailEffect(PaymentItem.Gold, GameScene.Instance._goodsTailEffect, gold, wayPoints[2]);                            
                        }
                        


                        goldSequence
                            .Join(gold.transform.DOLocalRotate(new Vector3(0, 1440, 0), 0.86f, RotateMode.FastBeyond360).SetEase(EaseType))
                            .Join(gold.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))                            
                            .OnComplete(() =>
                            {
                                if(effect)
                                {
                                    GoodsMove.ShowHitEffect(PaymentItem.Gold, GameScene.Instance.GoodsView, GameScene.Instance._goldHitEffect, GoodsView.Instance.GoldIconPos.position);
                                }                                
                                gold.SetActive(false);                                                                                          
                                goldSequence.Kill(gold);                                
                            });                        
                    }
                    break;

                case PaymentItem.Heart:
                    if (heartQueue.Count > 0)
                    {
                        GameObject heart = heartQueue.Dequeue();
                        heart.SetActive(true);

                        heart.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);
                        
                        heart.transform.localScale = Vector3.one;

                        heart.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(84, 95.15f);

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(heart.transform.localPosition, 0);
                        wayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        wayPoints.SetValue(end, 2);


                        Sequence heartSequence = DOTween.Sequence();
                        DOTween.Init(false, false, LogBehaviour.ErrorsOnly);

                        if(effect)
                        {
                            GoodsMove.ShowTailEffect(PaymentItem.Heart, GameScene.Instance._goodsTailEffect, heart, wayPoints[2]);

                            heartSequence
                            .Append(heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))                            
                            .OnComplete(() =>
                            {
                                GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._heartHitEffect, GoodsView.Instance.HeartIconPos.position);
                                heart.SetActive(false);
                                heartSequence.Kill(heart);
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
                           });
                        }                                                                                             
                    }
                    break;

                case PaymentItem.FreeDiamond:
                    if (DiamondQueue.Count > 0)
                    {
                        GameObject diamond = DiamondQueue.Dequeue();
                        diamond.SetActive(true);

                        diamond.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(diamond.transform.localPosition, 0);
                        wayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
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
                                if(effect)
                                {
                                    GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._diaHitEffect, GoodsView.Instance.FreeDiamondIconPos.position);
                                }                                
                                diamond.SetActive(false);                                
                                diamondSequence.Kill(diamond);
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
            }
        }
    }

    
    public void ModelGoods(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, bool effect)
    {
        Vector3 end = Vector3.zero;
        Vector3 middle = Vector3.zero;
        switch (goods)
        {
            case PaymentItem.FreeDiamond:
                end = new Vector3(293f, 894.5f, 0f);
                break;
            case PaymentItem.Heart:
                end = new Vector3(-247.6f, 894f, 0f);
                break;
            case PaymentItem.Gold:
                end = new Vector3(2, 894, 0f);
                break;                
        }

        middle = new Vector3((start.x + end.x) / 2, (start.y + end.y) / 2, 0);
        
        Prepare(goods, start);
        ModelAnimate(amount, goods, speed, EaseType, start, middle, end, effect);        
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

        middle.x = middle.x + Random.Range(-300, 400);
        
        Prepare(goods, startObj.transform.localPosition);
        StageAnimate(amount, goods, speed, EaseType, startObj.transform.localPosition, middle, endObj.transform.localPosition, effect, () =>
            {
                onFinished?.Invoke();
                
                Destroy(startObj);
                Destroy(endObj);
            });
    }
}
