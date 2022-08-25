using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class SpecialMagazineInfo
	{
		public Int32 Code;
		public UInt64 Open;
		public DateTime DT_Open
		{
			get { return SBTime.Instance.ecma262ToServerTime(Open); }
		}
		public Int32 TitleLocale;
		public Int32 CoverImage;
		public UInt64 NoticeStart;
		public DateTime DT_NoticeStart
		{
			get { return SBTime.Instance.ecma262ToServerTime(NoticeStart); }
		}
		public UInt64 NoticeEnd;
		public DateTime DT_NoticeEnd
		{
			get { return SBTime.Instance.ecma262ToServerTime(NoticeEnd); }
		}

		public MagazineLocale GetMagazineLocaleByTitleLocale()
		{
			if (TitleLocale == default) return null;
			return SBDataSheet.Instance.MagazineLocale[TitleLocale];
		}
		public MagazineResource GetMagazineResourceByCoverImage()
		{
			if (CoverImage == default) return null;
			return SBDataSheet.Instance.MagazineResource[CoverImage];
		}
	}
}
