using com.snowballs.SWHJ.client.view;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DecoPackageInfoPopup : Popup
{
    
    public enum EVENT
    {
        Left,
        Right,
    }

    public new class Params : Popup.Params
    {
        public CardLargeView.Params card;
        public List<DecoPackageInfoItemView.Param> itemParams;
        public string packageName;
        public bool isLeft;
        public bool isRight;
    }

    [SerializeField] private CardLargeView card;
    [SerializeField] private List<DecoPackageInfoItemView> decoItems;

    [SerializeField] private TMP_Text packageName;

    [SerializeField] private Button leftButton;

    [SerializeField] private Button rightButton;

    public override void OnOpen()
    {
        Params param = this.paramBuffer as DecoPackageInfoPopup.Params;

        base.OnOpen();

        this.OnRefresh(param);
    }

    public void OnRefresh(Params param)
    {
        this.card.ClearTextureAtlas();

        this.card.Refresh(param.card);
        
        for(int i = 0; i < this.decoItems.Count; i++)
        {
            this.decoItems[i].Refresh(param.itemParams[i]);
        }

        this.packageName.text = param.packageName;

        this.leftButton.interactable = param.isLeft;
        this.rightButton.interactable = param.isRight;

    }

    public void OnClickLeft(GameObject go)
    {
        CommonProcessController.PlayButtonSound();
        this.DoEvent(EVENT.Left, go);
    }

    public void OnClickRight(GameObject go)
    {
        CommonProcessController.PlayButtonSound();
        this.DoEvent(EVENT.Right, go);
    }
}
