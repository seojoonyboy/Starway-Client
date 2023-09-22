using System;
using System.Collections;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class PictureReceivePopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("매거진 감상팝업 // 밑에 버튼을 누르게 되면 감상하기로 갈 수 있는 팝업입니다.\n" +
             "매거진 획득팝업이랑 동시에 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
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
