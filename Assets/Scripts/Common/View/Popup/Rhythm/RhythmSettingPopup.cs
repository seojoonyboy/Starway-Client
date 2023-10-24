using Snowballs.Client.Model;
using Snowballs.Sheets;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RhythmSettingPopup : Popup
{
    [SerializeField] private TextMeshProUGUI speedValue;
    [SerializeField] private TextMeshProUGUI timingValue;

    [SerializeField] private TextMeshProUGUI noteSetting;
    [SerializeField] private TextMeshProUGUI noteSpeed;
    [SerializeField] private TextMeshProUGUI noteTiming;
    
    [SerializeField] private RectTransform note;
    

    public new class Params : Popup.Params
    {
        public string headerText;
        public string noteSettingText;
        public string noteSpeedText;
        public string noteTimingText;
    }

    float speed = 0;
    float timing = 0;
    float max = 0;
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

        max = (float)SBDataSheet.Instance.RhythmNoteSpeedInfo[1].MaxNoteSpeed;        
        //max = 10f;        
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
        speed += plus;
        if(speed > max) speed = (float)SBDataSheet.Instance.RhythmNoteSpeedInfo[1].MaxNoteSpeed;
        if(speed < 1.0f) speed = 1.0f;
        speedValue.text = speed.ToString("F1");
    }
    
    public void Timing(string value)
    {
        float minus = float.Parse(value);
        timing += minus;
        if(timing > 5.0f) timing = 5.0f;        
        timingValue.text = timing.ToString("F1");

    }

    private void Update()
    {        
        if(note.transform.localPosition.y < -350f)
        {
            note.transform.localPosition = new Vector3(0f, 300f, 0f);
            note.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        }
        else
        {
            note.transform.localPosition += Vector3.down * speed;
            note.transform.localScale = Vector3.Lerp(note.transform.localScale, Vector3.one, (Time.deltaTime * speed) * 0.2f);
        }
    }
}
