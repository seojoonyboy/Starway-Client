using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.view;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyDiamondListPopup : Popup
{
    [SerializeField] private RawImage image;
    [SerializeField] private List<ShopGoodsItemView> diamondItemViewList;
    [SerializeField] private PackageItemView packageItem;
    [SerializeField] private TextMeshProUGUI revokeText;
    
    public new class Params : Popup.Params
    {
        public List<StoreStorage.DiamondStoreData> diamondStoreDataList;
        public List<ShopGoodsItemView.Param> diamondViewParams;
        
        public StoreStorage.RecommendStoreData  recommendStoreData;
        public PackageItemView.Params packageParam;
        
        public string revokeText;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;

        for(int i = 0; i < this.diamondItemViewList.Count; i++)
        {
            this.diamondItemViewList[i].Refresh(param.diamondViewParams[i]);
        }

        this.revokeText.text = param.revokeText;

        if (param.recommendStoreData != null)
        {
            this.packageItem.gameObject.SetActive(true);
            this.packageItem.Refresh(param.packageParam);
        }
        else
        {
            this.packageItem.gameObject.SetActive(false);
        }
    }
}
