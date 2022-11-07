using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class IndicatorInfoSon
	{
		public Int32 Code;
		public Int32 Image;

		public TutorialResource GetTutorialResourceByImage()
		{
			if (Image == default) return null;
			return SBDataSheet.Instance.TutorialResource[Image];
		}
	}
}
