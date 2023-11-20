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

    public float velocty = 0;
    

    public new class Params : Popup.Params
    {
        public string headerText;
        public string noteSettingText;
        public string noteSpeedText;
        public string noteTimingText;
    }

    //노트 속도
    float speed = 0;
    //효과음 타이밍
    float timing = 0;
    // 노트 속도 최대
    float max = 0;
    public override void OnOpen()
    {
        if(GameStorage.RhythmNoteSpeed == 0)
        {
            speedValue.text = "7.0";            
        }
        else
        {
            speedValue.text = GameStorage.RhythmNoteSpeed.ToString("F1");
        }

        if(GameStorage.RhythmNoteTiming == 0)
        {
            timingValue.text = "0.0";            
        }
        else
        {
            timingValue.text = GameStorage.RhythmNoteTiming.ToString("F1");
        }

        speed = float.Parse(speedValue.text);
        timing = float.Parse(timingValue.text);

        Params pB = (Params)this.paramBuffer;
        this.headerText.text = pB.headerText;
        this.noteSetting.text = pB.noteSettingText;
        this.noteSpeed.text = pB.noteSpeedText;
        this.noteTiming.text = pB.noteTimingText;

        max = (float)SBDataSheet.Instance.RhythmNoteSpeedInfo[1].MaxNoteSpeed;                 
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
        else if(timing < (-5.0f)) timing = -5.0f;
        timingValue.text = timing.ToString("F1");

    }

    private void Update()
    {        
        if(note.transform.localPosition.y < -300f)
        {
            note.transform.localPosition = new Vector3(0f, 280f, 0f);
            note.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        }
        else
        {
            if(speed == 1)
            {
                note.transform.localPosition += Vector3.down * (speed * 3.5f);
                note.transform.localScale = Vector3.Lerp(note.transform.localScale, Vector3.one, (Time.deltaTime * speed) * 0.9f);
            }
            else if(speed == 10)
            {
                note.transform.localPosition += Vector3.down * (speed * 2f);
                note.transform.localScale = Vector3.Lerp(note.transform.localScale, Vector3.one, (Time.deltaTime * speed) * 0.7f);
            }
            else
            {
                note.transform.localPosition += Vector3.down * (speed * 2f);
                note.transform.localScale = Vector3.Lerp(note.transform.localScale, Vector3.one, (Time.deltaTime * speed) * 0.6f);
            }
            
            //note.transform.localScale = Vector3.Lerp(note.transform.localScale, Vector3.one, (Time.deltaTime * speed) * 0.2f);
        }
    }
}
