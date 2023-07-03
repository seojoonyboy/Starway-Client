using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.type;
using Snowballs.Network.Dto;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardShowPopup : Popup
{  
    [SerializeField] private RawImage iconImage;

    [SerializeField] private List<RewardItemView> items;
    [SerializeField] private TMP_Text count;

    public new class Params : Popup.Params
    {
        public List<RewardItemView.Param> itemParam;

    }

    public override void OnOpen()
    {
        Params param = (Params)this.paramBuffer;

        base.OnOpen();

        for (int i = 0; i < items.Count; i++)
        {
            if (i < param.itemParam.Count)
            {
                items[i].RefreshItem(param.itemParam[i]);
                items[i].gameObject.SetActive(true);
            }
            else
            {
                items[i].gameObject.SetActive(false);
            }
        }
    }
}
