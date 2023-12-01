using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Snowballs.Client.View;
using NaughtyAttributes;
using System.Collections;

public class StarBoxRewardReceivePopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("스타박스 보상을 받았을 때 나타납니다. ")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("내부에 있는 이펙트는 크기가 조절되어있어서 수정하실꺼면 직접 하나씩 수정하셔야 될 것 같습니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private List<RewardItemView> items;
    [SerializeField] private List<Animation> itemAnims;
    [SerializeField] private VerticalLayoutGroup parentLayout;

    [SerializeField] private HorizontalLayoutGroup row1;
    [SerializeField] private HorizontalLayoutGroup row2;
    [SerializeField] private HorizontalLayoutGroup row3;

    
    public new class Params : Popup.Params
    {
        public List<RewardItemView.Param> rewardParams;
    }
    
    public override void OnOpen()
    {
        Params param = (Params)this.paramBuffer;

        base.OnOpen();

        this.contextObj.SetActive(false);
        this.confirmBtn.gameObject.SetActive(false);

        switch (param.rewardParams.Count)
        {
            case 1:
            case 2:
            case 3:
                this.row2.gameObject.SetActive(false);
                this.row3.gameObject.SetActive(false);
                break;

            case 4:
            case 5:
            case 6:
                this.row3.gameObject.SetActive(false);
                break;


            case 7:
            case 8:
            case 9:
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

        CommonProcessController.PlayEffectSound("Common", 3);
        
        StartCoroutine(PlayAnim(param));
    }

    IEnumerator PlayAnim(Params param)
    {
        yield return new WaitForSeconds(1.3f);

        CommonProcessController.PlayEffectSound("Common", 2);
        
        for (int i = 0; i < items.Count; i++)
        {
            if (i < param.rewardParams.Count)
            {
                CommonProcessController.PlayEffectSound("Common", 4, 1f, 1.0f);
                yield return new WaitForSeconds(0.25f);
                this.itemAnims[i].Play();
            }
        }

        float waitTime = 0.3f * param.rewardParams.Count;

        yield return new WaitForSeconds(waitTime);

        this.contextObj.SetActive(true);
        this.confirmBtn.gameObject.SetActive(true);

    }
}
