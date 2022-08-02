using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class PopupInfo
	{
		public Int32 Code;
		public Int32 Type;
		public Boolean CloseBtnBool;
		public Int32 TitleLocale;
		public Int32 DesImage;
		public Int32 PopUpLocale;

		public SystemLocale GetSystemLocaleByTitleLocale()
		{
			if (TitleLocale == default) return null;
			return SBDataSheet.Instance.SystemLocale[TitleLocale];
		}
		public SystemResource GetSystemResourceByDesImage()
		{
			if (DesImage == default) return null;
			return SBDataSheet.Instance.SystemResource[DesImage];
		}
		public List<PopupDes> GetPopUpLocale()
		{
			if (PopUpLocale == default) return null;
			return SBDataSheet.Instance.GetPopupDesListByBundle(PopUpLocale);
		}
	}
}
