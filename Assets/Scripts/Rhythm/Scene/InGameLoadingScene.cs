using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Snowballs.Client.Scene;
using Snowballs.Client.View;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Snowballs.Client.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using Snowballs.Client.Foundation;
using Snowballs.Sheets;
using System.Text;
using Snowballs.Client.Type;
#if UNITY_ANDROID
using UnityEngine.AdaptivePerformance;
using UnityEngine.AdaptivePerformance.Samsung.Android;
#endif

namespace Artistar.Rhythm.Core
{
    public class InGameLoadingScene : MonoBehaviour
    {
        // const string StageFilePath = "STAGEs/0003";
        // const string AudioFilePath = "";

        [SerializeField]
        private GameObject inputPopup;

        [SerializeField]
        private TMP_InputField jsonInput;

        [SerializeField]
        private TMP_InputField musicInput;


        [SerializeField]
        private GameObject settingPopup;

        [SerializeField]
        private Toggle videoBackground;

        [SerializeField]
        private Toggle videoBackground2;

        [SerializeField]
        private Toggle videoBoard;

        [SerializeField]
        private Toggle effectLightStick;

        [SerializeField]
        private Toggle effectLight;

        [SerializeField]
        private Toggle effectStatusUI;

        [SerializeField]
        private Slider videoAlphaSlider;

        [SerializeField]
        private Toggle SceneStatus;


        [SerializeField]
        private TMP_Text velocity;

        [SerializeField]
        private Button velocityPlus;

        [SerializeField]
        private Button velocityMinus;


        [SerializeField]
        private TMP_InputField controlInput;

        [SerializeField]
        private TMP_Text syncInput;

        //    [SerializeField]
        //     private GameObject videoPlayers;

        [SerializeField]
        private Image difficult;

        [SerializeField]
        private Image difficultBorder;

        [SerializeField]
        private SpriteMulti difficultSprites;

        [SerializeField]
        private SpriteMulti difficultBorderSprites;

        [SerializeField]
        private RawImage album;

        [SerializeField]
        private TMP_Text title;

        public static InGameLoadingData LoadDatas = new InGameLoadingData();

        // For LYC.
        public static bool IsTestPlay = false;


        void Start()
        {

            if (GameScene.Instance != null)
            {
                GameScene.Instance.RefreshMenuUI(false);
            /*    GameScene.Instance.AudioController.AllStopCourutine();
                GameScene.Instance.AudioController.enabled = false;
                GameScene.Instance.AudioController.gameObject.SetActive(false);*/
                GameScene.Instance.enabled = false;
            }

#if UNITY_EDITOR
            Application.runInBackground = true;
#endif

#if !LOAD_WEB
            SetVelocity(0);
            InitControl();
            InitSync();
            //    settingPopup.gameObject.SetActive(true);


#else
            inputPopup.gameObject.SetActive(true);
#endif

            //DontDestroyOnLoad(videoPlayers);

            this.difficult.sprite = this.difficultSprites.GetSprite((int)GameStorage.RhythmGameStorage.StartStageInfo.difficulty -1);
            this.difficult.SetNativeSize();
            this.difficultBorder.sprite = this.difficultBorderSprites.GetSprite((int)GameStorage.RhythmGameStorage.StartStageInfo.difficulty - 1);

            var rhythmGameStorageStartStageInfo = GameStorage.RhythmGameStorage.StartStageInfo;
            if (rhythmGameStorageStartStageInfo.IsTutorial())
            {
                var song = SBDataSheet.Instance.RhythmSongList[1021];
                var album = song.GetRhythmAlbumThemeByRhythmAlbumSong();

                this.album.SetTexture(TextureController.GetTexturePath(album.GetRhythmAlbumCoverResourceByRhythmAlbumCoverResource()));

                this.title.text = LocaleController.GetLocale(song.GetRhythmSongLocaleByRhythmSongLocale()) ;
            }
            else
            {
                var song = SBDataSheet.Instance.RhythmSongList[GameStorage.RhythmGameStorage.StartStageInfo.musicCode];
                var album = song.GetRhythmAlbumThemeByRhythmAlbumSong();

                this.album.SetTexture(TextureController.GetTexturePath(album.GetRhythmAlbumCoverResourceByRhythmAlbumCoverResource()));

                this.title.text = LocaleController.GetLocale(song.GetRhythmSongLocaleByRhythmSongLocale()) ;
            }

            this.SetTargetFrameRate();

            this.StartCoroutine(PlayEffectSound());

            BlackNormalFade.FadeIn(() =>
            {
          
                OnCliCkStart();
            });
        }

        IEnumerator PlayEffectSound()
        {
            yield return new WaitForSeconds(0.35f);
            CommonProcessController.PlayOneShotEffectSound("Lobby", 4, 4, 1f);
        }

