using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using UnityEngine;
using UnityEngine.UI;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.presenter;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;

using TMPro;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.client.view;
using Snowballs.Network.Dto;
using com.snowballs.SWHJ.view;

public class MyCardSortPopup : Popup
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
