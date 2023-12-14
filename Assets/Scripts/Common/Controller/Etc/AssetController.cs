using Snowballs.Client.Type;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public static class AssetController
{
    public static IEnumerator OnDownloadFiles(CancellableSignal signal, List<WWWFile.DownloadPath> downloadList, GaugeBar gaugeBar)
    {
        foreach (WWWFile.DownloadPath downloadPath in downloadList)
        {
            yield return OnDownloadFile(signal, downloadPath, gaugeBar);
        }
    }

    private static Coroutine coroutine;
    private static IEnumerator OnDownloadFile(CancellableSignal signal, WWWFile.DownloadPath downloadPath, GaugeBar gaugeBar)
    {
        bool isFinished = false;
        coroutine = CoroutineTaskManager.AddTask(Request());
        
        yield return new WaitUntil(() => isFinished);
        
        IEnumerator Request()
        {
            UnityWebRequest request = UnityWebRequest.Get(downloadPath.GetUrl());
            
            string path = downloadPath.GetFilePath();
            request.downloadHandler = new DownloadHandlerFile(path);
            request.timeout = 20;
            
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                SBDebug.Log("Download title image error : " + request.result);
                ViewController.OpenApiErrorPopup((int)ClientErrorType.TitleDownloadImageError, (isOk) =>
                {
                    request.Dispose();
                    
                    if(coroutine != null) CoroutineTaskManager.RemoveTask(coroutine);
                    CoroutineTaskManager.AddTask(Request());
                });
            }
            else
            {
                SBDebug.Log("Download title image done!");

                string[] versionString = downloadPath.GetUrl().Split("?v=");
                int version = (versionString.Length > 1) ? Convert.ToInt32(versionString[1]) : 1;

                string prefsString = "background_" + Path.GetFileName(path);

                SBDebug.Log("prefsString Set : " + prefsString + " / Version : " + version);

                PlayerPrefs.SetInt(prefsString, version);

                isFinished = true;
            }
        }
    }
}
