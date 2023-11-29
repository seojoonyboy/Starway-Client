using System;
using E7.NotchSolution;
using UnityEngine;
using UnityEngine.UI;

public class ResolutionControllerBase : MonoBehaviour
{
    [Header("기준 값")]
    [SerializeField] protected float standardRatio = 1.78f;
    [SerializeField] protected float littleLongSizeLimitRatio = 2.0f;
    [SerializeField] protected float longSizeResizeLimitRatio = 2.22f;
    [SerializeField] protected float wideSizeResizeLimitRatio = 1.33f;

    [Header("Canvas 관련")]
    [SerializeField] protected Canvas _rootCanvas;               //최상단 Canvas
    [SerializeField] protected Canvas _rearCanvas;        //Width Height 모두 Stretch
    [SerializeField] protected Canvas _frontCanvas;        //Width Stretch (다시 상단, 하단 기준 나눌 예정)
    [SerializeField] protected Canvas _standardRatioFixedCanvas; //기준 해상도로 크기 고정
    [SerializeField] protected Canvas _paddingCanvas;            //대응 해상도 이상 넘어갔을때 패딩용 캔버스
    [SerializeField] protected CanvasScaler _rootCanvasScaler;
    
    [SerializeField] protected RectTransform uiRect;
    [SerializeField] protected RectTransform paddingBottom, paddingTop;
    
    private float _uiRectHeight;
    private float _fullStretchCanvasHeight;

    public Canvas RootCanvas => this._rootCanvas;
    public Canvas RearCanvas => this._rearCanvas;
    public Canvas FrontCanvas => this._frontCanvas;
    public Canvas StandardRatioFixedCanvas => this._standardRatioFixedCanvas;
    public Canvas PaddingCanvas => this._paddingCanvas;

    public CanvasScaler RootCanvasScaler => this._rootCanvasScaler;


    protected ScreenType _screenType;

    public ScreenType GetScreenType()
    {
        return this._screenType;
    }
    
    private void Start()
    {
        
    }

    public void Open(Action onComplete = null)
    {
        this.CheckScreenType();
        this.ResizeRearCanvas();
        this.ResizeFrontCanvas();
        
        onComplete?.Invoke();
        this.OnOpen();
    }

    public float GetPaddingHeight
    {
        get
        {
            if (_paddingCanvas.gameObject.activeInHierarchy)
            {
                return this.paddingBottom.sizeDelta.y;
            }
            else
            {
                return 0f;
            }
        }
    }

    private void CheckScreenType()
    {
        float screenRatio = (float)Screen.height / Screen.width;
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

    protected virtual void OnOpen()
    {
        // this.ResizePaddingCanvas();
    }

    private void ResizeRearCanvas()
    {
        //1. Safe Padding이 있으면 Off 해주고
        var safePadding = this._rearCanvas.GetComponent<SafePadding>();
        if (safePadding != null) { safePadding.enabled = false; }
        
        //세로로 긴 경우
        if ((this._screenType == ScreenType.LongType) || (this._screenType == ScreenType.ExtremeLong))
        {
            RectTransform canvasRect = this._rearCanvas.GetComponent<RectTransform>();
            float canvasWidth = Screen.width;
            float targetHeight = canvasWidth * this.longSizeResizeLimitRatio;
            
            if (targetHeight >= _rootCanvas.GetComponent<RectTransform>().rect.height)
                targetHeight = _rootCanvas.GetComponent<RectTransform>().rect.height;
            
        /*    canvasRect.anchorMin = new Vector2(0.0f, 0.5f);
            canvasRect.anchorMax = new Vector2(1.0f, 0.5f);
            canvasRect.anchoredPosition = new Vector2(0.0f, 0.0f);
            canvasRect.sizeDelta = new Vector2(0, targetHeight);*/
        }
        //가로로 긴 경우
        else if (this._screenType == ScreenType.WideType || this._screenType == ScreenType.ExtremeWide) { }
        else { }
        
        // float refWidth = this._rootCanvasScaler.referenceResolution.x;
        // float targetHeight = (float)(Screen.height * refWidth) / Screen.width;
        
        if (safePadding != null) { safePadding.enabled = true; }
    }

    private void ResizeFrontCanvas()
    {
        //1. Safe Padding이 있으면 Off 해주고
        var safePadding = this._frontCanvas.GetComponent<SafePadding>();
        if (safePadding != null) { safePadding.enabled = false; }
        
        //세로로 긴 경우
        if (this._screenType == ScreenType.LongType || this._screenType == ScreenType.ExtremeLong)
        {
            RectTransform canvasRect = this._frontCanvas.GetComponent<RectTransform>();
            
            //가로 세로 비율을 9:22(2.22) 비율에 맞춘다.
            float canvasWidth = Screen.width;
            float targetHeight = canvasWidth * this.longSizeResizeLimitRatio;
            
            if (targetHeight >= _rootCanvas.GetComponent<RectTransform>().rect.height)
                targetHeight = _rootCanvas.GetComponent<RectTransform>().rect.height;
            
          /*  canvasRect.anchorMin = new Vector2(0.0f, 0.5f);
            canvasRect.anchorMax = new Vector2(1.0f, 0.5f);
            canvasRect.anchoredPosition = new Vector2(0.0f, 0.0f);
            canvasRect.sizeDelta = new Vector2(0, targetHeight);
            
            this._uiRectHeight = targetHeight;*/
        }
        //가로로 긴 경우
        else if (this._screenType == ScreenType.WideType || this._screenType == ScreenType.ExtremeWide)
        {
            this._rootCanvasScaler.matchWidthOrHeight = 1.0f;
        }
        else
        {
            float targetWidth = 0;
            float targetHeight = Screen.height;
          //  this.uiRect.sizeDelta = new Vector2(targetWidth, targetHeight);
        }
        
        if (safePadding != null) { safePadding.enabled = true; }
    }

    protected virtual void ResizePaddingCanvas()
    {
        //세로로 긴 경우
        if (this._screenType == ScreenType.LongType || this._screenType == ScreenType.ExtremeLong)
        {
            this._paddingCanvas.gameObject.SetActive(true);
                
            //가로 세로 비율을 9:22(2.22) 비율에 맞춘다.
            float targetHeight = (float)(this._fullStretchCanvasHeight - this._uiRectHeight) / 2.0f;
            this.paddingBottom.sizeDelta = new Vector2(0, targetHeight);
            this.paddingTop.sizeDelta = new Vector2(0, targetHeight);
        }
        //가로로 긴 경우
        else if (this._screenType == ScreenType.WideType || this._screenType == ScreenType.ExtremeWide)
        {
            this._paddingCanvas.gameObject.SetActive(false);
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
}
