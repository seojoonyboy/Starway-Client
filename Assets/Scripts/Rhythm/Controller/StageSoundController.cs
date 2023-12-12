using UnityEngine;
using Artistar.Rhythm.Core;
using Snowballs.Client.Model;
using System.Collections;
using Snowballs.Client.Scene;
using Snowballs.Client.Controller;

namespace Artistar.Rhythm.Controller
{
    /// <summary>
    /// 게임내 Sound 와 관련된 부분을 관리하고 제어하는 StageController.
    /// </summary>
    public partial class StageController : BaseController
    {

        #region SerializeField

        [SerializeField]
        // 음악 플레이 되도록 하는 소스
        private AudioSource musicAudioSource;

        #endregion



        #region Private Variables

        private Wave musicAudioWave;

        float audioStartTime = 0;

        bool isSetAudioSourceTime = false;

        // 곡이 여러개일때 사용하려고 만들어 둠.
        int audioIndex = 0; // 오디오 재생을 하기위한 저장하는 Index.

        // 오디오 씽크.
        float audioSyncValue = 0;

        // 오디오 컨트롤. (스타트 시작을 조작하기 위한 변수)
        float audioControlValue = 0;


        float normalVolume = 1.0f;
        float minVolume = 0.2f;
        float fadeTime = 0.5f;

        float currentTime = 0;
        #endregion



        #region Const Variables

        const float BaseTempoValue = 480f;

        #endregion


        #region Public Methods

        public IEnumerator MusicFadeOut()
        {
            currentTime = 0;
            while (currentTime < fadeTime)
            {
                currentTime += Time.deltaTime;
                musicAudioSource.volume = Mathf.Lerp(normalVolume, minVolume, currentTime);

                yield return null;
            }
            musicAudioSource.volume = minVolume;
        }

        public IEnumerator MusicFadeIn()
        {
            currentTime = 0;
            while (currentTime < fadeTime)
            {
                currentTime += Time.deltaTime;
                musicAudioSource.volume = Mathf.Lerp(minVolume, normalVolume, currentTime);

                yield return null;
            }
            musicAudioSource.volume = normalVolume;
        }
        #endregion


        #region Private Methods

        private void InitSoundController()
        {
            this.isNoteSoundPlay = (GameStorage.RhythmSoundEffect == 0) ? false : true;

            this.audioSyncValue = GameStorage.RhythmNoteTiming * 0.1f;
            this.audioControlValue = PlayerPrefs.GetInt("control", 1);
#if !RHYTHM_TEST
            musicAudioSource.volume = this.normalVolume = GameScene.Instance.AudioController.GetRhythmBGM(AudioController.VoiceBundle.RhythmInGame);
#else
            musicAudioSource.volume = this.normalVolume = 1f;
#endif
        }

        // 첫 시작 시간을 임의로 바꾸기 위해 만들어진 함수. 개발을 위해 사용하는 함수다. 라이브에서는 호출 될 일이 없음.
        private void SetAudioSourceTime()
        {
            this.audioStartTime = BaseTempoValue * InGameLoadingScene.LoadDatas.Tempos[0].meter.numerator * 0.001f * (audioControlValue - 1);

            if (this.audioStartTime < 0)
            {
                this.audioStartTime = 0;
            }

            this.isSetAudioSourceTime = true;

            this.musicAudioSource.time = this.audioStartTime;
        }

        #endregion

    }
}
