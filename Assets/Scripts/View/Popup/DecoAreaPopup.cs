using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DecoAreaPopup : Popup
{
    public new class Params : Popup.Params
    {
        public CardGradeType grade;
        public string gradeText;

        public string descText;

        public List<DecoAreaItemView.Param> parts;
    }

    [SerializeField] private Image gradeBackground;
    [SerializeField] private SpriteMulti gradeBackgroundSpties;

    [SerializeField] private TMP_Text gradeText;

    [SerializeField] private TMP_Text descText;

    [SerializeField] private List<DecoAreaItemView> items;

    public override void OnOpen()
    {
        Params param = this.paramBuffer as DecoAreaPopup.Params;

        base.OnOpen();

        this.gradeBackground.sprite = this.gradeBackgroundSpties.GetSprite((int)param.grade - 1);

        this.gradeText.text = param.gradeText;

        this.descText.text = param.descText;

        for(int i = 0; i < items.Count; i++)
        {
            items[i].Refresh(param.parts[i]);
        }
    }
}
