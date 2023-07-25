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

    [SerializeField] private TMP_Text selectedText;

    [SerializeField] private GameObject ascendButtonObj;
    [SerializeField] private GameObject descendButtonObj;

    void Awake()
    {
        toggle = GetComponent<Toggle>();

        if (uiHandleRectTransform == null)
            return;

        handlePosition = uiHandleRectTransform.anchoredPosition;

        backgroundImage = uiHandleRectTransform.parent.GetComponent<Image>();
        handleImage = uiHandleRectTransform.GetComponent<Image>();

        backgroundDefaultColor = backgroundImage.color;
        handleDefaultColor = handleImage.color;

        toggle.onValueChanged.AddListener(OnSwitch);

        if (toggle.isOn)
            OnSwitch(true);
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
        this.ascendButtonObj.SetActive(on);
        this.descendButtonObj.SetActive(!on);
    }

    void OnSwitch(bool on)
    {
        this.ascendButtonObj.SetActive(on);
        this.descendButtonObj.SetActive(!on);
    }

    void OnDestroy()
    {
        toggle.onValueChanged.RemoveListener(OnSwitch);
    }
}
