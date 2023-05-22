using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.IO;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.view;
using com.snowballs.SWHJ.type;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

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
    [SerializeField] Sprite[] missionScrollImage;
    [SerializeField] Image missionScrollStatusImage;
    [SerializeField] private TextMeshProUGUI progressValue;

    bool missionStatus;


    MissionStatusType missionStatusType;

    public void SetData(MissionPopup.Info info, MissionPopup missionPopup)
    {
        this._data = info;
        missionTitle.text = info.Title;
        rewardTitle.text = info.rewardTitle;
        rewardQuantity.text = "X" + info.Quantity;
        rewardIcon.SetTexture(info.rewardIcon);
        rewardTitleIcon.SetTexture(info.rewardTitleImage);

        missionStatusType = info.status;
        progressValue.text = info.progress;

        if (info.status == MissionStatusType.Receivable)
        {
            newMark.SetActive(true);
        }
        else
        {
            newMark.SetActive(false);
        }

        switch(missionStatusType)
        {
            case MissionStatusType.NotAchieve:
                missionScrollStatusImage.sprite = missionScrollImage[1];
                ToggleButton(notAchieveButton);
                break;
            case MissionStatusType.Receivable:
                missionScrollStatusImage.sprite = missionScrollImage[0];
                ToggleButton(receivableButton);
                break;
            case MissionStatusType.Complete:
                missionScrollStatusImage.sprite = missionScrollImage[2];
                ToggleButton(completButton);
                break;
            default:
                missionScrollStatusImage.sprite = missionScrollImage[1];
                ToggleButton(notAchieveButton);
                break;
        }       
    }

    public void OnClick()
    {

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

        int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
        var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);
        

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
                itemParam.count = string.Format("X{0}", this._data.itemBoxes[i].ItemQuantity);

                popup.itemParam.Add(itemParam);
            }

            Popup.Load("RewardShowPopup", popup, (pop, result) => { });

        }
    }
}
