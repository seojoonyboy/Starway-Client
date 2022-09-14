using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AccumulateRewardItemView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI numberText;
    
    [SerializeField] private Image openImage;
    [SerializeField] private Image defaultImage;

    [SerializeField] private GameObject openObj;
    [SerializeField] private GameObject defaultObj;

    private DailyCumReward dailyCumReward;
    private AttendanceRewardDescriptionModal descriptionModal;
    
    private bool isReceived = false;
    public class Params
    {
        public int number;
        public bool isReceived;

        public string playerLocale;
        
        public Texture2D openImageTexture;
        public Texture2D defaultImageTexture;

        public AttendanceRewardDescriptionModal descriptionModal;
        public DailyCumReward dailyCumReward;
    }

    public void Refresh(Params p)
    {
        Texture2D openImageTexture = p.openImageTexture;
        Texture2D defaultImageTexture = p.defaultImageTexture;
        
        this.openImage.sprite = Sprite.Create(
            openImageTexture, 
            new Rect(0.0f, 0.0f, openImageTexture.width, openImageTexture.height),
            new Vector2(0.5f, 0.5f), 100.0f
        );
        this.defaultImage.sprite = Sprite.Create(
            defaultImageTexture, 
            new Rect(0.0f, 0.0f, defaultImageTexture.width, defaultImageTexture.height),
            new Vector2(0.5f, 0.5f), 100.0f
        );
        
        if (p.isReceived)
        {
            this.SetStateOpen();
        }
        else
        {
            this.SetStateClose();
            
            if(string.IsNullOrEmpty(p.playerLocale))
                this.numberText.text = p.number.ToString();
            else
            {
                Int32 eventLocaleCode = 9999;
                if (p.playerLocale == "ko")
                {
                    this.numberText.text = p.number + SBDataSheet.Instance.EventLocale[eventLocaleCode].KoKR;
                }
                else
                {
                    this.numberText.text = p.number + SBDataSheet.Instance.EventLocale[eventLocaleCode].EnUS;
                }
            }
        }

        this.dailyCumReward = p.dailyCumReward;
        this.descriptionModal = p.descriptionModal;
    }

    public void SetStateOpen()
    {
        this.isReceived = true;
        
        this.defaultObj.SetActive(false);
        this.openObj.SetActive(true);
    }

    public void SetStateClose()
    {
        this.isReceived = false;
        
        this.defaultObj.SetActive(true);
        this.openObj.SetActive(false);
    }

    public void OnClick()
    {
        if(this.isReceived) return;

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
        AttendanceRewardDescriptionModal.Params modalParam = new AttendanceRewardDescriptionModal.Params();
        modalParam.rewardItems = new List<AttendanceRewardDescriptionModal.Item>();

        string iconImageResAddress = String.Empty;
        if (playerStorage.Locale == "ko")
        {
            iconImageResAddress = SBDataSheet.Instance.ItemResource[this.dailyCumReward.Item].KoKRAddress;
        }
        else
        {
            iconImageResAddress = SBDataSheet.Instance.ItemResource[this.dailyCumReward.Item].EnUSAddress;
        }

        string iconFilePath = AssetPathController.PATH_FOLDER_ASSETS + iconImageResAddress;
        WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
            WWWFile.TYPE.Bytes, 
            String.Empty, 
            iconFilePath
        );
        
        TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
        {
            modalParam.rewardItems.Add(
                new AttendanceRewardDescriptionModal.Item(
                    texture, 
                    this.dailyCumReward.Value)
            );
            this.descriptionModal.OnOpen(modalParam);
        });
    }
}
