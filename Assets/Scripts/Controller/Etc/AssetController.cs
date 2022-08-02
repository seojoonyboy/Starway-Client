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

    private static IEnumerator OnDownloadFile(CancellableSignal signal, WWWFile.DownloadPath downloadPath, GaugeBar gaugeBar)
    {
        using (var request = UnityWebRequest.Get(downloadPath.GetUrl()))
        {
            if(gaugeBar)
                gaugeBar.StartLoadingGauge(downloadPath.GetFilePath());
            
            string path = downloadPath.GetFilePath();
            request.downloadHandler = new DownloadHandlerFile(path);
            var async = request.SendWebRequest();

            while (true)
            {
                if (request.result == UnityWebRequest.Result.ProtocolError || 
                    request.result == UnityWebRequest.Result.ConnectionError || 
                    request.result == UnityWebRequest.Result.DataProcessingError)
                {
                    Debug.LogError(request.error);
                    yield break;
                }

                if (async.isDone)
                {
                    Debug.Log("DONE!");
                    yield break;
                }

                yield return null;

                if (gaugeBar)
                    gaugeBar.UpdateLoadingGauge(async.progress);
                //Debug.Log(async.progress);
            }
        }
    }
}
