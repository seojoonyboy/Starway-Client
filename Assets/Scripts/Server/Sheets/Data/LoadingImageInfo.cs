using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class LoadingImageInfo
	{
		public Int32 Code;
		public Int32 LoadingImage;

		public TutorialResource GetTutorialResourceByLoadingImage()
		{
			if (LoadingImage == default) return null;
			return SBDataSheet.Instance.TutorialResource[LoadingImage];
		}
	}
}
