using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GaugeBar : MonoBehaviour
{
    [SerializeField] private Image gaugeBarImage;
    [SerializeField] private RectTransform gaugeBarRect;
    
    [SerializeField] private Text loadingMsg;
    [SerializeField] private Text headerText;

    private float curProgress = 0;

    public float padding = 24.0f;
    public float innerGaugeWidth = 870;
    public float innerGaugeHeight = 68.7f;
    
    public void StartLoadingGauge(string msg = null)
    {
        this.gaugeBarImage.fillAmount = 0;
        this.curProgress = -1;

        if (!string.IsNullOrEmpty(msg)) loadingMsg.text = msg;
    }

    public void UpdateLoadingGauge(float progress)
    {
        progress = Mathf.Clamp01(progress);
        if (this.curProgress < progress)
        {
            this.curProgress = progress;
        }

        this.loadingMsg.text = this.curProgress.ToString("0.#%");
        //this.gaugeBarRect.sizeDelta = new Vector2(progress * innerGaugeWidth, innerGaugeHeight);
        this.gaugeBarImage.fillAmount = progress;
    }

    
    public void UpdateLoadingRatioGauge(float ratio)
    {
        this.loadingMsg.text = ratio.ToString("0.#%");
        //  this.gaugeBarRect.sizeDelta = new Vector2(ratio * innerGaugeWidth, innerGaugeHeight);
        this.gaugeBarImage.fillAmount = ratio;
    }

    private void OnDisable()
    {
     //   this.gaugeBarRect.sizeDelta = new Vector2(innerGaugeWidth, innerGaugeHeight);
        this.gaugeBarImage.fillAmount = 0;
    }
}
