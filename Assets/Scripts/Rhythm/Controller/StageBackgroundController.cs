using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using Artistar.Rhythm.Core;

namespace Artistar.Rhythm.Controller
{
    /// <summary>
    /// 게임내 배경과 관련된 부분을 관리하고 제어하는 StageController.
    /// </summary>
    public partial class StageController : BaseController
    {



        #region SerializeField

        [Header ("StageBackgroundController")]

        [SerializeField]
        private VideoPlayer videoPlayer;

        [SerializeField]
        private GameObject fullVideoBackground;

        [SerializeField]
        private GameObject videoBoardLeft;

        [SerializeField]
        private GameObject videoBoardRight;



        // BackgroundType 이 이미지일 때 사용.
        [SerializeField]
        private RawImage fullPicture;

        // BackgroundType 이 MV 일 때 사용.
        [SerializeField]
        private RawImage fullVideo;

        // BackgroundType 이 무대 배경일 때 사용.
        [SerializeField]
        private RawImage videoLeft;

        [SerializeField]
        private RawImage videoRight;

        [SerializeField]
        private RawImage stageBackgroundImage;

        [SerializeField]
        private GameObject stageEffect;

        [SerializeField]
        private GameObject videoBorder;

        #endregion



        #region Private Methods

        private void SetLoopReachedEventHandler()
        {
            this.videoPlayer.loopPointReached += LoopPointReached;
        }

        private void LoopPointReached(VideoPlayer videoPlayer)
        {
           // if (InGameLoadingScene.LoadDatas.VideoPlayerType == InGameLoadingData.VideoType.Background2 || InGameLoadingScene.LoadDatas.VideoPlayerType == InGameLoadingData.VideoType.Board)
            if(InGameLoadingScene.LoadDatas.StageBackgroundType == InGameLoadingData.BackgroundType.BackgroundStage)
            {
                this.videoPlayer.clip = InGameLoadingScene.LoadDatas.BoardVideoClips[UnityEngine.Random.Range(0, InGameLoadingScene.LoadDatas.BoardVideoClips.Count)];
                this.videoPlayer.Play();
            }
        }

        private void SetBackgroundSetting()
        {
            switch (InGameLoadingScene.LoadDatas.StageBackgroundType)
            {
                case InGameLoadingData.BackgroundType.FullVideo:

                    // 임시임.
                    this.videoPlayer.clip = InGameLoadingScene.LoadDatas.BackgroundVideoClip[0];

                    this.fullVideoBackground.SetActive(true);
                    this.fullPicture.gameObject.SetActive(false);
                    this.videoBoardLeft.SetActive(false);
                    this.videoBoardRight.SetActive(false);

                    this.stageEffect.SetActive(false);
                    this.stageBackgroundImage.gameObject.SetActive(false);
                    this.videoBorder.SetActive(false);

                    break;

                case InGameLoadingData.BackgroundType.FullPicture:

                    this.fullVideoBackground.SetActive(false);
                    this.fullPicture.gameObject.SetActive(true);
                    this.videoBoardLeft.SetActive(false);
                    this.videoBoardRight.SetActive(false);

                    this.stageEffect.SetActive(false);
                    this.stageBackgroundImage.gameObject.SetActive(false);
                    this.videoBorder.SetActive(false);

                    break;

                case InGameLoadingData.BackgroundType.BackgroundStage:

                    // 임시임.
                    this.videoPlayer.clip = InGameLoadingScene.LoadDatas.BoardVideoClips[UnityEngine.Random.Range(0, InGameLoadingScene.LoadDatas.BoardVideoClips.Count)];

                    this.fullVideoBackground.SetActive(false);
                    this.fullPicture.gameObject.SetActive(false);
                    this.videoBoardLeft.SetActive(true);
                    this.videoBoardRight.SetActive(true);

                    this.stageEffect.SetActive(true);
                    this.stageBackgroundImage.gameObject.SetActive(true);
                    this.videoBorder.SetActive(true);

                    break;
            }

            /*float value = InGameLoadingScene.LoadDatas.VideoAlpha;

            if (InGameLoadingScene.LoadDatas.VideoPlayerType == InGameLoadingData.VideoType.Background)
            {
                this.videoPlayer.clip = InGameLoadingScene.LoadDatas.BackgroundVideoClip[0];

                this.videoBackground.SetActive(true);
                this.videoBoardLeft.SetActive(false);
                this.videoBoardRight.SetActive(false);

                if (value != 0)
                    this.videoCenter.color = new Color(value, value, value, 1f);
            }
            else if (InGameLoadingScene.LoadDatas.VideoPlayerType == InGameLoadingData.VideoType.Background2)
            {
                this.videoPlayer.clip = InGameLoadingScene.LoadDatas.BoardVideoClips[UnityEngine.Random.Range(0, InGameLoadingScene.LoadDatas.BoardVideoClips.Count)];

                this.videoBackground.SetActive(true);
                this.videoBoardLeft.SetActive(false);
                this.videoBoardRight.SetActive(false);

                if (value != 0)
                    this.videoCenter.color = new Color(value, value, value, 1f);
            }
            else
            {
                this.videoPlayer.clip = InGameLoadingScene.LoadDatas.BoardVideoClips[UnityEngine.Random.Range(0, InGameLoadingScene.LoadDatas.BoardVideoClips.Count)];

                this.videoBackground.SetActive(false);
                this.videoBoardLeft.SetActive(true);
                this.videoBoardRight.SetActive(true);

                if (value != 0)
                {
                    this.videoLeft.color = new Color(value, value, value, 1f);
                    this.videoRight.color = new Color(value, value, value, 1f);
                }
            }*/
        }

        #endregion

    }
}
