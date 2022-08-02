using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class LoginView : View
    {
        public Button loginButtontn;

        [SerializeField] private Image logo;
        [SerializeField] private SpriteMulti logoSprites;

        [SerializeField] private TMP_Text loginText;

        [SerializeField] private TMP_Text copyright;

        public void SetLoginText(string text)
        {
            this.loginText.text = text;
        }

        public void SetCopyright(string text)
        {
            this.copyright.text = text;
        }

        public void HideGameObject()
        {
            this.logo.gameObject.SetActive(false);
            this.copyright.gameObject.SetActive(false);
        }

        public void ActiveBILogo(Language language)
        {
            if (language == Language.ko)
            {
                this.logo.sprite = this.logoSprites.GetSprite(0);
            }
            else
            {
                this.logo.sprite = this.logoSprites.GetSprite(1);

            }
        }
    }
}
