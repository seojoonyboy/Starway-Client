using Snowballs.Client.View;
using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using System;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using Snowballs.Client.Controller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardGradeUpResultPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("카드의 등급업이 끝났을 때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("카드 이미지는 에셋테이블에서 가져옵니다. \n내부프리팹들(CardLarge,Fx_Magzine_gain)은 기존 프리팹과 일부가 달라서 안에 있는 프리팹을 수정하시는게 좋습니다. ",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private CardLargeView card;
    [SerializeField] private Image[] stars;

    [SerializeField] private TMP_Text ratioDesc;
    [SerializeField] private TMP_Text rewardDesc;
    [SerializeField] private TMP_Text rewardDesc2;

    [SerializeField] private ParticleSystem particle;

    


    public new class Params : Popup.Params
    {
        public CardLargeView.Params cardParam;

        public int resultGrade;

        public string ratioDesc;
        public string rewardDesc;
        public string rewardDesc2;
    }

    public override void OnOpen()
    {
        Params param = this.paramBuffer as Params;

        base.OnOpen();
        
        CommonProcessController.PlayVoice(AudioController.VoiceBundle.CardRankUp);
        
        this.card.Refresh(param.cardParam);

        for (int i = 0; i < stars.Length; i++)
        {
            if (i < param.resultGrade)
            {
                this.stars[i].gameObject.SetActive(true);
            }
            else
            {
                this.stars[i].gameObject.SetActive(false);
            }
        }

        this.ratioDesc.text = param.ratioDesc;
        this.rewardDesc.text = param.rewardDesc;
        this.rewardDesc2.text = param.rewardDesc2;
        StartCoroutine(DelayAction(0.1f));

    }

    IEnumerator DelayAction(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        this.particle.Play();
    }
}
