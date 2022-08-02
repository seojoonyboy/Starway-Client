using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AccumulateRewardItemView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI numberText;
    
    [SerializeField] private Image openImage;
    [SerializeField] private Image defaultImage;

    [SerializeField] private GameObject openObj;
    [SerializeField] private GameObject defaultObj;
    public class Params
    {
        public int number;
        public bool isReceived;
        
        public Texture2D openImageTexture;
        public Texture2D defaultImageTexture;
    }

    public void Refresh(Params p)
    {
        Texture2D openImageTexture = p.openImageTexture;
        Texture2D defaultImageTexture = p.defaultImageTexture;
        
        this.openImage.sprite = Sprite.Create(
            openImageTexture, 
            new Rect(0.0f, 0.0f, openImageTexture.width, openImageTexture.height),
            new Vector2(0.5f, 0.5f), 100.0f
        );
        this.defaultImage.sprite = Sprite.Create(
            defaultImageTexture, 
            new Rect(0.0f, 0.0f, defaultImageTexture.width, defaultImageTexture.height),
            new Vector2(0.5f, 0.5f), 100.0f
        );

        if (p.isReceived)
        {
            this.SetStateOpen();
        }
        else
        {
            this.SetStateClose();
            this.numberText.text = p.number.ToString();
        }
    }

    private void SetStateOpen()
    {
        this.defaultObj.SetActive(false);
        this.openObj.SetActive(true);
    }

    private void SetStateClose()
    {
        this.defaultObj.SetActive(true);
        this.openObj.SetActive(false);
    }
}
