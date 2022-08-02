using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ItemProduction
	{
		public Int32 Code;
		public Int32 ItemType;
		public Int32 ConnectCode;
		public Int32 BoxBundle;
		public Int32 RandomBoxBundle;
		public Int32 InfiniteTime;
		public Int32 NameLocale;
		public Int32 IconImage;

		public ItemType GetItemTypeByItemType()
		{
			if (ItemType == default) return null;
			return SBDataSheet.Instance.ItemType[ItemType];
		}
		public List<ItemBox> GetBoxBundle()
		{
			if (BoxBundle == default) return null;
			return SBDataSheet.Instance.GetItemBoxListByBundle(BoxBundle);
		}
		public List<ItemRandomBox> GetRandomBoxBundle()
		{
			if (RandomBoxBundle == default) return null;
			return SBDataSheet.Instance.GetItemRandomBoxListByBundle(RandomBoxBundle);
		}
		public ItemLocale GetItemLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.ItemLocale[NameLocale];
		}
		public ItemResource GetItemResourceByIconImage()
		{
			if (IconImage == default) return null;
			return SBDataSheet.Instance.ItemResource[IconImage];
		}
	}
}
