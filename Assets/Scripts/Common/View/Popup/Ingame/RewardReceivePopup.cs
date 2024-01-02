using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using Assets.Scripts.Particle;
using Snowballs.Client.View;
using NaughtyAttributes;
using TMPro;
using Snowballs.Client.Model;

public class RewardReceivePopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("카드가 아니라 일반 보상을 받았을 때 나타납니다. ")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("내부에 있는 이펙트는 크기가 조절되어있어서 수정하실꺼면 직접 하나씩 수정하셔야 될 것 같습니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private List<RewardItemView> items;
    [SerializeField] private VerticalLayoutGroup parentLayout;

    [SerializeField] private HorizontalLayoutGroup row1;
    [SerializeField] private HorizontalLayoutGroup row2;
    [SerializeField] private GameObject popup;
    [SerializeField] private ParticleSystem particle;
    [SerializeField] private RewardParticleEffectView rewardParticleEffectView;

    [SerializeField] private float effectAppearAfterSec = 0.3f;      //Glow 효과 지연 시간 [밀리 세컨드]
    public float value;

    private const int NUM_PER_ROW = 4;
    [SerializeField] private RectTransform bgRect;                  //SWEB

    [SerializeField] private TMP_Text pageText;         
    
    public new class Params : Popup.Params
    {
        public List<RewardItemView.Param> rewardParams;
        public bool isPage;
        public string pageText;
    }
    
    public override void OnOpen()
    {
        Params param = (Params)this.paramBuffer;

        base.OnOpen();
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
            case CommonProcessController.IKONINFO:
                break;
            
            default:
                MoveEffect.PopupAppearEffect(popup);
                break;
        }
        
        CommonProcessController.PlayEffectSound(
            sheetName : "Common",
            id : 4, 
            delay: 0.15f
        );

        popup.GetComponent<Canvas>().overrideSorting = true;
        popup.GetComponent<Canvas>().sortingLayerID = SortingLayer.NameToID("PopupEffect_Front");

        switch (param.rewardParams.Count)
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

        if(param.isPage)
        {
            this.pageText.text = param.pageText;
        }
        else
        {
            this.pageText.text = string.Empty;
        }


        for(int i = 0; i < items.Count; i++)
        {
            if (i < param.rewardParams.Count)
            {
                this.items[i].gameObject.SetActive(true);
                this.items[i].RefreshItem(param.rewardParams[i]);

                GameObject rewardObj = this.items[i].transform.Find("Fx_RewardReceive").gameObject;
                rewardObj.SetActive(true);
                RewardParticleEffectView effectView = rewardObj.GetComponent<RewardParticleEffectView>();

                switch (CommonProcessController.GetNameString())
                {
                    case CommonProcessController.KWONEUNBIINFO:
                    case CommonProcessController.IKONINFO: 
                        if (this.IsNormalType(param.rewardParams[i].itemCode)) 
                            effectView.PlayNormalEffect(effectAppearAfterSec).Forget();
                        else 
                            effectView.PlaySpecialEffect(effectAppearAfterSec).Forget();
                        break;
                    
                    default:
                        if (this.IsNormalType(param.rewardParams[i].itemCode)) 
                            effectView.PlayNormalEffect(effectAppearAfterSec);
                        else 
                            effectView.PlaySpecialEffect(effectAppearAfterSec);
                        break;
                }
            }
            else
            {
                this.items[i].gameObject.SetActive(false);
            }
        }

        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                this.bgRect.sizeDelta = param.rewardParams.Count > 4 ? 
                    new Vector2(0, 1384.0f) : 
                    new Vector2(0, 1384.0f);
                break;
        }        
    }

    public void UpdateContext(string contextMsg)
    {
        this.context.text = contextMsg;
    }

    private bool IsNormalType(Int32 itemCode)
    {
        return itemCode != 2;
    }


    //public void ToastMessage(Int32 code)
    //{
    //    string message = GetLocaleText(code);
    //    Toast.Active(message, 0.8f);

    //    string GetLocaleText(Int32? localeCode)
    //    {
    //        if (!localeCode.HasValue) return String.Empty;

    //        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

    //        return LocaleController.GetSystemLocale(localeCode.Value);
    //    }
    //}
}
