using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Artistar.Rhythm.Core
{
    public class RhythmGameClearData
    {
        public Clear rhythmClear;

        public class Clear
        {
            public int musicCode;
            public int grade;
            public int highRecord;
        }

        public RhythmGameClearData(Clear data)
        {
            rhythmClear = data;
        }        
    }
}

