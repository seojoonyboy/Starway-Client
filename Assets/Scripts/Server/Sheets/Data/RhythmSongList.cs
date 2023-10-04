using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmSongList
	{
		public Int32 Code;
		public Int32 RhythmAlbumSong;
		public Int32 RhythmSongLevel;
		public Boolean RhythmSongLevelVisible;
		public Int32 RhythmStartRank;
		public Int32 RhythmBackgroundBundle;
		public Int32 RhythmSongLocale;
		public String PattenAddress;

		public RhythmAlbumTheme GetRhythmAlbumThemeByRhythmAlbumSong()
		{
			if (RhythmAlbumSong == default) return null;
			return SBDataSheet.Instance.RhythmAlbumTheme[RhythmAlbumSong];
		}
		public RhythmLevelType GetRhythmLevelTypeByRhythmSongLevel()
		{
			if (RhythmSongLevel == default) return null;
			return SBDataSheet.Instance.RhythmLevelType[RhythmSongLevel];
		}
		public RhythmScoreRank GetRhythmScoreRankByRhythmStartRank()
		{
			if (RhythmStartRank == default) return null;
			return SBDataSheet.Instance.RhythmScoreRank[RhythmStartRank];
		}
		public RhythmBackgroundBundle GetRhythmBackgroundBundleByRhythmBackgroundBundle()
		{
			if (RhythmBackgroundBundle == default) return null;
			return SBDataSheet.Instance.RhythmBackgroundBundle[RhythmBackgroundBundle];
		}
		public RhythmSongLocale GetRhythmSongLocaleByRhythmSongLocale()
		{
			if (RhythmSongLocale == default) return null;
			return SBDataSheet.Instance.RhythmSongLocale[RhythmSongLocale];
		}
	}
}
