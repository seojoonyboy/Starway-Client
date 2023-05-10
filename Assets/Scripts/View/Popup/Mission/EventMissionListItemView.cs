using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventMissionListItemView : EnhancedScrollerCellView
{
    // Start is called before the first frame update
    private EventMissionListPopup.Info _data;
    public EventMissionListPopup.Info Data => this._data;


    public void SetData(EventMissionListPopup.Info info, EventMissionListPopup eventMissionListPopup)
    {
        this._data = info;
    }
}
