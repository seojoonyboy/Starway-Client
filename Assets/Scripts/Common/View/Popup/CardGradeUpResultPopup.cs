using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardGradeUpResultPopup : Popup
{
    [SerializeField] private CardLargeView card;
    [SerializeField] private Image[] stars;

    [SerializeField] private TMP_Text ratioDesc;
    [SerializeField] private TMP_Text rewardDesc;

    [SerializeField] private ParticleSystem particle;

    


    public new class Params : Popup.Params
    {
        public CardLargeView.Params cardParam;

        public int resultGrade;

        public string ratioDesc;
        public string rewardDesc;
    }

    public override void OnOpen()
    {
        Params param = this.paramBuffer as Params;

        base.OnOpen();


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
        StartCoroutine(DelayAction(0.1f));

    }

    IEnumerator DelayAction(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        this.particle.Play();
    }
}
