using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Type;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Snowballs.Client.Foundation;

public class EventMissionListItemView : EnhancedScrollerCellView
{
    // Start is called before the first frame update
    private EventMissionListPopup.Info _data;
    public EventMissionListPopup.Info Data => this._data;

    [SerializeField] private TextMeshProUGUI missionTitle;
    [SerializeField] private TextMeshProUGUI rewardTitle;
    [SerializeField] private TextMeshProUGUI rewardQuantity;
    [SerializeField] private RawImage rewardIcon;
    [SerializeField] private RawImage rewardTitleIcon;
    [SerializeField] private GameObject newMark;
    [SerializeField] private GameObject receivableButton, notAchieveButton, completButton;
    [SerializeField] private Sprite[] missionScrollImage;                                   //SWAT
    [SerializeField] private Image missionScrollStatusImage;                                //SWAT
    [SerializeField] private TextMeshProUGUI receivableText, notAchieveText;
    [SerializeField] private TextMeshProUGUI progressValue;

    MissionStatusType missionStatusType;
    EventMissionListPopup _eventMissionListPopup;

    public void SetData(EventMissionListPopup.Info info, EventMissionListPopup eventMissionListPopup)
    {
        this._data = info;
        _eventMissionListPopup = eventMissionListPopup;

        missionTitle.text = info.Title;
        missionTitle.ForceMeshUpdate();
        if (missionTitle.textInfo.lineCount > 1)
        {
            missionTitle.lineSpacing = -40f;
        }        
        rewardTitle.text = info.rewardTitle;
        rewardQuantity.text = "X" + info.Quantity;
        rewardIcon.SetTexture(info.rewardIcon);
        rewardTitleIcon.SetTexture(info.rewardTitleImage);

        missionStatusType = info.status;

        progressValue.text = info.clearCount + " / " + info.allCount;
        progressValue.ForceMeshUpdate();

        if(progressValue.textInfo.lineCount > 1)
        {
            progressValue.text = info.clearCount + "\n" + "/" + info.allCount;
            progressValue.lineSpacing = -40f;
        }


        receivableText.text = LocaleController.GetMissionLocale(13);
        notAchieveText.text = LocaleController.GetMissionLocale(13);

        if (info.status == MissionStatusType.Receivable)
        {
            newMark.SetActive(true);
        }
        else
        {
            newMark.SetActive(false);
        }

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

    private void ToggleButton(GameObject targetObj)
    {
        this.notAchieveButton.SetActive(this.notAchieveButton == targetObj);
        this.receivableButton.SetActive(this.receivableButton == targetObj);
        this.completButton.SetActive(this.completButton == targetObj);
    }

    public void OnClickShowReward()
    {
        CommonProcessController.PlayButtonSound();
        RewardShowPopup.Params popup = new RewardShowPopup.Params();

        // int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
        // var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);

        popup.itemParam = new List<RewardItemView.Param>();
        
        if (this._data.IsClearRewardBoxItem)
        {

            for (int i = 0; i < this._data.ClearRewardBoxItems.Count; i++)
            {
                var item = this._data.ClearRewardBoxItems[i].GetItemProductionByItemProduction();

                RewardItemView.Param itemParam = new RewardItemView.Param();
                itemParam.itemPath = TextureController.GetTexturePath(item.GetItemResourceByIconImage());
                itemParam.itemName = LocaleController.GetLocale(item.GetItemLocaleByNameLocale());
                itemParam.count = string.Format("X{0}", this._data.ClearRewardBoxItems[i].ItemQuantity.ConvertCommaString());

                popup.itemParam.Add(itemParam);
            }

            Popup.Load("RewardShowPopup", popup, (pop, result) => { });

        }
    }

    public void OnClickShow()
    {
        _eventMissionListPopup.GetReward(this._data.status, this._data.code, this._data.bundileCode);
    }
}
