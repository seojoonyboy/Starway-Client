using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmHit
	{
		public Int32 Code;
		public Double HitRankRatio;
		public Double LifeDisRatio;
		public Boolean ComboCnt;
	}
}
