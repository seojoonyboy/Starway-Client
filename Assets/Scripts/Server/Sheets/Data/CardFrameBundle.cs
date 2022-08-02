using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardFrameBundle
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 PartsType;
		public Int32 PartsCode;

		public CardPartsInfo GetCardPartsInfoByPartsType()
		{
			if (PartsType == default) return null;
			return SBDataSheet.Instance.CardPartsInfo[PartsType];
		}
		public CardFrameParts GetCardFramePartsByPartsCode()
		{
			if (PartsCode == default) return null;
			return SBDataSheet.Instance.CardFrameParts[PartsCode];
		}
	}
}
