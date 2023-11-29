using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Artistar.Puzzle.Core;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using DG.Tweening;
using NaughtyAttributes;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using TMPro;

public class NormalAndTimeModeResultFailPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("스코어모드를 실패했을때 나타나는 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image backgroundSmallImage;
    
    [SerializeField] private TextMeshProUGUI touchToExitText;
    [SerializeField] private TextMeshProUGUI touchToExitTextShadowText;             //SWEB
    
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
        bool isKwonEunbi = CommonProcessController.GetNameString() == CommonProcessController.KWONEUNBIINFO;
        //Large background Image 처리

        string imagePath = isKwonEunbi ? 
            GameStorage.ScoreModeStorage.GetResultFailBackgroundTexturePath(scoreModeInfoCode) :
            GameStorage.ScoreModeStorage.GetResultBackgroundTexturePath(scoreModeInfoCode);
        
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

                if (!isKwonEunbi)
                {
                    int smallTextureCount = GameStorage.ScoreModeStorage.GetResultSmallTextureCount(scoreModeInfoCode);
                    if (smallTextureCount == 0)
                    {
                        cb?.Invoke();
                    }
                    else
                    {
                        if (smallTextureCount > 0)
                        {
                            //test code
                            scoreModeInfoCode = 1;
                            //end test code
                            
                            int rndIndex = Random.Range(0, smallTextureCount - 1);

                            if (SBDataSheet.Instance.ScoreModeInfoSon != null)
                            {
                                var smallImages = SBDataSheet.Instance.ScoreModeInfoSon[scoreModeInfoCode].GetFaleImage();
                                imagePath = GameStorage.ScoreModeStorage.GetResultSmallTexturePath(scoreModeInfoCode, smallImages[rndIndex].Image);

                                if (imagePath != null)
                                {
                                    WWWFile.DownloadPath smallImageDownloadPath = 
                                        new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, imagePath);
                            
                                    TextureController.GetTexture(smallImageDownloadPath, false, (_isSuccess, _texture) =>
                                    {
                                        this.backgroundSmallImage.enabled = true;
                                        this.backgroundSmallImage.sprite = Sprite.Create(
                                            _texture, 
                                            new Rect(0, 0, _texture.width, _texture.height), 
                                            new Vector2(0.5f, 0.5f), 100f);
                                        
                                        float canvasHeight = PopupRoot.Instance.GetHeight();
                                        float screenHeight = canvasHeight;
                                        float textureRatio = 1920.0f / 1661.0f;

                                        float targetWidth = screenHeight / textureRatio;
                                        this.backgroundImage.GetComponent<RectTransform>().sizeDelta = new Vector2(targetWidth, screenHeight);
                                        
                                        cb?.Invoke();
                                    });
                                }
                                else
                                {
                                    cb?.Invoke();
                                }
                            }
                            else
                            {
                                cb?.Invoke();
                            }
                        }
                    }
                }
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
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                this.touchToExitTextShadowText.text = 
                    this.touchToExitText.text = LocaleController.GetSystemLocale(477);                
                break;
            
            default:
                break;
        }
        this.touchToExitText.text = LocaleController.GetSystemLocale(477);
    }
}
