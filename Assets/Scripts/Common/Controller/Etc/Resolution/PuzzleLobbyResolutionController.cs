using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleLobbyResolutionController : ResolutionControllerBase
{
    [SerializeField] private RectTransform backgroundRect;

    protected override void OnOpen()
    {
        base.OnOpen();        
    }

    protected override void ResizePaddingCanvas() { }

    private void ResizeBackgroundImage()
    {
        //세로로 긴 경우
        if (this._screenType == ScreenType.LongType || this._screenType == ScreenType.ExtremeLong)
        {
            if (Screen.width < 1920)
            {
                this.backgroundRect.GetComponent<RawImage>().SetNativeSize();
            }
            else
            {
                //가로 세로 비율을 9:22(2.22) 비율에 맞춘다.
                float targetWidth = Screen.width;
                float targetHeight = targetWidth * this.longSizeResizeLimitRatio;
                this.backgroundRect.sizeDelta = new Vector2(targetWidth, targetHeight);
            }
        }
        //가로로 긴 경우
        else if (this._screenType == ScreenType.WideType || this._screenType == ScreenType.ExtremeWide)
        {
            float targetWidth = Screen.width;
            float targetHeight = 1920f;
            this.backgroundRect.sizeDelta = new Vector2(targetWidth, targetHeight);
        }
    }

}
