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
		public Int32 RhythmSongOder;
		public Int32 RhythmSongLevel;
		public Int32 RhythmStartRank;
		public Int32 RhythmBackground;
		public Int32 RhythmSongLocale;
		public Int32 RhythmSongRankingBundle;
		public String RhythmSongLink;
		public String APattenAddress;
		public Int32 APattenBoosterNoteCnt;
		public String BPattenAddress;
		public Int32 BPattenBoosterNoteCnt;
		public String CPattenAddress;
		public Int32 CPattenBoosterNoteCnt;
		public String DPattenAddress;
		public Int32 DPattenBoosterNoteCnt;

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
		public List<RhythmBackgroundBundle> GetRhythmBackground()
		{
			if (RhythmBackground == default) return null;
			return SBDataSheet.Instance.GetRhythmBackgroundBundleListByBundle(RhythmBackground);
		}
		public RhythmSongLocale GetRhythmSongLocaleByRhythmSongLocale()
		{
			if (RhythmSongLocale == default) return null;
			return SBDataSheet.Instance.RhythmSongLocale[RhythmSongLocale];
		}
		public List<RhythmRankingInfo> GetRhythmSongRankingBundle()
		{
			if (RhythmSongRankingBundle == default) return null;
			return SBDataSheet.Instance.GetRhythmRankingInfoListByBundle(RhythmSongRankingBundle);
		}
	}
}
