using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.IO;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.View;
using Snowballs.Client.Type;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Snowballs.Network.API;
using Snowballs.Client.Scene;
using Snowballs.Network.Dto;
using Snowballs.Util;
using Snowballs.Sheets.Data;
using System;
using System.Linq;
using Snowballs.Client.Foundation;

public delegate void SelectedDelegate(EnhancedScrollerCellView cellView);


public class MissionItemView : EnhancedScrollerCellView
{
    // Start is called before the first frame update

    private MissionPopup.Info _data;
    public MissionPopup.Info Data => this._data;

    [SerializeField] private TextMeshProUGUI missionTitle;
    [SerializeField] private TextMeshProUGUI rewardTitle;
    [SerializeField] private TextMeshProUGUI rewardQuantity;
    [SerializeField] private RawImage rewardIcon;
    [SerializeField] private RawImage rewardTitleIcon;
    [SerializeField] private GameObject newMark;
    [SerializeField] GameObject receivableButton, notAchieveButton, completButton;
    [SerializeField] private TextMeshProUGUI receivableText, notAchieveText;
    [SerializeField] Sprite[] missionScrollImage;                           //SWAT
    [SerializeField] Image missionScrollStatusImage;                        //SWAT
    [SerializeField] private TextMeshProUGUI progressValue;

    public SelectedDelegate selected;

    bool missionStatus;
    private MissionPopup _missionPopup;

    MissionStatusType missionStatusType;

    public void SetData(MissionPopup.Info info, MissionPopup missionPopup)
    {
        _missionPopup = missionPopup;
        this._data = info;

        this.RefreshCellView();
    }
    
    public override void RefreshCellView()
    {
        missionTitle.text = this._data.Title;
        missionTitle.ForceMeshUpdate();
        if(missionTitle.textInfo.lineCount > 1)
        {
            this.missionTitle.lineSpacing = -40f;
        }                 

        rewardTitle.text = this._data.rewardTitle;
        rewardQuantity.text ="X" + this._data.Quantity;        
        rewardIcon.SetTexture(this._data.rewardIcon);
        rewardTitleIcon.SetTexture(this._data.rewardTitleImage);

        missionStatusType = this._data.status;

        progressValue.text = this._data.clearCount + " / " + this._data.allCount;
        progressValue.ForceMeshUpdate();
        if(progressValue.textInfo.lineCount > 1)
        {
            this.progressValue.text = this._data.clearCount + "\n" + "/" + this._data.allCount;
            this.progressValue.lineSpacing = -40f;
            this.progressValue.characterSpacing = -3;

        }  
        
        
        if (this._data.status == MissionStatusType.Receivable)
        {
            newMark.SetActive(true);
        }
        else
        {
            newMark.SetActive(false);
        }

        this.notAchieveText.text = LocaleController.GetMissionLocale(13);
        this.receivableText.text = LocaleController.GetMissionLocale(13);

        bool isKwonEunbi = CommonProcessController.GetNameString() == CommonProcessController.KWONEUNBIINFO;
        
        switch (missionStatusType)
        {
            case MissionStatusType.NotAchieve:
                if(!isKwonEunbi){ missionScrollStatusImage.sprite = missionScrollImage[1]; }
                ToggleButton(notAchieveButton);
                break;
            case MissionStatusType.Receivable:
                if(!isKwonEunbi){ missionScrollStatusImage.sprite = missionScrollImage[0]; }
                ToggleButton(receivableButton);
                break;
            case MissionStatusType.Complete:
                if(!isKwonEunbi){ missionScrollStatusImage.sprite = missionScrollImage[2]; }
                ToggleButton(completButton);
                break;
            default:
                if(!isKwonEunbi){ missionScrollStatusImage.sprite = missionScrollImage[1]; }
                ToggleButton(notAchieveButton);
                break;
        }
        
    }
    
    // 상태에 따른 버튼 활성화(MissionStatusType)
    private void ToggleButton(GameObject targetObj)
    {
        this.notAchieveButton.SetActive(this.notAchieveButton == targetObj);
        this.receivableButton.SetActive(this.receivableButton == targetObj);
        this.completButton.SetActive(this.completButton == targetObj);
    }

    // 보상 중 박스 아이템 상세 팝업 창
    public void OnClickShowReward()
    {
        CommonProcessController.PlayButtonSound();
        RewardShowPopup.Params popup = new RewardShowPopup.Params();

        //int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
        //var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);


        popup.itemParam = new List<RewardItemView.Param>();

        Debug.Log(this._data.IsClearRewardBoxItem);

        if (this._data.IsClearRewardBoxItem)
        {

            for (int i = 0; i < this._data.itemBoxes.Count; i++)
            {
                var item = this._data.itemBoxes[i].GetItemProductionByItemProduction();

                RewardItemView.Param itemParam = new RewardItemView.Param();
                itemParam.itemPath = TextureController.GetTexturePath(item.GetItemResourceByIconImage());
                itemParam.itemName = LocaleController.GetLocale(item.GetItemLocaleByNameLocale());
                itemParam.count = string.Format("X{0}", this._data.itemBoxes[i].ItemQuantity.ConvertCommaString());

                popup.itemParam.Add(itemParam);
            }

            Popup.Load("RewardShowPopup", popup, (pop, result) => { });

        }
    }

    // 미션 클리어 보상 획득
    public void OnClickReward()
    {        
         _missionPopup.GetReward(this._data.status, this._data.code, this._data.bundileCode);        
    }    
}
