using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class GameConfig
	{
		public Int32 Code;
		public Int32 integerValue;
		public Double floatValue;
		public String stringValue;
		public Boolean booleanValue;
	}
}
