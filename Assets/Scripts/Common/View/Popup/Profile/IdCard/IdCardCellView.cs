using EnhancedUI.EnhancedScroller;
using System.Collections.Generic;

namespace com.snowballs.SWHJ.client.view
{
    public class IdCardCellView : EnhancedScrollerCellView
    {
        public IdCardRowCellView[] rowCellViews;
        public void SetData(List <IdCardAssist.Params> data, int startingIndex)
        {
            for (var i = 0; i < this.rowCellViews.Length; i++)
            {
                if (data == null) continue;
                var dataInfo = startingIndex + i;
                this.rowCellViews[i].Refresh(dataInfo < data.Count ? data[dataInfo] : null);
            }
        }
    }
}
