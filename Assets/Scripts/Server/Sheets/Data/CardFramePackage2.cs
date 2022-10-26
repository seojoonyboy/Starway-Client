using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardFramePackage2
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 FrameSetCode;
		public Int32 Probability;

		public CardFrameSet2 GetCardFrameSet2ByFrameSetCode()
		{
			if (FrameSetCode == default) return null;
			return SBDataSheet.Instance.CardFrameSet2[FrameSetCode];
		}
	}
}
