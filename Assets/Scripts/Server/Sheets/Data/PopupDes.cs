using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class PopupDes
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 DesLocale;

		public SystemLocale GetSystemLocaleByDesLocale()
		{
			if (DesLocale == default) return null;
			return SBDataSheet.Instance.SystemLocale[DesLocale];
		}
	}
}
