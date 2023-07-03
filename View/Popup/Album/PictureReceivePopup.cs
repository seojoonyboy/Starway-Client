using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PictureReceivePopup : Popup
{
    [SerializeField] private RawImage pictureImage;
    [SerializeField] private Button enjoyBtn;

    [SerializeField] private ParticleSystem particle;

    new public class Params : Popup.Params
    {
        public WWWFile.DownloadPath imagePath;
        public Action<PictureReceivePopup> Enjoy;
    }

    public override void OnOpen()
    {
        base.OnOpen();
        Params param = (Params)this.paramBuffer;

        this.pictureImage.SetTexture(param.imagePath);

        StartCoroutine(DelayAction(0.2f));
    }

    IEnumerator DelayAction(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        this.particle.Play();
    }

    public void OnClickEnjoy()
    {
        Params param = (Params)this.paramBuffer;
        param.Enjoy(this);
    }
}
