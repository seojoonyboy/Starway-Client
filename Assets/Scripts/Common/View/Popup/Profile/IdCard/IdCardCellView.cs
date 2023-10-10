using System.Collections.Generic;

using Snowballs.Client.Controller.IdCard;

using EnhancedUI.EnhancedScroller;
using UnityEngine;

namespace Snowballs.Client.View.IdCard
{
    public class IdCardCellView : EnhancedScrollerCellView
    {
        [SerializeField] private IdCardRowCellView[] rowCellViews;
        public void SetData(List <IdCardController.Params> data, int di)
        {
            for (var i = 0; i < this.rowCellViews.Length; i++)
            {
                if (data == null) continue;
                var cellNum = di + i;
                this.rowCellViews[i].Refresh(cellNum < data.Count ? data[cellNum] : null);
            }
        }
    }
}
