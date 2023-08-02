using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Artistar.Puzzle.Core;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using DG.Tweening;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using TMPro;

public class NormalAndTimeModeResultFailPopup : Popup
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image backgroundSmallImage;
    
    [SerializeField] private TextMeshProUGUI touchToExitText;
    [SerializeField] private TextMeshProUGUI touchToExitTextShadowText;
    
    [SerializeField] private Button exitButton;
    
    public new class Params : Popup.Params
    {
        public int scoreModeInfoCode;
        
        public Int32 selectedStageNo;
        public StageScoreState resultKind;
        
        public Int32 score;
        public Int32 move;
        public Int32 stageMove;
        public Int32 stageChanceMove;
        
        public StageBlockDto[] removeBlocks;
        public Int64 playTime;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();
        
        InGameController.isLocked = true;
        
        Params pB = paramBuffer as Params;
        this.InitLocales();
        
        LoadingIndicator.Show();
        exitButton.interactable = false;
        this.InitTextures(pB.scoreModeInfoCode, () =>
        {
            LoadingIndicator.Hide();
            exitButton.interactable = true;
        });
    }

    public void OnClickToExit()
    {
        this.OnTriggerOk();
    }

    public void InitTextures(int scoreModeInfoCode, Action cb)
    {
        //Large background Image 처리
        string imagePath = GameStorage.ScoreModeStorage.GetResultFailBackgroundTexturePath(scoreModeInfoCode);
        if (imagePath != null)
        {
            WWWFile.DownloadPath downloadPath = 
                new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, imagePath);
            TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
            {
                this.backgroundImage.enabled = true;
                this.backgroundImage.sprite = Sprite.Create(
                    texture, 
                    new Rect(0, 0, texture.width, texture.height), 
                    new Vector2(0.5f, 0.5f), 100f);

                this.backgroundImage.mainTexture.wrapMode = TextureWrapMode.Clamp;
                
                cb?.Invoke();
            });
        }
        else
        {
            cb?.Invoke();
        }
    }

    public void InitLocales()
    {
        this.touchToExitTextShadowText.text = this.touchToExitText.text = LocaleController.GetSystemLocale(477);
    }
}
