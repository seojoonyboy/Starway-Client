using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ChallengeStage
	{
		public Int32 Code;
		public String CollectionAddress;
		public Int32 BGImage;
		public Int32 BGMusic;

		public StageResource GetStageResourceByBGImage()
		{
			if (BGImage == default) return null;
			return SBDataSheet.Instance.StageResource[BGImage];
		}
		public StageResource GetStageResourceByBGMusic()
		{
			if (BGMusic == default) return null;
			return SBDataSheet.Instance.StageResource[BGMusic];
		}
	}
}
