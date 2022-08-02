using UnityEngine;
using UnityEngine.UI;

public class TodayCheckPopup : Popup
{
    [SerializeField] private Toggle today;
    public Toggle Today
    {
        get
        {
            return this.today;
        }
    }

    public new class Params : Popup.Params
    {
     
    }

    public override void OnOpen()
    {
        Params param = (Params)this.paramBuffer;

        base.OnOpen();
    }


    public void OnToggle(Toggle togle)
    {

    }

}
