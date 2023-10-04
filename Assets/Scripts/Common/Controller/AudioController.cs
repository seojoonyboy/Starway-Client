using System;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using Snowballs.Client.Model;
using DG.Tweening;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;
using Random = UnityEngine.Random;

public class AudioController : MonoBehaviour
{
    [SerializeField] private AudioSource audioBGM;
    [SerializeField] private AudioClip[] audioBGMClips;

    [SerializeField] private AudioSource[] audioSoundEffects;
    [SerializeField] private AudioSource[] rocketSEChannel;
    [SerializeField] private AudioSource[] bombSEChannel;
    [SerializeField] private AudioSource[] paperPlaneMeteorChannel;
    [SerializeField] private AudioSource[] mirrorballBlackHollChannel;
    [SerializeField] private AudioSource[] shootingStarChannel;
    [SerializeField] private AudioSource[] missionBlockChannel;
    [SerializeField] private AudioSource[] normalBlockChannel;
    [SerializeField] private AudioSource[] previewChannel;
    
    [SerializeField] private AudioSource[] lobbyRankBtnChannel;
    [SerializeField] private AudioSource[] menuBtnChannel;
    [SerializeField] private AudioSource[] playBtnChannel;

    [SerializeField] private AudioSource audioVoice;
    [SerializeField] private AudioClip[] audioVoiceClips;

    [SerializeField] private AudioMixerManager audioMixer;

    List<VoiceResource> voiceList;
    const string TitleDefaultBGM = "Sounds/download_eunbi_master";

    [SerializedDictionary("Sheet Name", "Sheet List")]
    public SerializedDictionary<string, List<AudioSheetData>> audioDict;
    
