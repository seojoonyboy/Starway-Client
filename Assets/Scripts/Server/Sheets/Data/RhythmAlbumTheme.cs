using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmAlbumTheme
	{
		public Int32 Code;
		public Int32 RhythmAlbumOder;
		public Int32 RhythmAlbumLocale;
		public Int32 RhythmAlbumCoverResource;

		public RhythmAlbumLocale GetRhythmAlbumLocaleByRhythmAlbumLocale()
		{
			if (RhythmAlbumLocale == default) return null;
			return SBDataSheet.Instance.RhythmAlbumLocale[RhythmAlbumLocale];
		}
		public RhythmAlbumCoverResource GetRhythmAlbumCoverResourceByRhythmAlbumCoverResource()
		{
			if (RhythmAlbumCoverResource == default) return null;
			return SBDataSheet.Instance.RhythmAlbumCoverResource[RhythmAlbumCoverResource];
		}
	}
}
