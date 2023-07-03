using System;

using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;

public class YesNoPopup : Popup
{
    public new class Params : Popup.Params
    {
    }

    public override void OnOpen()
    {
        Params pB = (Params)this.paramBuffer;

        base.OnOpen();
    }
}
