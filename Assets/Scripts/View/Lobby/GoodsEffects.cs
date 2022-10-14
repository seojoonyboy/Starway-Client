using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEditor;
using com.snowballs.SWHJ.type;
using System.Management.Instrumentation;

public class GoodsEffects : MonoBehaviour
{
    [SerializeField] GameObject[] GoldPrefab;
    [SerializeField] GameObject[] HeartPrefab;
    [SerializeField] GameObject[] diamondPrefab;

    [SerializeField] Vector3[] WayPoints;

    Queue<GameObject> GoldsQueue = new Queue<GameObject>();
    Queue<GameObject> HeartQueue = new Queue<GameObject>();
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

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }


    public void Prepar(PaymentItem goods, Vector3 start)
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
        for (int i = 0; i < GoldPrefab.Length; i++)
        {
            gold = GoldPrefab[i];
            gold.transform.localPosition = start;
            gold.SetActive(false);
            GoldsQueue.Enqueue(gold);
        }
    }

    public void PrepareHeart(Vector3 start)
    {
        GameObject heart;
        for (int i = 0; i < HeartPrefab.Length; i++)
        {
            heart = HeartPrefab[i];
            heart.transform.localPosition = start;
            heart.SetActive(false);
            HeartQueue.Enqueue(heart);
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
                    if (GoldsQueue.Count > 0)
                    {
                        GameObject gold = GoldsQueue.Dequeue();
                        gold.SetActive(true);

                        gold.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        WayPoints = new Vector3[3];
                        WayPoints.SetValue(gold.transform.localPosition, 0);
                        WayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        WayPoints.SetValue(end, 2);

                        gold.transform.DOLocalPath(WayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(EaseType).OnComplete(() =>
                        {
                            gold.SetActive(false);
                            GoldsQueue.Enqueue(gold);
                        });
                    }
                    break;

                case PaymentItem.Heart:
                    if (HeartQueue.Count > 0)
                    {
                        GameObject heart = HeartQueue.Dequeue();
                        heart.SetActive(true);

                        heart.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        WayPoints = new Vector3[3];
                        WayPoints.SetValue(heart.transform.localPosition, 0);
                        WayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        WayPoints.SetValue(end, 2);

                        heart.transform.DOLocalPath(WayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(EaseType).OnComplete(() =>
                        {
                            heart.SetActive(false);
                            HeartQueue.Enqueue(heart);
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

                        WayPoints = new Vector3[3];
                        WayPoints.SetValue(diamond.transform.localPosition, 0);
                        WayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        WayPoints.SetValue(end, 2);

                        diamond.transform.DOLocalPath(WayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(EaseType).OnComplete(() =>
                        {
                            diamond.SetActive(false);
                            DiamondQueue.Enqueue(diamond);
                        });
                    }
                    break;
            }
        }
    }

    public void ModelGoods(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, Vector3 middle, Vector3 end)
    {
        SBDebug.Log(string.Format("modle start"));
        Instance.Prepar(goods, start);
        Instance.ModelAnimate(amount, goods, speed, EaseType, start, middle, end);
        SBDebug.Log(string.Format("modle end"));
    }
}
