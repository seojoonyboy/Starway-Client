using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class MileageStoreInfo
	{
		public Int32 Code;
		public Int32 ResetDayCheck;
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
		public Int32 MileageStore;

		public List<MileageStore> GetMileageStore()
		{
			if (MileageStore == default) return null;
			return SBDataSheet.Instance.GetMileageStoreListByBundle(MileageStore);
		}
	}
}
