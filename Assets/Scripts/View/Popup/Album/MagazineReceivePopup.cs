using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MagazineReceivePopup : Popup
{
    [SerializeField] private RawImage magazineImage;

    [SerializeField] private ParticleSystem particle;
    [SerializeField] private RewardParticleEffectView rewardParticleEffectView;
    
    new public class Params : Popup.Params
    {
        public WWWFile.DownloadPath imagePath;
    }

    public override void OnOpen()
    {
        base.OnOpen();
        Params param = (Params)this.paramBuffer;

        this.magazineImage.SetTexture(param.imagePath);
        this.rewardParticleEffectView.gameObject.SetActive(true);
        this.rewardParticleEffectView.PlaySpecialEffect();

        StartCoroutine(DelayAction(0.2f));
    }

    IEnumerator DelayAction(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        this.particle.Play();
    }

}
