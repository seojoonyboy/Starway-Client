using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ProfileSelect
	{
		public Int32 Code;
		public Int32 TutorialProfileResource;

		public ProfileResource GetProfileResourceByTutorialProfileResource()
		{
			if (TutorialProfileResource == default) return null;
			return SBDataSheet.Instance.ProfileResource[TutorialProfileResource];
		}
	}
}
