using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardFrameGachaSon
	{
		public Int32 Code;
		public Int32 NameLocale;
		public Int32 OrderIndex;
		public Int32 PackageCode;
		public Int32 Price;
		public Int32 BannerImage;
		public Int32 MainImage;
		public Int32 SetProbability;
		public Int32 RandomProbability;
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

		public ProductLocale GetProductLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.ProductLocale[NameLocale];
		}
		public List<CardFramePackageSon> GetPackageCode()
		{
			if (PackageCode == default) return null;
			return SBDataSheet.Instance.GetCardFramePackageSonListByBundle(PackageCode);
		}
		public List<FrameGachaPrice> GetPrice()
		{
			if (Price == default) return null;
			return SBDataSheet.Instance.GetFrameGachaPriceListByBundle(Price);
		}
		public GachaResource GetGachaResourceByBannerImage()
		{
			if (BannerImage == default) return null;
			return SBDataSheet.Instance.GachaResource[BannerImage];
		}
		public GachaResource GetGachaResourceByMainImage()
		{
			if (MainImage == default) return null;
			return SBDataSheet.Instance.GachaResource[MainImage];
		}
	}
}
