using com.snowballs.SWHJ.client.view;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DecoPackageProbabilityPopup : Popup
{
    public new class Params : Popup.Params
    {
        public string setProbabilityTitle;
        public string setProbabilityValue;
        public string setNameText;
        public string setProbabilityText;
        public List<PackageSetProbabilityView.Param> setItemsParam;

        public string partsProbabilityTitle;
        public string partsProbabilityValue;
        public string partsTypeText;
        public string partsNameText;
        public string partsProbabilityText;
        public List<PackageProbabilityView.Param> partItemsParam;
    }

    [SerializeField] private GameObject setContents;
    [SerializeField] private GameObject line;
    [SerializeField] private GameObject partsContents;

    [SerializeField] private PackageSetProbabilityView setItem;
    [SerializeField] private TMP_Text setProbabilityTitle;
    [SerializeField] private TMP_Text setProbabilityValue;
    [SerializeField] private TMP_Text setNameText;
    [SerializeField] private TMP_Text setProbabilityText;

    [SerializeField] private PackageProbabilityView partsItem;
    [SerializeField] private TMP_Text partsProbabilityTitle;
    [SerializeField] private TMP_Text partsProbabilityValue;
    [SerializeField] private TMP_Text partsTypeText;
    [SerializeField] private TMP_Text partsNameText;
    [SerializeField] private TMP_Text partsProbabilityText;


    public override void OnOpen()
    {
        base.OnOpen(); 

        Params param = this.paramBuffer as DecoPackageProbabilityPopup.Params;

        if (param.setItemsParam.Count > 0)
        {
            this.setContents.gameObject.SetActive(true);
            this.setProbabilityTitle.text = param.setProbabilityTitle;
            this.setProbabilityValue.text = param.setProbabilityValue;
            this.setNameText.text = param.setNameText;
            this.setProbabilityText.text = param.setProbabilityText;

            for (int i = 0; i < param.setItemsParam.Count; i++)
            {
                var item = Instantiate(setItem, setItem.transform.parent);
                item.gameObject.SetActive(true);
                item.Refresh(param.setItemsParam[i]);
            }
        }
        else
        {
            this.setContents.gameObject.SetActive(false);
        }

        if (param.partItemsParam.Count > 0)
        {
            this.partsContents.gameObject.SetActive(true);
            this.partsProbabilityTitle.text = param.partsProbabilityTitle;
            this.partsTypeText.text = param.partsTypeText;
            this.partsNameText.text = param.partsNameText;
            this.partsProbabilityText.text = param.partsProbabilityText;

            for (int i = 0; i < param.partItemsParam.Count; i++)
            {
                var item = Instantiate(partsItem, partsItem.transform.parent);
                item.gameObject.SetActive(true);
                item.Refresh(param.partItemsParam[i]);
            }
        }
        else
        {
            this.partsContents.gameObject.SetActive(false);
        }

        if(param.setItemsParam.Count > 0 && param.partItemsParam.Count > 0)
        {
            this.line.gameObject.SetActive(true);
        }
        else
        {
            this.line.gameObject.SetActive(false);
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
