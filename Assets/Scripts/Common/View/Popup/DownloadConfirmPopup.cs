using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DownloadConfirmPopup : Popup
{
    // [SerializeField] private TMP_Text contextText;

    public void SetContext(uint byteSize, bool isFirstDownload)
    {
        this.OnOpen();

        var mbSize = this.ToMegaByte(byteSize);

        if(mbSize < 1.0d)
        {
            mbSize = 1.0d;
        }

        if (isFirstDownload)
        {
            context.text = string.Format(LocaleController.GetBuiltInLocale(2), mbSize);
        }
        else
        {
            context.text = string.Format(LocaleController.GetBuiltInLocale(15), mbSize);
        }
    }

    private double ToMegaByte(uint byteSize)
    {
        const int scale = 1024;
        float mbSize = (float)byteSize / scale / scale;
        return Math.Round(mbSize, 2);
    }
}
