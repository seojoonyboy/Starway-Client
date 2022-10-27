using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardFrameBundleSon
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 PartsType;
		public Int32 PartsCode;

		public CardPartsInfoSon GetCardPartsInfoSonByPartsType()
		{
			if (PartsType == default) return null;
			return SBDataSheet.Instance.CardPartsInfoSon[PartsType];
		}
		public CardFramePartsSon GetCardFramePartsSonByPartsCode()
		{
			if (PartsCode == default) return null;
			return SBDataSheet.Instance.CardFramePartsSon[PartsCode];
		}
	}
}
