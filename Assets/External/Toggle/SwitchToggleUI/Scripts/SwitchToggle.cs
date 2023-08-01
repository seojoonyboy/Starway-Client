using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class SwitchToggle : MonoBehaviour
{
    [SerializeField] RectTransform uiHandleRectTransform;
    [SerializeField] Color backgroundActiveColor;
    [SerializeField] Color handleActiveColor;

    Image backgroundImage, handleImage;

    Color backgroundDefaultColor, handleDefaultColor;

    Toggle toggle;

    Vector2 handlePosition;

    string asc;
    string desc;

    [SerializeField] private TMP_Text descText;
    [SerializeField] private TMP_Text ascText;

    [SerializeField] private TMP_Text selectedText;

    [SerializeField] private GameObject ascendButtonObj;
    [SerializeField] private GameObject descendButtonObj;

    void Awake()
    {
        toggle = GetComponent<Toggle>();

        if (uiHandleRectTransform != null)
        {

            handlePosition = uiHandleRectTransform.anchoredPosition;

            backgroundImage = uiHandleRectTransform.parent.GetComponent<Image>();
            handleImage = uiHandleRectTransform.GetComponent<Image>();

            backgroundDefaultColor = backgroundImage.color;
            handleDefaultColor = handleImage.color;
        }

        toggle.onValueChanged.AddListener(OnSwitch);

        if (toggle.isOn)
            OnSwitch(true);
    }

    public void SetText(string ascText, string descText)
    {
        this.asc = ascText;

        if (this.ascText != null)
        {
            this.ascText.text = ascText;
        }

        this.desc = descText;

        if (this.descText != null)
        {
            this.descText.text = descText;
        }
    }

    void RefreshText()
    {
        if (toggle.isOn)
        {
            if (this.selectedText != null)
                this.selectedText.text = asc;
            // this.ascText.gameObject.SetActive(false);
            //  this.descText.gameObject.SetActive(true);
        }
        else
        {
            if (this.selectedText != null)
                this.selectedText.text = desc;
            //this.ascText.gameObject.SetActive(true);
            // this.descText.gameObject.SetActive(false);
        }
    }

    public void RefreshToggle(bool isOn, bool isForced)
    {
        toggle.SetIsOnWithoutNotify(isOn);
        if (isForced)
        {
            ForcedSwitch(toggle.isOn);
        }
        else
        {
            OnSwitch(toggle.isOn);
        }
    }

    public bool ToggleIsOn
    {
        get
        {
            return toggle.isOn;
        }
    }
    void ForcedSwitch(bool on)
    {
        if (this.descText != null && this.ascText != null)
        {
            uiHandleRectTransform.anchoredPosition = on ? handlePosition * -1 : handlePosition; // no anim
            //uiHandleRectTransform.DOAnchorPos(on ? handlePosition * -1 : handlePosition, .4f).SetEase(Ease.InOutBack);

            backgroundImage.color = on ? backgroundActiveColor : backgroundDefaultColor; // no anim
            //backgroundImage.DOColor(on ? backgroundActiveColor : backgroundDefaultColor, .6f);

            handleImage.color = on ? handleActiveColor : handleDefaultColor; // no anim
            //handleImage.DOColor(on ? handleActiveColor : handleDefaultColor, .4f);

            this.RefreshText();
        }
        else
        {
            if(ascendButtonObj != null)
                this.ascendButtonObj.SetActive(on);

            if (descendButtonObj != null)
                this.descendButtonObj.SetActive(!on);
        }
    }

    void OnSwitch(bool on)
    {
        if (this.descText != null && this.ascText != null)
        {
            //uiHandleRectTransform.anchoredPosition = on ? handlePosition * -1 : handlePosition ; // no anim
            uiHandleRectTransform.DOAnchorPos(on ? handlePosition * -1 : handlePosition, .4f).SetEase(Ease.InOutBack);

            //backgroundImage.color = on ? backgroundActiveColor : backgroundDefaultColor ; // no anim
            backgroundImage.DOColor(on ? backgroundActiveColor : backgroundDefaultColor, .6f);

            //handleImage.color = on ? handleActiveColor : handleDefaultColor ; // no anim
            handleImage.DOColor(on ? handleActiveColor : handleDefaultColor, .4f);

            this.RefreshText();
        }
        else
        {
            if (ascendButtonObj != null)
                this.ascendButtonObj.SetActive(on);

            if (descendButtonObj != null)
                this.descendButtonObj.SetActive(!on);
        }
    }

    void OnDestroy()
    {
        toggle.onValueChanged.RemoveListener(OnSwitch);
    }
}
