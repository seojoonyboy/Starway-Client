using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class LoginView : View
    {
        public Button loginButton;

        [SerializeField] private Image logo;
        [SerializeField] private SpriteMulti logoSprites;

        [SerializeField] private TMP_Text loginText;

        [SerializeField] private TMP_Text copyright;
        [SerializeField] private TMP_Text version;

        [SerializeField] private TMP_Text server;
        [SerializeField] private TMP_Text commitHash;
        
        public void SetLoginText(string text)
        {
            this.loginText.text = text;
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

        public void HideGameObject()
        {
            this.logo.gameObject.SetActive(false);
            this.copyright.gameObject.SetActive(false);
            this.version.gameObject.SetActive(false);
#if ENABLE_SELECT_SERVER
            this.server.gameObject.SetActive(false);
            this.commitHash.gameObject.SetActive(false);
#endif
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
