using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using com.snowballs.SWHJ.type;
using Assets.Scripts.Particle;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.presenter;
using TMPro;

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

    [SerializeField] int goodsCount;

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
        goodsCount = 0;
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

    public void ModelAnimate(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, Vector3 middle, Vector3 end)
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

                        GoodsMove.ShowTailEffect(PaymentItem.Gold, GameScene.Instance._goodsTailEffect, gold, wayPoints[2]);

                        Sequence goldSequence = DOTween.Sequence();
                        Sequence textSequence = DOTween.Sequence();

                        DOTween.Init(false, false, LogBehaviour.ErrorsOnly);
                        
                        gold.transform.DOKill();
                       
                        goldSequence
                            .Join(gold.transform.DOLocalRotate(new Vector3(0, 720, 0), 0.8f, RotateMode.FastBeyond360).SetEase(EaseType))
                            .Join(gold.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))                            
                            .OnComplete(() =>
                            {
                                goodsCount++;
                                GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._goldHitEffect, GoodsView.Instance.GoldIconPos.position);
                                gold.SetActive(false);

                                if (goodsCount == amount)
                                {
                                    GoodsView.Instance.SetGoldPoint("+" + string.Format("{0:#,0}",goodsCount * 100));
                                    MoveEffect.SlideMoveYPointFadeEffect(textSequence, GoodsView.Instance.GoldPointPos.gameObject,0);
                                }
                                goldsQueue.Enqueue(gold);
                                goldSequence.Kill(true);
                                
                            });                       
                    }
                    break;

                case PaymentItem.Heart:
                    if (heartQueue.Count > 0)
                    {
                        GameObject heart = heartQueue.Dequeue();
                        heart.SetActive(true);

                        heart.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(heart.transform.localPosition, 0);
                        wayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        wayPoints.SetValue(end, 2);

                        GoodsMove.ShowTailEffect(PaymentItem.Heart, GameScene.Instance._goodsTailEffect, heart, wayPoints[2]);

                        heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType).OnComplete(() =>
                        {
                            GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._heartHitEffect, GoodsView.Instance.HeartIconPos.position);
                            heart.SetActive(false);
                            heartQueue.Enqueue(heart);
                        });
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

                        GoodsMove.ShowTailEffect(PaymentItem.FreeDiamond, GameScene.Instance._goodsTailEffect, diamond, wayPoints[2]);

                        diamond.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType).OnComplete(() =>
                        {
                            GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._diaHitEffect,GoodsView.Instance.FreeDiamondIconPos.position);
                            diamond.SetActive(false);
                            DiamondQueue.Enqueue(diamond);
                        });
                    }
                    break;
            }
        }
    }

    public void ModelGoods(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, Vector3 middle)
    {
        Vector3 end = Vector3.zero;
        switch (goods)
        {
            case PaymentItem.FreeDiamond:
                end = new Vector3(250f, 894f, 0f);
                break;
            case PaymentItem.Heart:
                end = new Vector3(-250f, 894f, 0f);
                break;
            case PaymentItem.Gold:
                end = new Vector3(2, 894, 0f);
                break;
        }
        
        // SBDebug.Log(string.Format("modle start"));
        Instance.Prepare(goods, start);
        Instance.ModelAnimate(amount, goods, speed, EaseType, start, middle, end);
        // SBDebug.Log(string.Format("modle end"));
    }
}