        private void SetTargetFrameRate()
        {
#if UNITY_ANDROID
            // 가변 재생이 가능한 기기들이고 60Hz 이상의 프레임이 있는 기기들의 targetFrameRate 을 셋팅해준다.
            // https://docs.unity3d.com/Packages/com.unity.adaptiveperformance.samsung.android@5.0/manual/vrr.html
            if (Holder.Instance != null && Holder.Instance.Active)
            {
                if (VariableRefreshRate.Instance != null)
                {
                    int[] SupportedRefreshRates = VariableRefreshRate.Instance.SupportedRefreshRates;

                    int frameRate = SupportedRefreshRates[SupportedRefreshRates.Length - 1];

                    /*for(int i = 0; i < SupportedRefreshRates.Length; i++)
                    {
                        if(SupportedRefreshRates[i] == 60)
                        {
                            VariableRefreshRate.Instance.SetRefreshRateByIndex(i);
                            Application.targetFrameRate = 60;
                            return;
                        }
                    }*/

                    if (frameRate > 60)
                    {
                        VariableRefreshRate.Instance.SetRefreshRateByIndex(SupportedRefreshRates.Length - 1);

                        Debug.Log("[SDJ] frameRate : " + frameRate);

                        Application.targetFrameRate = frameRate;
                        return;
                    }
                }
            }
#elif !UNITY_EDITOR && UNITY_IOS

            // iOS도 필요에따라 높일지 정해야함.
            // iOS 는 그냥 최대 60으로 감.

#endif
            Application.targetFrameRate = 60;

        }

        async UniTask Initialize()
        {
 
#if !LOAD_WEB
            this.LoadKnotSprite();

            if (!IsTestPlay)
            {
                this.LoadStageFile();
            }


            this.LoadTempo();

            this.LoadSortedKnots();

            if (!GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
            {
                this.SetBoosterNote();   
            }

            this.SetSetting();

            this.SetVariables();

            await this.LoadVideo();

            if (!IsTestPlay)
            {
                await this.LoadAudioTask();
            }

            // SceneManager.LoadScene("RhythmInGame", LoadSceneMode.Single);

            await UniTask.Delay(TimeSpan.FromSeconds(0.5f));

            BlackNormalFade.FadeOut(() =>
            {
                GameScene.Instance.HeartAutoCharger.StopTimer();
                GameScene.Instance.CloverAutoCharger.StopTimer();
                GameScene.Instance.RhythmTicketAutoCharger.StopTimer();
                SceneController.OpenScene(SceneController.Scene.RhythmInGame, () =>
                {

                });
            });
#else
            this.LoadKnotSprite();
            StartCoroutine(GetJsonData());
#endif
        }

        void LoadKnotSprite()
        {
            if (InGameLoadingScene.LoadDatas.NodeSprites == null)
            {
                InGameLoadingScene.LoadDatas.NodeSprites = new Sprite[10];
                for (int i = 0; i < 10; i++)
                {
                    byte[] nt = new byte[] { (byte)(65 + (byte)i) };
                    string nts = System.Text.Encoding.ASCII.GetString(nt, 0, 1);
                    InGameLoadingScene.LoadDatas.NodeSprites[i] = Resources.Load("KNOTs/Note" + nts, typeof(Sprite)) as Sprite;
                }
            }
        }

        async UniTask BackgroundPictureAsync(WWWFile.DownloadPath path)
        {
            bool isResult = false;
            TextureController.GetTexture(path, true, (isSuccess, newTexture) =>
            {
                if (isSuccess)
                {
                    InGameLoadingScene.LoadDatas.bacgroundImage = newTexture;
                }
                else
                {
                    // 기본으로 셋팅해주자.
                }

                isResult = true;

            });

            await UniTask.WaitUntil(() => isResult);
        }

        async UniTask BackgroundVideoAsync(string url)
        {
            string videoFilePath = url;
#if (UNITY_ANDROID || UNITY_IOS) //&& !UNITY_EDITOR
            videoFilePath = string.Format("file://{0}", videoFilePath);
#endif
            SBDebug.Log("Video Path ko : " + videoFilePath);

            GameScene.Instance.RhythmBackgroundVideoPlayer.url = videoFilePath;

           GameScene.Instance.RhythmBackgroundVideoPlayer.Prepare();

            await UniTask.WaitUntil(() => GameScene.Instance.RhythmBackgroundVideoPlayer.isPrepared);
        }


        async UniTask BoardVideoAsync(List<string> urls)
        {
            for (int i = 0; i < GameScene.Instance.RhythmBoardVideoPlayers.Length; i++)
            {
                GameScene.Instance.RhythmBoardVideoPlayers[i].enabled = false;
            }


            for (int i = 0; i < urls.Count; i++)
            {
                GameScene.Instance.RhythmBoardVideoPlayers[i].enabled = true;

                string videoFilePath = urls[i];
#if (UNITY_ANDROID || UNITY_IOS) //&& !UNITY_EDITOR
                videoFilePath = string.Format("file://{0}", videoFilePath);
#endif
                SBDebug.Log("Video Path ko : " + videoFilePath);

                GameScene.Instance.RhythmBoardVideoPlayers[i].url = videoFilePath;

                GameScene.Instance.RhythmBoardVideoPlayers[i].Prepare();
            }

            await UniTask.WaitUntil(() =>
            (GameScene.Instance.RhythmBoardVideoPlayers[0].enabled) ? GameScene.Instance.RhythmBoardVideoPlayers[0].isPrepared : true
            && (GameScene.Instance.RhythmBoardVideoPlayers[1].enabled) ? GameScene.Instance.RhythmBoardVideoPlayers[1].isPrepared : true
            && (GameScene.Instance.RhythmBoardVideoPlayers[2].enabled) ? GameScene.Instance.RhythmBoardVideoPlayers[2].isPrepared : true
            && (GameScene.Instance.RhythmBoardVideoPlayers[3].enabled) ? GameScene.Instance.RhythmBoardVideoPlayers[3].isPrepared : true
            && (GameScene.Instance.RhythmBoardVideoPlayers[4].enabled) ? GameScene.Instance.RhythmBoardVideoPlayers[4].isPrepared : true
            && (GameScene.Instance.RhythmBoardVideoPlayers[5].enabled) ? GameScene.Instance.RhythmBoardVideoPlayers[5].isPrepared : true);

        }


        IEnumerator GetJsonData()
        {
            using (UnityWebRequest webRequest = UnityWebRequest.Get(jsonInput.text))
            {
                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    var json = webRequest.downloadHandler.text;

                    JObject obj = JObject.Parse(json);
                    this.LoadFromJObject(obj);

                    this.LoadTempo();

                    this.LoadSortedKnots();

                    this.SetBoosterNote();

                    //this.SetBasicSetting();
                    this.SetSetting();

                    this.LoadVideo();

                    StartCoroutine(this.GetAudioData());
                }
            }
        }

