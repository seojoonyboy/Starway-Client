using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardFrameSetSon
	{
		public Int32 Code;
		public Int32 NameLocale;
		public Int32 FrameBundle;

		public CardFrameLocale GetCardFrameLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.CardFrameLocale[NameLocale];
		}
		public List<CardFrameBundleSon> GetFrameBundle()
		{
			if (FrameBundle == default) return null;
			return SBDataSheet.Instance.GetCardFrameBundleSonListByBundle(FrameBundle);
		}
	}
}
