using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardFrameParts
	{
		public Int32 Code;
		public Int32 NameLocale;
		public Int32 Resource;
		public Int32 IconImage;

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
	}
}
