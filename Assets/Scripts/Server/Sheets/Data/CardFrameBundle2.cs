using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardFrameBundle2
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 PartsType;
		public Int32 PartsCode;

		public CardPartsInfo2 GetCardPartsInfo2ByPartsType()
		{
			if (PartsType == default) return null;
			return SBDataSheet.Instance.CardPartsInfo2[PartsType];
		}
		public CardFrameParts2 GetCardFrameParts2ByPartsCode()
		{
			if (PartsCode == default) return null;
			return SBDataSheet.Instance.CardFrameParts2[PartsCode];
		}
	}
}
