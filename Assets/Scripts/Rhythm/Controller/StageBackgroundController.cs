using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using Artistar.Rhythm.Core;
using System;
using System.Collections;
using Snowballs.Client.Scene;
using Cysharp.Threading.Tasks;

namespace Artistar.Rhythm.Controller
{
    /// <summary>
    /// 게임내 배경과 관련된 부분을 관리하고 제어하는 StageController.
    /// </summary>
    public partial class StageController : BaseController
    {

        public enum LightStickPlayType
        {
            None = 0,
            ToLeft = 1,
            ToRight = 2,
            ToDown = 3,
            ToUp = 4,
            AllLighting = 5,
            Blink = 6,
        }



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
        private VideoPlayer changeVideoPlayer;

        [SerializeField]
        private Texture changeVideoTexture;

        [SerializeField]
        private GameObject stageEffect;

        [SerializeField]
        private GameObject videoBorder;


        [SerializeField]
        private ParticleSystems[] lightSticks;


        [Serializable]
        public class ParticleSystems
        {
            public GameObject parentObj;
            public ParticleSystem[] particles;
        }

        [SerializeField]
        private Material glitchMaterial;

        #endregion

        private LightStickPlayType currentPlayLightStick = LightStickPlayType.None;

        ParticleSystem.MinMaxGradient grad = new ParticleSystem.MinMaxGradient();


        public void ChangeColorLightSitck(Color mainColor, Color subColor)
        {
            grad.mode = ParticleSystemGradientMode.TwoColors;
            grad.colorMin = mainColor;
            grad.colorMax = subColor;

            for (int i = 0; i < lightSticks[(int)currentPlayLightStick - 1].particles.Length; i++)
            {
                var main = lightSticks[(int)currentPlayLightStick - 1].particles[i].main;
                main.startColor = grad;
            }
        }

        IEnumerator _co;

        public void PlayLightStick(int index, float time)
        {
            if (_co != null)
            {
                StopCoroutine(_co);
            }

            currentPlayLightStick = (LightStickPlayType)(index);

            for (int i = 0; i < lightSticks.Length; i++)
            {
                if (lightSticks[i].parentObj.activeInHierarchy)
                {
                    lightSticks[i].parentObj.SetActive(false);
                }
            }

            _co = ActiveLightStick(lightSticks[index - 1].parentObj, time);

            StartCoroutine(_co);
        }

        IEnumerator ActiveLightStick(GameObject obj, float playTime)
        {
            obj.SetActive(true);
            yield return new WaitForSeconds(playTime);

            currentPlayLightStick = LightStickPlayType.None;
            obj.SetActive(false);
        }


        private void PlaySpecialEffect(int effect)
        {
            if(effect == 1)
            {
                PlayFlowerEffect();
            }
            else if(effect == 2)
            {
                PlayFireworkEffect();
            }
        }

        public async UniTask ChangeVideo(int type, string name)
        {
       //     changeVideoPlayer.time = 0;
        //    changeVideoPlayer.Play();

            switch (type)
            {
                case 1:
                    // videoLeft.texture = changeVideoTexture;
                    // videoRight.texture = changeVideoTexture;
                    videoLeft.material = glitchMaterial;
                    videoRight.material = glitchMaterial;
                    break;

                case 2:
                    // videoLeft.texture = changeVideoTexture;
                    videoLeft.material = glitchMaterial;
                    break;

                case 3:
                    // videoRight.texture = changeVideoTexture;
                    videoRight.material = glitchMaterial;
                    break;

            }          

            await UniTask.Delay(1000);

            this.PlayBackgroundVideo(type, name);
        }


        private void PlayBackgroundVideo(int type, string name)
        {
            var videoPlayer = InGameLoadingScene.LoadDatas.BoardVideoDic[name];

            switch(type)
            {
                case 1:
                    videoLeft.material = null;
                    videoRight.material = null;
                    videoLeft.texture = videoPlayer.targetTexture;
                    videoRight.texture = videoPlayer.targetTexture;

                    break;

                case 2:
                    videoLeft.material = null;
                    videoLeft.texture = videoPlayer.targetTexture;
                
                    break;

                case 3:
                    videoRight.material = null;
                    videoRight.texture = videoPlayer.targetTexture;
                    break;

            }
     
            videoPlayer.Play();


           /* string videoFilePath = Application.persistentDataPath + "/video/" + name;
#if (UNITY_ANDROID || UNITY_IOS) //&& !UNITY_EDITOR
            videoFilePath = string.Format("file://{0}", videoFilePath);
#endif
            Debug.Log("Video Path ko : " + videoFilePath);

            this.videoPlayer.url = videoFilePath;
            this.videoPlayer.Play();*/
        }

        #region Private Methods

        private void SetLoopReachedEventHandler()
        {
         //   this.videoPlayer.loopPointReached += LoopPointReached;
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
         //   PlayLightStick(0, 15, Color.red, Color.blue);

            switch (InGameLoadingScene.LoadDatas.StageBackgroundType)
            {
                case InGameLoadingData.BackgroundType.FullVideo:

                    // 임시임.
                    //   this.videoPlayer.clip = InGameLoadingScene.LoadDatas.BackgroundVideoClip[0];
                    this.fullVideo.texture = GameScene.Instance.RhythmBackgroundVideoPlayer.targetTexture;

                    this.fullVideoBackground.SetActive(true);
                    this.fullPicture.gameObject.SetActive(false);
                    this.videoBoardLeft.SetActive(false);
                    this.videoBoardRight.SetActive(false);

                    this.stageEffect.SetActive(false);
                    this.stageBackgroundImage.gameObject.SetActive(false);
                    this.videoBorder.SetActive(false);

                    GameScene.Instance.RhythmBackgroundVideoPlayer.Play();

                    break;

                case InGameLoadingData.BackgroundType.FullPicture:

                    this.fullPicture.texture = InGameLoadingScene.LoadDatas.bacgroundImage;

                    this.fullVideoBackground.SetActive(false);
                    this.fullPicture.gameObject.SetActive(true);
                    this.videoBoardLeft.SetActive(false);
                    this.videoBoardRight.SetActive(false);

                    this.stageEffect.SetActive(false);
                    this.stageBackgroundImage.gameObject.SetActive(false);
                    this.videoBorder.SetActive(false);

                    break;

                case InGameLoadingData.BackgroundType.BackgroundStage:

                    var videoPlayer = GameScene.Instance.RhythmBoardVideoPlayers[0];

                    videoLeft.texture = videoPlayer.targetTexture;
                    videoRight.texture = videoPlayer.targetTexture;
                    // 임시임.
                    //this.videoPlayer.clip = InGameLoadingScene.LoadDatas.BoardVideoClips[UnityEngine.Random.Range(0, InGameLoadingScene.LoadDatas.BoardVideoClips.Count)];

                    this.fullVideoBackground.SetActive(false);
                    this.fullPicture.gameObject.SetActive(false);
                    this.videoBoardLeft.SetActive(true);
                    this.videoBoardRight.SetActive(true);

                    this.stageEffect.SetActive(true);
                    this.stageBackgroundImage.gameObject.SetActive(true);
                    this.videoBorder.SetActive(true);

                    videoPlayer.Play();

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
