using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GaugeBar : MonoBehaviour
{
    [SerializeField] private Image gaugeBarImage;

    [SerializeField] private Text loadingMsg;

    [SerializeField] private GameObject subLoadingMsgGroup;
    [SerializeField] private Text subLoadingLeftMsg;
    [SerializeField] private Text subLoadingCenterMsg;
    [SerializeField] private Text subLoadingRightMsg;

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

    public void UpdateSubLoadingLeftText(string message)
    {
        this.subLoadingLeftMsg.text = message;
    }
    
    public void UpdateSubLoadingRightText(string message)
    {
        this.subLoadingRightMsg.text = message;
    }

    public void UpdateSubLoadingCenterText(PROGRESSBARLEVEL progressLevel)
    {
        this.subLoadingMsgGroup.gameObject.SetActive(true);
        this.subLoadingCenterMsg.DOKill();
        this.subLoadingCenterMsg.text = String.Empty;
        
        string fullMessage = String.Empty;
        switch (progressLevel)
        {
            case PROGRESSBARLEVEL.ONE:
                fullMessage = "....";
                break;
            case PROGRESSBARLEVEL.TWO:
                fullMessage = "...";
                break;
        }
        
        this.subLoadingCenterMsg
            .DOText(fullMessage, 4).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
    }

    public void DisableLoadingMsg()
    {
        this.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        this.gaugeBarImage.fillAmount = 0;
        this.subLoadingCenterMsg.DOKill();
        this.subLoadingCenterMsg.text = String.Empty;
        
        this.subLoadingMsgGroup.gameObject.SetActive(false);
    }
}