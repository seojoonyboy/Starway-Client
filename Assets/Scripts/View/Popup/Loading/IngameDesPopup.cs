using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Snowballs.Sheets;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class IngameDesPopup : Popup
{
    [SerializeField] private RawImage bgImage;
    
    public new class Params : Popup.Params
    {
        public float interval = 1.0f;
        public int stageLevel = 0;
        public WWWFile.DownloadPath imagePath;
    }


    private Coroutine _coroutine;
    public override void OnOpen()
    {
        base.OnOpen();
        Params p = (Params)this.paramBuffer;


        bgImage.SetTexture(p.imagePath, true);

        /*try
        {
            var playerLocale = LocaleController.GetPlayerLocale();
            switch (playerLocale)
            {
                case "ko":
                {
                    int loadingImageIndex = Random.Range(1, SBDataSheet.Instance.LoadingImageInfo.Values.Count);
                    string localeAddress = AssetPathController.PATH_FOLDER_ASSETS +
                                               SBDataSheet.Instance.TutorialResource[loadingImageIndex].KoKRAddress;
                    
                    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                        WWWFile.TYPE.Bytes, String.Empty, localeAddress);
                    TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                    {
                        this.bgImage.texture = texture;
                    });
                    break;
                }
                case "en":
                {
                    int loadingImageIndex = Random.Range(0, SBDataSheet.Instance.LoadingImageInfo.Values.Count - 1);
                    string localeAddress = AssetPathController.PATH_FOLDER_ASSETS + 
                                           SBDataSheet.Instance.TutorialResource[loadingImageIndex].EnUSAddress;
                    
                    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                        WWWFile.TYPE.Bytes, String.Empty, localeAddress);
                    TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                    {
                        this.bgImage.texture = texture;
                    });
                    break;
                }
            }
        }
        catch (Exception ex) { }*/

        this._coroutine =
            CoroutineTaskManager.AddTask(this.AutoClickAfter(p.interval));
    }

    IEnumerator AutoClickAfter(float interval)
    {
        yield return new WaitForSeconds(interval);
        this.OnTriggerOk();
    }

    public void OnDestroy()
    {
        if(this._coroutine != null)
            CoroutineTaskManager.RemoveTask(this._coroutine);
    }
}
