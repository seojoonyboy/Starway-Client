using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Unity.VisualScripting;

public class EffectsTest : MonoBehaviour
{
    [SerializeField] GameObject[] coinPrefab;
    [SerializeField] GameObject[] heartPrefab;
    [SerializeField] GameObject[] diamondPrefab;

    [SerializeField] Vector3[] wayPoints;
    
    //[SerializeField] Transform wayPoints1;
    //[SerializeField] Transform wayPoints2;
    //[SerializeField] Transform wayPoints3;
    //[SerializeField] Transform wayPoints4;
    //[SerializeField] Transform wayPoints5;
    //[SerializeField] Transform wayPoints6;
    //[SerializeField] Transform wayPoints7;

    Queue<GameObject> coinsQueue = new Queue<GameObject>();
    Queue<GameObject> heartQueue = new Queue<GameObject>();
    Queue<GameObject> diamondQueue = new Queue<GameObject>();

    [Space]
    [Header("Animation settings")]
    [SerializeField][Range(0.1f, 5f)] float minAnimDuration;
    [SerializeField][Range(0.1f, 5f)] float maxAnimDuration;

    [SerializeField] Ease easeType;

    [SerializeField] float spread;

    public enum GOODS
    {
        Coin,
        Heart,
        Diamond
    }

    public void Prepar(GOODS goods, Vector3 start)
    {                
        switch(goods)
        {
            case GOODS.Coin:                               
                PrepareCoins(start);
                break;

            case GOODS.Heart:              
                PrepareHeart(start);
                break;

            case GOODS.Diamond:
                PrepareDiamond(start);
                break;
        }
    }

    void PrepareCoins(Vector3 start)
    {
        GameObject coin;
        for (int i = 0; i < coinPrefab.Length; i++)
        {
            coin = coinPrefab[i];
            coin.transform.localPosition = start;
            coin.SetActive(false);
            coinsQueue.Enqueue(coin);
        }
    }

    void PrepareHeart(Vector3 start)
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

    void PrepareDiamond(Vector3 start)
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

    public void ModelAnimate(int amount, GOODS goods, float speed, Ease EaseType, Vector3 start, Vector3 middle, Vector3 end)
    {
        for(int i = 0; i < amount; i++)
        {
            switch(goods)
            {
                case GOODS.Coin:
                    if (coinsQueue.Count > 0)
                    {
                        GameObject coin = coinsQueue.Dequeue();
                        coin.SetActive(true);

                        //coin.transform.localPosition = wayPoints1.localPosition + new Vector3(Random.Range(-speed, speed), 0f, 0f);
                        coin.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);

                        float duration = Random.Range(minAnimDuration, maxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(coin.transform.localPosition, 0);
                        //wayPoints.SetValue(wayPoints2.localPosition + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        wayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        //wayPoints.SetValue(wayPoints3.localPosition, 2);
                        wayPoints.SetValue(end, 2);

                        coin.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(EaseType).OnComplete(() =>
                        {
                            coin.SetActive(false);
                            coinsQueue.Enqueue(coin);
                        });
                    }
                    break;

                case GOODS.Heart:
                    if (heartQueue.Count > 0)
                    {
                        GameObject heart = heartQueue.Dequeue();
                        heart.SetActive(true);

                        //heart.transform.localPosition = wayPoints1.localPosition + new Vector3(Random.Range(-speed, speed), 0f, 0f);
                        heart.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);

                        float duration = Random.Range(minAnimDuration, maxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(heart.transform.localPosition, 0);
                        //wayPoints.SetValue(wayPoints6.localPosition + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        wayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        //wayPoints.SetValue(wayPoints5.localPosition, 2);
                        wayPoints.SetValue(end, 2);

                        heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(EaseType).OnComplete(() =>
                        {
                            heart.SetActive(false);
                            heartQueue.Enqueue(heart);
                        });
                    }
                    break;

                case GOODS.Diamond:
                    if (diamondQueue.Count > 0)
                    {
                        GameObject diamond = diamondQueue.Dequeue();
                        diamond.SetActive(true);

                        //diamond.transform.localPosition = wayPoints1.localPosition + new Vector3(Random.Range(-speed, speed), 0f, 0f);
                        diamond.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);

                        float duration = Random.Range(minAnimDuration, maxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(diamond.transform.localPosition, 0);
                        //wayPoints.SetValue(wayPoints6.localPosition + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        wayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        //wayPoints.SetValue(wayPoints4.localPosition, 2);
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

    //void Animate(int amount)
    //{
    //    for (int i = 0; i < amount; i++)
    //    {
    //        if (coinsQueue.Count > 0)
    //        {
    //            GameObject coin = coinsQueue.Dequeue();
    //            coin.SetActive(true);

    //            coin.transform.localPosition = wayPoints1.localPosition + new Vector3(Random.Range(-spread, spread), 0f, 0f);

    //            float duration = Random.Range(minAnimDuration, maxAnimDuration);

    //            wayPoints = new Vector3[3];
    //            wayPoints.SetValue(coin.transform.localPosition, 0);
    //            wayPoints.SetValue(wayPoints2.localPosition + new Vector3(Random.Range(-spread, spread), 0f, 0f), 1);                
    //            wayPoints.SetValue(wayPoints3.localPosition, 2);

    //            coin.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(easeType).OnComplete(() => {
    //                coin.SetActive(false);
    //                coinsQueue.Enqueue(coin);                    
    //            });
    //        }
    //    }
    //}

    public void ModelGoods(int amount, GOODS goods, float speed, Ease EaseType, Vector3 start, Vector3 middle, Vector3 end)
    {
        SBDebug.Log(string.Format("modle start"));
        Prepar(goods, start);
        ModelAnimate(amount, goods, speed, EaseType, start, middle, end);
        SBDebug.Log(string.Format("modle end"));
    }

    //void AnimateHeart(int amount)
    //{
    //    for (int i = 0; i < amount; i++)
    //    {
    //        if (heartQueue.Count > 0)
    //        {
    //            GameObject heart = heartQueue.Dequeue();
    //            heart.SetActive(true);

    //            heart.transform.localPosition = wayPoints1.localPosition + new Vector3(Random.Range(-spread, spread), 0f, 0f);

    //            float duration = Random.Range(minAnimDuration, maxAnimDuration);

    //            wayPoints = new Vector3[3];
    //            wayPoints.SetValue(heart.transform.localPosition, 0);
    //            wayPoints.SetValue(wayPoints6.localPosition + new Vector3(Random.Range(-spread, spread), 0f, 0f), 1);
    //            wayPoints.SetValue(wayPoints5.localPosition, 2);

    //            heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(easeType).OnComplete(() => {
    //                heart.SetActive(false);
    //                heartQueue.Enqueue(heart);
    //            });
    //        }
    //    }
    //}

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F8))
        {                        
            ModelGoods(10, GOODS.Coin, 250, Ease.InFlash, new Vector3(4, -506, 0), new Vector3(274, 123, 0), new Vector3(2, 894, 0) );
        }
        
        if(Input.GetKeyDown(KeyCode.F9))
        {            
            ModelGoods(5, GOODS.Heart, 250, Ease.InFlash, new Vector3(4, -506, 0), new Vector3(-199, 127, 0), new Vector3(-254, 894, 0) );
        }

        if(Input.GetKeyDown(KeyCode.F7))
        {
            ModelGoods(5, GOODS.Diamond, 200, Ease.InOutFlash, new Vector3(4, -506, 0), new Vector3(-199, 127, 0), new Vector3(288, 894, 0) );
        }

    }    
}
