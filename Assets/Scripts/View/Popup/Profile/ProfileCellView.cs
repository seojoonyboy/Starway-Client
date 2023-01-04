using EnhancedUI.EnhancedScroller;
using System.Collections.Generic;

namespace com.snowballs.SWHJ.client.view
{
    public class ProfileCellView : EnhancedScrollerCellView
    {
        public ProfileRowCellView[] rowCellViews;
        public void SetData(List <MyProfileAssist.Params> data, int startingIndex)
        {
            for (var i = 0; i < rowCellViews.Length; i++)
            {
                if (data is null) continue;
                var dataInfo = startingIndex + i;
                rowCellViews[i].SetData(dataInfo < data.Count ? data[dataInfo] : null);
            }
        }
    }
}