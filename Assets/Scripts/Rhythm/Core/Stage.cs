using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;


namespace Artistar.Rhythm.Core
{
    public class Stage : Base
    {
        private static Stage _singleton = null;
        public static Stage singleton { get {
            if (null == Stage._singleton) {
                Stage._singleton = new Stage();
            }
            return Stage._singleton;
        }}

        // 스테이지 기본 정보
        public Dictionary<string, List<Knot>> KNOTs = new Dictionary<string, List<Knot>>();
        public List<Line> LINEs = new List<Line>();

        // 시간별로 오브젝트를 나눠서 넣어준다.
        public List<Tempo> TEMPOs = new List<Tempo>();
        public List<Knot> sortedKNOTs = new List<Knot>();
        public double totalPlayTime = 0.0;

        public float touchWidth = 0f;
        public float sizeMargin = 0f;
        public float topMarginTick = 0f;
        public float bottomMarginTick = 0f;

        public double score = 0;
        public UInt32 maxScore = 0;
        public UInt32 maxCombo = 0;
        public StageMode mode = StageMode.Pyramid;

        public double scoreGradeScore = 0;

        public UInt32 perfectCount = 0;
        public UInt32 greatCount = 0;
        public UInt32 goodCount = 0;
        public UInt32 badCount = 0;
        public UInt32 missCount = 0;

        public UInt32 normalNoteClearCount = 0;
        public UInt32 longNoteClearCount = 0;
        public UInt32 flickNoteClearCount = 0;
        public UInt32 boosterNoteClearCount = 0;

        // Get/Set
        public string name
        {
            get {
                Info info = (Info)this.GetKnot(1, 1, 1, 1, KnotType.Info);
                if (null != info)
                    return info.name;
                return null;
            }
        }

        public DifficultType difficultType
        {
            get {
                Info info = (Info)this.GetKnot(1, 1, 1, 1, KnotType.Info);
                if (null != info)
                    return info.difficultType;
                return DifficultType.None;
            }
        }

        public GridType gridType
        {
            get {
                Info info = (Info)this.GetKnot(1, 1, 1, 1, KnotType.Info);
                if (null != info)
                    return info.gridType;
                return GridType.None;
            }
        }

        public UInt32 totalBars
        {
            get {
                Info info = (Info)this.GetKnot(1, 1, 1, 1, KnotType.Info);
                if (null != info)
                    return info.totalBars;
                return 40;
            }
        }

        // TODO: 스테이지내 속도변화되면 이 값도 변화 되도록 처리해야 한다.
        public float velocity 
        {
            get {
                Speed speed = (Speed)this.GetKnot(1, 1, 4, 4, KnotType.Speed);
                if (null != speed)
                    return speed.velocity;
                return 1f;
            }
        }

        public void Clear()
        {
            this.KNOTs.Clear();
            this.LINEs.Clear();
            this.TEMPOs.Clear();
            this.sortedKNOTs.Clear();
            this.score = 0;
            this.maxScore = 0;
            this.scoreGradeScore = 0;

            this.normalNoteClearCount = 0;
            this.longNoteClearCount = 0;
            this.flickNoteClearCount = 0;
            this.boosterNoteClearCount = 0;
        }

        public void Restart()
        {
            this.score = 0;
            this.maxScore = 0;
            this.maxCombo = 0;
            this.perfectCount = 0;
            this.greatCount = 0;
            this.goodCount = 0;
            this.badCount = 0;
            this.missCount = 0;
            this.scoreGradeScore = 0;

            this.normalNoteClearCount = 0;
            this.longNoteClearCount = 0;
            this.flickNoteClearCount = 0;
            this.boosterNoteClearCount = 0;
        }

