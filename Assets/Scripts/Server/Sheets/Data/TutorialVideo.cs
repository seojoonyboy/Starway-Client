using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class TutorialVideo
	{
		public Int32 Code;
		public Int32 videos;

		public TutorialResource GetTutorialResourceByvideos()
		{
			if (videos == default) return null;
			return SBDataSheet.Instance.TutorialResource[videos];
		}
	}
}
