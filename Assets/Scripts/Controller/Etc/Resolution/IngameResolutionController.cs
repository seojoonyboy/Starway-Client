using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngameResolutionController : ResolutionControllerBase
{
    protected override void OnOpen()
    {
        //base.OnOpen();
        //this.AdditionalResize();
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

    protected override void ResizePaddingCanvas()
    {
        
    }
}
