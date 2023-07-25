using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.client.view;

public class MyCardSortPopup : Popup
{
    [Serializable]
    public class ToggleItem
    {
        public Toggle toggle;
        public TMP_Text text;
    }

    [SerializeField] private Color normalColor;
    [SerializeField] private Color selectColor;

    [SerializeField] private List<ToggleItem> toggleItems;


    // ���� �˾����� ���õ� SortType.
    [HideInInspector]
    public SortType SelectedSortType = SortType.Acquired;

    public class ItemParam
    {
        public string title;
        public SortType type;
        public bool isOn;
    }

    public new class Params : Popup.Params
    {
        public List<ItemParam> itemParams;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;

        this.SetItems(param);
    }

    public override void OnTriggerOk()
    {
        CommonProcessController.PlayEffectSound("Common", 1);
        base.OnTriggerOk();
    }

    public override void OnTriggerX()
    {
        CommonProcessController.PlayEffectSound("Common", 1);
        base.OnTriggerX();
    }

    public void SetItems(Params param)
    {
        for (int i = 0; i < this.toggleItems.Count; i++)
        {
            if (i < param.itemParams.Count)
            {
                this.toggleItems[i].toggle.gameObject.SetActive(true);
                this.toggleItems[i].text.text = param.itemParams[i].title;
                //this.toggleItems[i].toggle.SetIsOnWithoutNotify(param.itemParams[i].isOn);

                if (param.itemParams[i].isOn)
                {
                    this.toggleItems[i].toggle.SetIsOnWithoutNotify(param.itemParams[i].isOn);
                    this.SelectedSortType = param.itemParams[i].type;

                    if (param.itemParams[i].isOn)
                    {
                        this.toggleItems[i].text.color = this.selectColor;
                    }
                }
            }
            else
            {
                this.toggleItems[i].toggle.gameObject.SetActive(false);
            }
        }
    }

    public void OnClickToggle(Toggle toggle)
    {
        CommonProcessController.PlayEffectSound("Common", 1);
        
        int index = int.Parse(toggle.gameObject.name);

        Params param = (Params)this.paramBuffer;
        this.SelectedSortType = param.itemParams[index].type;

        for(int i = 0; i < param.itemParams.Count; i++)
        {
            if (index == i)
            {
                this.toggleItems[i].text.color = this.selectColor;
            }
            else
            {
                this.toggleItems[i].text.color = this.normalColor;
            }

        }
    }
}
