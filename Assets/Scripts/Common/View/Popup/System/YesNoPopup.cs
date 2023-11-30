using Snowballs.Client.Foundation;

public class YesNoPopup : Popup
{
    public new class Params : Popup.Params
    {
        public string headerText;
        public string context;
        
        public string noBtnText;
        public string yesBtnText;
    }

    public override void OnOpen()
    {
        Params pB = (Params)this.paramBuffer;

        base.OnOpen();

        if (SceneController.IsLandScapeScene())
        {
            this.transform.Find("Bg").SetAnchors(UIExtention.AnchorPresets.MiddleCenter);
            this.transform.Find("Bg").SetSize(1400, 900);
        }
    }
    
    public void RefreshUIText(Params p)
    {
        this.headerText.text = p.headerText;
        this.context.text = p.context;
        
        this.yesBtnText.text = p.yesBtnText;
        this.noBtnText.text = p.noBtnText;
    }
}
