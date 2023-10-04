using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardGachaSon
	{
		public Int32 Code;
		public Int32 NameLocale;
		public Int32 DesLocale;
		public Int32 Type;
		public Int32 OrderIndex;
		public Int32 LvUpProbability;
		public Int32 LvUpPackageCode;
		public Int32 CardProbability;
		public Int32 PackageCode;
		public Boolean EventBool;
		public Int32 CardGachaEvent;
		public Int32 Countitem;
		public Int32 MainImage;
		public UInt64 SellStartAt;
		public DateTime DT_SellStartAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(SellStartAt); }
		}
		public UInt64 SellEndAt;
		public DateTime DT_SellEndAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(SellEndAt); }
		}
		public Int32 N1Price;
		public Int32 N1BonusItem;
		public Int32 N1BonusValue;
		public Int32 N10Price;
		public Int32 N10BonusItem;
		public Int32 N10BonusValue;

		public ProductLocale GetProductLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.ProductLocale[NameLocale];
		}
		public ProductLocale GetProductLocaleByDesLocale()
		{
			if (DesLocale == default) return null;
			return SBDataSheet.Instance.ProductLocale[DesLocale];
		}
		public List<CardGachaLvUpPackageSon> GetLvUpPackageCode()
		{
			if (LvUpPackageCode == default) return null;
			return SBDataSheet.Instance.GetCardGachaLvUpPackageSonListByBundle(LvUpPackageCode);
		}
		public List<CardGachaPackageSon> GetPackageCode()
		{
			if (PackageCode == default) return null;
			return SBDataSheet.Instance.GetCardGachaPackageSonListByBundle(PackageCode);
		}
		public List<CardGachaEventSon> GetCardGachaEvent()
		{
			if (CardGachaEvent == default) return null;
			return SBDataSheet.Instance.GetCardGachaEventSonListByBundle(CardGachaEvent);
		}
		public ItemProduction GetItemProductionByCountitem()
		{
			if (Countitem == default) return null;
			return SBDataSheet.Instance.ItemProduction[Countitem];
		}
		public GachaResource GetGachaResourceByMainImage()
		{
			if (MainImage == default) return null;
			return SBDataSheet.Instance.GachaResource[MainImage];
		}
		public List<CardGachaPrice> GetN1Price()
		{
			if (N1Price == default) return null;
			return SBDataSheet.Instance.GetCardGachaPriceListByBundle(N1Price);
		}
		public ItemProduction GetItemProductionByN1BonusItem()
		{
			if (N1BonusItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[N1BonusItem];
		}
		public List<CardGachaPrice> GetN10Price()
		{
			if (N10Price == default) return null;
			return SBDataSheet.Instance.GetCardGachaPriceListByBundle(N10Price);
		}
		public ItemProduction GetItemProductionByN10BonusItem()
		{
			if (N10BonusItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[N10BonusItem];
		}
	}
}
