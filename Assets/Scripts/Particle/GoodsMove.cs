using UnityEngine;

namespace Assets.Scripts.Particle
{
    public class GoodsMove : MonoBehaviour
    {
        public static void ShowHitEffect(GameObject hitEffect,Vector3 hitPosition)
        {
            hitPosition.z = 0;
            hitEffect.SetActive(false);
            hitEffect.transform.position = hitPosition;
            hitEffect.SetActive(true);
        }
    }
}
