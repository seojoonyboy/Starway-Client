using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardFramePartsSon
	{
		public Int32 Code;
		public Int32 NameLocale;
		public Int32 Resource;
		public Int32 IconImage;
		public Int32 FrameBonusScore;

		public CardFrameLocale GetCardFrameLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.CardFrameLocale[NameLocale];
		}
		public CardFrameResource GetCardFrameResourceByResource()
		{
			if (Resource == default) return null;
			return SBDataSheet.Instance.CardFrameResource[Resource];
		}
		public CardExtraResource GetCardExtraResourceByIconImage()
		{
			if (IconImage == default) return null;
			return SBDataSheet.Instance.CardExtraResource[IconImage];
		}
		public CardExtraResource GetCardExtraResourceByFrameBonusScore()
		{
			if (FrameBonusScore == default) return null;
			return SBDataSheet.Instance.CardExtraResource[FrameBonusScore];
		}
	}
}
