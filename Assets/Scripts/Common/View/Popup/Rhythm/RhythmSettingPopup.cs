using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RhythmSettingPopup : Popup
{
    [SerializeField] private TextMeshProUGUI speedValue;
    [SerializeField] private TextMeshProUGUI timingValue;

    [SerializeField] private TextMeshProUGUI noteSetting;
    [SerializeField] private TextMeshProUGUI noteSpeed;
    [SerializeField] private TextMeshProUGUI noteTiming;

    public new class Params : Popup.Params
    {
        public string headerText;
        public string noteSettingText;
        public string noteSpeedText;
        public string noteTimingText;
    }

    float speed = 0;
    float timing = 0;
    public override void OnOpen()
    {
        if(PlayerPrefs.GetFloat("Speed") != 0)
        {
            speedValue.text = PlayerPrefs.GetFloat("Speed").ToString();
        }
        else
        {
            speedValue.text = "5.0";
        }

        if(PlayerPrefs.GetFloat("Timing") != 0)
        {
            timingValue.text = PlayerPrefs.GetFloat("Timing").ToString();
        }
        else
        {
            timingValue.text = "0.0";
        }

        speed = float.Parse(speedValue.text);
        timing = float.Parse(timingValue.text);

        Params pB = (Params)this.paramBuffer;
        this.headerText.text = pB.headerText;
        this.noteSetting.text = pB.noteSettingText;
        this.noteSpeed.text = pB.noteSpeedText;
        this.noteTiming.text = pB.noteTimingText;
    }

    public void SettingSave()
    {
        PlayerPrefs.SetFloat("Speed", float.Parse(speedValue.text));
        PlayerPrefs.SetFloat("Timing", float.Parse(timingValue.text));
        this.OnTriggerOk();
    }

    public void Speed(string value)
    {
        
        float plus = float.Parse(value);
        speed += plus;
        speedValue.text = speed.ToString("F1");
    }
    
    public void Timing(string value)
    {
        float minus = float.Parse(value);
        timing += minus;
        timingValue.text = timing.ToString("F1");

    }    
}