    public void Awake()
    {
        int randomCode = Random.Range(1, 9);

        StartCoroutine(InitTitleBGM());
        
        this.SetMasterMixerVolume(0.0f);
        this.SetBgmMixerVolume(0);
        this.SetSoundEffectMixerVolume(0.0f);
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

    private List<AudioClipInfo> ingameAudioClipInfos = new List<AudioClipInfo>();
    
    public class AudioClipInfo
    {
        public AudioSource audioSource;
        public AudioClip clip;
        
        public float remainTime;

        public AudioClipInfo(AudioSource audioSource, AudioClip clip)
        {
            this.clip = clip;
            this.audioSource = audioSource;
            
            remainTime = 0.0f;
        }
    }

    private void Update()
    {
        foreach (AudioClipInfo clipInfo in this.ingameAudioClipInfos)
        {
            clipInfo.remainTime = clipInfo.clip.length - clipInfo.audioSource.time;
        }
    }

    public void SceneChangePlay(SceneController.Scene scene)
    {
        audioBGM.volume = 1.0f;
        
        this.SetBgmMixerVolume(0);
        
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
                case SceneController.Scene.RhythmLobby:
                    if (audioBGM.clip != audioBGMClips[(int)BGM.Lobby] || !audioBGM.isPlaying)
                    {
                        audioBGM.clip = audioBGMClips[(int)BGM.Lobby];
                        audioBGM.Stop();
                    }
                    this.SetBgmMixerVolume(-4);
                    audioBGM.volume = 0f;
                    break;
                case SceneController.Scene.MyCard:
                case SceneController.Scene.ArtBook:
                case SceneController.Scene.SelectLobby:
                case SceneController.Scene.PuzzleLobby:                
                case SceneController.Scene.SelectCard:
                case SceneController.Scene.Shop:
                    if (audioBGM.clip != audioBGMClips[(int)BGM.Lobby] || !audioBGM.isPlaying)
                    {
                        audioBGM.clip = audioBGMClips[(int)BGM.Lobby];
                        audioBGM.Play();
                    }
                    
                    this.SetBgmMixerVolume(-4);
                    audioBGM.volume = 0.5f;
                    break;

                case SceneController.Scene.InGame:
                    if (audioBGM.clip != audioBGMClips[(int)BGM.InGame] || !audioBGM.isPlaying)
                    {
                        StartCoroutine(LoadIngameBGM());
                    }
                    this.SetBgmMixerVolume(-4);
                    audioBGM.volume = 0.7f;
                    break;
            }
        }
    }
    
    public void SetMasterMixerVolume(float volume)
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                this.audioMixer.SetMasterMixerVolume(volume);
                break;
        }
    }

    public void SetSoundEffectMixerVolume(float volume)
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                this.audioMixer.SetSoundEffectMixerVolume(volume);
                break;
        }
    }

    public void SetBgmMixerVolume(int volume)
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                this.audioMixer.SetBgmMixerVolume(volume);
                break;
        }
    }

    public IEnumerator InitTitleBGM()
    {
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(CommonProcessController.GetTitleBGMUri, AudioType.OGGVORBIS))
        {
            yield return www.SendWebRequest();

            // SBDebug.Log("InitTitleBGM res : " + www.result);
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

            // SBDebug.Log("InitLobbyBGM res : " + www.result);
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
            this.SceneChangePlay(SceneController.Scene.SelectLobby);
        }
    }

    // 효과음 STOP
    public void StopSoundEffect()
    {
        IsSoundEffect = false;

        foreach (AudioSource audioSource in audioSoundEffects)
        {
            audioSource.Stop();
        }
    }

    // 효과음 PLAY.
    public void OnSoundEffect()
    {
        IsSoundEffect = true;
    }

    private List<AudioClip> muteAudioClip = new List<AudioClip>();
    
    public void MuteSoundEffect(string sheetName, int id, float duration = 0.3f)
    {
        foreach (AudioSource audioSource in audioSoundEffects)
        {
            var targetClip = this.audioDict[sheetName].Find(x => x.ID == id).audioClip;
            if (targetClip != null)
            {
                muteAudioClip.Add(targetClip);
                
                CoroutineTaskManager.AddTask(_InvokeAfter(duration, targetClip));
                
                if (audioSource.clip == targetClip)
                {
                    audioSource.volume = 1.0f;
                    audioSource.Stop();
                    audioSource.clip = null;
                }
            }
        }
        
        IEnumerator _InvokeAfter(float sec, AudioClip clip)
        {
            yield return new WaitForSeconds(sec);
            muteAudioClip.Remove(clip);
        }
    }

    public void ResetSoundEffect()
    {
        foreach (AudioSource audioSource in audioSoundEffects)
        {
            if(audioSource == null) continue;
            
            audioSource.Stop();
            audioSource.volume = 1.0f;
            audioSource.clip = null;
        }
    }


    private Coroutine fadeInOutCor = null;
    public void FadeInOutBGM(float duration, float startVolume, float minVolume)
    {
        if(fadeInOutCor != null) StopCoroutine(fadeInOutCor);
        fadeInOutCor = StartCoroutine(_Task(duration));
        
        IEnumerator _Task(float duration)
        {
            if (audioBGM != null) { audioBGM.volume = minVolume; }
            yield return new WaitForSeconds(duration);
            if (audioBGM != null) { audioBGM.volume = startVolume; }
            
            // float startVal = startVolume;
            // float currVal = startVal;
            // while (currVal > minVolume)
            // {
            //     currVal -= startVal * 0.1f * Time.deltaTime / (duration * 0.5f);
            //     if (audioBGM != null) { audioBGM.volume = currVal; }
            //     yield return null;
            // }
            //
            // while (currVal < startVal)
            // {
            //     currVal += startVal * 0.1f * Time.deltaTime / (duration * 0.5f);
            //     if (audioBGM != null) { audioBGM.volume = currVal; }
            //     yield return null;
            // }
            //
            fadeInOutCor = null;
        }
    }

    public void PlaySoundEffect(string sheetName, int id, Action onFinished, float volume = 1.0f)
    {
        if (IsSoundEffect)
        {
            try
            {
                AudioClip targetClip = this.audioDict[sheetName].Find(x => x.ID == id).audioClip;
                if (muteAudioClip.Contains(targetClip)) { return; }
                
                AudioSource audioSource = this.GetAvailableAudioSource(sheetName, id);
                audioSource.clip = this.audioDict[sheetName].Find(x => x.ID == id).audioClip;
                audioSource.volume = volume;
                audioSource.Play();

                if (IsSpecialBlockSE(sheetName, id))
                {
                    this.ingameAudioClipInfos.Add(new AudioClipInfo(audioSource, audioSource.clip));
                }
                else if (IsNormalBlockExplodeSE(sheetName, id))
                {
                    this.ingameAudioClipInfos.Add(new AudioClipInfo(audioSource, audioSource.clip));
                }
                
                CoroutineTaskManager.AddTask(_InvokeAfter(
                    onFinished, 
                    audioSource.clip.length + 1.0f, 
                    audioSource, 
                    sheetName, 
                    id)
                );
            }
            catch (Exception ex)
            {
                SBDebug.Log(
                    string.Format("음원을 찾을 수 없습니다! sheet명 : {0}, id값 : {1}", sheetName, id)
                );
                
                onFinished?.Invoke();
            }
            
            IEnumerator _InvokeAfter(Action cb, float sec, AudioSource audioSource, string sheetName, int id)
            {
                yield return new WaitForSeconds(sec);
                audioSource.Stop();
                audioSource.volume = 1.0f;
                audioSource.clip = null;

                if (this.IsSpecialBlockSE(sheetName, id))
                {
                    var targetItem = this.ingameAudioClipInfos.Find(
                        x => x.clip == audioSource.clip
                    );
                    
                    if(targetItem != null) this.ingameAudioClipInfos.Remove(targetItem);
                }
                cb?.Invoke();
            }
        }
        else
        {
            onFinished?.Invoke();
        }
    }

    private bool IsSpecialBlockSE(string sheetName, int id)
    {
        if (sheetName != "Ingame") return false;
        return (id >= 3) && (id <= 17);
    }

    private bool IsNormalBlockExplodeSE(string sheetName, int id)
    {
        if (sheetName != "Ingame") return false;
        return id == 0;
    }

    private AudioSource GetAvailableAudioSource(string sheetName, int id)
    {
        AudioSource[] targetChannel = null;
        if (sheetName == "Ingame")
        {
            //일반블록 SE
            if (id == 0 || id == 1 || id == 2)
            {
                targetChannel = normalBlockChannel;
                
                //일반 블록 Explode FadeOut 처리
                // if (id == 0) { this.FadeOutBlockExplodeSounds(targetChannel); }
            }
            //폭탄 SE
            if (id == 3 || id == 4 || id == 5)
            {
                targetChannel = bombSEChannel;
                this.FadeOutBlockExplodeSounds(targetChannel);
            }
            //로켓 SE
            else if (id == 6 || id == 7)
            {
                targetChannel = rocketSEChannel;
                this.FadeOutBlockExplodeSounds(targetChannel);
            }
            //비행기&메테오 SE
            else if (id == 8 || id == 9 || id == 10 || id == 11)
            {
                targetChannel = paperPlaneMeteorChannel;
                this.FadeOutBlockExplodeSounds(targetChannel);
            }
            //블랙홀&미려볼 SE
            else if (id == 12 || id == 13)
            {
                targetChannel = mirrorballBlackHollChannel;
                this.FadeOutBlockExplodeSounds(targetChannel);
            }
            //슈팅스타 SE
            else if (id == 14 || id == 15 || id == 16 || id == 17)
            {
                targetChannel = shootingStarChannel;
            }
            //미션 관련 SE
            else if (id == 18 || id == 19 || id == 20)
            {
                targetChannel = missionBlockChannel;
                this.FadeOutBlockExplodeSounds(targetChannel);
            }
        }
        else
        {
            if (sheetName == "Lobby" && id == 1)
            {
                targetChannel = this.menuBtnChannel;
            }
            else if (sheetName == "Lobby" && id == 2)
            {
                targetChannel = this.playBtnChannel;
            }
            else if (sheetName == "Lobby" && id == 3)
            {
                targetChannel = this.lobbyRankBtnChannel;
            }
            else
            {
                targetChannel = audioSoundEffects;   
            }
        }

        if (targetChannel != null)
        {
            foreach (AudioSource audioSource in targetChannel)
            {
                if (audioSource.clip == null)
                {
                    return audioSource;
                }
            }
        }
        return null;
    }

    //음원이 중첩되었을 때 처리를 위한 기존 음원 FadeOut 처리 
    public void FadeOutBlockExplodeSounds(AudioSource[] targetChannel)
    {
        foreach (AudioSource source in targetChannel)
        {
            if (source.clip != null && source.isPlaying)
            {
                var targetClip = this.ingameAudioClipInfos.Find(x => x.clip == source.clip);
                if (targetClip != null)
                {
                    // SBDebug.Log("SJW remain clip time : " + targetClip.remainTime);
                    //source.Stop();
                    
                    source
                        .DOFade(0, targetClip.remainTime)
                        .SetEase(Ease.OutQuint);
                }
            }
        }

        void StopAudioSource(AudioSource audioSource)
        {
            audioSource.Stop();
            audioSource.clip = null;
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

    public bool ReadAudioExcelSheetData()
    {
        try
        {
            string[] filteredSheetNames = new string[] { "BGM", "Card", "Common", "Ingame", "Intro", "Lobby" };

            audioDict = new SerializedDictionary<string, List<AudioSheetData>>();
            foreach (var sheetName in filteredSheetNames)
            {
                List<AudioSheetData> dataList = new List<AudioSheetData>();
                var data = Resources.Load("Sounds/Sheets/" + sheetName) as TextAsset;
                // SBDebug.Log("Audio Controller 03");
                if (data != null)
                {
                    var jArray = JArray.Parse(data.text);
                    // SBDebug.Log("Audio Controller 04");
                    foreach (JObject item in jArray)
                    {
                        string id = item.GetValue("id").ToString();
                        string keyName = item.GetValue("keyName").ToString();
                        string path = item.GetValue("path").ToString().Split('.')[0];

                        // SBDebug.Log("Audio Controller id : " + id);
                        // SBDebug.Log("Audio Controller keyName : " + keyName);
                        // SBDebug.Log("Audio Controller path : " + path);
                    
                        AudioSheetData audioSheetData = new AudioSheetData(id, keyName, path);
                        dataList.Add(audioSheetData);
                    }
                }

                this.audioDict.Add(sheetName, dataList);
            }
            return true;
        }
        catch (Exception ex)
        {
            SBDebug.LogWarning("Audio Controller Init Error : " + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// AudioSheets.xlsx 파일 기준으로 해당하는 AudioClip을 찾아 반환
    /// </summary>
    /// <param name="key1">시트 이름</param>
    /// <param name="key2">시트 내부 KeyName 컬럼 값</param>
    /// <returns>AudioClip 음원 파일</returns>
    public AudioClip GetTargetAudioClip(string key1, string key2)
    {
        if (this.audioDict == null) return null;
        if (!this.audioDict.ContainsKey(key1)) return null;

        var targetAudioSheet = this.audioDict[key1].Find(x => x.keyName == key2);
        if (targetAudioSheet == null) return null;
        
        return targetAudioSheet.audioClip;
    }

    /// <summary>
    /// AudioSheets.xlsx 파일 기준으로 해당하는 AudioClip을 찾아 반환
    /// </summary>
    /// <param name="key">시트 이름</param>
    /// <param name="code">시트 내부 ID 컬럼 값</param>
    /// <returns>AudioClip 음원 파일</returns>
    public AudioClip GetTargetAudioClip(string key, int code)
    {
        if (this.audioDict == null) return null;
        if (!this.audioDict.ContainsKey(key)) return null;

        var targetAudioSheet = this.audioDict[key].Find(x => x.ID == code);
        if (targetAudioSheet == null) return null;
        
        return targetAudioSheet.audioClip;
    }
}

[System.Serializable]
public class AudioSheetData
{
    public Int32 ID;
    public string keyName;
    public string path;

    public AudioClip audioClip;
    
    public AudioSheetData(string code, string keyName, string path)
    {
        Int32.TryParse(code, out this.ID);
        this.keyName = keyName;
        this.path = path;
            
        this.audioClip = Resources.Load(this.path) as AudioClip;
    }
}