using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ScoreModeFaleImageSon
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 Image;

		public EventResource GetEventResourceByImage()
		{
			if (Image == default) return null;
			return SBDataSheet.Instance.EventResource[Image];
		}
	}
}
