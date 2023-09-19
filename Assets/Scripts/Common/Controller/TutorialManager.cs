using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.presenter;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private VideoPlayer tutorialVideoPlayer;
    [SerializeField] private RawImage targetVideoTexture;
    [SerializeField] private GameObject fullSizeTutorial;

    [SerializeField] private GameObject skipButtonObj;
    [SerializeField] private TextMeshProUGUI skipButtonText;
    
    private bool isOpened = false;
    private Coroutine prepareVideoCoroutine = null;

    private TutorialRecord _tutorialRecord;

    [Header("Tutorial")]
    [SerializeField] private GameObject maskCanvas;                     //SWIK : 튜토리얼용 마스크 캔버스
    [SerializeField] private GameObject textUICanvas;                   //SWIK : 튜토리얼용 텍스트 캔버스
    [SerializeField] private TextMeshProUGUI textUICanvasText;          //SWIK : 튜토리얼용 텍스트 컴포넌트
    [SerializeField] private GameObject softMask;                       //SWIK : 튜토리얼용 SoftMask [Punch용 이미지]
    [SerializeField] private GameObject dimmedObj;                      //SWIK : 튜토리얼용 Dimmed GameObject [화면 Dimmed용]
    [SerializeField] private RectTransform softMaskRect;                //SWIK : 튜토리얼용 SoftMask Rect [Punch용 이미지]
    
    private List<Dictionary<string, object>> tutorialCommonDict;        //SWIK
    private List<Dictionary<string, object>> tutorialTypeDict;          //SWIK
    private List<Dictionary<string, object>> tutorialLocaleDict;        //SWIK
    
    public void Open(Action cb)
    {
        bool res = this.LoadTutorialRecordFile();
        if (!res)
        {
            cb?.Invoke();
            return;
        }
        
        this.prepareVideoCoroutine = CoroutineTaskManager.AddTask(this.PrepareVideo(cb));
        this.isOpened = true;

        //튜토리얼 강제 비활성화
        //test code
        // this.isOpened = false;
        //end test code
        
        // this.TestCode();

        //TODO : Project 분기 처리
        bool isIkonProject = true;
        if (isIkonProject)
        {
            this.OpenIkonTutorial();
        }
        
        cb?.Invoke();
    }

    public void OpenIkonTutorial()
    {
        MakeDummyTutorials();
        
        void MakeDummyTutorials()
        {
            this.tutorialCommonDict = CSVReader.Read("Tutorial/TutorialCommon");
            this.tutorialTypeDict = CSVReader.Read("Tutorial/TutorialType");
            this.tutorialLocaleDict = CSVReader.Read("Tutorial/TutorialLocale");
        }
    }

    public void PlayTutorial(int tutorialType)
    {
        //TODO 뒤로가기 기능 차단
        
        var tutorialSet = this.GetTutorialCommonDict(tutorialType);
        this.Run(tutorialSet).Forget();
    }

    private async UniTask Run(List<Dictionary<string, object>> set)
    {
        foreach (Dictionary<string, object> row in set)
        {
            await WaitClick(row);
        }
    }

    private async UniTask WaitClick(Dictionary<string, object> commonData)
    {
        if(!this.maskCanvas.activeSelf) this.maskCanvas.SetActive(true);
        
        this.HighlightTarget(commonData);
        
        string contextCode = commonData["TutorialText"].ToString();
        var targetLocale = this.tutorialLocaleDict
            .Find(x => x["Code"].ToString() == contextCode);
        
        CancellationTokenSource cancelTextAnimToken = new CancellationTokenSource();
        TextTyping(targetLocale["KoKR"].ToString(), cancelTextAnimToken);

        SBDebug.Log("SJW TutorialManager CommonData : " + commonData["Code"].ToString());
        
        //화면 터치 대기 (아무곳이나)
        await UniTask.WaitUntil(() => Input.anyKeyDown);
        cancelTextAnimToken.Cancel();
        this.textUICanvas.gameObject.SetActive(true);
        SBDebug.Log("화면 터치 1차 발생 !");
        
        //Text Animation을 즉시 중단시키고, Text를 모두 보여준다.
        await UniTask.Delay(TimeSpan.FromSeconds(0.2f));

        //한번 더 화면을 터치하면 다음 단계로 넘어간다
        await UniTask.WaitUntil(() => Input.anyKeyDown);
        SBDebug.Log("화면 터치 2차 발생 !");
    }

    private void HighlightTarget(Dictionary<string, object> commonRowData)
    {
        string tutorialTypeCode = commonRowData["TutorialType"].ToString();
        Dictionary<string, object> targetTutorialType = this.GetTargetTutorialType(tutorialTypeCode);
        
        if(targetTutorialType == null) return;
        string targetSceneName = targetTutorialType["ContentLink"].ToString();
        
        string gameObjectPath = TutorialPath.GetPath(targetSceneName, commonRowData["Target"].ToString());
        var targetGameObj = GameObject.Find(gameObjectPath);
        
        this.ResizeSoftMaskRect(targetGameObj);
        
        SBDebug.Log(gameObjectPath);
    }

    private async UniTask TextTyping(string context, CancellationTokenSource token)
    {
        this.textUICanvas.gameObject.SetActive(true);
        
        string subText = string.Empty;
        for (int i = 0; i < context.Length; i++)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(0.1f));
            
            subText += context.Substring(0, i);
            this.textUICanvasText.text = subText;

            subText = string.Empty;
            
            token.Token.ThrowIfCancellationRequested();
        }
    }
    
    private List<Dictionary<string, object>> GetTutorialCommonDict(int tutorialType)
    {
        var result = this.tutorialCommonDict
            .FindAll(x => x["TutorialType"].ToString() == tutorialType.ToString());
        return result;
    }

    private Dictionary<string, object> GetTargetTutorialType(string code)
    {
        foreach (Dictionary<string, object> row in this.tutorialTypeDict)
        {
            if (row["Code"].ToString() == code)
            {
                return row;
            }
        }
        return null;
    }

    /// <summary>
    /// targetObj 크기에 맞추어 Rect Size를 재조정 해준다. [highlight 영역 지정]
    /// </summary>
    /// <param name="targetObj"></param>
    private void ResizeSoftMaskRect(GameObject targetObj)
    {
        RectTransform targetObjRect = targetObj.GetComponent<RectTransform>();
        this.softMaskRect.sizeDelta = targetObjRect.rect.size;
    }

    private void TestCode()
    {
        this._tutorialRecord.recordDict[50] = false;
    }

    private IEnumerator PrepareVideo(Action cb)
    {
        this.tutorialVideoPlayer.Prepare();
        
        while (!this.tutorialVideoPlayer.isPrepared)
        {
            yield return new WaitForSeconds(0.5f);
        }

        yield return null;
        cb?.Invoke();
    }

    //튜토리얼 유저 기록 파일 Load
    private bool LoadTutorialRecordFile()
    {
        //파일이 없는 상태인 경우 파일을 새로 만든다.
        try
        {
            string tutorialFilePath = AssetPathController.PATH_TUTORIAL_RECORD_FILE_PATH.ToString();

            string jsonStr = String.Empty;
            if (File.Exists(tutorialFilePath))
            {
                //파일은 있지만 읽지 못한 경우
                jsonStr = File.ReadAllText(tutorialFilePath);
                if (string.IsNullOrEmpty(jsonStr)) jsonStr = this.WriteTutorialRecordFile();
            }
            //파일이 존재하지 않는 경우
            else jsonStr = this.WriteTutorialRecordFile();
            
            this._tutorialRecord = JsonConvert.DeserializeObject<TutorialRecord>(jsonStr);
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[Tutorial] LoadTutorialRecordFile error!!!");
            Debug.LogWarning(ex.Message);
            return false;
        }
    }

    //튜토리얼 파일 Write
    private string WriteTutorialRecordFile()
    {
        try
        {
            if(!this.isOpened) return String.Empty;
            
            if (this._tutorialRecord == null) this._tutorialRecord = new TutorialRecord();

            string json = JsonConvert.SerializeObject(this._tutorialRecord);
            
            string filePath = AssetPathController.PATH_TUTORIAL_RECORD_FILE_PATH.ToString();
            Debug.Log("write tutorial File : " + filePath);
            File.WriteAllText(filePath, json);
            
            return File.ReadAllText(filePath);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[Tutorial] WriteTutorialRecordFile error!!!");
            Debug.LogWarning(ex.Message);
            return null;
        }
    }

    public bool IsAlreadyWatchedTutorial(int code)
    {
        if (!this.isOpened) return true;

        try
        {
            if (this._tutorialRecord == null) this._tutorialRecord = new TutorialRecord();

            var recordDict = this._tutorialRecord.recordDict;
            if (recordDict.ContainsKey(code))
            {
                return recordDict[code];
            }
            return false;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[Tutorial] IsAlreadyWatchedTutorial error!!!");
            Debug.LogWarning(ex.Message);

            return true;
        }
    }

    //해당 스테이지의 튜토리얼이 존재하는가?
    public bool IsIngameTutorialExist(int targetLevel)
    {
        if (!this.isOpened) return false;
        if (this._tutorialRecord == null) return false;

        return SBDataSheet.Instance.StageInfo[targetLevel].TutorialBoolean;
    }

    public int GetIngameTutorialCode(int targetLevel)
    {
        if (!this.isOpened) return -1;
        if (this._tutorialRecord == null) return -1;

        return SBDataSheet.Instance.StageInfo[targetLevel].TutorialPopupRes;
    }

    private Action ingameVideoFinished;
    public void OpenIngameTutorialVideo(int stageLevel, int code, Action onFinished)
    {
        this.ingameVideoFinished = onFinished;
        if (!this.isOpened)
        {
            this.ingameVideoFinished?.Invoke();
            return;
        }

        var targetStageInfo = SBDataSheet.Instance.StageInfo[stageLevel];
        IngameTutorialPopup.Params popupParam = new IngameTutorialPopup.Params();
        popupParam.titleLocaleCode = targetStageInfo.TutorialPopupTitleLocale;
        popupParam.contextLocaleCode = targetStageInfo.TutorialPopupDesLocale;

        if (SBDataSheet.Instance.SystemLocale[15510] != null)
        {
            popupParam.confirmButtonLocaleCode = SBDataSheet.Instance.SystemLocale[15510].Code;    
        }
        popupParam.videoLocaleCode = targetStageInfo.TutorialPopupRes;
        popupParam.playerLocale = GameStorage.Instance.GetStorage<PlayerStorage>().Locale;
        popupParam.onVideoFinished += () => { };
        
        Popup.Load("Tutorial/IngameTutorialPopup", popupParam, (popup, result) =>
        {
            GameScene.Instance.sceneCam.enabled = false;
            onFinished?.Invoke();
        });

        this._tutorialRecord.recordDict[code] = true;
        this.WriteTutorialRecordFile();
    }
    
    public void ClearOutRenderTexture(RenderTexture renderTexture)
    {
        if(!this.isOpened) return;
        
        RenderTexture rt = RenderTexture.active;
        RenderTexture.active = renderTexture;
        GL.Clear(true, true, Color.clear);
        RenderTexture.active = rt;
    }

    
    private Action onVideoFinished;
    //로비용 튜토리얼 영상 재생
    public void OpenFullScreenTutorialVideo(int code, Action onFinished)
    {
        if(!this.isOpened) return;
        
        this.ClearOutRenderTexture(this.tutorialVideoPlayer.targetTexture);
        
        if(!this.isOpened) return;
        fullSizeTutorial.SetActive(true);

        if(!GameStorage.Instance.IsOpened) return;
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

        string videoResAddress = string.Empty;
        if (playerStorage.Locale == "ko")
        {
            videoResAddress = SBDataSheet.Instance.TutorialResource[code].KoKRAddress;
            this.skipButtonText.text = SBDataSheet.Instance.SystemLocale[103].KoKR;
        }
        else
        {
            videoResAddress = SBDataSheet.Instance.TutorialResource[code].EnUSAddress;
            this.skipButtonText.text = SBDataSheet.Instance.SystemLocale[103].EnUS;
        }
        
        string videoFilePath = AssetPathController.PATH_FOLDER_ASSETS + videoResAddress;
#if (UNITY_ANDROID || UNITY_IOS) //&& !UNITY_EDITOR
        //videoFilePath = string.Format("file://{0}", videoFilePath);
#endif
        Debug.Log("Video Path ko : " + videoFilePath);
        
        this.tutorialVideoPlayer.url = videoFilePath;
        this.onVideoFinished = onFinished;
        this.tutorialVideoPlayer.loopPointReached += OnVideoFinished;
        this.tutorialVideoPlayer.Play();

        GameScene.Instance.AllStopCourutine();
        GameScene.Instance.SetBGMVolume(0.1f);

        //TutorialRecord 파일 갱신
        this._tutorialRecord.recordDict[code] = true;
        this.WriteTutorialRecordFile();
    }

    private void OnVideoFinished(VideoPlayer source)
    {
        GameScene.Instance.SetBGMVolume(0.4f);
        this.onVideoFinished?.Invoke();
        this.fullSizeTutorial.SetActive(false);
    }

    public void OnSkipButton()
    {
        if(!this.isOpened) return;

        GameScene.Instance.SetBGMVolume(0.4f);
        this.tutorialVideoPlayer.Stop();
        this.tutorialVideoPlayer.frame = 0;
        this.tutorialVideoPlayer.loopPointReached -= OnVideoFinished;
        this.fullSizeTutorial.SetActive(false);
        this.onVideoFinished?.Invoke();
    }

    private void OnDestroy()
    {
        CoroutineTaskManager.RemoveTask(this.prepareVideoCoroutine);
        this.onVideoFinished = null;
    }
}

