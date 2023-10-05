using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmComboScore
	{
		public Int32 Code;
		public Int32 FirstCombo;
		public Int32 EndCombo;
		public Double NoteComboPercent;
	}
}
