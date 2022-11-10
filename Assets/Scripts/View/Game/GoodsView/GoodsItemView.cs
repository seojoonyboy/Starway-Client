using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.view;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 각각의 재화 아이콘에 대한 View
/// </summary>
public class GoodsItemView : View
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private GraphicRaycaster raycaster;
    [SerializeField] private Button button;
    [SerializeField] private GameObject plusIcon;

    public void ToggleButton(bool isOn)
    {
        if(this.plusIcon  != null)
        {
            this.plusIcon.SetActive(isOn);
        }        
        this.button.interactable = isOn;
    }

    public void ToggleCanvasOverridingSort(bool isOn)
    {
        this.canvas.overrideSorting = isOn;
    }

    public void ToggleGraphicRaycaster(bool isOn)
    {
        this.raycaster.enabled = isOn;
    }
}
