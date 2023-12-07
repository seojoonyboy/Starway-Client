using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

namespace Artistar.Rhythm.Core
{
    // 인게임에 결과 저장 데이터.
    public class RhythmGameResultData
    {
        public Result resultData;

        public class Result
        {
            public int perfectCount;
            public int greatCount;
            public int goodCount;
            public int badCount;
            public int missCount;

            public int normalNoteClearCount = 0;
            public int longNoteClearCount = 0;
            public int flickNoteClearCount = 0;
            public int boosterNoteClearCount = 0;

            public int maxComboCount;

            public double totalScore;

            public int grade;

            public bool isNewRecord;
        }


        public RhythmGameResultData(Result data)
        {
            resultData = data;
        }

        public void Clear()
        {
            resultData = new Result();
        }
    }
}
