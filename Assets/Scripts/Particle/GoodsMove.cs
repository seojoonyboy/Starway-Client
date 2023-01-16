using System.Collections;

using UnityEngine;

using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.type;

namespace Assets.Scripts.Particle
{
    public class GoodsMove : MonoBehaviour
    {
        public static void ShowHitEffect(GameObject hitEffect,Vector3 hitPosition)
        {
            hitPosition.z = 0;
            hitEffect.SetActive(false);
            hitEffect.transform.position = hitPosition + new Vector3(-0.11f, 0, 0);
            hitEffect.SetActive(true);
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
                yield return null;
            }

            yield return new WaitForSeconds(0.4f);
        }
    }
    
    
}
