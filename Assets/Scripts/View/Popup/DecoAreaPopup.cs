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

        public int levelSection;
        public string levelSectionText;
        public string gradeText;

        public string descText;

        public List<DecoAreaItemView.Param> parts;
    }

    //   [SerializeField] private Image gradeBackground;
    // [SerializeField] private SpriteMulti gradeBackgroundSpties;

    // [SerializeField] private TMP_Text gradeText;

    [SerializeField] private Image[] levelIcons;
    [SerializeField] private SpriteMulti levelIconsSprite;

    [SerializeField] private TMP_Text descText;

    [SerializeField] private TMP_Text levelSectionText;

    [SerializeField] private List<DecoAreaItemView> items;

    public override void OnOpen()
    {
        GoodsView.Instance.Hide();
        
        Params param = this.paramBuffer as DecoAreaPopup.Params;

        base.OnOpen();

        //    this.gradeBackground.sprite = this.gradeBackgroundSpties.GetSprite((int)param.grade - 1);

        //  this.gradeText.text = param.gradeText;

        for (int i = 0; i < this.levelIcons.Length; i++)
        {
            if (i < (int)param.levelSection)
            {
                this.levelIcons[i].sprite = this.levelIconsSprite.GetSprite(1);
            }
            else
            {
                this.levelIcons[i].sprite = this.levelIconsSprite.GetSprite(0);
            }
        }
        this.levelSectionText.text = param.levelSectionText;

        this.descText.text = param.descText;

        for(int i = 0; i < items.Count; i++)
        {
            items[i].Refresh(param.parts[i]);
        }
    }

    public override void OnTriggerX()
    {
        base.OnTriggerX();
        
        GoodsView.Instance.ShowWithScale();
    }

    public override void OnTriggerOk()
    {
        base.OnTriggerOk();
        
        GoodsView.Instance.ShowWithScale();
    }
}
