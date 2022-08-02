using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class StageMagazineInfo
	{
		public Int32 Code;
		public Int32 OpenLevel;
		public Int32 DesMinLevel;
		public Int32 DesMaxLevel;
		public Int32 CoverImage;
		public Int32 NameLocale;

		public MagazineResource GetMagazineResourceByCoverImage()
		{
			if (CoverImage == default) return null;
			return SBDataSheet.Instance.MagazineResource[CoverImage];
		}
		public MagazineLocale GetMagazineLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.MagazineLocale[NameLocale];
		}
	}
}
