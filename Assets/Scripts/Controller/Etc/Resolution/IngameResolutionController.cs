using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IngameResolutionController : ResolutionControllerBase
{
    [SerializeField] private Canvas dimmedCanvas;
    [SerializeField] private Canvas highlightCanvas;
    [SerializeField] private Transform dimmedSkillDesc;
    
    protected override void OnOpen()
    {
        base.OnOpen();
        
        //this.AdditionalResize();
        this.InitDimmedCanvas();
        this.InitHighlightCanvas();
    }

    private void AdditionalResize()
    {
        if (this._screenType == ScreenType.LongType || this._screenType == ScreenType.ExtremeLong)
        {
            // this.uiRect.anchorMin = new Vector2(0.5f, 0.5f);
            // this.uiRect.anchorMax = new Vector2(0.5f, 0.5f);
            // this.uiRect.sizeDelta = new Vector2(0, 0);
            //
            // Vector2 referenceResolution = _rootCanvasScaler.referenceResolution;
            // int targetHeight = (int)Math.Round(referenceResolution.x * this.longSizeResizeLimitRatio);
            // this.uiRect.sizeDelta = new Vector2(referenceResolution.x, targetHeight);
            //
            // float height = PaddingCanvas.rootCanvas.GetComponent<RectTransform>().rect.height;
            // float paddingHeight = (height - targetHeight) / 2.0f;
        }
        else
        {
            this.uiRect.offsetMin = new Vector2(0, 0);
            this.uiRect.offsetMax = new Vector2(0, 0);
            this.uiRect.anchorMin = new Vector2(0, 0);
            this.uiRect.anchorMax = new Vector2(1, 1);
            this.uiRect.sizeDelta = new Vector2(0, 0);
            this._rootCanvasScaler.matchWidthOrHeight = 1.0f;
        }
    }

    protected override void ResizePaddingCanvas() { }

    private void InitDimmedCanvas()
    {
        CanvasScaler canvasScaler = this.dimmedCanvas.GetComponent<CanvasScaler>();
        if (this._screenType == ScreenType.LongType || this._screenType == ScreenType.ExtremeLong)
        {
            this.dimmedSkillDesc.localPosition = new Vector3(0, 500);
            this._rootCanvasScaler.matchWidthOrHeight = 0.0f;
            
            canvasScaler.referenceResolution = new Vector2(1152, 2048);
        }
        else
        {
            double standardRatio = Math.Round(this.standardRatio, 2);
            double currentRatio = Math.Round((float)Screen.width / Screen.height, 2);

            if (standardRatio <= currentRatio)
            {
                canvasScaler.matchWidthOrHeight = 0.0f;
                
                this.dimmedSkillDesc.localPosition = new Vector3(0, 600);
            }
            else
            {
                canvasScaler.referenceResolution = Screen.width < 1080f ? 
                    new Vector2(1080f, 1920f) : 
                    new Vector2(Screen.width, Screen.height);
                canvasScaler.matchWidthOrHeight = 1.0f;
                
                this.dimmedSkillDesc.localPosition = new Vector3(0, 450);
            }
        }
    }

    private void InitHighlightCanvas()
    {
        CanvasScaler canvasScaler = this.highlightCanvas.GetComponent<CanvasScaler>();
        if (this._screenType == ScreenType.LongType || this._screenType == ScreenType.ExtremeLong)
        {
            this.dimmedSkillDesc.localPosition = new Vector3(0, 500);
            this._rootCanvasScaler.matchWidthOrHeight = 0.0f;
            
            canvasScaler.referenceResolution = new Vector2(1152, 2048);
        }
        else
        {
            double standardRatio = Math.Round(this.standardRatio, 2);
            double currentRatio = Math.Round((float)Screen.width / Screen.height, 2);

            if (standardRatio <= currentRatio)
            {
                canvasScaler.matchWidthOrHeight = 0.0f;
            }
            else
            {
                canvasScaler.referenceResolution = Screen.width < 1080f ? 
                    new Vector2(1080f, 1920f) : 
                    new Vector2(Screen.width, Screen.height);
                canvasScaler.matchWidthOrHeight = 1.0f;
            }
        }
    }
}
