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
    [SerializeField] private TextMeshProUGUI loadingMsg;

    [SerializeField] private GameObject subLoadingMsgGroup;
    [SerializeField] private TextMeshProUGUI subLoadingLeftMsg;
    [SerializeField] private TextMeshProUGUI subLoadingCenterMsg;
    [SerializeField] private TextMeshProUGUI subLoadingRightMsg;

    public enum PROGRESSBARLEVEL
    {
        ONE,
        TWO
    }

    private float curProgress = 0;

    public void UpdateLoadingRatioGauge(float ratio)
    {
        float value = ratio * 100f;

        value = Mathf.Clamp(value, 0f, 100f);

        this.loadingMsg.text = (value == 0) ? "0%" : string.Format("{0:0.#}%", value);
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
            .DOText(fullMessage, 2).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
    }

    private void OnDisable()
    {
        this.gaugeBarImage.fillAmount = 0;
        this.subLoadingCenterMsg.DOKill();
        this.subLoadingCenterMsg.text = String.Empty;

        this.subLoadingMsgGroup.gameObject.SetActive(false);
    }
}
