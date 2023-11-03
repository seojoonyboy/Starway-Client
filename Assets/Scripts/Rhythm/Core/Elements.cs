using System;
using UnityEngine;
using Newtonsoft.Json.Linq;

namespace Artistar.Rhythm.Core
{
    using Artistar.Rhythm.Controller;
    using Snowballs.Client.Model;

    public class Position : Base
    {
        public UInt32 bar;
        public UInt32 bit;
        public UInt32 startChannel;
        public UInt32 endChannel;
        public float offset;

        public static string MakeKey(UInt32 bar, UInt32 bit, UInt32 startChannel, UInt32 endChannel) {
            return bar.ToString() + "-" + bit.ToString() + "-" + startChannel.ToString() + "-" + endChannel.ToString();
        }
        public string key { get { return Position.MakeKey(this.bar, this.bit, this.startChannel, this.endChannel); }}

        public Position()
        {
            this.bar = 0;
            this.bit = 0;
            this.startChannel = 0;
            this.endChannel = 0;
            this.offset = 0.0f;
        }

        public Position(UInt32 bar, UInt32 bit, UInt32 startChannel, UInt32 endChannel)
        {
            this.bar = bar;
            this.bit = bit;
            this.startChannel = startChannel;
            this.endChannel = endChannel;
            this.offset = 0.0f;
        }

        public bool IsEqual(Position pos)
        {
            return 
                this.bar == pos.bar &&
                this.bit == pos.bit &&
                 this.startChannel == pos.startChannel &&
                this.endChannel == pos.endChannel &&
                this.offset == pos.offset;
        }

        public bool IsEqualTime(Position pos)
        {
            return
                this.bar == pos.bar &&
                this.bit == pos.bit &&
                this.offset == pos.offset;
        }

        public override void LoadFromJObject(JObject obj)
        {
            this.bar = (UInt32)obj["bar"];
            this.bit = (UInt32)obj["bit"];
            this.startChannel = (UInt32)obj["startChannel"];
            this.endChannel = (UInt32)obj["endChannel"];
            this.offset = (float)obj["offset"];
        }
    }


    public class Effect : Base
    {
        public string color;
        public string subColor;
        public int lightStickMove;
        public float lightStickTime;
        public string laneColor;
        public int specialEffect;
        public string videoName;
        public int videoType;

        public Effect()
        {
            this.color = string.Empty;
            this.subColor = string.Empty;
        }

        public Effect(string color, string subColor)
        {
            this.color = color;
            this.subColor = subColor;
        }

        public override void LoadFromJObject(JObject obj)
        {
            if (obj == null)
                return;

            if (obj.ContainsKey("color"))
                this.color = (string)obj["color"];

            if (obj.ContainsKey("subColor"))
                this.subColor = (string)obj["subColor"];

            if(obj.ContainsKey("lightStickMove"))
            this.lightStickMove = (int)obj["lightStickMove"];

            if (obj.ContainsKey("lightStickTime"))
                this.lightStickTime = (float)obj["lightStickTime"];

            if (obj.ContainsKey("laneColor"))
                this.laneColor = (string)obj["laneColor"];

            if (obj.ContainsKey("specialEffect"))
                this.specialEffect = (int)obj["specialEffect"];

            if (obj.ContainsKey("videoName"))
                this.videoName = (string)obj["videoName"];

            if (obj.ContainsKey("videoType"))
                this.videoType = (int)obj["videoType"];

        }
    }


    public class Tempo
    {
        public Meter meter;
        public BPM bpm;
        public Width width;
        public float beginTime;

        public float duration { get { return null != this.meter && null != this.bpm ? this.meter.GetDurationByBPM(this.bpm.bpm) : 0.0f; }}

        public Tempo()
        {
            this.meter = null;
            this.bpm = null;
            this.width = null;
            this.beginTime = 0.0f;
        }
    }


    public class Knot : Base
    {
        public KnotType knotType;
        public KnotAttr knotAttr;
        public Position position = null;
        public UInt32 uniq;
        public float beginTime;

