using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class PackagePopUp
	{
		public Int32 Code;
		public Int32 PopUpType;
		public Int32 Bundle;

		public PopupInfo GetPopupInfoByPopUpType()
		{
			if (PopUpType == default) return null;
			return SBDataSheet.Instance.PopupInfo[PopUpType];
		}
	}
}
