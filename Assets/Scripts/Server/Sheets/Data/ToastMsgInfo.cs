using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ToastMsgInfo
	{
		public Int32 Code;
		public Int32 MsgLocale;

		public SystemLocale GetSystemLocaleByMsgLocale()
		{
			if (MsgLocale == default) return null;
			return SBDataSheet.Instance.SystemLocale[MsgLocale];
		}
	}
}