        IEnumerator GetAudioData()
        {
            using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(musicInput.text, AudioType.MPEG))
            {
                yield return www.SendWebRequest();

                if (www.result == UnityWebRequest.Result.ConnectionError)
                {
                    SBDebug.Log(www.error);
                }
                else
                {
                    AudioClip audioClip = DownloadHandlerAudioClip.GetContent(www);

                    InGameLoadingScene.LoadDatas.AudioClips.Add(audioClip);

                    //.LoadScene("RhythmInGame", LoadSceneMode.Single);

                    BlackNormalFade.FadeOut(() =>
                    {
                        SceneController.OpenScene(SceneController.Scene.RhythmInGame, () =>
                        {

                        });
                    });
                }
            }
        }

        public void OnClickURLStart()
        {
            SetVelocity(0);
            InitControl();
            InitSync();
            settingPopup.gameObject.SetActive(true);
        }

        public void OnCliCkStart()
        {
            InGameLoadingScene.LoadDatas.Clear();

            if (InGameLoadingScene.IsTestPlay)
            {
                StartCoroutine(GetJsonData(() =>
                {
                    StartCoroutine(GetMusicData(() =>
                    {
                        Initialize().Forget();
                    }));
                }));
            }
            else
            {
                Initialize().Forget();
            }
        }

        void LoadStageFile()
        {
            string json = String.Empty;
            if (GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
            {
                json = GameStorage.RhythmGameStorage.GetTutorialJsonString();
            }
            else
            {
                if (File.Exists(GameStorage.RhythmGameStorage.StartStageInfo.GetPlaySongNotePath))
                {
                    json = File.ReadAllText(GameStorage.RhythmGameStorage.StartStageInfo.GetPlaySongNotePath);
                }

                /*TextAsset targetFile = Resources.Load<TextAsset>(
                    GameStorage.RhythmGameStorage.GetDummyStageFilePath()
                );
                json = targetFile.text;*/
            }
            
            JObject obj = JObject.Parse(json);
            this.LoadFromJObject(obj);
        }


        IEnumerator GetJsonData(Action callback)
        {
            using (UnityWebRequest webRequest = UnityWebRequest.Get(this.jsonInput.text))
            {
                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    var json = webRequest.downloadHandler.text;

                    JObject obj = JObject.Parse(json);
                    this.LoadFromJObject(obj);
                }

                callback();
            }
        }


