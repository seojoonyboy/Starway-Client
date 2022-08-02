using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AttendanceItem : MonoBehaviour
{
    [SerializeField] private GameObject openEffect;
    [SerializeField] private Image mainImage;
    [SerializeField] private Image rewardIcon;
    
    [SerializeField] private TextMeshProUGUI numberText;
    
    [SerializeField] private Button btn;
    
    private Action<int> onClick = null;

    private bool isOpened = false;
    private bool flag = false;

    private int Code;

    private Sprite frontCardImage;
    private Sprite backCardImage;
    
    private int slotIndex = 0;
    public class Params
    {
        public int slotIndex = 0;
        
        public bool isOpened = false;
        
        public Action<int> onClick;
        public Texture2D frontCardTexture;
        public Texture2D backCardTexture;
    }

    public void Refresh(Params p)
    {
        this.onClick = p.onClick;
        this.isOpened = p.isOpened;
        this.slotIndex = p.slotIndex;
        
        this.btn.onClick.AddListener(this.OnClick);

        this.frontCardImage = Sprite.Create(
            p.frontCardTexture,
            new Rect(0.0f, 0.0f, p.frontCardTexture.width, p.frontCardTexture.height),
            new Vector2(0.5f, 0.5f), 100.0f
        );
        
        this.backCardImage = Sprite.Create(
            p.backCardTexture,
            new Rect(0.0f, 0.0f, p.backCardTexture.width, p.backCardTexture.height),
            new Vector2(0.5f, 0.5f), 100.0f
        );
        
        this.SetDefaultState();
    }

    /// <summary>
    /// 뒤집음 처리
    /// </summary>
    public void SetOpenState(Texture2D rewardIconTexture, int amount)
    {
        this.mainImage.sprite = this.frontCardImage;
        
        this.rewardIcon.sprite = Sprite.Create(
            rewardIconTexture,
            new Rect(0.0f, 0.0f, rewardIconTexture.width, rewardIconTexture.height),
            new Vector2(0.5f, 0.5f), 100.0f
        );
        this.numberText.text = "+ " + amount;
    }

    /// <summary>
    /// 기본 상태
    /// </summary>
    public void SetDefaultState()
    {
        this.mainImage.sprite = this.backCardImage;
    }

    private void OnClick()
    {
        if(this.isOpened) return;
        if(this.flag) return;

        this.flag = true;
        StartCoroutine(_Effect());

        IEnumerator _Effect()
        {
            if(this != null)
                this.openEffect.SetActive(true);
            
            yield return new WaitForSeconds(1.5f);

            if (this != null)
            {
                this.openEffect.SetActive(false);
                this.onClick?.Invoke(this.slotIndex);
            }
            this.flag = false;
        }
    }
}