        public String key { get { return this.position.key; } }

        public int NoteChannel { get { return (int)this.position.startChannel; } }

        public static Knot Factory(JObject obj)
        {
            KnotType knotType = (KnotType)(int)obj["knotType"];
            Knot knot = null;
            switch (knotType) {
                case KnotType.Note: knot = new Note(); break;
                case KnotType.BPM: knot = new BPM(); break;
                case KnotType.Meter: knot = new Meter(); break;
                case KnotType.Info: knot = new Info(); break;
                case KnotType.Speed: knot = new Speed(); break;
                case KnotType.Width: knot = new Width(); break;
                case KnotType.Wave: knot = new Wave(); break;
                case KnotType.Memo: knot = new Memo(); break;
                case KnotType.Grid: knot = new Grid(); break;
                default:
                    throw new System.NotImplementedException();
            }
            if (null != knot)
                knot.LoadFromJObject(obj);
            return knot;
        }

        public Knot(KnotType knotType)
        {
            this.knotType = knotType;
            this.knotAttr = KnotAttr.Movable;
            this.position = new Position();
            this.uniq = 0;
            this.beginTime = 0.0f;
        }

        public override void LoadFromJObject(JObject obj)
        {
            this.knotType = (KnotType)(int)obj["knotType"];
            this.knotAttr = (KnotAttr)(int)obj["knotAttr"];
            this.position.LoadFromJObject(obj["position"] as JObject);
            this.uniq = (UInt32)obj["uniq"];
        }
    }

    public class Note : Knot
    {
        public NoteType type;
        public Line forwardLine;
        public Line backwardLine;
        public UInt32 score;
        public JUDGMENT jUDGMENT;
        public bool isCount;
        public bool isLastNote;
        public bool isBoosterNote;
        public Effect effect;

        public Note() : base(KnotType.Note)
        {
            this.type = NoteType.A;
            this.forwardLine = null;
            this.backwardLine = null;
            this.score = 0;
            this.jUDGMENT = JUDGMENT.None;
            this.isCount = false;
            this.isLastNote = false;
            this.isBoosterNote = false;
            this.effect = new Effect();
        }



        public override void LoadFromJObject(JObject obj)
        {
            base.LoadFromJObject(obj);
            this.type = (NoteType)(int)obj["type"];
            // NOTE: forwardLine, backwardLine은 여기에 가져오지 않음
            this.effect.LoadFromJObject(obj["effect"] as JObject);
        }

      
        float ratio;
        public void SetScoreBy(float distance)
        {
            ratio = distance / Constants.NOTE_RADIOUS;
            if (ratio < 0.5) 
                this.score = 10;
            else if (ratio < 0.8)
                this.score = 7;
            else
                this.score = 5;
        }

        public void SetNoteCheckBy(JUDGMENT check)
        {
            switch (check)
            {
                case JUDGMENT.Perfect:
                    //this.score = 10;
                    Stage.singleton.perfectCount++;
                    TestUIController.instance.NoteCheck = Constants.PERFECT;                    
                    break;
                case JUDGMENT.Great:
                    //this.score = 9;
                    Stage.singleton.greatCount++;
                    TestUIController.instance.NoteCheck = Constants.Great;
                    break;
                case JUDGMENT.Good:
                    //this.score = 7;
                    Stage.singleton.goodCount++;
                    TestUIController.instance.NoteCheck = Constants.GOOD;                    
                    break;
                case JUDGMENT.Bad:
                    //this.score = 7;
                    Stage.singleton.badCount++;
                    TestUIController.instance.NoteCheck = Constants.BAD;
                    break;
                case JUDGMENT.Miss:
                    //this.score = 0;
                    TestUIController.instance.NoteCheck = Constants.MISS;                    
                    break;               
            }
        }


