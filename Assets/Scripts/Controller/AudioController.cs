using System;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using UnityEngine;
using UnityEngine.Networking;
using Random = UnityEngine.Random;

public class AudioController : MonoBehaviour
{
    [SerializeField] private AudioSource audioBGM;
    [SerializeField] private AudioClip[] audioBGMClips;

    [SerializeField] private AudioSource audioSoundEffect;
    [SerializeField] private AudioClip[] audioSoundEffectClips;

    [SerializeField] private AudioSource audioVoice;
    [SerializeField] private AudioClip[] audioVoiceClips;

    List<VoiceResource> voiceList;

    const string SnowBallsPath = "Sounds/Entry/{0}/snowballs";
    const string PartnerPath = "Sounds/Entry/{0}/partner";
    const string TitlePath = "Sounds/Entry/{0}/game_title";
    const string TitleDefaultBGM = "Sounds/ateez_loading_master";

    public void Awake()
    {
        int randomCode = Random.Range(1, 9);

        var snowballs = Resources.Load<AudioClip>(string.Format(SnowBallsPath, randomCode));
        this.audioSoundEffectClips[(int)SoundEffect.Snowballs] = snowballs;

        var partner = Resources.Load<AudioClip>(string.Format(PartnerPath, randomCode));
        this.audioSoundEffectClips[(int)SoundEffect.Partner] = partner;

        var game_title = Resources.Load<AudioClip>(string.Format(TitlePath, randomCode));
        this.audioSoundEffectClips[(int)SoundEffect.GameTitle] = game_title;

        StartCoroutine(InitTitleBGM());
    }

    public static bool IsSoundBGM
    {
        get { return (PlayerPrefs.GetInt("SoundBGM", 1) == 1); }
        set { PlayerPrefs.SetInt("SoundBGM", value ? 1 : 0); }
    }

    public static bool IsSoundEffect
    {
        get { return (PlayerPrefs.GetInt("SoundEffect", 1) == 1); }
        set { PlayerPrefs.SetInt("SoundEffect", value ? 1 : 0); }
    }

    public enum BGM
    {
        Title,
        Lobby,
        InGame,
    }

    public enum SoundEffect
    {
        Button,
        GachaVideo,
        Gacha_1,
        Gacha_2,
        Partner,
        Snowballs,
        GameTitle,
        CardLight,
        StartButton,
    }


    public enum VoiceBundle
    {
        FirstLobby = 1,                       //로비 첫 진입 시
        ProfileEquip = 2,                     // 프로필 장착 버튼 터치 시
        GetMagazine = 3,                   // 로비에서 매거진 획득 연출 시 출력.
        EntryMagazine = 4,                // 매거진 씬 진입 시 
        SetLobbyBackground = 5,       // 화보 사진의 로비 장착 버튼 터치 시 출력
        EntryShop = 6,                      // 상점 씬 진입 시
        EntrySelectCard = 7,              // 뽑기 씬 진입 시
        EntryMyCard = 8,                  // 내 카드 씬 진입 시
        EntryDeco = 9,                     // 카드 꾸미기 씬 진입 시 
        CardUpgrade = 10,               // 카드 등급 업 팝업 등장 시
        StageStart = 11,                  // 게임 시작 버튼 터치 시
        StageClear = 12,                  // 스테이지 클리어 연출 등장 시
        StageFail = 13,                    // 레벨 실패 팝업 등장 시
        SkillGaugeMax = 14,            // 스킬 게이지가 MAX가 되었을 때 
        UseSkill = 15,                      // 스킬 사용 연출 등장 시
        Exit = 16,                           // 게임 종료 팝업 등장 시
    }

    public void SceneChangePlay(SceneController.Scene scene)
    {
        if (IsSoundBGM)
        {
            switch (scene)
            {
                case SceneController.Scene.Title:
                    if (audioBGM.clip != audioBGMClips[(int)BGM.Title] || !audioBGM.isPlaying)
                    {
                        audioBGM.clip = audioBGMClips[(int)BGM.Title];
                        audioBGM.Play();
                    }
                    break;
                case SceneController.Scene.MyCard:
                case SceneController.Scene.ArtBook:
                case SceneController.Scene.Lobby:
                case SceneController.Scene.SelectCard:
                case SceneController.Scene.Shop:

                    if (audioBGM.clip != audioBGMClips[(int)BGM.Lobby] || !audioBGM.isPlaying)
                    {
                        audioBGM.clip = audioBGMClips[(int)BGM.Lobby];
                        audioBGM.Play();
                    }
                    break;

                case SceneController.Scene.InGame:
                    if (audioBGM.clip != audioBGMClips[(int)BGM.InGame] || !audioBGM.isPlaying)
                    {
                        StartCoroutine(LoadIngameBGM());
                    }
                    break;
            }
        }
    }

