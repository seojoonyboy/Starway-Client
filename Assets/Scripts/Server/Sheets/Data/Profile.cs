using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class Profile
	{
		public Int32 Code;
		public Int32 OderIndex;
		public Int32 Image;
		public Int32 DesLocale;

		public ProfileResource GetProfileResourceByImage()
		{
			if (Image == default) return null;
			return SBDataSheet.Instance.ProfileResource[Image];
		}
		public CardProfileLocale GetCardProfileLocaleByDesLocale()
		{
			if (DesLocale == default) return null;
			return SBDataSheet.Instance.CardProfileLocale[DesLocale];
		}
	}
}
