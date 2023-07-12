using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MagazineReceivePopup : Popup
{
    [SerializeField] private RawImage magazineImage;

    [SerializeField] private ParticleSystem particle;

    [SerializeField] private GameObject fx_rewardReceive;
    [SerializeField] private GameObject fx_magazineGain;

    [SerializeField] private float delayRewardReceiveTime = 0.2f;
    
    new public class Params : Popup.Params
    {
        public WWWFile.DownloadPath imagePath;
    }

    public override void OnOpen()
    {
        base.OnOpen();
        Params param = (Params)this.paramBuffer;

        this.magazineImage.SetTexture(param.imagePath);

        StartCoroutine(DelayAction(0.2f));
    }

    IEnumerator DelayAction(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        this.particle.Play();

        this.fx_magazineGain.SetActive(true);
        yield return new WaitForSeconds(this.delayRewardReceiveTime);
        this.fx_rewardReceive.SetActive(true);
    }
}
