using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IngameResolutionController : ResolutionControllerBase
{
    protected override void OnOpen()
    {
        base.OnOpen();
        this.AdditionalResize();
    }

    private void AdditionalResize()
    {
        if (this._screenType == ScreenType.LongType || this._screenType == ScreenType.ExtremeLong)
        {
            this.uiRect.anchorMin = new Vector2(0.5f, 0.5f);
            this.uiRect.anchorMax = new Vector2(0.5f, 0.5f);
            
            Vector2 referenceResolution = _rootCanvasScaler.referenceResolution;
            int targetHeight = (int)Math.Round(referenceResolution.x * this.longSizeResizeLimitRatio);
            
            //Note.
            //Screen Space Camera 설정인 경우, reference resolution 에 따라 Rect 사이즈가 강제된다.
            //따라서, 현재 Screen Size로 reference resolution 를 설정해줘서 Rect 사이즈를 일치시켜 준다.
            this._rootCanvasScaler.referenceResolution = new Vector2(Screen.width, Screen.height);
            // this.uiRect.sizeDelta = new Vector2(referenceResolution.x, Screen.safeArea.height);
            
            var safeArea = Screen.safeArea;
            Vector2 minAnchor = safeArea.position;
            Vector2 maxAnchor = minAnchor + safeArea.size;

            minAnchor.x /= Screen.width;
            minAnchor.y /= Screen.height;
            maxAnchor.x /= Screen.width;
            maxAnchor.y /= Screen.height;

            this.uiRect.anchorMin = minAnchor;
            this.uiRect.anchorMax = maxAnchor;
            this.uiRect.sizeDelta = Vector2.zero;
            
            // float height = PaddingCanvas.rootCanvas.GetComponent<RectTransform>().rect.height;
            // float paddingHeight = (height - targetHeight) / 2.0f;
            // this.paddingBottom.sizeDelta = new Vector2(0, paddingHeight);
            // this.paddingTop.sizeDelta = new Vector2(0, paddingHeight);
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
        
        this.PaddingCanvas.gameObject.SetActive(false);
    }
}
