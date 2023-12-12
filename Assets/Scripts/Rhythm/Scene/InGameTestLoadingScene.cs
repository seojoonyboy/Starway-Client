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
    public class InGameTestLoadingScene : MonoBehaviour
    {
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

        [SerializeField]
        private GameObject audioListener;

        [SerializeField]
        private TMP_Text perfect;

        [SerializeField]
        private TMP_Text great;

        [SerializeField]
        private TMP_Text good;

        [SerializeField]
        private TMP_Text bad;

        [SerializeField]
        private TMP_Text miss;

        [SerializeField]
        private TMP_Text combo;

        public static InGameLoadingData LoadDatas = new InGameLoadingData();

        // For LYC.
        public static bool IsTestPlay = false;

        public static int perfectCount = 0;
        public static int greatCount = 0;
        public static int goodCount = 0;
        public static int badCount = 0;
        public static int missCount = 0;
        public static int comboCount = 0;
        void Start()
        {
            DontDestroyOnLoad(audioListener);
#if RHYTHM_TEST
            Application.runInBackground = true;

            this.SetTargetFrameRate();

            this.perfect.text = perfectCount.ToString();
            this.great.text = greatCount.ToString();
            this.good.text = goodCount.ToString();
            this.bad.text = badCount.ToString();
            this.miss.text = missCount.ToString();
            this.combo.text = comboCount.ToString();

            SetVelocity(0);
            InitControl();
            InitSync();
            settingPopup.gameObject.SetActive(true);
#endif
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


        IEnumerator GetJsonData()
        {
            using (UnityWebRequest webRequest = UnityWebRequest.Get(jsonInput.text))
            {
                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    var json = webRequest.downloadHandler.text;

                    JObject obj = JObject.Parse(json);

                    this.LoadKnotSprite();

                    this.LoadFromJObject(obj);

                    this.LoadTempo();

                    this.LoadSortedKnots();

                    this.SetBoosterNote();

                    //this.SetBasicSetting();
                    this.SetSetting();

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

                    SceneManager.LoadScene("RhythmInGame");
                }
            }
        }

        public void OnCliCkStart()
        {
            InGameLoadingScene.LoadDatas.Clear();

            StartCoroutine(GetJsonData());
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

                if(boosterCount >= 15)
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


            InGameLoadingScene.LoadDatas.StageBackgroundType = InGameLoadingData.BackgroundType.BackgroundStage;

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
            float value = GameStorage.RhythmNoteSpeed;
            value = value + val;
            GameStorage.RhythmNoteSpeed = value;
            velocity.text = string.Format("{0:0.0}", value);

            if(value >= 10.0f)
            {
                this.velocityPlus.interactable = false;
            }
            else
            {
                this.velocityPlus.interactable = true;
            }

            if(value <= 2f)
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
            syncInput.text = string.Format("{0:0.00}", GameStorage.RhythmNoteTiming);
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
            float value = GameStorage.RhythmNoteTiming;
            value = value + val;

            GameStorage.RhythmNoteTiming = value;
            syncInput.text = string.Format("{0:0.00}", GameStorage.RhythmNoteTiming);
        }


    }
}
