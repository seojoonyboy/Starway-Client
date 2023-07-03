using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopupRootResolutionController : MonoBehaviour
{
    [Tooltip("최대 기준 Ratio 더 넓어지면 배경만 늘어남")] 
    [SerializeField] private float maxRatio;

    [Tooltip("배경 이미지 기준 Ratio. 기본값 1.78")] 
    [SerializeField] private float minRatio;

    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private CanvasScaler canvasScaler;
    
    private Screen screen = new Screen();
    
    public delegate void OnFinishedResizing(bool isSuccess);
    private OnFinishedResizing onFinishedResizingCallback;
    
    public void Open(OnFinishedResizing callback = null)
    {
        this.onFinishedResizingCallback = callback;
        Coroutine configRoutine = StartCoroutine(this.InitConfig());
    }

    public void SetNotch(float value)
    {
        SBDebug.Log("value = " + value);
        this.canvasRect.offsetMin = new Vector2(this.canvasRect.offsetMin.x, value);
        this.canvasRect.offsetMax = new Vector2(this.canvasRect.offsetMax.x, -value);
    }

    private IEnumerator InitConfig()
    {
        screen.width = UnityEngine.Screen.width;
        screen.height = UnityEngine.Screen.height;

        screen.ratio = (float)Math.Round(screen.height / (float)screen.width, 2);

      //  this.canvasRect.anchorMin = new Vector2(0.5f, 0.5f);
      //  this.canvasRect.anchorMax = new Vector2(0.5f, 0.5f);
        
        if (this.IsSuitableRes())
        {
            Debug.Log("PopupRootResolutionController Suitable Res...");
        }
        else
        {
            bool isTooLong = screen.ratio > this.maxRatio;
            if (isTooLong)
            {
             //   this.canvasRect.sizeDelta = new Vector2(1080, 1920);
            }
            else
            {
                //저해상도 대응 [ex. iPhone SE]
                /*if (this.screen.width < 1080)
                {
                    this.canvasScaler.referenceResolution = new Vector2(1080f, 2160f);
                    this.canvasScaler.matchWidthOrHeight = 0;
                }*/
                if (this.screen.ratio <= 1.77f)
                {
                    this.canvasScaler.referenceResolution = new Vector2(1080f, 2160f);
                    this.canvasScaler.matchWidthOrHeight = 1;
                }
                else
                {
                    this.canvasScaler.referenceResolution = new Vector2(screen.width, screen.height);
                    this.canvasScaler.matchWidthOrHeight = 1;
                }
            }
            Debug.Log("PopupRootResolutionController UnSuitable Res...");
        }
        yield return null;
    }
    
    private bool IsSuitableRes()
    {
        return (this.minRatio <= screen.ratio) && (screen.ratio <= maxRatio);
    }

    public class Screen
    {
        public int width;
        public int height;
        
        public float ratio;
    }
}
