using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class SpecialID
	{
		public Int32 Code;
		public Int32 ProfileImage;
		public Int32 SignImage;
		public Int32 NameLocale;

		public SpecialIDResource GetSpecialIDResourceByProfileImage()
		{
			if (ProfileImage == default) return null;
			return SBDataSheet.Instance.SpecialIDResource[ProfileImage];
		}
		public SpecialIDResource GetSpecialIDResourceBySignImage()
		{
			if (SignImage == default) return null;
			return SBDataSheet.Instance.SpecialIDResource[SignImage];
		}
		public SpecialIDLocale GetSpecialIDLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.SpecialIDLocale[NameLocale];
		}
	}
}
