using Snowballs.Client.View;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.View;
using EnhancedUI.EnhancedScroller;
using UnityEngine;
using UnityEngine.Video;
using Snowballs.Client.Type;
using UnityEngine.UI;
using Snowballs.Client.Foundation;
using TMPro;

namespace Snowballs.Client.View
{
    public class SelectCardView : View
    {
        [SerializeField] private Image oneImage;
        [SerializeField] private SpriteMulti oneImageSprites;

        [SerializeField] private GameObject oneGacha;
        [SerializeField] private Image goodsOne;
        [SerializeField] private SpriteMulti goodsOneSprites;
        [SerializeField] private TMP_Text valueOneTitle;
        [SerializeField] private TMP_Text valueOneTitle_shadow;             //SWEB
        [SerializeField] private TMP_Text valueOne;

        [SerializeField] private GameObject subscriptionGacha;
        [SerializeField] private TMP_Text subscriptionTitle;
        [SerializeField] private TMP_Text subscriptionText;

        [SerializeField] private GameObject adGacha;
        [SerializeField] private TMP_Text adTitle;
        [SerializeField] private TMP_Text adTitle_shadow;                   //SWEB
        [SerializeField] private TMP_Text adText;

        [SerializeField] private Image addOneImage;
        [SerializeField] private SpriteMulti addOneSprites;
        [SerializeField] private GameObject addOneObj;
        [SerializeField] private TMP_Text addOneValue;


        [SerializeField] private Image tenImage;
        [SerializeField] private SpriteMulti tenImageSprites;

        [SerializeField] private Image goodsTen;
        [SerializeField] private SpriteMulti goodsTenSprites;
        [SerializeField] private TMP_Text valueTenTitle;
        [SerializeField] private TMP_Text valueTenTitle_shadow;             //SWEB
        [SerializeField] private TMP_Text valueTenSubTitle;
        [SerializeField] private TMP_Text valueTen;

        [SerializeField] private Image addTenImage;
        [SerializeField] private SpriteMulti addTenSprites;
        [SerializeField] private GameObject addTenObj;
        [SerializeField] private TMP_Text addTenValue;

        [SerializeField] private TMP_Text detailText;

        [SerializeField] private SelectCardScrollView scrollerView;
        
        [SerializeField] private TMP_Text oneDesc_left;                 //1회뽑기 좌측 설명 문구
        [SerializeField] private TMP_Text oneDesc_right;                //1회뽑기 우측 설명 문구
        [SerializeField] private TMP_Text tenDesc_Left;                 //10회뽑기 좌측 설명 문구
        [SerializeField] private TMP_Text tenDesc_Right;                //10회뽑기 우측 설명 문구

        [SerializeField] private RectTransform oneDescGroupRect;
        [SerializeField] private RectTransform oneDescBGRect;
        
        [SerializeField] private RectTransform tenDescGroupRect;
        [SerializeField] private RectTransform tenDescBgRect;
        
        public SelectCardScrollView ScrollerView
        {
            get
            {
                return this.scrollerView;
            }
        }

        public class Param
        {
            public GachaType type;

            public PaymentItem oneAddItem;
            public string valueOne;
            public string addValueOne;

            public PaymentItem tenAddItem;
            public string valueTen;
            public string addValueTen;

            public bool isTicketOne;
            public bool isTicketTen;

            public string valueOneTitle;
            public string valueTenTitle;

            public string tenDesc;

            public string valueTenSubTitle;

            public string detailText;

            public string subscriptionText;
            public bool isSubscriptionGacha;
            public bool isADGacha;
        }

        const int Diamond = 0;
        const int NormalTicket = 1;
        const int EventTicket = 2;

        [SerializeField] VideoPlayer videoPlayer = null;

        [SerializeField] VideoPlayer videoPlayerBg = null;

        public VideoPlayer VideoPlayer
        {
            get
            {
                return this.videoPlayer;
            }
        }

        public VideoPlayer VideoPlayerBg
        {
            get
            {
                return this.videoPlayerBg;
            }
        }

        [SerializeField] private VideoClip whiteVideo;
        [SerializeField] private VideoClip yellowVideo;
        [SerializeField] private VideoClip prismVideo;

        public enum EVENT
        {
            Back, 
            Help,
            GachaBasic,
            GachaPremium,
            Probability,
            SubscriptionGacha,
            ADGacha,
        }