        public void SetNoteCheckByWithoutConut(JUDGMENT check)
        {
            switch (check)
            {
                case JUDGMENT.Perfect:
                    TestUIController.instance.NoteCheck = Constants.PERFECT;
                    break;

                case JUDGMENT.Great:
                    TestUIController.instance.NoteCheck = Constants.Great;
                    break;
                case JUDGMENT.Good:
                    TestUIController.instance.NoteCheck = Constants.GOOD;
                    break;
                case JUDGMENT.Bad:
                    TestUIController.instance.NoteCheck = Constants.BAD;
                    break;
                case JUDGMENT.Miss:
                    TestUIController.instance.NoteCheck = Constants.MISS;
                    break;
            }
        }

        public UInt32 maxScore {
            get { return 10; }
        }

        // 롱노트이면 롱노트에서 위치
        public NoteLocationType Location
        {
            get
            {
                if (forwardLine == null && backwardLine == null)
                {
                    return NoteLocationType.Single;
                }
                else if (forwardLine != null && backwardLine == null)
                {
                    return NoteLocationType.BeginNote;
                }
                else if (forwardLine == null && backwardLine != null)
                {
                    return NoteLocationType.EndNote;
                }
                else
                {
                    return NoteLocationType.CenterNote;
                }                       
            }
        }

        public bool IsSingleNote
        {
            get
            {
                if (type == NoteType.A || type == NoteType.C || type == NoteType.D)
                    return true;

                return false;
            }
        }

        // 일반노트 인지.
        public bool IsNormalTypeNote
        {
            get
            {
                switch (type)
                {
                    case NoteType.A:
                    case NoteType.B:
                    case NoteType.D:
                        return true;

                    case NoteType.C:
                    default:
                        return false;

                }
            }
        }

        // 플릭노트 인지.
        public bool IsFlickNote
        {
            get
            {
                switch (type)
                {
                    case NoteType.A:
                    case NoteType.B:
                    case NoteType.D:
                    default:
                        return false;

                    case NoteType.C:
                        return true;

                }
            }
        }
    }


    public class BPM : Knot
    {
        public float bpm;

        public BPM() : base(KnotType.BPM)
        {
            this.bpm = 110.0f;
        }

        public override void LoadFromJObject(JObject obj)
        {
            base.LoadFromJObject(obj);
            this.bpm = (float)obj["BPM"];
        }
    }


    public class Meter : Knot
    {
        public byte numerator;
        public byte denominator;

        public Meter() : base(KnotType.Meter)
        {
            this.numerator = 4;
            this.denominator = 4;
        }

        public float GetDurationByBPM(float bpm)
        {
            return (float)this.numerator * 60.0f / bpm;
        }

        public override void LoadFromJObject(JObject obj)
        {
            base.LoadFromJObject(obj);
            this.numerator = (byte)obj["numerator"];
            this.denominator = (byte)obj["denominator"];
        }
    }


    public class Info : Knot
    {
        public string name;
        public DifficultType difficultType;
        public GridType gridType;
        public UInt32 totalBars;

        public Info() : base(KnotType.Info)
        {
            this.name = "Untitled";
            this.difficultType = DifficultType.Easy;
            this.gridType = GridType.X2;
            this.totalBars = 40;
        }

        public override void LoadFromJObject(JObject obj)
        {
            base.LoadFromJObject(obj);
            this.name = (string)obj["name"];
            this.difficultType = (DifficultType)(int)obj["difficultType"];
            this.gridType = (GridType)(int)obj["gridType"];
            this.totalBars = (UInt32)obj["totalBars"];
        }
    }


    public class Speed : Knot
    {
        public float velocity;

        public Speed() : base(KnotType.Speed)
        {
            this.velocity = 50.0f;
        }

        public override void LoadFromJObject(JObject obj)
        {
            base.LoadFromJObject(obj);
            //this.velocity = (float)obj["velocity"];
            this.velocity = 1f + ((7f - GameStorage.RhythmNoteSpeed) * 0.2f); //PlayerPrefs.GetFloat("velocity", 1.0f);
        }
    }


