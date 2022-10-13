using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EffectsTest : MonoBehaviour
{
    [SerializeField] GameObject[] coinPrefab;
    [SerializeField] GameObject[] heartPrefab;

    [SerializeField] Vector3[] wayPoints;
    
    [SerializeField] Transform wayPoints1;
    [SerializeField] Transform wayPoints2;
    [SerializeField] Transform wayPoints3;
    [SerializeField] Transform wayPoints4;
    [SerializeField] Transform wayPoints5;

    Queue<GameObject> coinsQueue = new Queue<GameObject>();
    Queue<GameObject> heartQueue = new Queue<GameObject>();

    [Space]
    [Header("Animation settings")]
    [SerializeField][Range(0.1f, 5f)] float minAnimDuration;
    [SerializeField][Range(0.1f, 5f)] float maxAnimDuration;

    [SerializeField] Ease easeType;

    [SerializeField] float spread;

    void PrepareCoins()
    {
        GameObject coin;
        for (int i = 0; i < coinPrefab.Length; i++)
        {
            coin = coinPrefab[i];
            coin.transform.localPosition = wayPoints1.localPosition;
            coin.SetActive(false);
            coinsQueue.Enqueue(coin);
        }
    }

    void PrepareHeart()
    {
        GameObject heart;
        for (int i = 0; i < heartPrefab.Length; i++)
        {
            heart = heartPrefab[i];
            heart.transform.localPosition = wayPoints1.localPosition;
            heart.SetActive(false);
            heartQueue.Enqueue(heart);
        }
    }

    void Animate(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (coinsQueue.Count > 0)
            {
                GameObject coin = coinsQueue.Dequeue();
                coin.SetActive(true);

                coin.transform.localPosition = wayPoints1.localPosition + new Vector3(Random.Range(-spread, spread), 0f, 0f);

                float duration = Random.Range(minAnimDuration, maxAnimDuration);

                wayPoints = new Vector3[3];
                wayPoints.SetValue(coin.transform.localPosition, 0);
                wayPoints.SetValue(wayPoints2.localPosition + new Vector3(Random.Range(-spread, spread), 0f, 0f), 1);
                wayPoints.SetValue(wayPoints3.localPosition, 2);

                coin.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(easeType).OnComplete(() => {
                    coin.SetActive(false);
                    coinsQueue.Enqueue(coin);                    
                });
            }
        }
    }

    void AnimateHeart(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (heartQueue.Count > 0)
            {
                GameObject heart = heartQueue.Dequeue();
                heart.SetActive(true);

                heart.transform.localPosition = wayPoints1.localPosition + new Vector3(Random.Range(-spread, spread), 0f, 0f);

                float duration = Random.Range(minAnimDuration, maxAnimDuration);

                wayPoints = new Vector3[3];
                wayPoints.SetValue(heart.transform.localPosition, 0);
                wayPoints.SetValue(wayPoints2.localPosition + new Vector3(Random.Range(-spread, spread), 0f, 0f), 1);
                wayPoints.SetValue(wayPoints5.localPosition, 2);

                heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(easeType).OnComplete(() => {
                    heart.SetActive(false);
                    heartQueue.Enqueue(heart);
                });
            }
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F8))
        {
            PrepareCoins();
            Animate(20);
        }

        if(Input.GetKeyDown(KeyCode.F9))
        {
            PrepareHeart();
            AnimateHeart(5);
        }
    }

    
}
