using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RhythmLobbyResolutionController : ResolutionControllerBase
{
    [SerializeField] private RectTransform backgroundRect;

    protected override void OnOpen()
    {
        base.OnOpen();

        //  this.ResizeBackgroundImage();
    }

    protected override void ResizePaddingCanvas() { }

    private void ResizeBackgroundImage()
    {
        //���η� �� ���
        if (this._screenType == ScreenType.LongType || this._screenType == ScreenType.ExtremeLong)
        {
            if (Screen.width < 1920)
            {
                this.backgroundRect.GetComponent<RawImage>().SetNativeSize();
            }
            else
            {
                //���� ���� ������ 9:22(2.22) ������ �����.
                float targetWidth = Screen.width;
                float targetHeight = targetWidth * this.longSizeResizeLimitRatio;
                this.backgroundRect.sizeDelta = new Vector2(targetWidth, targetHeight);
            }
        }
        //���η� �� ���
        else if (this._screenType == ScreenType.WideType || this._screenType == ScreenType.ExtremeWide)
        {
            float targetWidth = Screen.width;
            float targetHeight = 1920f;
            this.backgroundRect.sizeDelta = new Vector2(targetWidth, targetHeight);
        }
    }
}
