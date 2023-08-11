using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.presenter;
using Newtonsoft.Json;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using TMPro;
using Unity.VisualScripting;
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
        cb?.Invoke();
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