        public void RefreshGachaLocaleTexts(string oneGachaDesc_left, string oneGachaDesc_right, string tenGachaDesc_left, string tenGachaDesc_right)
        {
            this.oneDesc_left.text = oneGachaDesc_left;
            this.oneDesc_right.text = oneGachaDesc_right;
            this.tenDesc_Left.text = tenGachaDesc_left;
            this.tenDesc_Right.text = tenGachaDesc_right;

            oneDescBGRect.gameObject.SetActive(true);
            tenDescBgRect.gameObject.SetActive(true);

            CoroutineTaskManager.AddTask(UpdateBgSize());
            
            IEnumerator UpdateBgSize()
            {
                //1연차쪽 Desc 배경 세팅
                {
                    RectTransform oneDescLeftRect = this.oneDesc_left.GetComponent<RectTransform>();
                    RectTransform oneDescRightRect = this.oneDesc_right.GetComponent<RectTransform>();

                    if (string.IsNullOrEmpty(oneGachaDesc_right))
                    {
                        oneDescGroupRect.gameObject.SetActive(false);
                        oneDescBGRect.sizeDelta = new Vector2(0, this.oneDescBGRect.sizeDelta.y);
                    }
                    else
                    {
                        oneDescGroupRect.gameObject.SetActive(true);
                        
                        yield return new WaitForEndOfFrame();
                        
                        oneDescBGRect.sizeDelta = new Vector2(
                            oneDescLeftRect.rect.width + oneDescRightRect.rect.width + 100f, 
                            this.oneDescBGRect.sizeDelta.y
                        );
                    }
                }
                
                //10연차쪽 Desc 배경 세팅
                {
                    RectTransform tenDescLeftRect = this.tenDesc_Left.GetComponent<RectTransform>();
                    RectTransform tenDescRightRect = this.tenDesc_Right.GetComponent<RectTransform>();

                    if (string.IsNullOrEmpty(tenGachaDesc_right))
                    {
                        tenDescGroupRect.gameObject.SetActive(false);
                        tenDescBgRect.sizeDelta = new Vector2(0, this.tenDescBgRect.sizeDelta.y);
                    }
                    else
                    {
                        tenDescGroupRect.gameObject.SetActive(true);
                        
                        yield return new WaitForEndOfFrame();
                        
                        tenDescBgRect.sizeDelta = new Vector2(
                            tenDescLeftRect.rect.width + tenDescRightRect.rect.width + 100f, 
                            this.tenDescBgRect.sizeDelta.y
                        );
                    }
                }
            }
        }

        public override void Refresh() { }

        public void Refresh(Param param)
        {
            if (param.type == GachaType.Event)
            {
                this.oneImage.sprite = this.oneImageSprites.GetSprite(1);
                this.tenImage.sprite = this.tenImageSprites.GetSprite(1);

                this.goodsOne.sprite = (param.isTicketOne) ? this.goodsOneSprites.GetSprite(EventTicket) : this.goodsOneSprites.GetSprite(Diamond);
                this.goodsTen.sprite = (param.isTicketTen) ? this.goodsTenSprites.GetSprite(EventTicket) : this.goodsTenSprites.GetSprite(Diamond);

                this.adGacha.gameObject.SetActive(false);
                this.oneGacha.SetActive(true);
                this.subscriptionGacha.SetActive(false);

            }
            else if (param.type == GachaType.Basic)
            {
                this.oneImage.sprite = this.oneImageSprites.GetSprite(0);
                this.tenImage.sprite = this.tenImageSprites.GetSprite(0);

                this.goodsOne.sprite = (param.isTicketOne) ? this.goodsOneSprites.GetSprite(NormalTicket) : this.goodsOneSprites.GetSprite(Diamond);
                this.goodsTen.sprite = (param.isTicketTen) ? this.goodsTenSprites.GetSprite(NormalTicket) : this.goodsTenSprites.GetSprite(Diamond);

                if (param.isSubscriptionGacha)
                {
                    this.adGacha.gameObject.SetActive(false);
                    this.oneGacha.SetActive(false);
                    this.subscriptionGacha.SetActive(true);
                }
                else if(param.isADGacha)
                {
                    this.adGacha.gameObject.SetActive(true);
                    this.oneGacha.SetActive(false);
                    this.subscriptionGacha.SetActive(false);
                }
                else
                {
                    this.adGacha.gameObject.SetActive(false);
                    this.oneGacha.SetActive(true);
                    this.subscriptionGacha.SetActive(false);
                }
            }

            this.adTitle.text = this.subscriptionTitle.text = param.valueOneTitle;
            this.adText.text = this.subscriptionText.text = param.subscriptionText;

            this.valueOneTitle.text = param.valueOneTitle;
            this.valueTenTitle.text = param.valueTenTitle;
            
            this.valueTenSubTitle.text = param.valueTenSubTitle;
            this.detailText.text = param.detailText;

            this.addOneObj.gameObject.SetActive(!param.isTicketOne);
            this.addTenObj.gameObject.SetActive(!param.isTicketTen);

            this.valueOne.text = param.valueOne;
            this.valueTen.text = param.valueTen;

            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    this.adTitle_shadow.text = this.subscriptionTitle.text = param.valueOneTitle;
                    
                    this.valueOneTitle_shadow.text = param.valueOneTitle;
                    this.valueTenTitle_shadow.text = param.valueTenTitle;
                    break;
                
                default:
                    this.addOneValue.text = param.addValueOne;
                    this.addTenValue.text = param.addValueTen;
                    break;
            }
        }

        public void OnClickBack(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Back, go);
        }

        public void OnClickHelp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Help, go);
        }

        public void OnClickGachaBasic(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.GachaBasic, go);
        }

        public void OnClickGachaPremium(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.GachaPremium, go);
        }

        public void OnClickProbability(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Probability, go);
        }

        public void OnClickSubscriptionGacha(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.SubscriptionGacha, go);
        }

        public void OnClickADGacha(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ADGacha, go);
        }


        public void SetRect(Vector2 rect)
        {
            scrollerView.gameObject.GetComponent<RectTransform>().sizeDelta = rect;
        }

        public enum VideoType
        {
            White,
            Yellow,
            Prism,
        }

        public void SetVideoClip(VideoType type)
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    this.videoPlayer.clip = this.whiteVideo;
                    break;

                default:
                    switch (type)
                    {
                        case VideoType.White:
                            this.videoPlayer.clip = this.whiteVideo;
                            break;

                        case VideoType.Yellow:
                            this.videoPlayer.clip = this.yellowVideo;
                            break;

                        case VideoType.Prism:
                            this.videoPlayer.clip = this.prismVideo;
                            break;
                    }
                    break;
            }

        }
    }
}
