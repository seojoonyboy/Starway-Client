using Newtonsoft.Json.Linq;
using Snowballs.Client.Type;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

namespace Artistar.Rhythm.Core
{
    // 인게임에 사용되는 미리 로드되는 데이터.
    public class InGameLoadingData
    {
        
        // 노트들이 사용하는 Sprite 들.
        public Sprite[] NodeSprites = null;

        // 음원.
        public List<AudioClip> AudioClips = new List<AudioClip>();

        // 모든 Knots.
        public Dictionary<string, List<Knot>> Knots = new Dictionary<string, List<Knot>>();

        // 모든 Lines.
        public List<Line> Lines = new List<Line>();

        // 정보.
        public List<Tempo> Tempos = new List<Tempo>();

        // 정렬된 Knots.
        public List<Knot> SortedKnots = new List<Knot>();

        // 영상.
        public List<VideoClip> BoardVideoClips = new List<VideoClip>();

        public List<VideoClip> BackgroundVideoClip = new List<VideoClip>();

        public Dictionary<string, VideoPlayer> BoardVideoDic = new Dictionary<string, VideoPlayer>();

        public string BackgroundVideoUrl = string.Empty;

        public BackgroundType StageBackgroundType = BackgroundType.BackgroundStage;

        public Texture2D bacgroundImage;

        public GamePlayVariables Variables = new GamePlayVariables();

        public class GamePlayVariables
        {
            public int initialHP = 1000;

            //노트별 점수
            public int normalNoteHitScore = 0;
            public int longNoteHitScore = 0;
            public int flickNoteHitScore = 0;
            public int boosterNoteHitScore = 0;

            //노트별 피버 점수
            public int normalNoteHitFeverScore = 0;
            public int longNoteHitFeverScore = 0;
            public int flickNoteHitFeverScore = 0;
            public int boosterNoteHitFeverScore = 0;

            // 노트별 미스 차감 점수.
            public int normalNoteMissScore = 0;
            public int longNoteMissScore = 0;
            public int flickNoteMissScore = 0;
            public int boosterNoteMissScore = 0;

            // 판정등급 스코어 비율
            public double perfectSocreRatio = 1d;
            public double greatSocreRatio = 1d;
            public double goodSocreRatio = 1d;
            public double badSocreRatio = 1d;
            public double missSocreRatio = 1d;

            // 판정등급 스코어 비율
            public double perfectDecreaseHPRatio = 1d;
            public double greatDecreaseHPRatio = 1d;
            public double goodDecreaseHPRatio = 1d;
            public double badDerceaseHPRatio = 1d;
            public double missDecreaseHPRatio = 1d;

            public bool perfectCombo = true;
            public bool greatCombo = true;
            public bool goodCombo = false;
            public bool badCombo = false;
            public bool missCombo = false;

            // 장착한 카드에 따른 스코어 등급 배율.
            public double scoreGradeRatio = 1d;

            // 장착한 카드에 따른 초기 스코어 등급.
            public RhythmScoreGradeType currentScoreGrade = RhythmScoreGradeType.A;
            public int gradeScoreMaxGaugeValue = 0;

            // 장착된 카드의 노트 당 보너스 점수.
            public double cardsBonusScore = 0d;

            public double criticalRatio = 0d;

            public double lifeDecreaseRatio = 0d;

            public double defaultWeighRatio = 0d;
            public double feverWeighRatio = 0d;

            public int feverMaxCount = 0;
            public float feverRetentionTime = 0;

            public NoteType boosterCountNoteType = NoteType.D;
            public int boosterActiveCount = 0;
        }

        // 응원봉.
        public bool IsLightStick = true;

        // 불빛.
        public bool IsLight = true;

        // 상태 UI.
        public bool IsStatusUI = true;

        public bool IsSceneStatus = true;

        public float VideoAlpha = 255f;


        /*public enum VideoType
        {
            Background = 0,
            Background2 = 1,
            Board = 2,
        }*/

        public enum BackgroundType
        {
            None = 0,
            FullVideo = 1,
            FullPicture = 2,
            BackgroundStage = 3,

            All = 99, // 사용하나..? 일단 테이블에 있어서 추가해둠.
        }


        public enum DifficultyType
        {
            None = 0,
            Normal = 1,
            Hard = 2,
            VeryHard = 3,
            Extreme = 4,
        }



        public void Clear()
        {
            this.NodeSprites = null;

            this.AudioClips.Clear();
            this.Knots.Clear();
            this.Lines.Clear();
            this.Tempos.Clear();
            this.SortedKnots.Clear();

            this.BoardVideoClips.Clear();
            this.BackgroundVideoClip.Clear();
            this.BoardVideoDic.Clear();

            this.BackgroundVideoUrl = string.Empty;

            this.Variables = new GamePlayVariables();

            this.bacgroundImage = null;

            this.StageBackgroundType = BackgroundType.BackgroundStage;

            this.VideoAlpha = 255f;

            this.IsLight = true;
            this.IsLightStick = true;
            this.IsStatusUI = true;
            this.IsSceneStatus = true;
        }
    }
}
