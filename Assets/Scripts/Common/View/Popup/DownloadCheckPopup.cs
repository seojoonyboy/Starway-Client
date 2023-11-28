using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Client.View;
using Snowballs.Network.Dto;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class DownloadCheckPopup : Popup
{
    string url = string.Empty;
    int musicCode = 0;

    int urlVersion = 0;
    int txtVersion = 0;

    public new class Params : Popup.Params
    {
        public RhythmPopup rhythmPopup;
        public bool isNeedDownload;
        public int musicCode;
        public string musicUrl;
        public string musicFilePath;
        public string downloadingText;
    }

    [SerializeField]
    private GameObject gauge;

    [SerializeField]
    private Image gaugeValue;

    [SerializeField] 
    private TMP_Text gaugePercent;

    [SerializeField]
    private TMP_Text downloadingText;

    public override void OnOpen()
    {
        Params param = this.paramBuffer as DownloadCheckPopup.Params;

        base.OnOpen();

        url = param.musicFilePath;
        musicCode = param.musicCode;

        this.gauge.SetActive(false);
        this.downloadingText.text = param.downloadingText;
    }

    void SaveVersionTextData()
    {
        string path = Application.persistentDataPath + "/music";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        string[] musicUrl = url.Split("?v=");


        string fileName = string.Format("{0}.txt", musicCode);

        FileStream fo = new FileStream(path + "/" + fileName, FileMode.Create);
        StreamWriter sw = new StreamWriter(fo, System.Text.Encoding.UTF8);

        sw.Write(musicUrl[1]);
        sw.Flush();
        sw.Close();
    }

    private void LoadVersionTextData()
    {
        string path = Application.persistentDataPath + "/music";

        txtVersion = 0;

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        string dataPath = Path.Combine(path , musicCode + ".txt");

        if (File.Exists(dataPath))
        {
            StreamReader sr = new StreamReader(dataPath);
            txtVersion = Convert.ToInt32(sr.ReadToEnd());
            sr.Close();
        }
    }

    public void OnClickDownLoad()
    {
        string[] musicUrl = url.Split("?v=");

        this.gauge.SetActive(true);
        this.context.text = string.Empty;

        this.confirmBtn.gameObject.SetActive(false);
        this.cancelBtn.gameObject.SetActive(false);

        CommonProcessController.PlayButtonSound();

        StartCoroutine(downloadWithProgress(musicUrl[0]
        , (progress) =>
        {
            int val = (int)progress;

            if (val >= 100)
            {
                val = 100;
            }
            else if (val < 0)
            {
                val = 0;
            }
            this.gaugePercent.text = String.Format("{0}%", val);

            this.gaugeValue.fillAmount = progress * 0.01f;

            SBDebug.Log(progress);
        }));
    }

    IEnumerator downloadWithProgress(string url, System.Action<float> progress)
    {
        using (var uwr = new UnityWebRequest(url, UnityWebRequest.kHttpVerbGET))
        {
            string path = Path.Combine(Application.persistentDataPath + "/music", musicCode + ".ogg");
            uwr.downloadHandler = new DownloadHandlerFile(path);

            uwr.SendWebRequest();

            while (!uwr.isDone)
            {
                float downloadDataProgress = (uwr.downloadProgress * 100);

                progress(downloadDataProgress);

                yield return null;
            }

            if (uwr.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(uwr.error);
            }
            else
            {
                Debug.Log("File successfully downloaded and saved to " + path);
                this.gaugeValue.fillAmount = 1f;
                this.gaugePercent.text = String.Format("{0}%", 100);
                SaveVersionTextData();
                yield return new WaitForSeconds(1f);
                LoadingIndicator.Show();
                yield return new WaitForSeconds(1f);

                this.OnTriggerOk();
            }
        }
    }

    public void RhythmStart()
    {
        this.Hide();

        var networkManager = GameScene.Instance.NetworkManager;

        RhythmStartDto dto = new RhythmStartDto(GameStorage.RhythmGameStorage.StartStageInfo.musicCode, (int)GameStorage.RhythmGameStorage.StartStageInfo.difficulty, false, (int)GameStorage.PlayerStorage.RhythmTicket, 1);

        RequestDto<RhythmStartDto> requestDto = new RequestDto<RhythmStartDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

        networkManager.RhythmStart(requestDto, (response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                BlackNormalFade.FadeOut(() =>
                {
                    Params param = this.paramBuffer as DownloadCheckPopup.Params;

                    // 이거때문에 안됨. 공용으로 호출하게 수정필요.
                    GoodsView.Instance.canChangeView = true;

                    TextureController.ClearTextures();
                    Resources.UnloadUnusedAssets();
                    GC.Collect();

                    /*GameStorage.RhythmGameStorage.StartStageInfo = new RhythmGameStorage.StartStage();
                    GameStorage.RhythmGameStorage.StartStageInfo.difficulty = Artistar.Rhythm.Core.InGameLoadingData.DifficultyType.Normal;
                    GameStorage.RhythmGameStorage.StartStageInfo.type = Artistar.Rhythm.Core.InGameLoadingData.BackgroundType.BackgroundStage;
                    GameStorage.RhythmGameStorage.StartStageInfo.musicCode = 11;*/
                    GameStorage.RhythmGameStorage.StartStageInfo.rhythmStartNo = response.data.rhythmStartNo;

                    SBDebug.Log("------------------------------------------------------------------");
                    SBDebug.Log(GameStorage.RhythmGameStorage.StartStageInfo.difficulty);
                    SBDebug.Log(GameStorage.RhythmGameStorage.StartStageInfo.type);
                    SBDebug.Log(GameStorage.RhythmGameStorage.StartStageInfo.musicCode);
                    SBDebug.Log("------------------------------------------------------------------");

                    Artistar.Rhythm.Core.InGameLoadingScene.IsTestPlay = false;

                    SceneController.nextSceneSceneId = SceneController.Scene.RhythmInGameLoading;
                    SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                    {
                        this.result.isOnOk = true;
                        param.rhythmPopup.Close();
                        this.Close();
                        LoadingIndicator.Hide();
                    });
                });

            }
            else
            {
              
            }
        });
    }
}
