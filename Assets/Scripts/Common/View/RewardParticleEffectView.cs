using System;
using com.snowballs.SWHJ.client.view;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class RewardParticleEffectView : View
{
    [SerializeField] private GameObject reward_Effect_01;
    [SerializeField] private GameObject reward_Effect_02;

    public async UniTaskVoid PlayNormalEffect(float duration = 0)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(duration));
        
        if(this.reward_Effect_01 != null) this.reward_Effect_01.SetActive(true);
        if(this.reward_Effect_02 != null) this.reward_Effect_02.SetActive(false);
    }

    public async UniTaskVoid PlaySpecialEffect(float duration = 0)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(duration));
        
        if(this.reward_Effect_01 != null) this.reward_Effect_01.SetActive(false);
        if(this.reward_Effect_02 != null) this.reward_Effect_02.SetActive(true);
    }
}
