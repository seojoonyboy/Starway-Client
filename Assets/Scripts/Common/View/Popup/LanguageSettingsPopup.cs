using System;
using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;

using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Util;

using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.presenter;
using System;
using com.snowballs.SWHJ.Foundation;

public class LanguageSettingsPopup : Popup
{
    // [SerializeField] private Button closeBtn;

    [SerializeField] private GameObject poolButton;
    [SerializeField] private Transform buttonParent;

    [SerializeField] private Color deactiveColor;
    public new class Params : Popup.Params { }


    public void OnLanguageBtn(string lang)
    {
        LoadingIndicator.Show();

        SettingDto settingDto = new SettingDto(lang, GetPrevPushSetting());
        RequestDto<SettingDto> requestDto = new RequestDto<SettingDto>(
            0,
            settingDto,
            Guid.NewGuid().ToString(),
            SBTime.Instance.ISOServerTime
        );

        GamePlayer.ChangeSetting(requestDto, dto =>
        {
            LoadingIndicator.Hide();

            bool isSuccess = (ResponseCode)dto.code == ResponseCode.OK;
            if (isSuccess)
            {
                GameStorage.PlayerStorage.SetPlayerLocale(lang);

                switch(lang)
                {
                    case "ko":
                        GameStorage.UserAccountLanguage = Language.ko;
                        break;
                    case "en":
                        GameStorage.UserAccountLanguage = Language.en;
                        break;
                    case "jp":
                        GameStorage.UserAccountLanguage = Language.jp;
                        break;
                    case "th":
                        GameStorage.UserAccountLanguage = Language.th;
                        break;
                }

                //GameStorage.UserAccountLanguage = (lang == "ko") ? Language.ko : Language.en;

                //toast message
                Toast.Active(string.Format(LocaleController.GetSystemLocale(13), lang), 0.8f);

                PopupRoot.Instance.CloseForcedAllPopup();

                GameScene.Instance.SetMenuViewText();

                SceneController.OpenScene(SceneController.Scene.SelectLobby);


            }
            else
            {
                ConfirmPopup.Params cfP = new ConfirmPopup.Params();
                cfP.headerText = "언어 설정 변경 실패";
                cfP.context = string.Format("에러 코드 : {0}", dto.code);
                Popup.Load("System/ConfirmPopup", cfP, (popup2, result2) =>
                {

                });
            }
        });
    }

    public bool GetPrevPushSetting()
    {
        return GameStorage.IsPushNotification;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Language[] languages = new[] { Language.ko, Language.en, Language.jp, Language.th };
        foreach (Language language in languages)
        {
            GameObject btnObj = Instantiate(poolButton, buttonParent);
            btnObj.SetActive(true);
            btnObj.transform.Find("Image").gameObject.SetActive(false);
            btnObj.name = language.ToString();
            btnObj
                .transform
                .Find("Text")
                .GetComponent<TMP_Text>().text = LocaleController.GetLanguageString(language);
            
            Button btnComp = btnObj.GetComponent<Button>();
            DOTweenAnimation tweenAnimation = btnObj.GetComponent<DOTweenAnimation>();
            tweenAnimation.onComplete.AddListener(() =>
            {
                OnLanguageBtn(language.ToString());
            });

            if (language == GameStorage.PlayerStorage.PlayerLocale)
            {
                switch (CommonProcessController.GetNameString())
                {
                    case CommonProcessController.KWONEUNBIINFO:
                        btnComp.interactable = false;
                        btnComp
                            .transform
                            .Find("Text")
                            .GetComponent<TMP_Text>().color = Color.black;
                        btnComp.transform.Find("Image").gameObject.SetActive(true);
                        btnComp.GetComponent<Image>().sprite = btnObj.GetComponent<SpriteMulti>().GetSprite(0);
                        break;
                    
                    default:
                        btnComp.interactable = false;
                        btnComp
                            .transform
                            .Find("Text")
                            .GetComponent<TMP_Text>().color = Color.white;
                        btnComp.transform.Find("Image").gameObject.SetActive(true);
                        break;
                }
            }
            else
            {
                switch (CommonProcessController.GetNameString())
                {
                    case CommonProcessController.KWONEUNBIINFO:
                        btnComp.GetComponent<Image>().sprite = btnObj.GetComponent<SpriteMulti>().GetSprite(1);
                        break;
                }
            }
        }
    }
}
