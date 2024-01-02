using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Snowballs.Client.Model;
using Snowballs.Client.Type;
using Snowballs.Client.View;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class AttendanceItem : MonoBehaviour
{
    [SerializeField] private GameObject openEffect;
    [SerializeField] private Image mainImage;
    
    [SerializeField] private TextMeshProUGUI numberText;
    [SerializeField] private Button btn;

    [SerializeField] private GameObject rewardItemObj;
    
    [SerializeField] private Transform singleRewardParent;
    [SerializeField] private Transform multipleRewardsParent;
    
    private Action<int> onClick = null;
    
    private Texture2D frontCardImageTexture;
    private Texture2D backCardImageTexture;

    public int dailyID;
    public int itemIndex = 0;

    private bool isOpened = false;
    public bool canOpen = true;
    
    public void Init(Param p)
    {
        this.dailyID = p.dailyID;
        this.itemIndex = p.itemIndex;
        
        this.isOpened = p.isOpened;
        
        this.frontCardImageTexture = p.frontCardImageTexture;
        this.backCardImageTexture = p.backCardImageTexture;

        var mainImageRect = this.mainImage.GetComponent<RectTransform>();
        mainImageRect.sizeDelta = p.isEventPopup ? new Vector2(421.0f, 421.0f) : new Vector2(480.0f, 480.0f);

        rewardItemObj.GetComponent<Canvas>().overrideSorting = true;
        rewardItemObj.GetComponent<Canvas>().sortingLayerID = SortingLayer.NameToID("IngameModal");
        rewardItemObj.GetComponent<Canvas>().sortingOrder = 202;


        if (this.isOpened)
        {
            //mainImage.sprite = Sprite.Create(
            //    this.frontCardImageTexture, 
            //    new Rect(0.0f, 0.0f, this.frontCardImageTexture.width, this.frontCardImageTexture.height), 
            //    new Vector2(0.5f, 0.5f), 100f
            //);
            mainImage.enabled = false;
            if (p.todayReceivedItems != null)
            {
                this.UpdateRewardedIcons(p.todayReceivedItems);
            }
        }
        else
        {
            mainImage.sprite = Sprite.Create(
                this.backCardImageTexture, 
                new Rect(0.0f, 0.0f, this.backCardImageTexture.width, this.backCardImageTexture.height), 
                new Vector2(0.5f, 0.5f), 100f
            );
        }
    }

    public void UpdateRewardedIconWithAcquiredItems(AcquiredItemDto acquiredItemDto)
    {
        var acquiredItems = acquiredItemDto.acquiredItems;
        List<CodeValueDto> codeValueDtoList = new List<CodeValueDto>();

        for (int i = 0; i < acquiredItems.Length; i++)
        {
            bool isBoxItem = SBDataSheet.Instance.ItemProduction[acquiredItems[i].code].ItemType == 3 || 
                         SBDataSheet.Instance.ItemProduction[acquiredItems[i].code].ItemType == 4;

            if (!isBoxItem)
            {
                codeValueDtoList.Add(
                    new CodeValueDto(acquiredItems[i].code, (int)acquiredItems[i].count)
                );
            }
        }
        
        //1. 스토리지의 플레이어 출석 정보를 갱신해준다.
        this.UpdateRewardedIcons(codeValueDtoList.ToArray());
        GameStorage.PlayerStorage.UpdateDailyEventInfo(this.dailyID, codeValueDtoList.ToArray());
    }

    //이미 받은 상태라면, 이전에 획득한 보상을 보여주는 용도
    public void UpdateRewardedIcons(CodeValueDto[] itemCodes)
    {
        if(itemCodes == null) return;
        
        List<CodeValueDto> codeValueDtoList = new List<CodeValueDto>();
        for (int i = 0; i < itemCodes.Length; i++)
        {
            //이미 받은 상태이면 itemProduction 코드를 전달받는다.
            ItemProduction itemProduction = SBDataSheet.Instance.ItemProduction[itemCodes[i].code];
            bool isBoxItem = itemProduction.ItemType == 3 || itemProduction.ItemType == 4;
            
            if (!isBoxItem)
            {
                codeValueDtoList.Add(
                    new CodeValueDto(itemProduction.Code, (int)itemCodes[i].value)
                );
            }
        }

        bool isSingleReward = codeValueDtoList.Count == 1;
        if (isSingleReward)
        {
            this.mainImage.gameObject.SetActive(true);
            
            GameObject itemRewardObj = Instantiate(this.rewardItemObj, this.singleRewardParent);
            itemRewardObj.SetActive(true);
            this.UpdateRewardIcon(codeValueDtoList[0], itemRewardObj);
        }
        else
        {
            this.mainImage.gameObject.SetActive(false);
            
            for (int i = 0; i < codeValueDtoList.Count; i++)
            {
                CodeValueDto codeValueDto = codeValueDtoList[i];
                GameObject itemRewardObj = Instantiate(this.rewardItemObj, this.multipleRewardsParent);
                itemRewardObj.SetActive(true);
                this.UpdateRewardIcon(codeValueDto, itemRewardObj);
            }
        }
    }

    private void UpdateRewardIcon(CodeValueDto codeValueDto, GameObject itemObj)
    {
        ItemProduction targetItemProduction = SBDataSheet.Instance.ItemProduction[codeValueDto.code];
        int amount = codeValueDto.value;
        
        itemObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "x" + amount;
        Image iconImage = itemObj.GetComponent<Image>();
        
        string iconAddress = String.Empty;
        
        iconAddress = LocaleController.GetItemAddress(targetItemProduction.IconImage);
        
        if (targetItemProduction != null)
        {
            //단일 아이템
            if ((targetItemProduction.ItemType == (int)ItemDataItemType.UsableItem) ||
                (targetItemProduction.ItemType == (int)ItemDataItemType.ActiveItem))
            {
                iconAddress = LocaleController.GetItemAddress(targetItemProduction.IconImage);
            }
            //박스 아이템
            else if (targetItemProduction.ItemType == (int)ItemDataItemType.ItemBox)
            {
                iconAddress = LocaleController.GetItemAddress(targetItemProduction.IconImage);
            }
            //랜덤 박스 아이템
            else if (targetItemProduction.ItemType == (int)ItemDataItemType.ItemRandomBox)
            {
                //실제 획득한 아이템의 이미지를 보여준다.
                //서버 정보로는, 랜덤 박스라는 정보만 알려주기 때문에 구체적인 획득 결과는 클라에서 따로 저장하는 방식
                //근데 그러면, 유저가 다른 기기로 접속하면, 결과를 알 방법이 없음...
                iconAddress = LocaleController.GetItemAddress(targetItemProduction.IconImage);
            }
            else
            {
                iconAddress = LocaleController.GetItemAddress(targetItemProduction.IconImage);
            }
        }
        
        string iconPath = AssetPathController.PATH_FOLDER_ASSETS + iconAddress;
        
        WWWFile.DownloadPath downloadPath =
            new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, iconPath);
        
        TextureController.GetTexture(downloadPath, false, (isSuccess, rewardIconTexture) =>
        {
            iconImage.sprite = Sprite.Create(
                rewardIconTexture, 
                new Rect(0.0f, 0.0f, rewardIconTexture.width, rewardIconTexture.height), 
                new Vector2(0.5f, 0.5f), 
                100f
            );
        });
    }

    public class Param
    {
        public int dailyID;
        public bool isEventPopup;

        public int itemIndex;
        public CodeValueDto[] todayReceivedItems;
        
        public bool isOpened = false;
        
        public Texture2D frontCardImageTexture;
        public Texture2D backCardImageTexture;
    }

    public bool CanClick()
    {
        if (this.isOpened) return false;
        if (!this.canOpen) return false;
        
        return true;
    }

    public void OnClick(
        AttendanceCheckPopup popup, 
        DailyDto dailyDto, 
        List<DailyCumReward> dailyCumRewards, 
        EventStorage.DailyEventData eventData,
        Action<int, AcquiredItemDto> cb)
    {
        this.isOpened = true;
        this.canOpen = false;
        
        popup.BlockCloseButton();
        
        CoroutineTaskManager.AddTask(Tasks(cb));

        IEnumerator Tasks(Action<int, AcquiredItemDto> cb)
        {
            bool protocolFinished = false;

            AcquiredItemDto acquiredItemDto = null;
            AcquiredItemDto responseDtoData = null;
            popup.RequestReward(this.itemIndex, this, responseDto =>
            {
                protocolFinished = true;
                acquiredItemDto = responseDto.data;
                responseDtoData = responseDto.data;
            });

            yield return new WaitUntil(() => protocolFinished && acquiredItemDto != null);

            LoadingIndicator.Hide();

            this.openEffect.SetActive(true);
      
            yield return new WaitForSeconds(1.0f);
            
            mainImage.sprite = Sprite.Create(
                this.frontCardImageTexture, 
                new Rect(0.0f, 0.0f, this.frontCardImageTexture.width, this.frontCardImageTexture.height), 
                new Vector2(0.5f, 0.5f), 100f
            );
            
            yield return new WaitForSeconds(0.8f);

            var targetDailyCumReward = dailyCumRewards.Find(x => x.DailyCumCount == (dailyDto.count + 1));

            AcquiredItemDto copiedAcquiredItemDto = 
                new AcquiredItemDto(acquiredItemDto.acquiredItems, null);
            List<VariationItemDto> copiedAcquiredItems = new List<VariationItemDto>();
            copiedAcquiredItems.AddRange(copiedAcquiredItemDto.acquiredItems.ToList());

            if (targetDailyCumReward != null)
            {
                var targetItem = copiedAcquiredItems.ToList()
                    .Find(x => x.code == targetDailyCumReward.Item);

                if (targetItem != null)
                {
                    var targetAccumulateItem =
                        copiedAcquiredItems.Find(x => x.code == targetItem.code);

                    if (targetAccumulateItem != null)
                    {
                        copiedAcquiredItems.Remove(targetItem);
                        copiedAcquiredItems.RemoveAll(
                            x => (x.parent != 0) && (x.parent == targetItem.code)
                        );
                        
                        copiedAcquiredItemDto.acquiredItems = copiedAcquiredItems.ToArray();
                    }
                }
            }
            
            if (responseDtoData != null)
            {
                this.UpdateRewardedIconWithAcquiredItems(copiedAcquiredItemDto);
            }

            Color tempColor = mainImage.color;
           
            popup.UnBlockCloseButton();           
            cb?.Invoke(this.itemIndex, acquiredItemDto);
            yield return new WaitForSeconds(0.8f);

            while (mainImage.color.a > 0)
            {
                tempColor.a -= Time.deltaTime / 0.5f;
                mainImage.color = tempColor;

                if (tempColor.a <= 0f) tempColor.a = 0f;
                yield return null;
            }
        }
    }
}