        public void Ready(StageMode mode)
        {
            lastIdx = 0;

            this.KNOTs = InGameLoadingScene.LoadDatas.Knots;
            this.LINEs = InGameLoadingScene.LoadDatas.Lines;

            this.TEMPOs = InGameLoadingScene.LoadDatas.Tempos;
            this.sortedKNOTs = InGameLoadingScene.LoadDatas.SortedKnots;

            // 템포를 설정하고
            //this.RefreshTempos();
            // 총 플레이타임을 얻고
            this.totalPlayTime = 0.0;
            foreach (Tempo tempo in this.TEMPOs)
                this.totalPlayTime += tempo.duration;
            // 정렬할 놉을 얻고

            /*this.sortedKNOTs.Clear();
            foreach (KeyValuePair<string, List<Knot>> item in this.KNOTs) {
                foreach (Knot knot in item.Value) {
                    this.sortedKNOTs.Add(knot);
                    // Wave를 미리 로딩 해둔다. 얻을 수가 없다면 null로 셋팅하여 플레이 하지 않도록 처리한다.
                    if (KnotType.Wave == knot.knotType)
                        ((Wave)knot).loadAudioClip();
                }
            }
            // 시작해야 하는 시간을 계산해서 넣어준다.
            foreach (Knot knot in this.sortedKNOTs) {
                var tempo = this.GetTempo(knot.position.bar);
                if (null != tempo)
                    knot.beginTime = tempo.beginTime + tempo.duration / tempo.meter.numerator * (knot.position.bit + knot.position.offset - 1); 
            }
            // 놉들을 플레이할 시간순서대로 정렬한다.
            this.sortedKNOTs.Sort((knot0, knot1) => {
                if (knot0.beginTime != knot1.beginTime)
                    return knot0.beginTime.CompareTo(knot1.beginTime);
                else
                    return knot0.position.channel.CompareTo(knot1.position.channel);
            });*/

            this.ResetByType(mode);
        }

        public void ResetByType(StageMode mode)
        {
            this.mode = mode;
            float height = 1480f; // Screen.height;
            switch (this.mode) {
            case StageMode.Straight:
                    this.touchWidth = 200f;// Constants.SCREEN_WIDTH / (6.0f + Constants.MAX_CHANNEL);
                this.sizeMargin = this.touchWidth * 2f;
                this.topMarginTick = this.velocity * (height - Constants.BASE_HEIGHT/2f + Constants.NOTE_RADIOUS) / height;
                this.bottomMarginTick = this.velocity * (Constants.BASE_HEIGHT/2f + Constants.NOTE_RADIOUS) / height;
                break;
            case StageMode.Pyramid:
                this.touchWidth = 200f;//Constants.SCREEN_WIDTH / (Constants.MAX_CHANNEL);
                    this.sizeMargin = this.touchWidth * 2f;

                    this.topMarginTick =  (1 / this.velocity) * 2.5f; // (3f * this.velocity * (height - Constants.BASE_HEIGHT / 2f + Constants.NOTE_RADIOUS) / height) * 1.5f;
                    this.bottomMarginTick = 0.25f;//(Constants.BASE_HEIGHT/0.9f + Constants.NOTE_RADIOUS) / height;// (1 / this.velocity); // (this.velocity * (Constants.BASE_HEIGHT / 2f + Constants.NOTE_RADIOUS) / height) * 6f;
                  //  this.topMarginTick = this.velocity * (height - Constants.BASE_HEIGHT / 2f + Constants.NOTE_RADIOUS) / height;
                  //  this.bottomMarginTick = this.velocity * (Constants.BASE_HEIGHT / 2f + Constants.NOTE_RADIOUS) / height;

                    //Debug.Log("velocity : " + velocity);
                    //Debug.Log("topMarginTick : " + topMarginTick);
                    //Debug.Log("bottomMarginTick : " + bottomMarginTick);
                    break;
            default: // case StageType.Popcorn:
                this.touchWidth = 200f;// Constants.SCREEN_WIDTH / (5.0f + Constants.MAX_CHANNEL);
                    this.sizeMargin = this.touchWidth * 2f;
                this.topMarginTick = 2f * this.velocity * (height - Constants.BASE_HEIGHT/2f + Constants.NOTE_RADIOUS) / height;
                this.bottomMarginTick = this.velocity * (Constants.BASE_HEIGHT/2f + Constants.NOTE_RADIOUS) / height;
                break;
            }
        }

