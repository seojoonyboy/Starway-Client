using System;
using System.Collections;
using System.Collections.Generic;
using Artistar.Puzzle.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

public class NormalBlockController : BaseController
{
    [SerializeField] private List<SpriteRenderer> obj;

    public List<SpriteRenderer> Obj
    {
        get => obj;
        set => Obj = value;
    }

    [SerializeField] private Animator animators;
    public Animator Animators
    {
        get => animators;
        set => Animators = value;
    }
    
    // 이펙트 자체를 안보이게 하기 위해
    [SerializeField] private List<GameObject> effects;
    public List<GameObject> Effects
    {
        get => effects;
        set => Effects = value;
    }
    
    // 이펙트 멈추기 위해
    [SerializeField] private List<ParticleSystem> particleEffect;
    public List<ParticleSystem> ParticleEffect
    {
        get => particleEffect;
        set => ParticleEffect = value;
    }
    
    [SerializeField] private float waitTime;
    public float WaitTime
    {
        get => waitTime;
        set => WaitTime = value;
    }

    public void WaitRandomTime()
    {
        waitTime = Random.Range(0.0f, 3.0f);
        
        SetEffect(false);
        
        if (this.animators != null)
        {
            this.animators.enabled = false;
        }
        
        WaitForSec(this.waitTime,(() =>
        {
            if (this.animators != null)
            {
                this.animators.enabled = true;
            }
            SetEffect(true);
        })).Forget();
    }
    
    async UniTask WaitForSec(float waitTime, Action cb)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(waitTime));
        cb?.Invoke();
    }

    private void SetEffect(bool check)
    {
        if (this.effects != null)
        {
            foreach (var effect in this.Effects)
            {
                if(effect != null)
                    effect.SetActive(check);
            }
        }
    }
    
}
