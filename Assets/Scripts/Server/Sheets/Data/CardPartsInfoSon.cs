using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardPartsInfoSon
	{
		public Int32 Code;
		public Int32 Name;
		public Int32 OrderIndex;
		public Int32 OpenLevel;

		public CardProfileLocale GetCardProfileLocaleByName()
		{
			if (Name == default) return null;
			return SBDataSheet.Instance.CardProfileLocale[Name];
		}
		public CardGradeSon GetCardGradeSonByOpenLevel()
		{
			if (OpenLevel == default) return null;
			return SBDataSheet.Instance.CardGradeSon[OpenLevel];
		}
	}
}
