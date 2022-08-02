using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardFramePackage
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 FrameSetCode;
		public Int32 Probability;

		public CardFrameSet GetCardFrameSetByFrameSetCode()
		{
			if (FrameSetCode == default) return null;
			return SBDataSheet.Instance.CardFrameSet[FrameSetCode];
		}
	}
}
