using System;
using System.Collections;
using System.Security.Cryptography;
using UnityEngine;
using DG.Tweening;

namespace com.snowballs.SWHJ.client.view
{
    public class IngameCardSkillEffectView : MonoBehaviour
    {
        private Params paramBuffer;
        
        public class Params
        {
            public Transform parent;

            public GameObject tailPrefab;
            public GameObject endPrefab;
            
            public Vector3 from;
            public Vector3 moveTo;
        }
        
        //이동 이펙트
        public void OnMove(Params p, Action onComplete)
        {
            this.paramBuffer = p;
            
            StartCoroutine(DoEffect(p.moveTo, onComplete));
        }

        IEnumerator DoEffect(Vector2 moveTo, Action onComplete)
        {
            yield return MoveTask(moveTo);
            // yield return HitTask();
            
            onComplete?.Invoke();
        }
        
        IEnumerator MoveTask(Vector2 moveTo)
        {
            float duration = 1.0f;
            GameObject tailObj = Instantiate(this.paramBuffer.tailPrefab, this.paramBuffer.parent);

            yield return new WaitForSeconds(0.1f);
            tailObj.transform.position = this.paramBuffer.from;
            tailObj.GetComponent<ParticleSystem>().Play();
            tailObj.transform.DOMove(moveTo, duration, false).SetEase(Ease.InOutQuad);
            yield return new WaitForSeconds(duration);
            Destroy(tailObj);
        }

        //종료 이펙트
        IEnumerator HitTask()
        {
            GameObject endObj = Instantiate(this.paramBuffer.endPrefab, this.paramBuffer.parent);
            endObj.transform.position = this.paramBuffer.moveTo;
            yield return new WaitForSeconds(0.5f);
            Destroy(endObj);
        }
    }
}