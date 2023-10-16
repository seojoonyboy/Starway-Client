using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using Artistar.Rhythm.Core;

namespace Artistar.Rhythm.Controller
{
    /// <summary>
    /// 게임내 Video 와 관련된 부분을 관리하고 제어하는 StageController.
    /// </summary>
    public partial class StageController : BaseController
    {

        #region SerializeField

        [SerializeField]
        private VideoPlayer videoPlayer;

        [SerializeField]
        private GameObject videoBackground;

        [SerializeField]
        private GameObject videoBoardLeft;

        [SerializeField]
        private GameObject videoBoardRight;

        [SerializeField]
        private RawImage videoCenter;

        [SerializeField]
        private RawImage videoLeft;

        [SerializeField]
        private RawImage videoRight;

        #endregion



        #region Private Methods

        private void SetLoopReachedEventHandler()
        {
            this.videoPlayer.loopPointReached += LoopPointReached;
        }

        private void LoopPointReached(VideoPlayer videoPlayer)
        {
            if (InGameLoadingScene.LoadDatas.VideoPlayerType == InGameLoadingData.VideoType.Background2 || InGameLoadingScene.LoadDatas.VideoPlayerType == InGameLoadingData.VideoType.Board)
            {
                this.videoPlayer.clip = InGameLoadingScene.LoadDatas.BoardVideoClips[UnityEngine.Random.Range(0, InGameLoadingScene.LoadDatas.BoardVideoClips.Count)];
                this.videoPlayer.Play();
            }
        }

        private void SetVideoSetting()
        {
            float value = InGameLoadingScene.LoadDatas.VideoAlpha;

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
            }
        }

        #endregion

    }
}
