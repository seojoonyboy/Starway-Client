using com.snowballs.SWHJ.presenter;
using Snowballs.Sheets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SubscriptionRevokePopup : Popup
{
    public new class Params : Popup.Params
    {
      
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;

    }
}
