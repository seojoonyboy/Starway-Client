using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GaugeBar : MonoBehaviour
{
    [SerializeField] private Image gaugeBarImage;
    [SerializeField] private RectTransform gaugeBarRect;
    
    [SerializeField] private TextMeshProUGUI loadingMsg;
    [SerializeField] private TextMeshProUGUI subLoadingMsg;
    [SerializeField] private TextMeshProUGUI headerText;

    public enum PROGRESSBARLEVEL
    {
        ONE,
        TWO
    }

    private string[] progressPool1 = new string[]
    {
        "Loading",
        "Loading.",
        "Loading..",
        "Loading..."
    };
    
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

    private void OnDisable()
    {
        this.gaugeBarImage.fillAmount = 0;
        this.subLoadingMsg.DOKill();
        this.subLoadingMsg.gameObject.SetActive(false);
    }
}
