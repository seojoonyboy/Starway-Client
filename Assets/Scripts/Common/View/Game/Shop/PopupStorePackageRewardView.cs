using System;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.Foundation;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopupStorePackageRewardView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI iconNameText;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI amountText;
    private ItemProduction reward;
    private AttendanceRewardDescriptionModal descriptionModal;
    int value = 0;    

    public void OnRefresh(WWWFile.DownloadPath imageDownloadPath, string localeName, int amount, ItemProduction item, AttendanceRewardDescriptionModal modal)
    {
        TextureController.GetTexture(imageDownloadPath, false, (isSucess, texture) =>
        {
            iconImage.sprite = Sprite.Create(
                texture, 
                new Rect(0.0f, 0.0f, texture.width, texture.height), 
                new Vector2(0.5f, 0.5f), 
                100f
            );
        });

        this.iconNameText.text = localeName;
        this.amountText.text = amount.ConvertCommaString();
        this.reward = item;
        this.value = amount;
        descriptionModal = modal;
    }

    public void OnClick()
    {
        Debug.Log("reward : " + reward.ConnectCode);
        bool isBoxItem = reward.ItemType == 3 || reward.ItemType == 4;
        if (!isBoxItem) return;
        AttendanceRewardDescriptionModal.Params modalParam = new AttendanceRewardDescriptionModal.Params();
        modalParam.rewardItems = new List<AttendanceRewardDescriptionModal.Item>();

        CoroutineTaskManager.AddTask(_DownloadTextures(() =>
        {
            this.descriptionModal.OnOpen(modalParam);
        }, reward.ItemType));

        IEnumerator _DownloadTextures(Action cb, int itemType)
        {
            //랜덤 박스
            if (itemType == 4)
            {
                List<ItemRandomBox> randomBoxItems = reward.GetRandomBoxBundle();

                foreach (ItemRandomBox randomBox in randomBoxItems)
                {
                    bool isFinished = false;

                    var iconImage = randomBox.GetItemProductionByItemProduction().GetItemResourceByIconImage();
                    var downloadPath = TextureController.GetTexturePath(iconImage);
                    TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
                    {
                        modalParam.rewardItems.Add(
                            new AttendanceRewardDescriptionModal.Item(texture, value)
                        );

                        isFinished = true;
                    });

                    yield return new WaitUntil(() => isFinished);

                    modalParam.isRandomBox = true;
                }

                cb?.Invoke();
            }
            //일반 박스
            else
            {
                var boxItems = reward.GetBoxBundle();
                foreach (ItemBox boxItem in boxItems)
                {
                    bool isFinished = false;

                    ItemResource iconImage = SBDataSheet.Instance.ItemProduction[boxItem.ItemProduction].GetItemResourceByIconImage();
                    var downloadPath = TextureController.GetTexturePath(iconImage);
                    TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
                    {
                        modalParam.rewardItems.Add(
                            new AttendanceRewardDescriptionModal.Item(texture, boxItem.ItemQuantity)
                        );

                        isFinished = true;
                    });

                    yield return new WaitUntil(() => isFinished);
                }

                cb?.Invoke();
            }
        }
    }
}