    IEnumerator PlayAfterSec(AudioSource clip, float waitSec)
    {
        yield return new WaitForSeconds(waitSec);
        clip.Play();
    }

    public IEnumerator InitTitleBGM()
    {
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(CommonProcessController.GetTitleBGMUri, AudioType.OGGVORBIS))
        {
            yield return www.SendWebRequest();

            SBDebug.Log("InitTitleBGM res : " + www.result);
            if (www.result == UnityWebRequest.Result.Success)
            {
                AudioClip myClip = DownloadHandlerAudioClip.GetContent(www);
                
                audioBGMClips[(int)BGM.Title] = myClip;
                GameStorage.TitleBGMFilePath = CommonProcessController.GetTitleBGMUri;
            }
            //Asset Title 배경음이 존재하지 않는 경우 (최초) 
            else
            {
                var defaultBGMClip = Resources.Load<AudioClip>(TitleDefaultBGM);
                audioBGMClips[(int)BGM.Title] = defaultBGMClip;
            }
        }
    }

    public IEnumerator InitLobbyBGM()
    {
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(CommonProcessController.GetLobbyBGMUri, AudioType.OGGVORBIS))
        {
            yield return www.SendWebRequest();

            SBDebug.Log("InitLobbyBGM res : " + www.result);
            if (www.result == UnityWebRequest.Result.Success)
            {
                AudioClip myClip = DownloadHandlerAudioClip.GetContent(www);
                
                audioBGMClips[(int)BGM.Lobby] = myClip;
            }
        }
    }


    IEnumerator LoadIngameBGM()
    {    
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(CommonProcessController.GetCurrentStageBGMUri, AudioType.OGGVORBIS))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(www.error);
                audioBGM.clip = audioBGMClips[(int)BGM.InGame];
                audioBGM.Play();
            }
            else
            {
                AudioClip myClip = DownloadHandlerAudioClip.GetContent(www);

                audioBGM.clip = myClip;
                audioBGM.Play();
            }
        }
    }


    // 배경 음악 STOP.
    public void StopBGM()
    {
        IsSoundBGM = false;
        this.audioBGM.Stop();
    }

    // 배경 음악 PLAY.
    public void PlayBGM()
    {
        IsSoundBGM = true;

        if(SceneController.currentSceneSceneId == SceneController.Scene.InGame)
        {
            this.SceneChangePlay(SceneController.Scene.InGame);
        }
        else 
        {
            this.SceneChangePlay(SceneController.Scene.Lobby);
        }
    }

    // 효과음 STOP
    public void StopSoundEffect()
    {
        IsSoundEffect = false;
        this.audioSoundEffect.Stop();
    }

    // 효과음 PLAY.
    public void OnSoundEffect()
    {
        IsSoundEffect = true;
    }

    public void PlaySoundEffect(SoundEffect se)
    {
        if (IsSoundEffect)
        {
            this.audioSoundEffect.clip = audioSoundEffectClips[(int)se];
            audioSoundEffect.Play();
        }
    }

    public void PlaySoundEffect(SoundEffect se, Action onFinished)
    {
        if (IsSoundEffect)
        {
            this.audioSoundEffect.clip = audioSoundEffectClips[(int)se];
            audioSoundEffect.Play();

            CoroutineTaskManager.AddTask(_InvokeAfter(onFinished, audioSoundEffect.clip.length));
        }
        else
        {
            onFinished?.Invoke();
        }

        IEnumerator _InvokeAfter(Action cb, float sec)
        {
            yield return new WaitForSeconds(sec);
            cb?.Invoke();
        }
    }

    public Dictionary<int, List<VoiceInfo>> VoiceMap { get; private set; }

    public class VoiceInfo
    {
        public VoiceResource voiceResource;
        public ArtistVoice artistVoice;

        public VoiceInfo(VoiceResource voiceResource, ArtistVoice artistVoice)
        {
            this.voiceResource = voiceResource;
            this.artistVoice = artistVoice;
        }
    }

    public void SetVoiceAudio()
    {
        int count = 0;

        this.VoiceMap = new Dictionary<int, List<VoiceInfo>>();

        foreach (ArtistVoice data in SBDataSheet.Instance.ArtistVoice.Values)
        {
            string path = AssetPathController.PATH_FOLDER_ASSETS + SBDataSheet.Instance.VoiceResource[data.VoiceRes].Address;

            if (VoiceMap.ContainsKey(data.VoiceBundle))
            {
                VoiceMap[data.VoiceBundle].Add(new VoiceInfo(SBDataSheet.Instance.VoiceResource[data.VoiceRes], data));
            }
            else
            {
                List<VoiceInfo> pathList = new List<VoiceInfo>();
                pathList.Add(new VoiceInfo(SBDataSheet.Instance.VoiceResource[data.VoiceRes], data));

                VoiceMap.Add(data.VoiceBundle, pathList);
            }

            count++;
        }

        voiceList = new List<VoiceResource>();
        foreach (VoiceResource data in SBDataSheet.Instance.VoiceResource.Values)
        {
            voiceList.Add(data);
        }

        //audioVoiceClips = new AudioClip[count];

        audioVoiceClips = new AudioClip[SBDataSheet.Instance.VoiceResource.Values.Count];

    }

    public void PlayVoice(VoiceBundle bundle, int artistCode)
    {
        if (!IsSoundEffect)
        {
            return;
        }

        var Infolist = VoiceMap[(int)bundle];

        Infolist = Infolist.FindAll(x => x.artistVoice.ArtistCode == artistCode);

        int index = Random.Range(0, Infolist.Count);

        var data = Infolist[index];

        string path = AssetPathController.PATH_FOLDER_ASSETS + data.voiceResource.Address;

#if (UNITY_ANDROID || UNITY_IOS)
        path = string.Format("file://{0}", path);
#endif

        int voiceIndex = voiceList.FindIndex(x => x.Code == data.voiceResource.Code);

        CoroutineTaskManager.AddTask(GetAudioClip(path, voiceIndex));
    }

    Coroutine AutofadeInCoroutine;
    Coroutine fadeOutCoroutine;
    Coroutine fadeInCoroutine;

    IEnumerator GetAudioClip(string uri, int index)
    {
        if (audioVoiceClips[index] != null)
        {
            audioVoice.clip = audioVoiceClips[index];

            if (fadeInCoroutine != null)
            {
                StopCoroutine(fadeInCoroutine);
            }
            if (AutofadeInCoroutine != null)
            {
                StopCoroutine(AutofadeInCoroutine);
            }
            if (fadeOutCoroutine != null)
            {
                StopCoroutine(fadeOutCoroutine);
            }
            fadeOutCoroutine = StartCoroutine(BGMFadeOut(audioBGM, 0.35f));
            AutofadeInCoroutine = StartCoroutine(ControllVoiceVolume());

            audioVoice.Play();
        }
        else
        {
            using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.OGGVORBIS))
            {
                yield return www.SendWebRequest();

                if (www.result == UnityWebRequest.Result.ConnectionError)
                {
                    Debug.Log(www.error);
                }
                else
                {
                    AudioClip myClip = DownloadHandlerAudioClip.GetContent(www);

                    audioVoice.clip = audioVoiceClips[index] = myClip;

                    if (fadeInCoroutine != null)
                    {
                        StopCoroutine(fadeInCoroutine);
                    }
                    if (AutofadeInCoroutine != null)
                    {
                        StopCoroutine(AutofadeInCoroutine);
                    }
                    if (fadeOutCoroutine != null)
                    {
                        StopCoroutine(fadeOutCoroutine);
                    }
                    fadeOutCoroutine = StartCoroutine(BGMFadeOut(audioBGM, 0.35f));
                    AutofadeInCoroutine = StartCoroutine(ControllVoiceVolume());

                    audioVoice.Play();
                }
            }
        }
    }


    IEnumerator ControllVoiceVolume()
    {
        do
        {
            yield return null;
        }
        while (audioVoice.isPlaying);

        if (fadeInCoroutine != null)
        {
            StopCoroutine(fadeInCoroutine);
        }
        fadeInCoroutine = StartCoroutine(BGMFadeIn(audioBGM, 0.4f));
    }


    public IEnumerator BGMFadeOut(AudioSource audioSource, float FadeTime)
    {
        float startVolume = audioSource.volume;

        while (audioSource.volume > 0.15f)
        {
            audioSource.volume -= startVolume * Time.deltaTime / FadeTime;

            yield return null;
        }
        audioSource.volume = 0.15f;
    }

    public IEnumerator BGMFadeIn(AudioSource audioSource, float FadeTime)
    {
        float startVolume = 0.15f;

        while (audioSource.volume < 0.4f)
        {
            audioSource.volume += startVolume * Time.deltaTime / FadeTime;

            yield return null;
        }

        audioSource.volume = 0.4f;
    }

    public void AllStopCourutine()
    {
        if (fadeInCoroutine != null)
        {
            StopCoroutine(fadeInCoroutine);
        }
        if (AutofadeInCoroutine != null)
        {
            StopCoroutine(AutofadeInCoroutine);
        }
        if (fadeOutCoroutine != null)
        {
            StopCoroutine(fadeOutCoroutine);
        }
    }

    public void SetBGMVolume(float value)
    {
        audioBGM.volume = value;
    }


}
