using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardExpSon
	{
		public Int32 Code;
		public Int32 CardLv;
		public Double LvScoreRate;
		public Int32 CardNoteScore;
		public Int32 NeedExp;
		public Int32 CumExp;
	}
}
