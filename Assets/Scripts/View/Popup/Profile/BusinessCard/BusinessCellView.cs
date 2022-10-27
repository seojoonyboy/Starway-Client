using EnhancedUI.EnhancedScroller;
using EnhancedUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EnhancedScrollerDemos.MultipleCellTypesDemo;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace com.snowballs.SWHJ.client.view
{
    public class BusinessCellView : EnhancedScrollerCellView
    {
        public BusinessRowCellView[] rowCellViews;

        public delegate BusinessRowCellView.Params OnEventListener(BusinessCellView cellView, BusinessRowCellView view, int cellIndex, int dataIndex);
        OnEventListener onEventListener;

        int di;
        public int Di
        {
            get
            {
                return this.di;
            }
        }
        public void SetData(List <BusinessPopup.Params> data, int startingIndex)
        {
            // loop through the sub cells to display their data (or disable them if they are outside the bounds of the data)
            for (var i = 0; i < rowCellViews.Length; i++)
            {       
                if (data !=null)
                {
                    var dataIndex = startingIndex + i;
                    // if the sub cell is outside the bounds of the data, we pass null to the sub cell
                    rowCellViews[i].SetData(startingIndex + i < data.Count ? data[startingIndex + i] : null);
                }
            }
        }
    }
}
