using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GradeUpPopup : Popup
{
    [SerializeField] Image background;

    [SerializeField] TMP_Text title;

    [SerializeField] Image gradeBackground;
    [SerializeField] SpriteMulti gradeBackgroundSpties;

    [SerializeField] Image gradeIcon;
    [SerializeField] SpriteMulti gradeIconSpties;

    [SerializeField] TMP_Text gradeText;

    [SerializeField] TMP_Text skillTitle;


    [SerializeField] RawImage skillIcon;
    [SerializeField] TMP_Text skillDesc;

    [SerializeField] RawImage rewardIcon;
    [SerializeField] TMP_Text rewardDesc;

    [SerializeField] TMP_Text slotDesc;

    [SerializeField] TMP_Text confirmButtonText;

    public new class Params : Popup.Params
    {
        public string title;

        public CardGradeType grade;
        public string gradeText;

        public string skillTite;

        public WWWFile.DownloadPath skillIconPath;
        public string skillDesc;

        public WWWFile.DownloadPath rewardIconPath;
        public string rewardDesc;

        public string slotDesc;

        public string confirmButtonText;
    }
    public override void OnOpen()
    {
        Params param = this.paramBuffer as GradeUpPopup.Params;

        base.OnOpen();

        var height = PopupRoot.Instance.GetHeight();

        this.background.GetComponent<RectTransform>().sizeDelta = new Vector2(this.background.GetComponent<RectTransform>().sizeDelta.x, height);

        this.title.text = param.title;

        this.gradeBackground.sprite = this.gradeBackgroundSpties.GetSprite((int)param.grade - 1);
        this.gradeIcon.sprite = this.gradeIconSpties.GetSprite((int)param.grade - 1);

        this.gradeText.text = param.gradeText;

        this.skillTitle.text = param.skillTite;
   
        this.skillIcon.SetTexture(param.skillIconPath);
        this.skillDesc.text = param.skillDesc;

        this.rewardIcon.SetTexture(param.rewardIconPath);
        this.rewardDesc.text = param.rewardDesc;

        this.slotDesc.text = param.slotDesc;

        this.confirmButtonText.text = param.confirmButtonText;
    }
}
