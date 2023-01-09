using EnhancedUI.EnhancedScroller;
using System.Collections.Generic;

namespace com.snowballs.SWHJ.client.view
{
    public class BusinessCellView : EnhancedScrollerCellView
    {
        public BusinessRowCellView[] rowCellViews;
        public void SetData(List <BusinessPopup.Params> data, int startingIndex)
        {
            for (var i = 0; i < this.rowCellViews.Length; i++)
            {
                if (data == null) continue;
                var dataInfo = startingIndex + i;
                this.rowCellViews[i].SetData(dataInfo < data.Count ? data[dataInfo] : null);
            }
        }
    }
}
