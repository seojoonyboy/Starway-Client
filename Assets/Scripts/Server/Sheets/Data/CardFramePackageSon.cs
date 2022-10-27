using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardFramePackageSon
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 FrameSetCode;
		public Int32 Probability;

		public CardFrameSetSon GetCardFrameSetSonByFrameSetCode()
		{
			if (FrameSetCode == default) return null;
			return SBDataSheet.Instance.CardFrameSetSon[FrameSetCode];
		}
	}
}
