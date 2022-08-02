using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class SubscribeBuff
	{
		public Int32 Code;
		public Int32 Buff;

		public Buff GetBuffByBuff()
		{
			if (Buff == default) return null;
			return SBDataSheet.Instance.Buff[Buff];
		}
	}
}
