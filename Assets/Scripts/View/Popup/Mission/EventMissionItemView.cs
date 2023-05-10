using com.snowballs.SWHJ.client.view;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventMissionItemView : EnhancedScrollerCellView
{
    // Start is called before the first frame update
    private EventMissionInfoPopup.Info _data;
    public EventMissionInfoPopup.Info Data => this._data;


    public void SetData(EventMissionInfoPopup.Info info, EventMissionInfoPopup EventMissionInfoPopup)
    {
        this._data = info;
    }

    public void Onclick()
    {        
        CommonProcessController.PlayButtonSound();

        EventMissionListPopup.Params p = new EventMissionListPopup.Params();
        Popup.Load("Mission/EventMissionListPopup", p, (popup, result) => 
        {

            //PopupRoot.Instance.CloseNoneResultAllPopup();            
            if(result.args != null)
            {
                bool isOnX = (bool)result.args;
                if (isOnX)
                {                    
                    PopupRoot.Instance.CloseNoneResultAllPopup();
                }
            }
            
        });        
    }

    public void OnEventDetail()
    {
        EventDetailPopup.Params p = new EventDetailPopup.Params();
        Popup.Load("Mission/EventDetailPopup", p, (popup, result) => { });
    }
}
