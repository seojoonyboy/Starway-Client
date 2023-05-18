using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EventDetailPopup : Popup
{
    // Start is called before the first frame update

    [SerializeField] private TextMeshProUGUI HelpText;


    public new class Params : Popup.Params
    {
        public string _Help;
    }

    public override void OnOpen()
    {
        Params pB = this.paramBuffer as EventDetailPopup.Params;
        HelpText.text = pB._Help;
        base.OnOpen();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
