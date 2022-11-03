using UnityEngine;
using UnityEngine.UI;
using TMPro;

using com.snowballs.SWHJ.client.view;

public class SeasonDetailRankingView : View
{
    [SerializeField] private Image rewardBannerImage;
    [SerializeField] private SeasonDetailRankingScroller rankingScroller;

    [SerializeField] private Button panelToggleButton;
    
    [SerializeField] private TextMeshProUGUI activatedHeaderText;
    [SerializeField] private TextMeshProUGUI deActivatedHeaderText;

    [SerializeField] private Transform toggleOnUI, toggleOffUI;
    public class Param
    {
        public int scoreModeInfoCode;
        public Texture2D rewardBannerTexture;
    }
    
    public void InitLocales()
    {
        this.deActivatedHeaderText.text = this.activatedHeaderText.text = LocaleController.GetSystemLocale(451);
    }
    
    public void ToggleUI(bool isOn)
    {
        this.gameObject.SetActive(isOn);
        
        if (isOn)
        {
            toggleOnUI.gameObject.SetActive(true);
            toggleOffUI.gameObject.SetActive(false);
        }
        else
        {
            toggleOnUI.gameObject.SetActive(false);
            toggleOffUI.gameObject.SetActive(true);
        }
    }
    
    public void InitScroller(Param p)
    {
        this.rewardBannerImage.sprite = Sprite.Create(
            p.rewardBannerTexture,
            new Rect(0.0f, 0.0f, p.rewardBannerTexture.width, p.rewardBannerTexture.height), 
            new Vector2(0.5f, 0.5f), 
            100.0f
        );
    }
}
