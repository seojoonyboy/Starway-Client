using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardFrameResource
	{
		public Int32 Code;
		public String ImageAddress;
		public String EffectScriptAddress;
		public String EffectTexture1Address;
		public String EffectTexture2Address;
		public String EffectTexture3Address;
	}
}
