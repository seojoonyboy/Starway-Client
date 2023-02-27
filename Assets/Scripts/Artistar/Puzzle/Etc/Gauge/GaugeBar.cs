using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GaugeBar : MonoBehaviour
{
    [SerializeField] private Image gaugeBarImage;

    [SerializeField] private Text loadingMsg;
    [SerializeField] private Text subLoadingMsg;

    public enum PROGRESSBARLEVEL
    {
        ONE,
        TWO
    }
    
    private float curProgress = 0;

    public void UpdateLoadingRatioGauge(float ratio)
    {
        this.loadingMsg.text = ratio.ToString("0.#%");
        this.gaugeBarImage.fillAmount = ratio;
    }

    public void UpdateSubLoadingMsg(PROGRESSBARLEVEL progressLevel, string additionalMsg)
    {
        this.subLoadingMsg.gameObject.SetActive(true);
        this.subLoadingMsg.DOKill();
        this.subLoadingMsg.text = String.Empty;
        
        string fullMessage = String.Empty;
        switch (progressLevel)
        {
            case PROGRESSBARLEVEL.ONE:
                fullMessage = additionalMsg + " Loading...";
                break;
            case PROGRESSBARLEVEL.TWO:
                fullMessage = additionalMsg + " Loading..";
                break;
        }
        
        this.subLoadingMsg
            .DOText(fullMessage, 5f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
    }

    public void DisableLoadingMsg()
    {
        this.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        this.gaugeBarImage.fillAmount = 0;
        this.subLoadingMsg.DOKill();
        this.subLoadingMsg.text = String.Empty;
        this.subLoadingMsg.gameObject.SetActive(false);
    }
}