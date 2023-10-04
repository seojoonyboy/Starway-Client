using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class IDCardInfoSon
	{
		public Int32 Code;
		public Int32 OderIndex;
		public Int32 Image;
		public Int32 DesLocale;

		public IDCardResourceSon GetIDCardResourceSonByImage()
		{
			if (Image == default) return null;
			return SBDataSheet.Instance.IDCardResourceSon[Image];
		}
		public ItemLocale GetItemLocaleByDesLocale()
		{
			if (DesLocale == default) return null;
			return SBDataSheet.Instance.ItemLocale[DesLocale];
		}
	}
}
