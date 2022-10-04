using System;
using System.Collections;
using System.Security.Cryptography;
using UnityEngine;
using DG.Tweening;
using Unity.VisualScripting;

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
            // yield return BeginTask();
            yield return MoveTask(moveTo);
            // yield return HitTask();
            
            onComplete?.Invoke();
        }

        IEnumerator BeginTask()
        {
            GameObject beginEffect = Resources.Load("GUI/Fx/Prefabs/Fx_skillBegin") as GameObject;
            
            GameObject tailObj = Instantiate(beginEffect, this.paramBuffer.parent);
            tailObj.transform.position = this.paramBuffer.from;
            tailObj.name = "Fx_skillBegin";
            
            yield return new WaitForSeconds(0.5f);
            Destroy(tailObj);
        }
        
        IEnumerator MoveTask(Vector2 moveTo)
        {
            float duration = 1.0f;
            GameObject tailObj = Instantiate(this.paramBuffer.tailPrefab, this.paramBuffer.parent);

            yield return new WaitForSeconds(0.1f);
            tailObj.transform.position = this.paramBuffer.from;
            tailObj.GetComponent<ParticleSystem>().Play();
            tailObj.transform.DOMove(moveTo, duration, false).SetEase(Ease.InOutQuad);
            yield return new WaitForSeconds(duration + 0.2f);
            
            Destroy(tailObj);
            
            GameObject endEffect = Resources.Load("GUI/Fx/Prefabs/Ingame/Fx_skillBegin") as GameObject;
            
            GameObject endObj = Instantiate(endEffect, this.paramBuffer.parent);
            endObj.transform.position = this.paramBuffer.moveTo;
            endObj.name = "Fx_skillBegin";
            SelfDestroy selfDestroy = endObj.AddComponent<SelfDestroy>();
            selfDestroy.interval = 0.5f;
        }

        //종료 이펙트
        IEnumerator HitTask()
        {
            GameObject endEffect = Resources.Load("GUI/Fx/Prefabs/Ingame/Fx_skillBegin") as GameObject;
            
            GameObject tailObj = Instantiate(endEffect, this.paramBuffer.parent);
            tailObj.transform.position = this.paramBuffer.moveTo;
            tailObj.name = "Fx_skillBegin";
            
            yield return new WaitForSeconds(0.5f);
            Destroy(tailObj);
        }
    }
}