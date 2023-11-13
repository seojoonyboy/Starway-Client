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

    protected override void ResizePaddingCanvas() { }

    protected override void OnOpen()
    {
        base.OnOpen();
        
        //가로로 긴 경우
        if (this._screenType == ScreenType.WideType || 
            this._screenType == ScreenType.ExtremeWide)
        {
            this.RootCanvasScaler.matchWidthOrHeight = 1.0f;
        }
        //세로로 긴 경우
        else
        {
            this.RootCanvasScaler.matchWidthOrHeight = 0.0f;
        }
    }

    public void SetBackground(Texture2D texture)
    {
        this.fixedRatioBackgroundObj.GetComponent<RawImage>().color = Color.white;
        this.fixedRatioTitleRect.GetComponent<Image>().color = Color.white;

        RawImage image = this.fixedRatioBackgroundObj.GetComponent<RawImage>();
        image.texture = texture;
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
