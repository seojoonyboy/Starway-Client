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
using Unity.VisualScripting;

namespace Assets.Scripts.Particle
{
    public class GoodsMove : MonoBehaviour
    {
        public static GameObject goldTail;
        // 로비 씬 위에 있는 아이콘 클릭 이펙트 + 흔들림
        public static void ShowHitEffect(PaymentItem itemCode, GoodsView imageLoadedView,GameObject hitEffect,Vector3 hitPosition)
        {
            switch (itemCode)
            {
                case PaymentItem.Gold:
                    Vector3 goldPosition = hitPosition;

                    goldPosition.z = 0;
                    hitEffect.SetActive(false);
                    hitEffect.transform.position = goldPosition + new Vector3(-0.11f, 0, 0); ;
                    hitEffect.SetActive(true);
                    break;
                case PaymentItem.Heart:
                    Vector3 heartPosition = hitPosition;

                    heartPosition.z = 0;
                    hitEffect.SetActive(false);
                    hitEffect.transform.position = heartPosition + new Vector3(-0.11f, 0, 0);
                    hitEffect.SetActive(true);
                    break;
                case PaymentItem.FreeDiamond:
                    Vector3 diaPosition = hitPosition;

                    diaPosition.z = 0;
                    hitEffect.SetActive(false);
                    hitEffect.transform.position = diaPosition + new Vector3(-0.11f, 0, 0); ;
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
                    MoveTail(coin, waypoint);
                    break;
                case PaymentItem.Heart:
                    var heart = Instance;
                    heart.SetActive(true);
                    heart.transform.localPosition = new Vector3(coin.transform.position.x, coin.transform.position.y, 0);

                    MoveTail(coin, waypoint);
                    break;
                case PaymentItem.FreeDiamond:
                    //diaTail = Instantiate(Instance, coin.transform);
                    //diaTail.transform.localPosition = Vector3.zero;

                    MoveTail(coin, waypoint);
                    break;
            }
        }
        public static void DestroyObj(GameObject Instance)
        {
            Instance.SetActive(false);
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
