using com.snowballs.SWHJ.client.view;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using DG.Tweening;
using System.Collections;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;

namespace Assets.Scripts.Particle
{
    public class GoodsMove : MonoBehaviour
    {
        // 로비 씬 위에 있는 아이콘 클릭 이펙트 + 흔들림
        public static void ShowHitEffect(PaymentItem itemCode, GoodsView imageLoadedView,GameObject hitEffect)
        {
            switch (itemCode)
            {
                case PaymentItem.Gold:
                    Vector3 goldPosition = imageLoadedView.GoldIconPos.position;

                    imageLoadedView.GoldTextPos.DOShakePosition(1);
                    imageLoadedView.GoldBgPos.DOShakePosition(1);

                    goldPosition.z = 0;
                    hitEffect.SetActive(false);
                    hitEffect.transform.position = goldPosition;
                    hitEffect.SetActive(true);
                    break;
                case PaymentItem.Heart:
                    Vector3 heartPosition = imageLoadedView.GoldIconPos.position;

                    imageLoadedView.GoldTextPos.DOShakePosition(1);
                    imageLoadedView.GoldBgPos.DOShakePosition(1);

                    heartPosition.z = 0;
                    hitEffect.SetActive(false);
                    hitEffect.transform.position = heartPosition;
                    hitEffect.SetActive(true);
                    break;
                case PaymentItem.FreeDiamond:
                    Vector3 diaPosition = imageLoadedView.GoldIconPos.position;

                    imageLoadedView.GoldTextPos.DOShakePosition(1);
                    imageLoadedView.GoldBgPos.DOShakePosition(1);

                    diaPosition.z = 0;
                    hitEffect.SetActive(false);
                    hitEffect.transform.position = diaPosition;
                    hitEffect.SetActive(true);
                    break;
            }
        }
        // 아이템이 움직일때 파티클 추가 
        public static void ShowTailEffect(PaymentItem itemCode, GameObject Instance, GameObject coin, Vector3 waypoint)
        {
            switch (itemCode)
            {
                case PaymentItem.Gold:
                    var goldTail = Instantiate(Instance, coin.transform);
                    goldTail.transform.localPosition = Vector3.zero;

                    MoveTail(coin, waypoint);
                    break;
                case PaymentItem.Heart:
                    var heartTail = Instantiate(Instance, coin.transform);
                    heartTail.transform.localPosition = Vector3.zero;

                    MoveTail(coin, waypoint);
                    break;
                case PaymentItem.FreeDiamond:
                    var diaTail = Instantiate(Instance, coin.transform);
                    diaTail.transform.localPosition = Vector3.zero;

                    MoveTail(coin, waypoint);
                    break;
            }
        }
        // 파티클을 지정된 위치로 이동
        public static IEnumerator MoveTail(GameObject coin, Vector3 waypoint)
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
    }
    
    
}
