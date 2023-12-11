using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Sheets;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RhythmSettingPopup : Popup
{
    [SerializeField] private TextMeshProUGUI speedValue;
    [SerializeField] private TextMeshProUGUI timingValue;           


    [SerializeField] private TextMeshProUGUI noteTextOn;
    [SerializeField] private TextMeshProUGUI noteTextOff;
    [SerializeField] private TextMeshProUGUI soundTextOn;
    [SerializeField] private TextMeshProUGUI soundTextOff;
    [SerializeField] private TextMeshProUGUI noteSpeedTabText;
    [SerializeField] private TextMeshProUGUI noteSpeedInfoText;
    [SerializeField] private TextMeshProUGUI noteTimingTabText;
    [SerializeField] private TextMeshProUGUI noteTimingInfoText;
    [SerializeField] private TextMeshProUGUI ingameMusicText;
    [SerializeField] private TextMeshProUGUI soundEffectText;
    [SerializeField] private TextMeshProUGUI cancelBtnText;
    [SerializeField] private TextMeshProUGUI confirmBtnText;
    [SerializeField] private TextMeshProUGUI noteTabText;
    
    [SerializeField] private RectTransform note;

    [SerializeField] private GameObject btnLeft;
    [SerializeField] private GameObject[] btnLefts;
    [SerializeField] private GameObject settingNote;

    [SerializeField] private GameObject btnRight;
    [SerializeField] private GameObject[] btnRights;
    [SerializeField] private GameObject settingSound;

    [SerializeField] private Sprite[] effectOnOff;

    [SerializeField] private Image[] settingSoundEffect;

    public float velocty = 0;

    bool isClick = false;
    float vla = 0;

    [SerializeField] private Slider volumSlider;
    [SerializeField] private TextMeshProUGUI volumText;

    [SerializeField] private GameObject verdict;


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

    //사운드 이펙트 상태
    int effect = 0;

    bool iseffect = true;

    public override void OnOpen()
    {
        if(Screen.width > 1152)
        {
            var notePosX = btnLeft.GetComponent<RectTransform>().anchoredPosition.x;
            var notePosY = btnLeft.GetComponent<RectTransform>().anchoredPosition.y;
            btnLeft.GetComponent<RectTransform>().anchoredPosition = new Vector2(notePosX + 80f, notePosY);

            var soundPosX = btnRight.GetComponent<RectTransform>().anchoredPosition.x;
            var soundPosY = btnRight.GetComponent<RectTransform>().anchoredPosition.y;
            btnRight.GetComponent<RectTransform>().anchoredPosition = new Vector2(soundPosX - 80f, soundPosY);
        }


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

        effect = GameStorage.RhythmSoundEffect;

        speed = float.Parse(speedValue.text);
        timing = float.Parse(timingValue.text);

        Params pB = (Params)this.paramBuffer;
        this.headerText.text = LocaleController.GetSystemLocale(40695);
       

        max = (float)SBDataSheet.Instance.RhythmNoteSpeedInfo[1].MaxNoteSpeed;

        OnSwich(true);
        if (effect == 0)
        {
            OnEffect(false);
        }
        else
        {
            OnEffect(true);
        }
        
        volumSlider.value = GameStorage.RhythmBGM;
        vla = volumSlider.value;
        volumText.text = (vla * 100).ToString("F0") + " %";

        InitLocale();
        //CommonProcessController.PlayEffectSound("Lobby", 6, 0.5f, 1f);
        GameScene.Instance.AudioController.PlayRhythmPreviewVolume(0f);
    }

    void InitLocale()
    {
        noteTextOn.text = noteTextOff.text = LocaleController.GetSystemLocale(40690);
        soundTextOn.text = soundTextOff.text = LocaleController.GetSystemLocale(40691);
        noteSpeedTabText.text = LocaleController.GetSystemLocale(40696);
        noteSpeedInfoText.text = LocaleController.GetSystemLocale(40694);
        noteTimingTabText.text = LocaleController.GetSystemLocale(40692);
        noteTimingInfoText.text = LocaleController.GetSystemLocale(40693);
        cancelBtnText.text = LocaleController.GetSystemLocale(40697);
        confirmBtnText.text = LocaleController.GetSystemLocale(40698);
        ingameMusicText.text = LocaleController.GetSystemLocale(40702);
        soundEffectText.text = LocaleController.GetSystemLocale(40703);
        noteTabText.text = LocaleController.GetSystemLocale(40699);
    }

    public void SettingSave()
    {
        GameStorage.RhythmNoteSpeed = float.Parse(speedValue.text);        
        GameStorage.RhythmNoteTiming = float.Parse(timingValue.text);
        GameStorage.RhythmSoundEffect = effect;

        vla = Mathf.Floor(volumSlider.value * 100f) / 100f;
        GameStorage.RhythmBGM = vla;
        isClick = false;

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
        verdict.GetComponent<Collider2D>().offset = new Vector2(0, -(timing * 10 * 1.5f));
    }

    public void OnSwich(bool isSelect)
    {
        if(isSelect)
        {
            btnLefts[0].SetActive(true);
            btnLefts[1].SetActive(false);
            settingNote.SetActive(true);
            btnRights[0].SetActive(false);
            btnRights[1].SetActive(true);
            settingSound.SetActive(false);
            GameScene.Instance.AudioController.PlayRhythmPreviewVolume(0f);
        }
        else
        {
            btnLefts[0].SetActive(false);
            btnLefts[1].SetActive(true);
            settingNote.SetActive(false);
            btnRights[0].SetActive(true);
            btnRights[1].SetActive(false);
            settingSound.SetActive(true);
        }
    }

    public void OnEffect(bool isEffect)
    {
        if(isEffect)
        {
            effect = 1;
            settingSoundEffect[0].sprite = effectOnOff[0];
            settingSoundEffect[1].sprite = effectOnOff[1];
        }
        else
        {
            effect = 0;
            settingSoundEffect[0].sprite = effectOnOff[1];
            settingSoundEffect[1].sprite = effectOnOff[0];
        }
    }

    public void ClosePopup()
    {
        GameScene.Instance.AudioController.PlayRhythmPreviewVolume(1f);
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

        // 볼륨 조절
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0) && settingSound.activeSelf)
        {
            isClick = true;
        }

        if (isClick)
        {
            vla = volumSlider.value;
            volumText.text = (volumSlider.value * 100).ToString("F0") + " %";            
        }       
        if(Input.GetMouseButtonUp(0) && settingSound.activeSelf)
        {
            GameScene.Instance.AudioController.PlayRhythmPreviewBGM(GameStorage.RhythmCode, vla, 100f);            
        }
#endif

#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            if(Input.touchCount > 0 && settingSound.activeSelf)
            {
                Touch touch = Input.GetTouch(0);

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        isClick = true;
                        break;              
                    case TouchPhase.Ended:
                        GameScene.Instance.AudioController.PlayRhythmPreviewBGM(GameStorage.RhythmCode, vla, 100f);
                        break;
                }


                if (isClick)
                {
                    vla = volumSlider.value;
                    volumText.text = (volumSlider.value * 100).ToString("F0") + " %";
                }
            }
#endif

    }
}
