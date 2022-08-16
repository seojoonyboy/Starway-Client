using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PassDescriptionModal : MonoBehaviour
{
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private Transform itemParent;
    private Action onClosed;
    public class Params
    {
        public List<Item> rewardItems;
        public Action onClosed;
    }

    public class Item
    {
        public Texture2D iconTexture;
        public int amount;

        public Item(Texture2D iconTexture, int amount)
        {
            this.iconTexture = iconTexture;
            this.amount = amount;
        }
    }

    public void OnOpen(Params p)
    {
        this.onClosed = p.onClosed;

        foreach (Item item in p.rewardItems)
        {
            GameObject itemObj = Instantiate(this.itemPrefab, itemParent);
            var numberText = itemObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            numberText.text = item.amount.ToString();

            var image = itemObj.GetComponent<Image>();
            image.sprite = Sprite.Create(
                item.iconTexture, 
                new Rect(0.0f, 0.0f, item.iconTexture.width, item.iconTexture.height), 
                new Vector2(0.5f, 0.5f), 
                100f
            );
        }
        gameObject.SetActive(true);
    }

    public void OnClose()
    {
        foreach (Transform child in this.itemParent)
        {
            Destroy(child.gameObject);
        }
        this.onClosed?.Invoke();
        this.gameObject.SetActive(false);
    }
}
