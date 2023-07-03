using E7.NotchSolution;
using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class ResolutionController : MonoBehaviour
{
    [Tooltip("최소 기준 Ratio. 더 작아지면 상하 베젤 생성")]
    [SerializeField] private float minRatio;

    [Tooltip("최대 기준 Ratio 더 넓어지면 배경만 늘어남")] 
    [SerializeField] private float maxRatio;

    [Tooltip("배경 이미지 기준 Ratio. 기본값 1.78")] 
    [SerializeField] private float bgRatio;
    
    [SerializeField] public Canvas RootCanvas;
    [SerializeField] public Canvas UICanvas;
    [SerializeField] public Canvas BGCanvas;
    [SerializeField] public Canvas PaddingCanvas;

    [SerializeField] public SafePadding[] safePadding;

    private Screen screen = new Screen();
    
    private CanvasScaler _rootCanvasScaler;
    
    private RectTransform _uiRect;
    private RectTransform _fixedBgRect;

    public RectTransform FixedBgRect
    {
        get
        {
            return _fixedBgRect;
        }
    }

    private RectTransform _stretchedBgRect;
    
    public delegate void OnFinishedResizing(bool isSuccess);
    private OnFinishedResizing onFinishedResizingCallback;

    public bool IsTooLong => screen.ratio > this.maxRatio;
    
    public class Screen
    {
        public int width;
        public int height;
        
        public float ratio;
    }

    private bool _isOpened = false;
    private bool IsOpened
    {
        get => this._isOpened;
        set
        {
            this._isOpened = value;
        }
    }

    private bool IsSuitableRes()
    {
        return (this.minRatio <= screen.ratio) && (screen.ratio <= maxRatio);
    }

    //entry point
    public void Open(OnFinishedResizing callback = null)
    {
        this.onFinishedResizingCallback = callback;
        this.CheckOpenCondition();
        
        if(!this.IsOpened) return;
        // Coroutine configRoutine = StartCoroutine(this.InitConfig());
        this.InitConfigFunc();

        if (this.safePadding != null)
        {
#if UNITY_IOS
            if(UnityEngine.iOS.Device.generation.ToString().Contains("iPhone"))
            {
                for (int i = 0; i < safePadding.Length; i++)
                {
                    this.safePadding[i].enabled = true;
                }
            }
#endif
        }
    }

    /// <summary>
    /// 필요한 정보가 입력되었는지 확인한다.
    /// </summary>
    private void CheckOpenCondition()
    {
        if (this.minRatio == 0 || this.maxRatio == 0)
        {
            Debug.LogWarning("해상도 조절을 위한 min, max ratio가 입력되지 않았습니다!");
            this.IsOpened = false;
            return;
        }

        if (this.minRatio > this.maxRatio)
        {
            Debug.LogWarning("minRatio 값이 maxRatio보다 클 수 없습니다!");
            this.IsOpened = false;
            return;
        }

        if (this.UICanvas == null || this.PaddingCanvas == null)
        {
            Debug.LogWarning("해상도 조절 대상 Canvas 연결이 되어 있지 않습니다!");
            this.IsOpened = false;
            return;
        }

        if (this.RootCanvas == null)
        {
            Debug.LogWarning("해상도 조절 대상 RootCanvas 연결이 되어 있지 않습니다!");
            this.IsOpened = false;
            return;
        }
        this._rootCanvasScaler = this.RootCanvas.GetComponent<CanvasScaler>();

        if (this.BGCanvas == null)
        {
            Debug.LogWarning("해상도 조절 대상 BGCanvas가 존재하지 않습니다!");
        }
        else
        {
            this._fixedBgRect = BGCanvas.transform.Find("FixedBG").GetComponent<RectTransform>();
            this._stretchedBgRect = BGCanvas.transform.Find("StretchedBG").GetComponent<RectTransform>();
        }

        this._uiRect = UICanvas.GetComponent<RectTransform>();
        
        this.IsOpened = true;
    }
    
    private IEnumerator InitConfig()
    {
        //Canvas를 불러오기 전까지 한프레임 대기
        yield return new WaitForEndOfFrame();
        
        //현재 유저 해상도 비율을 계산한다.
        Debug.Log("Init Config...");
        
        screen.width = UnityEngine.Screen.width;
        screen.height = UnityEngine.Screen.height;
        
        Debug.Log($"User Screen Width : {screen.width}");
        Debug.Log($"User Screen Height : {screen.height}");

        screen.ratio = (float)Math.Round(screen.height / (float)screen.width, 2);
        
        Debug.Log($"User Screen Ratio : {screen.ratio}");

        bool isTooLong = screen.ratio > this.maxRatio;
        //minRatio ~ maxRatio 사이의 비율인 경우
        if (this.IsSuitableRes())
        {
            //Canvas Scaler만 이용하여 조절한다.
            Debug.Log("User Suitable Res...");
            
            this._uiRect.anchorMin = new Vector2(0.0f, 0.0f);
            this._uiRect.anchorMax = new Vector2(1.0f, 1.0f);

            this._uiRect.offsetMin = new Vector2(0.0f, 0.0f);
            this._uiRect.offsetMax = new Vector2(0.0f, 0.0f);
        }
        //minRatio 보다 작거나 (가로로 넓거나)
        //maxRatio 보다 크거나 (세로로 길쭉하거나)
        else
        {
            Debug.Log("User UnSuitable Res...");
            
            _rootCanvasScaler.enabled = false;
            Vector2 referenceResolution = _rootCanvasScaler.referenceResolution;
            
            this._uiRect.anchorMin = new Vector2(0.5f, 0.5f);
            this._uiRect.anchorMax = new Vector2(0.5f, 0.5f);
            
            //세로로 길쭉한 경우
            if (isTooLong)
            {
                //RootCanvas Scaler의 Reference Resolution을 1080 * 2397 (2.22)로 세팅한다.
                referenceResolution = new Vector2(1080, 2397);
            }
            //가로로 넓은 경우
            else
            {
                //RootCanvas Scaler의 Reference Resolution을 1080 * 1920 (1.78)로 세팅한다.
                referenceResolution = new Vector2(1080, 1920);
            }

            _rootCanvasScaler.referenceResolution = referenceResolution;
            _rootCanvasScaler.enabled = true;
            
            this.ResizeUnsuitableRect(isTooLong);
        }
        this.ResizeBgRect(isTooLong);
        this.onFinishedResizingCallback?.Invoke(this.IsOpened);
    }

    private void InitConfigFunc()
    {
        //현재 유저 해상도 비율을 계산한다.
        Debug.Log("Init Config...");

        screen.width = UnityEngine.Screen.width;
        screen.height = UnityEngine.Screen.height;

        Debug.Log($"User Screen Width : {screen.width}");
        Debug.Log($"User Screen Height : {screen.height}");

        screen.ratio = (float)Math.Round(screen.height / (float)screen.width, 2);

        Debug.Log($"User Screen Ratio : {screen.ratio}");

        bool isTooLong = screen.ratio > this.maxRatio;
        //minRatio ~ maxRatio 사이의 비율인 경우
        if (this.IsSuitableRes())
        {
            //Canvas Scaler만 이용하여 조절한다.
            Debug.Log("User Suitable Res...");

            this._uiRect.anchorMin = new Vector2(0.0f, 0.0f);
            this._uiRect.anchorMax = new Vector2(1.0f, 1.0f);

            this._uiRect.offsetMin = new Vector2(0.0f, 0.0f);
            this._uiRect.offsetMax = new Vector2(0.0f, 0.0f);
        }
        //minRatio 보다 작거나 (가로로 넓거나)
        //maxRatio 보다 크거나 (세로로 길쭉하거나)
        else
        {
            Debug.Log("User UnSuitable Res...");

            _rootCanvasScaler.enabled = false;
            Vector2 referenceResolution = _rootCanvasScaler.referenceResolution;

            this._uiRect.anchorMin = new Vector2(0.5f, 0.5f);
            this._uiRect.anchorMax = new Vector2(0.5f, 0.5f);

            //세로로 길쭉한 경우
            if (isTooLong)
            {
                //RootCanvas Scaler의 Reference Resolution을 1080 * 2397 (2.22)로 세팅한다.
                referenceResolution = new Vector2(1080, 2397);
            }
            //가로로 넓은 경우
            else
            {
                //RootCanvas Scaler의 Reference Resolution을 1080 * 1920 (1.78)로 세팅한다.
                referenceResolution = new Vector2(1080, 1920);
            }

            _rootCanvasScaler.referenceResolution = referenceResolution;
            _rootCanvasScaler.enabled = true;

            this.ResizeUnsuitableRect(isTooLong);
        }
        this.ResizeBgRect(isTooLong);
        this.onFinishedResizingCallback?.Invoke(this.IsOpened);
    }

    /// <summary>
    /// UICanvas 조절
    /// minRatio ~ maxRatio 이외의 영역에 대한 조절 (후보정)
    /// </summary>
    /// <param name="isTooLong">세로로 지나치게 긴 상황인지?</param>
    private void ResizeUnsuitableRect(bool isTooLong)
    {
        Vector2 referenceResolution = _rootCanvasScaler.referenceResolution;
        
        if (isTooLong)
        {
            int targetHeight = (int)Math.Round(referenceResolution.x * this.maxRatio);
            this._uiRect.sizeDelta = new Vector2(referenceResolution.x, targetHeight);

            float height = PaddingCanvas.rootCanvas.GetComponent<RectTransform>().rect.height;
            float paddingHeight = (height - targetHeight) / 2.0f;
            RectTransform paddingTopRect =
                this.PaddingCanvas.transform.Find("PaddingTop").GetComponent<RectTransform>();
            RectTransform paddingBottomRect = 
                this.PaddingCanvas.transform.Find("PaddingBottom").GetComponent<RectTransform>();
            paddingTopRect.sizeDelta = new Vector2(0, paddingHeight);
            paddingBottomRect.sizeDelta = new Vector2(0, paddingHeight);
                
            PaddingCanvas.gameObject.SetActive(true);
        }
        else if (screen.ratio < this.minRatio)
        {
            UICanvas.rootCanvas.GetComponent<CanvasScaler>().enabled = false;
            
            float targetWidth = (float)(Math.Round(screen.height / this.bgRatio, 2));
            this._uiRect.sizeDelta = new Vector2(targetWidth, screen.height);
            
            PaddingCanvas.gameObject.SetActive(false);
        }
        //알 수 없는 상황
        else { }
    }

    /// <summary>
    /// BGCanvas 조절
    /// </summary>
    /// <param name="isTooLong"></param>
    private void ResizeBgRect(bool isTooLong)
    {
        if (isTooLong)
        {
            float uiCanvasWidth = this._uiRect.rect.width;
            float ragetHeight = this.bgRatio * uiCanvasWidth;
            this._fixedBgRect.sizeDelta = new Vector2(uiCanvasWidth, ragetHeight);
        }
        else
        {
            float uiCanvasHeight = this._uiRect.rect.height;
            
            float targetWidth = (float)(Math.Round(uiCanvasHeight / this.bgRatio, 2));
            this._fixedBgRect.sizeDelta = new Vector2(targetWidth, uiCanvasHeight);
            
            RectTransform paddingBottomRect = 
                this.PaddingCanvas.transform.Find("PaddingBottom").GetComponent<RectTransform>();
            this._stretchedBgRect.offsetMin = new Vector2(0, paddingBottomRect.rect.height);
        }
    }

    public void AdditionallyResizeGameSceneCanvas()
    {
        if (this.IsTooLong)
        {
            this._uiRect.anchorMin = new Vector2(0.5f, 0.5f);
            this._uiRect.anchorMax = new Vector2(0.5f, 0.5f);
            this._uiRect.sizeDelta = new Vector2(0, 0);
            
            Vector2 referenceResolution = _rootCanvasScaler.referenceResolution;
            int targetHeight = (int)Math.Round(referenceResolution.x * this.maxRatio);
            this._uiRect.sizeDelta = new Vector2(referenceResolution.x, targetHeight);

            float height = PaddingCanvas.rootCanvas.GetComponent<RectTransform>().rect.height;
            float paddingHeight = (height - targetHeight) / 2.0f;
        }
        else
        {
            this._uiRect.offsetMin = new Vector2(0, 0);
            this._uiRect.offsetMax = new Vector2(0, 0);
            this._uiRect.anchorMin = new Vector2(0, 0);
            this._uiRect.anchorMax = new Vector2(1, 1);
            this._uiRect.sizeDelta = new Vector2(0, 0);
        }
    }

    //추가 보정
    public void AdditionallyResizeLobbySceneCanvas(Transform[] targetRects)
    {
        //가로로 넓은 경우
        if (!IsSuitableRes() && !this.IsTooLong)
        {
            foreach (var target in targetRects)
            {
                RectTransform rect = target.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(screen.width, rect.sizeDelta.y);
            }
        }
        //세로로 긴 경우
        else if (!IsSuitableRes() && this.IsTooLong)
        {
            float uiCanvasHeight = this._uiRect.rect.height;
            
            float targetWidth = (float)(Math.Round(uiCanvasHeight / this.bgRatio, 2));
            this._fixedBgRect.sizeDelta = new Vector2(targetWidth, uiCanvasHeight);
            
            RectTransform paddingBottomRect = 
                this.PaddingCanvas.transform.Find("PaddingBottom").GetComponent<RectTransform>();
            this._stretchedBgRect.offsetMin = new Vector2(0, paddingBottomRect.rect.height);
        }
    }

    public void AdditionallyResizeIngameSceneCanvas()
    {
        if (!IsSuitableRes() && !this.IsTooLong)
        {
            this._uiRect.sizeDelta = new Vector2(screen.width, screen.height);
        }
    }
}