        IEnumerator GetMusicData(Action callback)
        {
            using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(musicInput.text, AudioType.MPEG))
            {
                yield return www.SendWebRequest();

                if (www.result == UnityWebRequest.Result.ConnectionError)
                {
                    Debug.Log(www.error);
                }
                else
                {
                    AudioClip audioClip = DownloadHandlerAudioClip.GetContent(www);

                    InGameLoadingScene.LoadDatas.AudioClips.Add(audioClip);
                }

                callback();
            }
        }


        void SetBoosterNote()
        {
            if (GameStorage.RhythmGameStorage.StartStageInfo.BoosterNoteCount == 0)
            {
                return;
            }

            int boosterCount = 0;

            for (int i = 0; i < InGameLoadingScene.LoadDatas.SortedKnots.Count; i++)
            {
                int randomIndex = UnityEngine.Random.Range(0, InGameLoadingScene.LoadDatas.SortedKnots.Count);

                var Knot = InGameLoadingScene.LoadDatas.SortedKnots[randomIndex];

                if(Knot.knotType == KnotType.Note && Knot is Note)
                {
                    var note = (Note)Knot;

                    if(note.type ==NoteType.A)
                    {
                        note.type = NoteType.D;
                        note.isBoosterNote = true;
                        boosterCount++;
                    }
                }

                if(boosterCount >= GameStorage.RhythmGameStorage.StartStageInfo.BoosterNoteCount)
                {
                    break;
                }
            }
        }

        public void LoadFromJObject(JObject obj)
        {
            InGameLoadingScene.LoadDatas.Knots.Clear();

            JArray knots = obj["KNOTs"] as JArray;
            if (null != knots)
            {
                foreach (JObject o in knots)
                {
                    Knot knot = Knot.Factory(o);
                    if (null != knot)
                    {
                        this.AddKnot(knot);
                    }
                }
            }

            InGameLoadingScene.LoadDatas.Lines.Clear();
            JArray lines = obj["LINEs"] as JArray;
            if (null != lines)
                foreach (JObject dicLine in lines)
                {
                    Line line = new Line();
                    if (null != line)
                    {
                        line.LoadFromJObject(dicLine);
                        JObject from = dicLine["from"] as JObject;
                        JObject to = dicLine["to"] as JObject;
                        if (from.ContainsKey("key") && from.ContainsKey("uniq") && to.ContainsKey("key") && to.ContainsKey("uniq"))
                        {
                            string fromKey = (string)from["key"];
                            UInt32 fromUniq = (UInt32)from["uniq"];
                            Note fromNote = (Note)this.GetKnot(fromKey, fromUniq);
                            string toKey = (string)to["key"];
                            UInt32 toUniq = (UInt32)to["uniq"];
                            Note toNote = (Note)this.GetKnot(toKey, toUniq);
                            if (null != fromNote && null != toNote)
                            {
                                line.fromNote = fromNote;
                                line.toNote = toNote;
                                this.AddLine(line);
                                // Debug.Log("ADD LINE " + fromKey + " to " + toKey);
                            }
                        }
                    }
                }
        }

        public void AddKnot(Knot knot)
        {
            List<Knot> branch = null;
            string key = knot.key;
            if (!InGameLoadingScene.LoadDatas.Knots.ContainsKey(key))
            {
                branch = new List<Knot>();
                InGameLoadingScene.LoadDatas.Knots.Add(key, branch);
            }
            else
            {
                branch = InGameLoadingScene.LoadDatas.Knots[key];
            }
            if (branch.Count < Constants.MAX_KNOTS_IN_BRANCH)
            {
                branch.Add(knot);
                return;
            }
        }


        public Knot GetKnot(string key, UInt32 uniq)
        {
            if (InGameLoadingScene.LoadDatas.Knots.ContainsKey(key))
            {
                List<Knot> branch = InGameLoadingScene.LoadDatas.Knots[key];
                foreach (Knot knot in branch)
                    if (knot.uniq == uniq)
                        return knot;
            }
            return null;
        }


        public void AddLine(Line line)
        {
            if (null == line.fromNote.forwardLine && null == line.toNote.backwardLine)
            {
                line.fromNote.forwardLine = line;
                line.toNote.backwardLine = line;
                InGameLoadingScene.LoadDatas.Lines.Add(line);
                return;
            }
            else
                return;
        }


        void LoadTempo()
        {
            InGameLoadingScene.LoadDatas.Tempos.Clear();

            var tmpBPMs = new List<BPM>();
            var tmpMETERs = new List<Meter>();
            var tmpGRIDs = new List<Grid>();
            var tmpWIDTHs = new List<Width>();

            foreach (KeyValuePair<string, List<Knot>> item in InGameLoadingScene.LoadDatas.Knots)
            {
                foreach (Knot knot in item.Value)
                {
                    switch (knot.knotType)
                    {
                        case KnotType.BPM:
                            tmpBPMs.Add((BPM)knot);
                            break;
                        case KnotType.Meter:
                            tmpMETERs.Add((Meter)knot);
                            break;
                        case KnotType.Grid:
                            tmpGRIDs.Add((Grid)knot);
                            break;
                        case KnotType.Width:
                            tmpWIDTHs.Add((Width)knot);
                            break;
                    }
                }
            }

            // for METER
            tmpMETERs.Sort((knot0, knot1) => knot0.key.CompareTo(knot1.key));
            UInt32 bar = 1;
            Meter m0 = null;
            foreach (Meter m1 in tmpMETERs)
            {
                if (null != m0)
                {
                    for (; bar < m1.position.bar; bar++)
                    {
                        var tempo = new Tempo();
                        tempo.meter = m0;
                        InGameLoadingScene.LoadDatas.Tempos.Add(tempo);
                    }
                }
                m0 = m1;
            }
            if (null != m0)
            {
                for (; bar <= this.totalBars; bar++)
                {
                    var tempo = new Tempo();
                    tempo.meter = m0;
                    InGameLoadingScene.LoadDatas.Tempos.Add(tempo);
                }
            }

            // for BPM
            tmpBPMs.Sort((knot0, knot1) => knot0.key.CompareTo(knot1.key));
            bar = 1;
            BPM m2 = null;
            float beginTime = 0.0f;
            foreach (BPM m3 in tmpBPMs)
            {
                if (null != m2)
                {
                    for (; bar < m3.position.bar; bar++)
                    {
                        var tempo = this.GetTempo(bar);
                        tempo.bpm = m2;
                        tempo.beginTime = beginTime;
                        beginTime += tempo.duration;
                    }
                }
                m2 = m3;
            }
            if (null != m2)
            {
                for (; bar <= this.totalBars; bar++)
                {
                    var tempo = this.GetTempo(bar);
                    tempo.bpm = m2;
                    tempo.beginTime = beginTime;
                    beginTime += tempo.duration;
                }
            }

            // for Width
            tmpWIDTHs.Sort((knot0, knot1) => knot0.key.CompareTo(knot1.key));
            bar = 1;
            Width w2 = null;
            foreach (Width w3 in tmpWIDTHs)
            {
                if (null != w2)
                {
                    for (; bar < w3.position.bar; bar++)
                    {
                        var tempo = this.GetTempo(bar);
                        tempo.width = w2;
                    }
                }
                w2 = w3;
            }
            if (null != w2)
            {
                for (; bar <= this.totalBars; bar++)
                {
                    var tempo = this.GetTempo(bar);
                    tempo.width = w2;
                }
            }
        }

        public UInt32 totalBars
        {
            get
            {
                Info info = (Info)this.GetKnot(1, 1, 1, 1, KnotType.Info);
                if (null != info)
                    return info.totalBars;
                return 40;
            }
        }

        public Knot GetKnot(UInt32 bar, UInt32 bit, UInt32 startChannel, UInt32 endChannel, KnotType knotType)
        {
            string key = Position.MakeKey(bar, bit, startChannel, endChannel);
            if (InGameLoadingScene.LoadDatas.Knots.ContainsKey(key))
            {
                List<Knot> branch = InGameLoadingScene.LoadDatas.Knots[key];
                foreach (Knot knot in branch)
                    if (knotType == knot.knotType)
                        return knot;
            }
            return null;
        }

        public Tempo GetTempo(UInt32 bar)
        {
            if (0 < bar && bar <= this.totalBars)
                return InGameLoadingScene.LoadDatas.Tempos[(int)bar - 1];
            return null;
        }


        public void LoadSortedKnots()
        {
            InGameLoadingScene.LoadDatas.SortedKnots.Clear();

            foreach (KeyValuePair<string, List<Knot>> item in InGameLoadingScene.LoadDatas.Knots)
            {
                foreach (Knot knot in item.Value)
                {
                    InGameLoadingScene.LoadDatas.SortedKnots.Add(knot);
                }
            }

            // ???????? ???? ?????? ???????? ????????.
            foreach (Knot knot in InGameLoadingScene.LoadDatas.SortedKnots)
            {
                var tempo = this.GetTempo(knot.position.bar);
                if (null != tempo)
                    knot.beginTime = tempo.beginTime + tempo.duration / tempo.meter.numerator * (knot.position.bit + knot.position.offset - 1);
            }
            // ?????? ???????? ???????????? ????????.
            InGameLoadingScene.LoadDatas.SortedKnots.Sort((knot0, knot1) => {
                if (knot0.beginTime != knot1.beginTime)
                    return knot0.beginTime.CompareTo(knot1.beginTime);
                else
                    return knot0.position.startChannel.CompareTo(knot1.position.startChannel);
            });

         //   ((Note)(InGameLoadingScene.LoadDatas.SortedKnots[InGameLoadingScene.LoadDatas.SortedKnots.Count - 1])).isLastNote = true;
        }

        public async UniTask LoadAudioTask()
        {
            InGameLoadingScene.LoadDatas.AudioClips.Clear();

            if (GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
            {
                await LoadAudioAsync(GameStorage.RhythmGameStorage.GetTutorialSongMusicPath);
            }
            else
            {
                if (IsTestPlay)
                {
                   
                }
                else
                {
                    await LoadAudioAsync(GameStorage.RhythmGameStorage.StartStageInfo.GetPlaySongMusicPath);
                }
            }

        }
        async UniTask LoadAudioAsync(string path)
        {
            bool isResult = false;

            Debug.Log(path);

            using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(path, AudioType.OGGVORBIS))
            {
                await www.SendWebRequest();

                if (www.result == UnityWebRequest.Result.ConnectionError)
                {
                    SBDebug.Log(www.error);
                }
                else
                {
                    AudioClip audioClip = DownloadHandlerAudioClip.GetContent(www);
                    InGameLoadingScene.LoadDatas.AudioClips.Add(audioClip);
                }

                isResult = true;
            }

            await UniTask.WaitUntil(() => isResult);
        }

        public void LoadAudio()
        {
            InGameLoadingScene.LoadDatas.AudioClips.Clear();

            if (GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
            {
                var audioClip = GameStorage.RhythmGameStorage.GetTutorialAudioClip();
                InGameLoadingScene.LoadDatas.AudioClips.Add(audioClip);
            }
            else
            {
                for (int i = 0; i < InGameLoadingScene.LoadDatas.SortedKnots.Count; i++)
                {
                    if (KnotType.Wave == InGameLoadingScene.LoadDatas.SortedKnots[i].knotType)
                    {
                        var audioClip = Resources.Load<AudioClip>("STAGEs/" + ((Wave)InGameLoadingScene.LoadDatas.SortedKnots[i]).fileName.Replace(".mp3", ""));
                        InGameLoadingScene.LoadDatas.AudioClips.Add(audioClip);
                    }
                }
            }
        }

        public async UniTask LoadVideo()
        {
            var rhythmGameStorage = GameStorage.RhythmGameStorage;
            if (InGameLoadingScene.LoadDatas.StageBackgroundType == InGameLoadingData.BackgroundType.FullPicture)
            {
                /*TextureController.GetTexture(TextureController.GetTexturePath(resourceData), true, (isSuccess, newTexture) =>
                {
                    if (isSuccess)
                    {
                        InGameLoadingScene.LoadDatas.bacgroundImage = newTexture;
                    }
                    else
                    {
                        // 기본으로 셋팅해주자.
                    }
                });*/

                GameScene.Instance.RhythmBackgroundVideoPlayer.enabled = false;

                for (int i = 0; i < GameScene.Instance.RhythmBoardVideoPlayers.Length; i++)
                {
                    GameScene.Instance.RhythmBoardVideoPlayers[i].enabled = false;
                }


                if (rhythmGameStorage.StartStageInfo.IsTutorial())
                {
                    await this.BackgroundPictureAsync(
                        GameStorage.RhythmGameStorage.GetTutorialFullPictureImagePath
                    );
                }
                else
                {
                    await this.BackgroundPictureAsync(
                        GameStorage.RhythmGameStorage.StartStageInfo.GetFullPictureImagePath
                    );
                }
            }
            else if (InGameLoadingScene.LoadDatas.StageBackgroundType == InGameLoadingData.BackgroundType.FullVideo)
            {
                GameScene.Instance.RhythmBackgroundVideoPlayer.enabled = true;

                for (int i = 0; i < GameScene.Instance.RhythmBoardVideoPlayers.Length; i++)
                {
                    GameScene.Instance.RhythmBoardVideoPlayers[i].enabled = false;            
                }

                //string videoFilePath = Application.streamingAssetsPath + "/background/" + "Background_2.mp4";
                if (rhythmGameStorage.StartStageInfo.IsTutorial())
                {
                    await BackgroundVideoAsync(
                        rhythmGameStorage.StartStageInfo.GetTutorialFullVideoPath
                    );
                }
                else
                {
                    await BackgroundVideoAsync(
                        rhythmGameStorage.StartStageInfo.GetFullVideoPath
                    );
                }
                //InGameLoadingScene.LoadDatas.BackgroundVideoClip.Clear();

                // int videoNumber = UnityEngine.Random.Range(1, 5);

                // var videoClip = Resources.Load<VideoClip>(String.Format("Video/Background/Background_{0}", videoNumber));

                //  InGameLoadingScene.LoadDatas.BackgroundVideoClip.Add(videoClip);
            }
            else if (InGameLoadingScene.LoadDatas.StageBackgroundType == InGameLoadingData.BackgroundType.BackgroundStage)
            {
                GameScene.Instance.RhythmBackgroundVideoPlayer.enabled = false;

                List<string> videoFilePaths = new List<string>();

                string resourcePath = rhythmGameStorage.StartStageInfo.IsTutorial() ? 
                    GameStorage.RhythmGameStorage.StartStageInfo.GetTutorialBackgroundBoardVideoResourcePath : 
                    GameStorage.RhythmGameStorage.StartStageInfo.GetBackgroundBoardVideoResourcePath;
                string videoFilePath = rhythmGameStorage.StartStageInfo.IsTutorial() ?
                    GameStorage.RhythmGameStorage.StartStageInfo.GetTutorialBackgroundBoardVideoPath : 
                    GameStorage.RhythmGameStorage.StartStageInfo.GetBackgroundBoardVideoPath;

                if (!InGameLoadingScene.LoadDatas.BoardVideoDic.ContainsKey(resourcePath))
                {
                    InGameLoadingScene.LoadDatas.BoardVideoDic.Add(resourcePath, GameScene.Instance.RhythmBoardVideoPlayers[0]);
                }

                videoFilePaths.Add(videoFilePath);

                for (int i = 0; i < InGameLoadingScene.LoadDatas.SortedKnots.Count; i++)
                {
                    var Knot = InGameLoadingScene.LoadDatas.SortedKnots[i];
                 
                    if (Knot.knotType == KnotType.Note && Knot is Note)
                    {
                        var note = (Note)Knot;

                        if (!string.IsNullOrEmpty(note.effect.videoName))
                        {
                            if (!InGameLoadingScene.LoadDatas.BoardVideoDic.ContainsKey(note.effect.videoName))
                            {
                                InGameLoadingScene.LoadDatas.BoardVideoDic.Add(note.effect.videoName, GameScene.Instance.RhythmBoardVideoPlayers[videoFilePaths.Count]);
                            }

                            //string boardVideoFilePath = Application.streamingAssetsPath + "/video/" + note.effect.videoName;
                            // 추후에 아래걸로 바꿔야함.
                            string boardVideoFilePath = AssetPathController.PATH_FOLDER_ASSET_EFFECT_VIDEO + note.effect.videoName;
                            videoFilePaths.Add(boardVideoFilePath);
                        }
                    }
                }

                await BoardVideoAsync(videoFilePaths);

                /*if (InGameLoadingScene.LoadDatas.BoardVideoClips.Count == 0)
                {
                    for (int i = 1; i <= 1; i++)
                    {
                        var videoClip = Resources.Load<VideoClip>(String.Format("Video/Board/Board_{0}", i));

                        InGameLoadingScene.LoadDatas.BoardVideoClips.Add(videoClip);
                    }
                }*/
            }
        }

        public void SetSetting()
        {
            /*if(this.videoBackground.isOn)
            {
                InGameLoadingScene.LoadDatas.StageBackgroundType = InGameLoadingData.BackgroundType.FullVideo;
            }
            else if (this.videoBackground2.isOn)
            {
                InGameLoadingScene.LoadDatas.StageBackgroundType = InGameLoadingData.BackgroundType.FullPicture;
            }
            else
            {
                InGameLoadingScene.LoadDatas.StageBackgroundType = InGameLoadingData.BackgroundType.BackgroundStage;
            }*/

            InGameLoadingScene.LoadDatas.VideoAlpha = this.videoAlphaSlider.value;

            InGameLoadingScene.LoadDatas.IsLightStick = this.effectLightStick.isOn;
            InGameLoadingScene.LoadDatas.IsLight = this.effectLight.isOn;
            InGameLoadingScene.LoadDatas.IsStatusUI = this.effectStatusUI.isOn;
          //  InGameLoadingScene.LoadDatas.IsSceneStatus = this.SceneStatus.isOn;

            if(GameStorage.RhythmGameStorage.StartStageInfo.type == InGameLoadingData.BackgroundType.FullPicture)
            {
                InGameLoadingScene.LoadDatas.StageBackgroundType = InGameLoadingData.BackgroundType.FullPicture;
            }
            else if (GameStorage.RhythmGameStorage.StartStageInfo.type == InGameLoadingData.BackgroundType.FullVideo)
            {
                InGameLoadingScene.LoadDatas.StageBackgroundType = InGameLoadingData.BackgroundType.FullVideo;
            }
            else if (GameStorage.RhythmGameStorage.StartStageInfo.type == InGameLoadingData.BackgroundType.BackgroundStage)
            {
                InGameLoadingScene.LoadDatas.StageBackgroundType = InGameLoadingData.BackgroundType.BackgroundStage;
            }
        }

        public void SetVariables()
        {
            InGameLoadingScene.LoadDatas.Variables.initialHP = SBDataSheet.Instance.RhythmHPInfo[1].RhythmHPMax;

            InGameLoadingScene.LoadDatas.Variables.normalNoteHitScore = SBDataSheet.Instance.RhythmNoteInfo[(int)NoteType.A].NoteBasicScore;
            InGameLoadingScene.LoadDatas.Variables.longNoteHitScore = SBDataSheet.Instance.RhythmNoteInfo[(int)NoteType.B].NoteBasicScore;
            InGameLoadingScene.LoadDatas.Variables.flickNoteHitScore = SBDataSheet.Instance.RhythmNoteInfo[(int)NoteType.C].NoteBasicScore;
            InGameLoadingScene.LoadDatas.Variables.boosterNoteHitScore = SBDataSheet.Instance.RhythmNoteInfo[7].NoteBasicScore;

            InGameLoadingScene.LoadDatas.Variables.normalNoteHitFeverScore = SBDataSheet.Instance.RhythmNoteInfo[(int)NoteType.A].FeverNoteScore;
            InGameLoadingScene.LoadDatas.Variables.longNoteHitFeverScore = SBDataSheet.Instance.RhythmNoteInfo[(int)NoteType.B].FeverNoteScore;
            InGameLoadingScene.LoadDatas.Variables.flickNoteHitFeverScore = SBDataSheet.Instance.RhythmNoteInfo[(int)NoteType.C].FeverNoteScore;
            InGameLoadingScene.LoadDatas.Variables.boosterNoteHitFeverScore = SBDataSheet.Instance.RhythmNoteInfo[7].FeverNoteScore;

            InGameLoadingScene.LoadDatas.Variables.normalNoteMissScore = SBDataSheet.Instance.RhythmNoteInfo[(int)NoteType.A].NoteBasicDisScore;
            InGameLoadingScene.LoadDatas.Variables.longNoteMissScore = SBDataSheet.Instance.RhythmNoteInfo[(int)NoteType.B].NoteBasicDisScore;
            InGameLoadingScene.LoadDatas.Variables.flickNoteMissScore = SBDataSheet.Instance.RhythmNoteInfo[(int)NoteType.C].NoteBasicDisScore;
            InGameLoadingScene.LoadDatas.Variables.boosterNoteMissScore = SBDataSheet.Instance.RhythmNoteInfo[7].NoteBasicDisScore;

            InGameLoadingScene.LoadDatas.Variables.perfectSocreRatio = SBDataSheet.Instance.RhythmHit[5].HitRankRatio;
            InGameLoadingScene.LoadDatas.Variables.greatSocreRatio = SBDataSheet.Instance.RhythmHit[4].HitRankRatio;
            InGameLoadingScene.LoadDatas.Variables.goodSocreRatio = SBDataSheet.Instance.RhythmHit[3].HitRankRatio;
            InGameLoadingScene.LoadDatas.Variables.badSocreRatio = SBDataSheet.Instance.RhythmHit[2].HitRankRatio;
            InGameLoadingScene.LoadDatas.Variables.missSocreRatio = SBDataSheet.Instance.RhythmHit[1].HitRankRatio;

            InGameLoadingScene.LoadDatas.Variables.perfectDecreaseHPRatio = SBDataSheet.Instance.RhythmHit[5].LifeDisRatio;
            InGameLoadingScene.LoadDatas.Variables.greatDecreaseHPRatio = SBDataSheet.Instance.RhythmHit[4].LifeDisRatio;
            InGameLoadingScene.LoadDatas.Variables.goodDecreaseHPRatio = SBDataSheet.Instance.RhythmHit[3].LifeDisRatio;
            InGameLoadingScene.LoadDatas.Variables.badDerceaseHPRatio = SBDataSheet.Instance.RhythmHit[2].LifeDisRatio;
            InGameLoadingScene.LoadDatas.Variables.missDecreaseHPRatio = SBDataSheet.Instance.RhythmHit[1].LifeDisRatio;

            InGameLoadingScene.LoadDatas.Variables.perfectCombo = SBDataSheet.Instance.RhythmHit[5].ComboCnt;
            InGameLoadingScene.LoadDatas.Variables.greatCombo = SBDataSheet.Instance.RhythmHit[4].ComboCnt;
            InGameLoadingScene.LoadDatas.Variables.goodCombo = SBDataSheet.Instance.RhythmHit[3].ComboCnt;
            InGameLoadingScene.LoadDatas.Variables.badCombo = SBDataSheet.Instance.RhythmHit[2].ComboCnt;
            InGameLoadingScene.LoadDatas.Variables.missCombo = SBDataSheet.Instance.RhythmHit[1].ComboCnt;

            InGameLoadingScene.LoadDatas.Variables.scoreGradeRatio = SBDataSheet.Instance.RhythmScoreRank[(int)GameStorage.MyCardStorage.RhythmLeaderCardsGrade].ScoreRank;

            InGameLoadingScene.LoadDatas.Variables.currentScoreGrade = (RhythmScoreGradeType)GameStorage.MyCardStorage.RhythmLeaderCardsGrade;
            InGameLoadingScene.LoadDatas.Variables.gradeScoreMaxGaugeValue = GameStorage.MyCardStorage.ScoreMaxGaugeValue;

            InGameLoadingScene.LoadDatas.Variables.cardsBonusScore = GameStorage.MyCardStorage.RhythmLeaderCardsAllBonusScore;

            InGameLoadingScene.LoadDatas.Variables.criticalRatio = GameStorage.MyCardStorage.RhythmLeaderCardsAllCriticalPercent;
            InGameLoadingScene.LoadDatas.Variables.lifeDecreaseRatio = GameStorage.MyCardStorage.RhythmLeaderCardsLifeDecreasePercent;

            InGameLoadingScene.LoadDatas.Variables.defaultWeighRatio = GameStorage.RhythmGameStorage.GetDefaultWeight(GameStorage.RhythmGameStorage.StartStageInfo.difficulty);
            InGameLoadingScene.LoadDatas.Variables.feverWeighRatio = GameStorage.RhythmGameStorage.GetFeverWeight(GameStorage.RhythmGameStorage.StartStageInfo.difficulty);

            InGameLoadingScene.LoadDatas.Variables.feverMaxCount = GameStorage.RhythmGameStorage.GetFeverMaxCount(GameStorage.RhythmGameStorage.StartStageInfo.difficulty);
            InGameLoadingScene.LoadDatas.Variables.feverRetentionTime = GameStorage.RhythmGameStorage.GetFeverRetentionTime(GameStorage.RhythmGameStorage.StartStageInfo.difficulty);


            InGameLoadingScene.LoadDatas.Variables.boosterCountNoteType = GameStorage.RhythmGameStorage.GetFeverCountNoteType(GameStorage.RhythmGameStorage.StartStageInfo.difficulty);
            InGameLoadingScene.LoadDatas.Variables.boosterActiveCount = GameStorage.RhythmGameStorage.GetFeverActiveCount(GameStorage.RhythmGameStorage.StartStageInfo.difficulty);
        }

        public void SetBasicSetting()
        {
            InGameLoadingScene.LoadDatas.StageBackgroundType = (InGameLoadingData.BackgroundType)(UnityEngine.Random.Range(0, 3) % 3);

            InGameLoadingScene.LoadDatas.VideoAlpha = 0f;

            InGameLoadingScene.LoadDatas.IsLightStick = this.effectLightStick.isOn;
            InGameLoadingScene.LoadDatas.IsLight = this.effectLight.isOn;
            InGameLoadingScene.LoadDatas.IsStatusUI = this.effectStatusUI.isOn;
        //    InGameLoadingScene.LoadDatas.IsSceneStatus = this.SceneStatus.isOn;
        }

        public void PlusVelocity()
        {
            this.SetVelocity(0.1f);
        }

        public void MinusVelocity()
        {
            this.SetVelocity(-0.1f);
        }

        public void SetVelocity(float val)
        {
            float value = PlayerPrefs.GetFloat("velocity", 1.0f);
            value = value + val;
            PlayerPrefs.SetFloat("velocity", value);
            velocity.text = string.Format("{0:0.0}", value);

            if(value >= 3.0f)
            {
                this.velocityPlus.interactable = false;
            }
            else
            {
                this.velocityPlus.interactable = true;
            }

            if(value <= 0.3f)
            {
                this.velocityMinus.interactable = false;
            }
            else
            {
                this.velocityMinus.interactable = true;
            }
        }


        public void PlusControl()
        {
            this.SetControl(1);
        }

        public void MinusControl()
        {
            this.SetControl(-1);
        }


        public void PlusTenControl()
        {
            this.SetControl(10);
        }

        public void MinusTenControl()
        {
            this.SetControl(-10);
        }

        public void InitControl()
        {
                controlInput.text = string.Format("{0}", PlayerPrefs.GetInt("control", 1));
        }
        public void SetControl()
        {
            if (!string.IsNullOrEmpty(this.controlInput.text))
            {
                PlayerPrefs.SetInt("control", Convert.ToInt32(this.controlInput.text));
                controlInput.text = string.Format("{0}", PlayerPrefs.GetInt("control", 1));
            }
        }

        public void SetControl(int val)
        {
            int value = PlayerPrefs.GetInt("control", 1);
            value = value + val;

            if(value < 1)
            {
                value = 1;
            }
            PlayerPrefs.SetInt("control", value);
            controlInput.text = string.Format("{0}", PlayerPrefs.GetInt("control", 1));
        }


        public void InitSync()
        {
            syncInput.text = string.Format("{0:0.00}", PlayerPrefs.GetFloat("sync", 0));
        }
        public void PlusSync()
        {
            this.SetSync(0.01f);
        }

        public void MinusSync()
        {
            this.SetSync(-0.01f);
        }


        public void SetSync(float val)
        {
            float value = PlayerPrefs.GetFloat("sync", 0);
            value = value + val;

            PlayerPrefs.SetFloat("sync", value);
            syncInput.text = string.Format("{0:0.00}", PlayerPrefs.GetFloat("sync", 0));
        }


    }
}
