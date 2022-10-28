using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardGachaPackageSon
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 CardCode;
		public Boolean EventBoolean;
		public Int32 Probability;

		public CardInfoSon GetCardInfoSonByCardCode()
		{
			if (CardCode == default) return null;
			return SBDataSheet.Instance.CardInfoSon[CardCode];
		}
	}
}
