using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.view;
using UnityEngine;

public class RewardParticleEffectView : View
{
    [SerializeField] private GameObject reward_Effect_01;
    [SerializeField] private GameObject reward_Effect_02;

    public void PlayNormalEffect()
    {
        this.reward_Effect_01.SetActive(true);
        this.reward_Effect_02.SetActive(false);
    }

    public void PlaySpecialEffect()
    {
        this.reward_Effect_01.SetActive(false);
        this.reward_Effect_02.SetActive(true);
    }
}
