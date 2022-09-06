using System;
using com.snowballs.SWHJ.presenter;
using Snowballs.Sheets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class IngameTutorialPopup : Popup
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject videoTextureObj;
    [SerializeField] private GameObject imageTextureObj;

    [SerializeField] private TextMeshProUGUI confirmButtonText;
    
    private Action onVideoFinished;
    public new class Params : Popup.Params
    {
        public Action onVideoFinished;

        public Int32? videoLocaleCode;
        public Int32? titleLocaleCode;
        public Int32? confirmButtonLocaleCode;

        public string playerLocale;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();
        this.videoPlayer.targetTexture.Release();
        
        Params pB = (Params)this.paramBuffer;
        this.onVideoFinished = pB.onVideoFinished;
        
        if (pB.playerLocale == "ko")
        {
            if (pB.titleLocaleCode.HasValue)
            {
                this.headerText.text = SBDataSheet.Instance.TutorialLocale[pB.titleLocaleCode.Value].KoKR;
            }

            if (pB.contextLocaleCode.HasValue)
            {
                this.context.text = SBDataSheet.Instance.TutorialLocale[pB.contextLocaleCode.Value].KoKR;
            }

            if (pB.confirmButtonLocaleCode.HasValue)
            {
                this.confirmButtonText.text = SBDataSheet.Instance.SystemLocale[pB.confirmButtonLocaleCode.Value].KoKR;
            }
        }
        else
        {
            if (pB.titleLocaleCode.HasValue)
            {
                this.headerText.text = SBDataSheet.Instance.TutorialLocale[pB.titleLocaleCode.Value].EnUS;
            }

            if (pB.contextLocaleCode.HasValue)
            {
                this.context.text = SBDataSheet.Instance.TutorialLocale[pB.contextLocaleCode.Value].EnUS;
            }
            
            if (pB.confirmButtonLocaleCode.HasValue)
            {
                this.confirmButtonText.text = SBDataSheet.Instance.SystemLocale[pB.confirmButtonLocaleCode.Value].EnUS;
            }
        }

        if (pB.videoLocaleCode.HasValue)
        {
            string videoOrImageResAddress = String.Empty;

            if (pB.playerLocale == "ko")
            {
                videoOrImageResAddress = SBDataSheet.Instance.TutorialResource[pB.videoLocaleCode.Value].KoKRAddress;
            }
            else
            {
                videoOrImageResAddress = SBDataSheet.Instance.TutorialResource[pB.videoLocaleCode.Value].EnUSAddress;
            }
            
            string videoFilePath = AssetPathController.PATH_FOLDER_ASSETS + videoOrImageResAddress;
            
            if (videoFilePath.Contains(".mp4"))
            {
                this.videoTextureObj.SetActive(true);
   
                this.videoPlayer.url = videoFilePath;
                this.videoPlayer.loopPointReached += OnVideoFinished;
                this.videoPlayer.Play();

                GameScene.Instance.AllStopCourutine();
                GameScene.Instance.SetBGMVolume(0.2f);
            }
            else
            {
                this.imageTextureObj.SetActive(true);

                string imagePath = AssetPathController.PATH_FOLDER_ASSETS + videoOrImageResAddress;
                WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                    WWWFile.TYPE.Bytes, 
                    string.Empty,
                    imagePath
                );
                
                TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
                {
                    RawImage image = this.imageTextureObj.GetComponent<RawImage>();
                    image.texture = texture;
                });
            }
        }
    }

    private void OnVideoFinished(VideoPlayer source)
    {
        this.onVideoFinished?.Invoke();
        base.OnTriggerOk();
    }

    private void OnDestroy()
    {
        this.onVideoFinished = null;
    }

    public override void Close()
    {
        GameScene.Instance.SetBGMVolume(0.5f);

        base.Close();
    }

}
