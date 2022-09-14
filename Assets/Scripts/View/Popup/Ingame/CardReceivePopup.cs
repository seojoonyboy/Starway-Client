using com.snowballs.SWHJ.client.view;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardReceivePopup : Popup
{

    [SerializeField] private List<CardRewardItemView> items;
    [SerializeField] private VerticalLayoutGroup parentLayout;

    [SerializeField] private HorizontalLayoutGroup row1;
    [SerializeField] private HorizontalLayoutGroup row2;

    public new class Params : Popup.Params
    {
        public List<CardRewardItemView.Param> rewardParams;
    }

    public override void OnOpen()
    {
        Params param = (Params)this.paramBuffer;

        base.OnOpen();

        if(param.rewardParams.Count == 1)
        {
            items[0].transform.localScale = new Vector3(2f, 2f, 2f);
        }

        switch(param.rewardParams.Count)
        {
            case 1:
            case 2:
            case 3:
            case 4:
                this.row2.gameObject.SetActive(false);
                break;

            case 5:
            case 6:
                this.row2.gameObject.SetActive(true);

                items[4].transform.SetParent(row2.transform);
                items[4].transform.SetAsFirstSibling();
                items[4].transform.localScale = Vector3.one;

                items[3].transform.SetParent(row2.transform);
                items[3].transform.SetAsFirstSibling();
                items[3].transform.localScale = Vector3.one;

                break;


            case 7:
            case 8:
                items[3].transform.SetParent(row1.transform);
                items[3].transform.SetAsLastSibling();
                items[3].transform.localScale = Vector3.one;

                items[4].transform.SetParent(row2.transform);
                items[4].transform.SetAsLastSibling();
                items[4].transform.localScale = Vector3.one;
                break;
        }


        for(int i = 0; i < items.Count; i++)
        {
            if (i < param.rewardParams.Count)
            {
                this.items[i].gameObject.SetActive(true);
                this.items[i].RefreshItem(param.rewardParams[i]);
            }
            else
            {
                this.items[i].gameObject.SetActive(false);
            }
        }

    }

}