        private void RefreshTempos()
        {
            this.TEMPOs.Clear();

            var tmpBPMs = new List<BPM>();
            var tmpMETERs = new List<Meter>();
            var tmpGRIDs = new List<Grid>();
            var tmpWIDTHs = new List<Width>();

            foreach (KeyValuePair<string, List<Knot>> item in this.KNOTs) {
                foreach (Knot knot in item.Value) {
                    switch (knot.knotType) {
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
            foreach (Meter m1 in tmpMETERs) {
                if (null != m0) {
                    for (; bar < m1.position.bar; bar++) {
                        var tempo = new Tempo();
                        tempo.meter = m0;
                        this.TEMPOs.Add(tempo);
                    }
                }
                m0 = m1;
            }
            if (null != m0) {
                for (; bar <= this.totalBars; bar++) {
                    var tempo = new Tempo();
                    tempo.meter = m0;
                    this.TEMPOs.Add(tempo);
                }
            }
            
            // for BPM
            tmpBPMs.Sort((knot0, knot1) => knot0.key.CompareTo(knot1.key));
            bar = 1;
            BPM m2 = null;
            float beginTime = 0.0f;
            foreach (BPM m3 in tmpBPMs) {
                if (null != m2) {
                    for(; bar < m3.position.bar; bar++) {
                        var tempo = this.GetTempo(bar);
                        tempo.bpm = m2;
                        tempo.beginTime = beginTime;
                        beginTime += tempo.duration;
                    }
                }
                m2 = m3;
            }
            if (null != m2) {
                for (; bar <= this.totalBars; bar++) {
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
            foreach (Width w3 in tmpWIDTHs) {
                if (null != w2) {
                    for (; bar < w3.position.bar; bar++) {
                        var tempo = this.GetTempo(bar);
                        tempo.width = w2;
                    }
                }
                w2 = w3;
            }
            if (null != w2) {
                for (; bar <= this.totalBars; bar++) {
                    var tempo = this.GetTempo(bar);
                    tempo.width = w2;
                }
            }
        }

        int lastIdx = 0;

        // 이진탐색(바이너리 서치)으로 플레이할 놉들을 얻는다.
        public void FindBySpan(int beginIdx, float fromTime, float toTime, ref List<Knot> knots)
        {

            beginIdx = lastIdx;

            int _lowerBound(float x) {
                int lo = beginIdx - 1, hi = this.sortedKNOTs.Count;
                while (lo + 1 < hi) {
                    int mid = (lo + hi) / 2;
                    if (!(this.sortedKNOTs[mid].beginTime >= x))
                        lo = mid;
                    else
                        hi = mid;
                }
                return hi;
            }
            int _upperBound(float x) {
                int lo = beginIdx - 1, hi = this.sortedKNOTs.Count;
                while (lo + 1 < hi) {
                    int mid = (lo + hi) / 2;
                    if (!(this.sortedKNOTs[mid].beginTime > x))
                        lo = mid;
                    else
                        hi = mid;
                }
                return hi;
            }
            int fromIdx = _lowerBound(fromTime);
            int toIdx = _upperBound(toTime);
            // Debug.Log("FromIdx " + fromIdx + ", ToIdx " + toIdx);
            knots.Clear();
            if (fromIdx >= toIdx)
                return;
            for (int i = fromIdx; i < toIdx; i++) {
                Knot knot = this.sortedKNOTs[i];
                knots.Add(knot);
                lastIdx = i;
                // 라인이 있다면 라인 끝단의 노트도 붙여서 같이 넣어준다.
                if (KnotType.Note == knot.knotType) {
                    Note note = (Note)knot;
                    Line line = note.forwardLine;
                    if (null != line) {
                        Note toNote = line.toNote ;
                        if (null != toNote)
                        {
                            knots.Add(toNote);
                            lastIdx = i;
                        }
                    }
                }
            }
        }

        public string AddKnot(Knot knot)
        {
            List<Knot> branch = null;
            string key = knot.key;
            if (! this.KNOTs.ContainsKey(key)) {
                branch = new List<Knot>();
                this.KNOTs.Add(key, branch);
            } else 
                branch = this.KNOTs[key];
            if (branch.Count < Constants.MAX_KNOTS_IN_BRANCH) {
                branch.Add(knot);
                return key;
            }
            return null;
        }

        public Knot GetKnot(UInt32 bar, UInt32 bit, UInt32 startChannel, UInt32 endChannel, KnotType knotType)
        {
            string key = Position.MakeKey(bar, bit, startChannel, endChannel);
            if (this.KNOTs.ContainsKey(key)) {
                List<Knot> branch = this.KNOTs[key];
                foreach (Knot knot in branch)
                    if (knotType == knot.knotType)
                        return knot;
            }
            return null;
        }

        public Knot GetKnot(string key, UInt32 uniq)
        {
            if (this.KNOTs.ContainsKey(key)) {
                List<Knot> branch = this.KNOTs[key];
                foreach (Knot knot in branch)
                    if (knot.uniq == uniq)
                        return knot;
            }
            return null;
        }

        public Tempo GetTempo(UInt32 bar)
        {
            if (0 < bar && bar <= this.totalBars)
                return this.TEMPOs[(int)bar - 1];
            return null;
        }

        public bool AddLine(Line line)
        {
            if (null == line.fromNote.forwardLine && null == line.toNote.backwardLine) {
                line.fromNote.forwardLine = line;
                line.toNote.backwardLine = line;
                this.LINEs.Add(line);
                return true;
            } else
                return false;
        }

        public bool LoadFromResources(string filePath)
        {
            TextAsset targetFile = Resources.Load<TextAsset>(filePath);
            string json = targetFile.text;
            // JSON 파싱
            try {
                JObject obj = JObject.Parse(json);
                this.Clear();
                this.LoadFromJObject(obj);
                return true;
            } catch (Exception e) {
                Debug.Log(e.ToString());
            }
            return false;
        }

        public override void LoadFromJObject(JObject obj)
        {
            this.KNOTs.Clear();
            JArray knots = obj["KNOTs"] as JArray;
            if (null != knots)
                foreach (JObject o in knots) {
                    Knot knot = Knot.Factory(o);
                    if (null != knot)
                        this.AddKnot(knot);
                }
            this.LINEs.Clear();
            JArray lines = obj["LINEs"] as JArray;
            if (null != lines)
                foreach (JObject dicLine in lines) {
                    Line line = new Line();
                    if (null != line) {
                        line.LoadFromJObject(dicLine);
                        JObject from = dicLine["from"] as JObject;
                        JObject to = dicLine["to"] as JObject;
                        if (from.ContainsKey("key") && from.ContainsKey("uniq") && to.ContainsKey("key") && to.ContainsKey("uniq")) {
                            string fromKey = (string)from["key"];
                            UInt32 fromUniq = (UInt32)from["uniq"];
                            Note fromNote = (Note)this.GetKnot(fromKey, fromUniq);
                            string toKey = (string)to["key"];
                            UInt32 toUniq = (UInt32)to["uniq"];
                            Note toNote = (Note)this.GetKnot(toKey, toUniq);
                            if (null != fromNote && null != toNote) {
                                line.fromNote = fromNote;
                                line.toNote = toNote;
                                this.AddLine(line);
                                // Debug.Log("ADD LINE " + fromKey + " to " + toKey);
                            }
                        }
                    }
                }
        }
    }
}

