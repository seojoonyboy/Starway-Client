using System;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Particle
{
    public class GoodsMove : MonoBehaviour
    {
        public static IEnumerator ShowHitEffect(GameObject hitEffect,Vector3 hitPosition, Action onFinished)
        {
            hitPosition.z = 0;
            hitEffect.SetActive(true);
            hitEffect.transform.position = hitPosition;
            yield return new WaitForSeconds(0.5f);
            hitEffect.SetActive(false);
            
            onFinished?.Invoke();
        }
    }
}
