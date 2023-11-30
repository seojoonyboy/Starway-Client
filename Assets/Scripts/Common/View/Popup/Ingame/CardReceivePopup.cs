using Snowballs.Client.View;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardReceivePopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("보상을 받았는데 보상중에 카드가 있으면 무조건 뜹니다.. 근데 보상을 카드로 주는 경우가 없는거 같습니다.\n결과적으론 카드뽑기창에서 보상으로 카드 받을때 뜨는거 같습니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("카드이미지는 에셋에서 가져옵니다. 이 팝업안의 프리팹도 다 바꿔줘야 합니다... \n< 이게 프리팹을 가져와서 그대로 쓴게 아니라 수치를 바꿔서 쓴거라 전부 적용이 안됩니다 ㅠ >",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion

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
                this.items[i].Refresh(param.rewardParams[i]);
            }
            else
            {
                this.items[i].gameObject.SetActive(false);
            }
        }
        
        CommonProcessController.PlayEffectSound("Common", 4);
    }

}
