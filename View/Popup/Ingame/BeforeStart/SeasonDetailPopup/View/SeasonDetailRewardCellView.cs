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

        [SerializeField] private Image background;
        [SerializeField] private GameObject meObj;

        [SerializeField] private Color normalBackgroundColor;
        [SerializeField] private Color meBackgroundColor;

        [SerializeField] private Color normalRankColor;
        [SerializeField] private Color meRankColor;
        private int dataIndex;
        
        public void SetData(SeasonDetailRewardScroller.RowData rowData, SeasonDetailRewardScroller scroller, int dataIndex)
        {
            this.Reset();

            this.dataIndex = dataIndex;
            var rankResult = scroller.GetRankRangeResult(this.dataIndex);
            this.SetRankUI(rankResult);
            this.SetRewards(rowData);
        }

        private void SetRankUI(SeasonDetailRewardScroller.RankCalcResult result)
        {
            if(result == null) return;

            if (result.isRange)
            {
                this.textTypeObj.SetActive(true);
                this.textTypeText.text = result.from + "-" + result.to;
            }
            else
            {
                if (result.rank.HasValue)
                {
                    this.iconTypeObj.SetActive(true);
                    
                    if(result.rank.Value == 1) this.rank1TypeObj.SetActive(true);
                    else if(result.rank.Value == 2) this.rank2TypeObj.SetActive(true);
                    else if(result.rank.Value == 3) this.rank3TypeObj.SetActive(true);
                }
                else
                {
                    if (result.upper.HasValue)
                    {
                        this.textTypeObj.SetActive(true);
                        this.textTypeText.text = string.Format(LocaleController.GetSystemLocale(410), result.upper.Value);//  "상위 " + result.upper.Value + "%";
                    }
                }
            }

            if(result.isMyRankReward)
            {
                this.meObj.SetActive(true);
                this.background.color = this.meBackgroundColor;
                this.textTypeText.color = this.meRankColor;
            }
            else
            {
                this.meObj.SetActive(false);
                this.background.color = this.normalBackgroundColor;
                this.textTypeText.color = this.normalRankColor;
            }
        }

        private void SetRewards(SeasonDetailRewardScroller.RowData data)
        {
            int index = 0;
            foreach (var reward in data.rewards)
            {
                var itemProduction = reward.type;
                ItemResource itemResource = itemProduction.GetItemResourceByIconImage();
                //   string itemImagePath = AssetPathController.PATH_FOLDER_ASSETS + LocaleController.GetItemResourceLocale(itemResource);
                WWWFile.DownloadPath downloadPath = TextureController.GetTexturePath(itemResource);//new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, itemImagePath);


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
