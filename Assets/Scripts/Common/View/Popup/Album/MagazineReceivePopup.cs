using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MagazineReceivePopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("매거진 획득 팝업 \n<획득 경로: 매거진을 받는 스테이지가 클리어 됐을때 로비에서 나타납니다>")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("Fx_RewardReceive는 따로 수정해야 합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private RawImage magazineImage;

    [SerializeField] private ParticleSystem particle;

    [SerializeField] private GameObject fx_rewardReceive;    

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
        
        yield return new WaitForSeconds(this.delayRewardReceiveTime);
        this.fx_rewardReceive.SetActive(true);
    }
}
