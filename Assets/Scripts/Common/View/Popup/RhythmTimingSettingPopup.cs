using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.View;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class RhythmTimingSettingPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("? UI 안바꿔도 되는 팝업입니다!!!!!!!!!!!!! 테스트용도 팝업!!!!!!!!!!!!!!!!!!!!")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    

    [SerializeField] private Toggle noteCheckToggle;
    [SerializeField] private Toggle perfectToggle;
    [SerializeField] private Toggle greatToggle;
    [SerializeField] private Toggle goodToggle;
   // [SerializeField] private Toggle badToggle;


    [SerializeField] private TMP_InputField noteCheckInput;
    [SerializeField] private TMP_InputField perfectInput;
    [SerializeField] private TMP_InputField greatInput;
    [SerializeField] private TMP_InputField goodInput;
    [SerializeField] private TMP_InputField flickInput;
    [SerializeField] private TMP_InputField longFlickInput;

    [SerializeField] private Toggle accurateFlickToggle;
    //   [SerializeField] private InputField badInput;

    public new class Params : Popup.Params
    {
        public WWWFile.DownloadPath helpPath;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;


        noteCheckToggle.isOn = (PlayerPrefs.GetInt("noteCheckToggle", 0) != 0);
        perfectToggle.isOn = (PlayerPrefs.GetInt("perfectToggle", 0) != 0);
        greatToggle.isOn = (PlayerPrefs.GetInt("greatToggle", 0) != 0);
        goodToggle.isOn = (PlayerPrefs.GetInt("goodToggle", 0) != 0);
      //  badToggle.isOn = (PlayerPrefs.GetInt("badToggle", 0) != 0);

        noteCheckInput.text = PlayerPrefs.GetFloat("noteCheckInput", 0.2f).ToString();
        perfectInput.text = PlayerPrefs.GetFloat("perfectInput", 0.05f).ToString();
        greatInput.text = PlayerPrefs.GetFloat("greatInput", 0.075f).ToString();
        goodInput.text = PlayerPrefs.GetFloat("goodInput", 0.1f).ToString();
        flickInput.text = PlayerPrefs.GetFloat("flickInput", 20f).ToString();
        longFlickInput.text = PlayerPrefs.GetFloat("longFlickInput", 4f).ToString();

        accurateFlickToggle.isOn = (PlayerPrefs.GetInt("accurateFlickToggle", 0) != 0);
        //  badInput.text = PlayerPrefs.GetFloat("badInput", 0.2f).ToString();
    }


    public void OnvalueChangedNoteCheck()
    {
        PlayerPrefs.SetInt("noteCheckToggle", (this.noteCheckToggle.isOn) ? 1 : 0);
    }

    public void OnvalueChangedPerfect()
    {
        PlayerPrefs.SetInt("perfectToggle", (this.perfectToggle.isOn) ? 1 : 0);
    }

    public void OnvalueChangedGreat()
    {
        PlayerPrefs.SetInt("greatToggle", (this.greatToggle.isOn) ? 1 : 0);
    }

    public void OnvalueChangedNoteGood()
    {
        PlayerPrefs.SetInt("goodToggle", (this.goodToggle.isOn) ? 1 : 0);
    }




    public void OnvalueChangedAccurateFlickToggle()
    {
        PlayerPrefs.SetInt("accurateFlickToggle", (this.accurateFlickToggle.isOn) ? 1 : 0);
    }


    public override void OnTriggerX()
    {
        base.OnTriggerX();

        if (!string.IsNullOrEmpty(noteCheckInput.text))
        {
            float value = 0f;
            if (float.TryParse(noteCheckInput.text, out value))
            {
                PlayerPrefs.SetFloat("noteCheckInput", value);
            }
            else
            {
                PlayerPrefs.SetFloat("noteCheckInput", 0.2f);
            }
        }
        else
        {
            PlayerPrefs.SetFloat("noteCheckInput", 0.2f);
        }


        if (!string.IsNullOrEmpty(perfectInput.text))
        {
            float value = 0f;
            if (float.TryParse(perfectInput.text, out value))
            {
                PlayerPrefs.SetFloat("perfectInput", value);
            }
            else
            {
                PlayerPrefs.SetFloat("perfectInput", 0.05f);
            }
        }
        else
        {
            PlayerPrefs.SetFloat("perfectInput", 0.05f);
        }


        if (!string.IsNullOrEmpty(greatInput.text))
        {
            float value = 0f;
            if (float.TryParse(greatInput.text, out value))
            {
                PlayerPrefs.SetFloat("greatInput", value);
            }
            else
            {
                PlayerPrefs.SetFloat("greatInput", 0.075f);
            }
        }
        else
        {
            PlayerPrefs.SetFloat("greatInput", 0.075f);
        }


        if (!string.IsNullOrEmpty(goodInput.text))
        {
            float value = 0f;
            if (float.TryParse(goodInput.text, out value))
            {
                PlayerPrefs.SetFloat("goodInput", value);
            }
            else
            {
                PlayerPrefs.SetFloat("goodInput", 0.1f);
            }
        }
        else
        {
            PlayerPrefs.SetFloat("goodInput", 0.1f);
        }


        if (!string.IsNullOrEmpty(flickInput.text))
        {
            float value = 0f;
            if (float.TryParse(flickInput.text, out value))
            {
                PlayerPrefs.SetFloat("flickInput", value);
            }
            else
            {
                PlayerPrefs.SetFloat("flickInput", 20f);
            }
        }
        else
        {
            PlayerPrefs.SetFloat("flickInput", 20f);
        }



        if (!string.IsNullOrEmpty(longFlickInput.text))
        {
            float value = 0f;
            if (float.TryParse(longFlickInput.text, out value))
            {
                PlayerPrefs.SetFloat("longFlickInput", value);
            }
            else
            {
                PlayerPrefs.SetFloat("longFlickInput", 4f);
            }
        }
        else
        {
            PlayerPrefs.SetFloat("longFlickInput", 4f);
        }
    }
}
