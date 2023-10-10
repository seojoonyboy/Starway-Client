using System.Collections.Generic;

using Snowballs.Client.Controller.Profile;

using EnhancedUI.EnhancedScroller;

namespace Snowballs.Client.View.Profile
{
    public class ProfileCellView : EnhancedScrollerCellView
    {
        public ProfileRowCellView[] rowCellViews;
        public void SetData(List <ProfileController.Params> data, int di)
        {
            for (var i = 0; i < this.rowCellViews.Length; i++)
            {
                if (data is null) continue;
                var cellNum = di + i;
                this.rowCellViews[i].Refresh(cellNum < data.Count ? data[cellNum] : null);
            }
        }
    }
}