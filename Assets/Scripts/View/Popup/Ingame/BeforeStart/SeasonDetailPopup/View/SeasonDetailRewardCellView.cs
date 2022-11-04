using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets.Data;
using TMPro;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class SeasonDetailRewardCellView : EnhancedScrollerCellView
    {
        [SerializeField] private GameObject indicator;
        
        [SerializeField] private GameObject iconTypeObj, textTypeObj;
        
        [SerializeField] private GameObject rank1TypeObj;
        [SerializeField] private GameObject rank2TypeObj;
        [SerializeField] private GameObject rank3TypeObj;

        [SerializeField] private TextMeshProUGUI textTypeText;

        [SerializeField] private Transform rewardIconParent;
        
        public class Param
        {
            public int scoreModeInfoCode;
        }
        
        public void SetData(SeasonDetailRewardScroller.RowData rowData)
        {
            this.Reset();
            
            bool isRangeRank = rowData.rewardData.MinRank == 0;
            if(isRangeRank) this.SetRangeRankUI(rowData);
            else this.SetNoneRangeRankUI(rowData);
        }

        private void SetNoneRangeRankUI(SeasonDetailRewardScroller.RowData data)
        {
            this.iconTypeObj.SetActive(true);
            
            if(data.rewardData.MinRank == 1) this.rank1TypeObj.SetActive(true);
            else if(data.rewardData.MinRank == 2) this.rank2TypeObj.SetActive(true);
            else if(data.rewardData.MinRank == 3) this.rank3TypeObj.SetActive(true);
            
            this.SetRewards(data);
        }
        
        private void SetRangeRankUI(SeasonDetailRewardScroller.RowData data)
        {
            this.SetRewards(data);
        }

        private void SetRewards(SeasonDetailRewardScroller.RowData data)
        {
            int index = 0;
            foreach (var reward in data.rewards)
            {
                var itemProduction = reward.type;
                ItemResource itemResource = itemProduction.GetItemResourceByIconImage();
                string itemImagePath = AssetPathController.PATH_FOLDER_ASSETS + LocaleController.GetItemResourceLocale(itemResource);
                WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, itemImagePath);
                
                var index1 = index;
                
                Transform targetSlot = this.rewardIconParent.GetChild(index1);
                targetSlot.gameObject.SetActive(true);
                targetSlot.Find("Amount").GetComponent<TextMeshProUGUI>().text = "x" + reward.amount;
                
                TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
                {
                    Image image = targetSlot.Find("Icon").GetComponent<Image>();
                    image.sprite = Sprite.Create(
                        texture,
                        new Rect(0.0f, 0.0f, texture.width, texture.height), 
                        new Vector2(0.5f, 0.5f), 
                        100.0f
                    );
                });

                index++;
            }
        }

        private void Reset()
        {
            this.iconTypeObj.SetActive(false);
            this.textTypeObj.SetActive(false);
            
            this.rank1TypeObj.SetActive(false);
            this.rank2TypeObj.SetActive(false);
            this.rank3TypeObj.SetActive(false);
            
            foreach (Transform iconTf in this.rewardIconParent)
            {
                iconTf.gameObject.SetActive(false);
            }
        }
    }
}
