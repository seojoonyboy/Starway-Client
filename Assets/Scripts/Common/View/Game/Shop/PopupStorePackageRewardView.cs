using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.Foundation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopupStorePackageRewardView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI iconNameText;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI amountText;

    public void OnRefresh(WWWFile.DownloadPath imageDownloadPath, string localeName, int amount)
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
    }
}