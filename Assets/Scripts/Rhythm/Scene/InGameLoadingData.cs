using Newtonsoft.Json.Linq;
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

            this.BackgroundVideoClip.Clear();


            this.BackgroundVideoUrl = string.Empty;

            //this.VideoPlayerType = VideoType.Background;
            this.StageBackgroundType = BackgroundType.BackgroundStage;

            this.VideoAlpha = 255f;

            this.IsLight = true;
            this.IsLightStick = true;
            this.IsStatusUI = true;
            this.IsSceneStatus = true;
        }
    }
}
