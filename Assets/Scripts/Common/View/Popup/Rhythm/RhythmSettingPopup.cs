using Snowballs.Client.Model;
using Snowballs.Sheets;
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
        if(GameStorage.RhythmNoteSpeed != 0)
        {
            speedValue.text = GameStorage.RhythmNoteSpeed.ToString("F1");
        }
        else
        {
            speedValue.text = "5.0";
        }

        if(GameStorage.RhythmNoteTiming != 0)
        {
            timingValue.text = GameStorage.RhythmNoteTiming.ToString("F1");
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
        GameStorage.RhythmNoteSpeed = float.Parse(speedValue.text);        
        GameStorage.RhythmNoteTiming = float.Parse(timingValue.text);       
        this.OnTriggerOk();
    }

    public void Speed(string value)
    {
        
        float plus = float.Parse(value);
        if(speed > SBDataSheet.Instance.RhythmNoteSpeedInfo[0].MaxNoteSpeed)
        {
            speed = (float)SBDataSheet.Instance.RhythmNoteSpeedInfo[0].MaxNoteSpeed;
        }
        else speed += plus;
        speedValue.text = speed.ToString("F1");
    }
    
    public void Timing(string value)
    {
        float minus = float.Parse(value);
        if(timing > 5.0f) timing = 5.0f;
        else timing += minus;
        timingValue.text = timing.ToString("F1");

    }    
}
