using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class TimeChargeItemInfo
	{
		public Int32 Code;
		public Int32 ChargeTime;
		public Int32 ChargeValue;
		public Int32 ChargeMaxValue;
	}
}
