using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmLevelType
	{
		public Int32 Code;
		public Int32 NoteType;
		public Int32 NoteCount;
		public Boolean FeverEntryActived;
		public Int32 MinCount;
		public Int32 MaxCount;
		public Int32 RetentionTime;
		public Boolean CumCntActived;
		public Double DefaultWeight;
		public Double FeverWeight;

		public RhythmNoteInfo GetRhythmNoteInfoByNoteType()
		{
			if (NoteType == default) return null;
			return SBDataSheet.Instance.RhythmNoteInfo[NoteType];
		}
	}
}
