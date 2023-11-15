using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmScoreRank
	{
		public Int32 Code;
		public Double ScoreRank;
		public Int32 CurrentGauge;
		public Int32 ScoreMinGauge;
		public Int32 ScoreMaxGauge;
		public Boolean NextGradeAchived;
		public Int32 NextScoreCode;
	}
}
