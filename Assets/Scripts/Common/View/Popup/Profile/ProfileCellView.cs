using EnhancedUI.EnhancedScroller;
using System.Collections.Generic;

namespace com.snowballs.SWHJ.client.view
{
    public class ProfileCellView : EnhancedScrollerCellView
    {
        public ProfileRowCellView[] rowCellViews;
        public void SetData(List <ProfileAssist.Params> data, int di)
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