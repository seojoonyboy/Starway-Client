using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using System.Collections;
using Snowballs.Client.Controller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class TitleView : View
    {
        [SerializeField] private TMP_Text loadingText;
        
        public GaugeBar downloadGaugeBar;
        
        [SerializeField] private FadeController fadeController;
        [SerializeField] private GameObject[] logos;

        [SerializeField] private GameObject bi_logo;
        
        [SerializeField] private Image logo;
        [SerializeField] private SpriteMulti logoSprites;
        [SerializeField] private TMP_Text copyright;

        [SerializeField] private TMP_Text version;

        [SerializeField] private TMP_Text server;
        [SerializeField] private TMP_Text commitHash;
        
        public void UpdateLoadingText(string newMsg)
        {
            this.loadingText.text = newMsg;
        }

        public void SetCopyright(string text)
        {
            this.copyright.text = text;
        }

        public void SetVersion(string text)
        {
            this.version.text = text;
        }

        public void SetServer(string text)
        {
            this.server.text = text;
            this.SetCommitHashText();
        }

        private void SetCommitHashText()
        {
            commitHash.gameObject.SetActive(true);
            
            TextAsset buildInfo = Resources.Load("BuildInfo") as TextAsset;
            if (buildInfo != null) this.commitHash.text = buildInfo.text;
        }

        public IEnumerator ShowLogo()
        {
            bool isFinished = false;
            
            logos[0].SetActive(true);
            logos[1].SetActive(false);
            
            CommonProcessController.PlayTitleVoiceSound(AudioController.LogoVoiceType.ENTERTAINMENT, 1.0f);

            fadeController.FadeOut(1.0f, () =>
            {
                fadeController.FadeIn(1.0f, () =>
                {
                    CommonProcessController.PlayTitleVoiceSound(AudioController.LogoVoiceType.SNOWBALLS, 1.0f);
                    
                    logos[0].SetActive(false);
                    logos[1].SetActive(true);
                    
                    fadeController.FadeOut(1.0f, () =>
                    {
                        fadeController.FadeIn(1.0f, () =>
                        {
                            isFinished = true;
                        
                            logos[0].SetActive(false);
                            logos[1].SetActive(false);
                        });
                    });
                });
            });
            yield return new WaitUntil(() => isFinished);
        }

        public void ActiveBILogo(Language language)
        {
            if(language == Language.ko)
            {
                this.logo.sprite = this.logoSprites.GetSprite(0);
            }
            else
            {
                this.logo.sprite = this.logoSprites.GetSprite(0);
            }
            this.bi_logo.SetActive(true);
            this.copyright.gameObject.SetActive(true);
            this.version.gameObject.SetActive(true);
#if ENABLE_SELECT_SERVER
            this.server.gameObject.SetActive(true);
            this.commitHash.gameObject.SetActive(true);
#endif
        }
    }
}

