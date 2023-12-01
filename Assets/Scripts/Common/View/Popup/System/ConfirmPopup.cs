using System;
using Snowballs.Client.Foundation;

public class ConfirmPopup : Popup
{
    public new class Params : Popup.Params
    {
        public string headerText = String.Empty;
        public string context = String.Empty;
        public string sideContext = String.Empty;
    }

    public override void OnOpen()
    {
        base.OnOpen(); 
        
        ConfirmPopup.Params pB = (ConfirmPopup.Params)this.paramBuffer;

        if(string.IsNullOrEmpty(pB.sideContext))
        {
            this.sideContext.gameObject.SetActive(false);
        }

        if(SceneController.IsLandScapeScene())
        {
            this.transform.Find("Bg").SetAnchors(UIExtention.AnchorPresets.MiddleCenter);
            this.transform.Find("Bg").SetSize(1400, 900);
        }
    }
}
