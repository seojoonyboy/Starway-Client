using System;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AvailableAttendanceItemView : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI amountText;

    private int count = 0;
    private Coroutine downloadCoroutine;
    
    private Action<DailyReward> onClickAction;
    private DailyReward dailyReward;
    
    public class Param
    {
        public Action<DailyReward> OnClickAction;
        
        public DailyReward dailyReward;
        public WWWFile.DownloadPath imagePath;
        public int amount;
    }

    public void Refresh(Param p)
    {
        TextureController.GetTexture(p.imagePath, false, ((isSuccess, texture) =>
        {
            this.icon.sprite = Sprite.Create(
                texture, 
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 100f
            );

            var hearder = LocaleController.GetSystemLocale(40803);
            //this.amountText.text = "x " + p.amount;
            this.amountText.text = string.Format(LocaleController.GetSystemLocale(40803), p.amount);
        }));

        this.dailyReward = p.dailyReward;
        this.onClickAction = p.OnClickAction;
    }

    public void OnClick()
    {
        this.onClickAction?.Invoke(this.dailyReward);
    }
}
