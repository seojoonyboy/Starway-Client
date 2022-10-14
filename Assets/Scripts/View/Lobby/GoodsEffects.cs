using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEditor;
using com.snowballs.SWHJ.type;
using System.Management.Instrumentation;

public class GoodsEffects : MonoBehaviour
{
    [SerializeField] GameObject[] goldPrefab;
    [SerializeField] GameObject[] heartPrefab;
    [SerializeField] GameObject[] diamondPrefab;

    [SerializeField] Vector3[] wayPoints;

    Queue<GameObject> goldsQueue = new Queue<GameObject>();
    Queue<GameObject> heartQueue = new Queue<GameObject>();
    Queue<GameObject> diamondQueue = new Queue<GameObject>();

    [Space]
    [Header("Animation settings")]
    [SerializeField][Range(0.1f, 5f)] float minAnimDuration;
    [SerializeField][Range(0.1f, 5f)] float maxAnimDuration;

    [SerializeField] Ease easeType;
    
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
                PrepareCoins(start);
                break;

            case PaymentItem.Heart:
                PrepareHeart(start);
                break;

            case PaymentItem.FreeDiamond:
                PrepareDiamond(start);
                break;
        }
    }

    public void PrepareCoins(Vector3 start)
    {
        GameObject coin;
        for (int i = 0; i < goldPrefab.Length; i++)
        {
            coin = goldPrefab[i];
            coin.transform.localPosition = start;
            coin.SetActive(false);
            goldsQueue.Enqueue(coin);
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
            diamondQueue.Enqueue(diamond);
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

                        float duration = Random.Range(minAnimDuration, maxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(gold.transform.localPosition, 0);
                        wayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        wayPoints.SetValue(end, 2);

                        gold.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(EaseType).OnComplete(() =>
                        {
                            gold.SetActive(false);
                            goldsQueue.Enqueue(gold);
                        });
                    }
                    break;

                case PaymentItem.Heart:
                    if (heartQueue.Count > 0)
                    {
                        GameObject heart = heartQueue.Dequeue();
                        heart.SetActive(true);

                        heart.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);

                        float duration = Random.Range(minAnimDuration, maxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(heart.transform.localPosition, 0);
                        wayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        wayPoints.SetValue(end, 2);

                        heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(EaseType).OnComplete(() =>
                        {
                            heart.SetActive(false);
                            heartQueue.Enqueue(heart);
                        });
                    }
                    break;

                case PaymentItem.FreeDiamond:
                    if (diamondQueue.Count > 0)
                    {
                        GameObject diamond = diamondQueue.Dequeue();
                        diamond.SetActive(true);

                        diamond.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);

                        float duration = Random.Range(minAnimDuration, maxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(diamond.transform.localPosition, 0);
                        wayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        wayPoints.SetValue(end, 2);

                        diamond.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(EaseType).OnComplete(() =>
                        {
                            diamond.SetActive(false);
                            diamondQueue.Enqueue(diamond);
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
