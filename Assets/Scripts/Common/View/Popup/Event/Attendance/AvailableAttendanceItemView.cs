using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AvailableAttendanceItemView : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI amountText;

    public class Param
    {
        public WWWFile.DownloadPath imagePath;
        public int amount;
    }

    public void Refresh(Param p)
    {
        TextureController.GetTexture(p.imagePath, false, ((isSuccess, texture) =>
        {
            this.icon.sprite = Sprite.Create(
                texture, 
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 100f
            );

            this.amountText.text = "x " + p.amount;
        }));
    }
}
