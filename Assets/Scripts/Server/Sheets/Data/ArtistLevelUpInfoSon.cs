using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ArtistLevelUpInfoSon
	{
		public Int32 Code;
		public Int32 ArtistCode;
		public Int32 UpdateIndex;
		public Int32 LevelUpItem;
		public Int32 UseItem;
		public Int32 UseItemValue;

		public ArtistInfoSon GetArtistInfoSonByArtistCode()
		{
			if (ArtistCode == default) return null;
			return SBDataSheet.Instance.ArtistInfoSon[ArtistCode];
		}
		public ItemProduction GetItemProductionByLevelUpItem()
		{
			if (LevelUpItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[LevelUpItem];
		}
		public ItemProduction GetItemProductionByUseItem()
		{
			if (UseItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[UseItem];
		}
	}
}
