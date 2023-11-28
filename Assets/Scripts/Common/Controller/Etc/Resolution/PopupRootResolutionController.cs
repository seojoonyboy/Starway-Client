using System;
using System.Collections;
using System.Collections.Generic;
using E7.NotchSolution;
using UnityEngine;
using UnityEngine.UI;

public class PopupRootResolutionController : MonoBehaviour
{
    [SerializeField] private RectTransform rootCanvasRect;
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private CanvasScaler canvasScaler;
    
    [SerializeField] private RectTransform popupParentRect;
    
    private Screen screen = new Screen();
    
    [SerializeField] protected float standardRatio = 1.78f;
    [SerializeField] protected float littleLongSizeLimitRatio = 2.0f;
    [SerializeField] protected float longSizeResizeLimitRatio = 2.22f;
    [SerializeField] protected float wideSizeResizeLimitRatio = 1.33f;
    
    public delegate void OnFinishedResizing(bool isSuccess);
    private OnFinishedResizing onFinishedResizingCallback;
    
    public void Open(OnFinishedResizing callback = null)
    {
        screen.width = UnityEngine.Screen.width;
        screen.height = UnityEngine.Screen.height;
        
        this.CheckScreenType();
        
        this.onFinishedResizingCallback = callback;
        Coroutine configRoutine = StartCoroutine(this.InitConfig());
    }

    private IEnumerator InitConfig()
    {
        //1. Safe Padding이 있으면 Off 해주고
        var safePadding = this.GetComponent<SafePadding>();
        if (safePadding != null) { safePadding.enabled = false; }
        
        screen.ratio = (float)Math.Round(screen.height / (float)screen.width, 2);
        
        //세로로 긴 경우
        if (this._screenType == ScreenType.LongType || this._screenType == ScreenType.ExtremeLong)
        {
            //가로 세로 비율을 9:22(2.22) 비율에 맞춘다.
            float canvasWidth = this.screen.width;
            float targetHeight = canvasWidth * this.longSizeResizeLimitRatio;
            
            if (targetHeight >= rootCanvasRect.rect.height)
                targetHeight = rootCanvasRect.rect.height;
            
            popupParentRect.anchorMin = new Vector2(0.0f, 0.5f);
            popupParentRect.anchorMax = new Vector2(1.0f, 0.5f);
            popupParentRect.sizeDelta = new Vector2(0, targetHeight);
        }
        //가로로 긴 경우
        else
        {
            popupParentRect.anchorMin = new Vector2(0.0f, 0.5f);
            popupParentRect.anchorMax = new Vector2(1.0f, 0.5f);
            popupParentRect.sizeDelta = new Vector2(
                0, 
                this.canvasScaler.referenceResolution.y
            );
            
            this.canvasScaler.matchWidthOrHeight = 1.0f;
        }
        
        yield return null;
    }
    
    protected ScreenType _screenType;
    
    private void CheckScreenType()
    {
        float screenRatio = (float)this.screen.height / this.screen.width;
        //세로로 긴 경우
        if (screenRatio > this.standardRatio)
        {
            //사이즈 조절 기준 비율보다 더 긴 경우
            this._screenType = screenRatio > this.longSizeResizeLimitRatio ? 
                ScreenType.ExtremeLong : ScreenType.LongType;
        }
        //가로로 넓은 경우
        else if(screenRatio < this.standardRatio)
        {
            //상하단바 길이 조절 기준 비율보다 더 넓은 경우
            this._screenType = screenRatio < this.wideSizeResizeLimitRatio ? 
                ScreenType.ExtremeWide : ScreenType.WideType;
        }
        //16:9 비율인 경우
        else
        {
            this._screenType = ScreenType.StandardRatio;
        }
    }

    float originalMatchWidthOrHeight = -1;

    public void ChangeMatchDependOnOrientation(bool isPortrait)
    {
        if (originalMatchWidthOrHeight == -1)
        {
            originalMatchWidthOrHeight = this.canvasScaler.matchWidthOrHeight;
        }

        if (!isPortrait)
        {
          //  if (this.canvasScaler.matchWidthOrHeight == 1f)
          //  {
                this.canvasScaler.matchWidthOrHeight = 0.6f;
          //  }
        }
        else
        {
            //    if (this.canvasScaler.matchWidthOrHeight == 0.6f)
            //    {
            this.canvasScaler.matchWidthOrHeight = originalMatchWidthOrHeight;
       //     }
        }
    }


    public enum ScreenType
    {
        StandardRatio = 0,      //기준 해상도 비율
        LongType = 1,           //세로로 긴 경우
        WideType = 2,           //가로로 넓은 경우
        ExtremeLong = 3,        //극단적으로 세로로 긴 경우
        ExtremeWide = 4,        //극단적으로 가로로 넓은 경우
    }

    public class Screen
    {
        public int width;
        public int height;
        
        public float ratio;
    }
}
