using System;
using System.Collections;
using UnityEngine;

using Artistar.Rhythm.Core;
using UnityEngine.Pool;

namespace Artistar.Rhythm.Controller
{
    /// <summary>
    /// 롱노트를 터치 했을때 생성되어 플레이 되는 이펙트. 
    /// </summary>
    public class TouchEffectController : BaseController
    { 
        // StageController 에서 사용하는 오브젝트 풀 객체.
        private IObjectPool<TouchEffectController> effectManagedPool;

        [SerializeField]
        private ParticleSystemCallback particleSystemCallback;

        [SerializeField]
        private ParticleSystem effectParticle;

        Vector3 effectPos = new Vector3(Constants.INIT_POS, Constants.LINE_POSITION_Y, 0f);
        Vector3 initPos = new Vector3(Constants.INIT_POS, Constants.INIT_POS, 0);

        private bool isAutioRelease = false;

        const float RePlayTime = 0.2f;

        public delegate void ParticleSystemStopCallback();
        public ParticleSystemStopCallback particleSystemStopCallback = null;

        public void SetManagedPool(IObjectPool<TouchEffectController> pool)
        {
            effectManagedPool = pool;

            particleSystemCallback.SetCallback(this);
            particleSystemStopCallback = OnParticleSystemCallback;

        } 

        public void PlayEffectPlarticle(float x)
        {
            //   return;
            /*if (effectParticle.isPlaying)
            {
                if (effectParticle.time >= RePlayTime)
                {
                    //  effectParticle.Play();
                    effectParticle.time = 0;
                }
            }
            else
            {
                effectParticle.Play();
            }*/
  
            this.effectPos.x = x;

          //  Debug.Log(effectPos.x);
            this.transform.localPosition = effectPos;
        }


        public void SetAutoRelease()
        {
            isAutioRelease = true;
        }


        public void OnParticleSystemCallback()
        {
            if (isAutioRelease)
            {
                isAutioRelease = false;
                //this.DestroyEffect();
            }
        }

        public void InitEffect()
        {
            this.transform.localPosition = initPos;
        }

        public void DestroyEffect()
        {
          //  effectParticle.time = 0;
          //  effectParticle.Stop();
            this.effectManagedPool.Release(this);
        }
    }
}

