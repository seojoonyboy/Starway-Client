using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.Foundation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopupStorePackageRewardView : MonoBehaviour
{
    [SerializeField] private RawImage iconImage;
    [SerializeField] private TextMeshProUGUI amountText;

    public void OnRefresh(WWWFile.DownloadPath imageDownloadPath, int amount)
    {
        this.iconImage.SetTexture(imageDownloadPath);
        this.amountText.text = amount.ConvertCommaString();
    }
}