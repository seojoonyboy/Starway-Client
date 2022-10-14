using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using System.Runtime.Remoting;

public class GoldEffect : MonoBehaviour
{
	[SerializeField] GameObject[] coinPrefab;

	[SerializeField] Vector3[] wayPoints;
	[SerializeField] Transform wayPoints1;
	[SerializeField] Transform wayPoints2;
	[SerializeField] Transform wayPoints3;

	Queue<GameObject> coinsQueue = new Queue<GameObject>();

	[Space]
	[Header("Animation settings")]
	[SerializeField] [Range(0.1f, 5f)] float minAnimDuration;
	[SerializeField] [Range(0.1f, 5f)] float maxAnimDuration;

	[SerializeField] Ease easeType;

	[SerializeField] float spread;

	// 파티클 추가
	[SerializeField] public GameObject goldHitEffect;

	private int _c = 0;

	public int Coins
	{
		get { return _c; }
		set
		{
			_c = value;
		}
	}
    private void Update()
    {
		//if (Input.GetKeyDown(KeyCode.F8))
		//{
		//	AddCoins(20);
		//}
	}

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

					Coins++;
				});
			}
		}
        

    }

	
	public void AddCoins(int amount)
	{
		PrepareCoins();
		Animate(amount);
	}
}
