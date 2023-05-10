using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.IO;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.view;
using System.Collections.Generic;
using UnityEngine;

public class MissionItemView : EnhancedScrollerCellView
{
    // Start is called before the first frame update

    private MissionPopup.Info _data;
    public MissionPopup.Info Data => this._data;


    public void SetData(MissionPopup.Info info, MissionPopup missionPopup)
    {
        this._data = info;      
    }
}
