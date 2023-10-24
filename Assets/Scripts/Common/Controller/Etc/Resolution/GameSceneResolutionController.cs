using Coffee.UIEffects;
using Snowballs.Client.Scene;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameSceneResolutionController : ResolutionControllerBase
{
    [Header("GameScene SerializeField")]
    [SerializeField] private GameObject fixedRatioBackgroundObj;
    [SerializeField] private RectTransform fixedRatioBackgroundRect;

    [SerializeField] private RectTransform fixedRatioTitleRect;

    public static GameSceneResolutionController instance = null;

    private void Awake()
    {
        instance = this;
    }

    protected override void OnOpen()
    {
        base.OnOpen();
        
        // this.ResizeUICanvas();
        // this.ResizePaddingCanvas();
    }

    public void SetBackground(Texture2D texture)
    {
        this.fixedRatioBackgroundObj.GetComponent<RawImage>().color = Color.white;
        this.fixedRatioTitleRect.GetComponent<Image>().color = Color.white;

        RawImage image = this.fixedRatioBackgroundObj.GetComponent<RawImage>();
        image.texture = texture;
        image.SetNativeSize();
        
        //일단 기준 크기까지 늘린다. [비율을 유지하면서 1920까지..]
        float _targetWidth = 1920f;
        float _targetHeight = (float)(image.texture.height * _targetWidth) / image.texture.width;
        image.GetComponent<RectTransform>().sizeDelta = new Vector2(_targetWidth, _targetHeight);

        if (this._screenType == ScreenType.LongType || this._screenType == ScreenType.ExtremeLong)
        {
            float wideStretchedCanvasHeight = this._wideStretchCanvas.GetComponent<RectTransform>().sizeDelta.y;
            //가로 세로 비율을 9:22(2.22) 비율에 맞춘다.
            float targetWidth = (float)(image.mainTexture.width * wideStretchedCanvasHeight) / image.mainTexture.height;
            float targetHeight = wideStretchedCanvasHeight;
            image.GetComponent<RectTransform>().sizeDelta = 
                new Vector2(targetWidth, targetHeight);
        }
        this.fixedRatioTitleRect.sizeDelta = new Vector2(0, FullStretchCanvas.GetComponent<RectTransform>().rect.height);
    }

    public void SetBackground(Texture2D texture, Vector2 sizeDelta)
    {
        this.SetBackground(texture);
        this.fixedRatioBackgroundRect.sizeDelta = sizeDelta;
    }

    public void ActiveBackground()
    {
        this.fixedRatioBackgroundObj.SetActive(true);
    }

    public void DeactiveBackground()
    {
        this.fixedRatioBackgroundObj.SetActive(false);
        this.fixedRatioTitleRect.gameObject.SetActive(false);
    }

    public void DeativePadding()
    {
        this.PaddingCanvas.gameObject.SetActive(false);
    }

    public void SetBackgroundDark()
    {
        this.fixedRatioBackgroundObj.GetComponent<RawImage>().color = Color.black;
        this.fixedRatioTitleRect.GetComponent<Image>().color = Color.black;
    }
}
