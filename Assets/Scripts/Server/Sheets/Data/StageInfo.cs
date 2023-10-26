using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class StageInfo
	{
		public Int32 Code;
		public String CollectionAddress;
		public Int32 ClearStarCode;
		public Int32 ClearStarCnt;
		public Int32 StageDifficult;
		public Int32 BGImage;
		public Int32 BGMusic;
		public Boolean TutorialBoolean;
		public Int32 TutorialPopupRes;
		public Int32 TutorialPopupTitleLocale;
		public Int32 TutorialPopupDesLocale;

		public ItemProduction GetItemProductionByClearStarCode()
		{
			if (ClearStarCode == default) return null;
			return SBDataSheet.Instance.ItemProduction[ClearStarCode];
		}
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
		public TutorialResource GetTutorialResourceByTutorialPopupRes()
		{
			if (TutorialPopupRes == default) return null;
			return SBDataSheet.Instance.TutorialResource[TutorialPopupRes];
		}
		public TutorialLocale GetTutorialLocaleByTutorialPopupTitleLocale()
		{
			if (TutorialPopupTitleLocale == default) return null;
			return SBDataSheet.Instance.TutorialLocale[TutorialPopupTitleLocale];
		}
		public TutorialLocale GetTutorialLocaleByTutorialPopupDesLocale()
		{
			if (TutorialPopupDesLocale == default) return null;
			return SBDataSheet.Instance.TutorialLocale[TutorialPopupDesLocale];
		}
	}
}
