using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardGachaPackage
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 CardCode;
		public Boolean EventBoolean;
		public Int32 Probability;

		public CardInfo GetCardInfoByCardCode()
		{
			if (CardCode == default) return null;
			return SBDataSheet.Instance.CardInfo[CardCode];
		}
	}
}