    public class Width : Knot
    {
        public byte startChannel;
        public byte endChannel;

        public Width() : base(KnotType.Width)
        {
            this.startChannel = 1;
            this.endChannel = 12;
        }

        public override void LoadFromJObject(JObject obj)
        {
            base.LoadFromJObject(obj);
            this.startChannel = (byte)obj["startChannel"];
            this.endChannel = (byte)obj["endChannel"];
        }
    }


    public class Wave : Knot
    {
        public string fileName;
        public AudioClip audioClip;

        public Wave() : base(KnotType.Wave)
        {
            this.fileName = "unknown";
            this.audioClip = null;
        }

        public override void LoadFromJObject(JObject obj)
        {
            base.LoadFromJObject(obj);
            this.fileName = (string)obj["fileName"];
        }

        public bool loadAudioClip()
        {
            this.audioClip = Resources.Load<AudioClip>("STAGEs/" + this.fileName.Replace(".mp3", ""));
            return this.audioClip != null;
        }

        public bool Play(AudioSource audioSource)
        {
            if (null != audioSource && null != this.audioClip && !audioSource.isPlaying) {
                audioSource.clip = this.audioClip;
                audioSource.Play();
                return true;
            } else {
                return false;
            }
        }
    }


    public class Memo : Knot
    {
        public string content;

        public Memo() : base(KnotType.Memo)
        {
            this.content = "";
        }

        public override void LoadFromJObject(JObject obj)
        {
            base.LoadFromJObject(obj);
            this.content = (string)obj["content"];
        }
    }


    public class Grid : Knot
    {
        public GridType type;

        public Grid() : base(KnotType.Grid)
        {
            this.type = GridType.X2;
        }

        public override void LoadFromJObject(JObject obj)
        {
            base.LoadFromJObject(obj);
            this.type = (GridType)(int)obj["type"];
        }
    }


    public class Line : Base
    {
        public EaseType easeType;
        public LineType type;
        public Note fromNote;
        public Note toNote;

        public UInt32 maxTickCount;
        public UInt32 tickCount;
        public UInt32 score;

        public Line()
        {
            this.easeType = EaseType.Linear;
            this.type = LineType.A;
            this.fromNote = null;
            this.toNote = null;

            this.maxTickCount = 0;
            this.tickCount = 0;
            this.score = 0;
        }

        /*public void CalcScore()
        {
            if (this.fromNote.position.IsEqualTime(this.toNote.position)) {
                // 수평라인
                this.score = _calcHorizonLine();
                if (0 < this.maxTickCount) {
                    float ratio = (float)this.tickCount / (float)this.maxTickCount;
                    if (ratio < 0.7f)
                        this.score = (UInt32)((float)this.score * 0.7f);
                }
            } else {
                // 수직&사선라인
                // Debug.Log("CalcScore " + this.tickCount + " / " + this.maxTickCount);
                if (0 < this.maxTickCount) {
                    float ratio = (float)this.tickCount / (float)this.maxTickCount;
                    if (0f == ratio)
                        this.score = 0;
                    else if (ratio < 0.5f)
                        this.score = 5;
                    else if (ratio < 0.7f)
                        this.score = 7;
                    else
                        this.score = 10;
                } else
                    this.score = _calcHorizonLine();
            }
            UInt32 _calcHorizonLine()
            {
                UInt32 score;
                if (0 < this.fromNote.score && 0 < this.toNote.score)
                    score = 10;
                else if (0 < this.fromNote.score || 0 < this.toNote.score)
                    score = 7;
                else
                    score = 0;
                return score;
            }
        }

        public UInt32 maxScore {
            get { return 10; }
        }*/

        public override void LoadFromJObject(JObject obj)
        {
            this.type = (LineType)(int)obj["type"];
            this.easeType = (EaseType)(int)obj["easing"];
        }
    }

    public class TouchInfo : Line
    {
        public Line info;

        public TouchInfo()
        {
            this.info = null;
        }
    }

}