[System.Serializable]
public class TutorialRecord
{
    //code값, 시청여부
    public Dictionary<int, bool> recordDict;

    public TutorialRecord()
    {
        if(SBDataSheet.Instance == null) return;
        if(SBDataSheet.Instance.TutorialVideo == null) return;
        
        this.recordDict = new Dictionary<int, bool>();
        var tutorials = SBDataSheet.Instance.TutorialVideo.Values;

        foreach (TutorialVideo tutorial in tutorials)
        {
            this.recordDict.Add(tutorial.Code, false);
        }

        var ingameTutorials = SBDataSheet.Instance.StageInfo.Values.ToList()
            .FindAll(x => x.TutorialBoolean == true);
        
        foreach (StageInfo stageInfo in ingameTutorials)
        {
            this.recordDict.Add(stageInfo.TutorialPopupRes, false);
        }
    }
}

/// <summary>
/// DataSheet가 올라가기 이전에 임시로 Dummy DataSheet를 만들기 위한 임시 Class
/// DataSheet 연동 이후 제거 예정
/// </summary>
public class TutorialCommon
{
    public Int32 Code;                              //튜토리얼 ID값
    public Int32 TutorialType;                      //튜토리얼 타입
    public Int32 TutorialText;                      //튜토리얼 로케일 코드
    public Int32 TutorialSkip;                       //건너뛰기 여부
    public Int32 NextTutorial;                      //다음 출력 대사
    public Int32 TutorialReward;                     //보상 지급 여부
    public Int32 TutorialRewardBundleCode;          //보상 아이템 번들
    public Int32 TutorialPopupResource;             //텍스트 팝업 리소스
    public Int32 TextXPos;                          //대사 출력 위치 X (좌측이 0, 우측이 1)
    public Int32 TextYPos;                          //대사 출력 위치 Y (하단이 0, 상단이 1)
    public string Target;                           //투토리얼 대상이 되는 GameObject (해당씬 : 대상)
    public string ProfileMGPos;                     //아티스트 이미지 위치 (좌우 : 상하)
}

/// <summary>
/// DataSheet가 올라가기 이전에 임시로 Dummy DataSheet를 만들기 위한 임시 Class
/// DataSheet 연동 이후 제거 예정
/// </summary>
public class DummyTutorialType
{
    public Int32 Code;                              //튜토리얼 타입 ID값
    public string ContentLink;                      //대상 씬
}

/// <summary>
/// DataSheet가 올라가기 이전에 임시로 Dummy DataSheet를 만들기 위한 임시 Class
/// DataSheet 연동 이후 제거 예정
/// </summary>
public class DummyTutorialLocale
{
    public Int32 Code;
    
    public string KoKR;
    public string EnUS;
    public string JaJP;
    public string ThTH;
}