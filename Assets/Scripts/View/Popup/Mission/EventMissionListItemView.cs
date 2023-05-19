using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField] GameObject receivableButton, notAchieveButton, completButton;
    [SerializeField] Sprite[] missionScrollImage;
    [SerializeField] Image missionScrollStatusImage;
    [SerializeField] private TextMeshProUGUI progressValue;

    MissionStatusType missionStatusType;

    public void SetData(EventMissionListPopup.Info info, EventMissionListPopup eventMissionListPopup)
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

        switch (missionStatusType)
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

    private void ToggleButton(GameObject targetObj)
    {
        this.notAchieveButton.SetActive(this.notAchieveButton == targetObj);
        this.receivableButton.SetActive(this.receivableButton == targetObj);
        this.completButton.SetActive(this.completButton == targetObj);

    }
}
