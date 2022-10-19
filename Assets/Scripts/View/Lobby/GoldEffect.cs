using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using System.Runtime.Remoting;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using Artistar.Network;
using com.snowballs.SWHJ.client.view;
using Assets.Scripts.Particle;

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

				GoodsMove.ShowTailEffect(PaymentItem.Gold,GameScene.Instance._goodsTailEffect,coin,wayPoints[2]);

                coin.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetLookAt(new Vector3(0, 0, 0)).SetEase(easeType).OnComplete(() => {
                    //GoodsMove.ShowHitEffect(PaymentItem.Gold,GameScene.Instance.GoodsView, GameScene.Instance._goldHitEffect);
                    coin.SetActive(false);
					coinsQueue.Enqueue(coin);

					Coins++;
				});
			}
		}
    }

	IEnumerator moveTail(GameObject coin,Vector3 waypoint)
	{
        float time = Time.deltaTime;
        float duration = 1.0f;

        while (time < duration)
        {
			var targetPos = new Vector2(waypoint.x, waypoint.y);
            coin.transform.localPosition = new Vector3(targetPos.x, targetPos.y, 0);

            time += Time.deltaTime;
            Debug.Log(time);
            yield return null;
        }

        yield return new WaitForSeconds(0.4f);
    }

	
	
	public void AddCoins(int amount)
	{
		PrepareCoins();
		Animate(amount);
	}
}
