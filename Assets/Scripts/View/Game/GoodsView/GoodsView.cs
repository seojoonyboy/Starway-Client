using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;
using TMPro;

using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.type;
using DG.Tweening;
using System.Collections;
using com.snowballs.SWHJ.presenter;
using Unity.VisualScripting;
//using Newtonsoft.Json.Linq;
//using static System.Net.Mime.MediaTypeNames;

namespace com.snowballs.SWHJ.client.view
{
    public class GoodsView : View
    {
        public enum EVENT
        {
            Heart,
            Gold,
            Diamond,
        }

        [SerializeField] private HorizontalLayoutGroup horizontalLayoutGroup;

        [SerializeField] private TextMeshProUGUI remainTime;
        public TextMeshProUGUI RemainTimeText => this.remainTime;

        [SerializeField] private GameObject heart;
        public GameObject _heart => this.heart;
        [SerializeField] private TextMeshProUGUI heartCount;
        [SerializeField] private GoodsItemView heartItemView;

        public static GoodsView Instance = null;

        public TextMeshProUGUI RemainHeartCountText => this.heartCount;

        [SerializeField] private GameObject gold;
        public GameObject _gold => this.gold;
        [SerializeField] private TMP_Text goldCount;
        [SerializeField] private GoodsItemView goldItemView;

        [SerializeField] private GameObject diamond;
        [SerializeField] private TMP_Text diamondCount;
        [SerializeField] private GoodsItemView diamondItemView;
        public GameObject _dia => this.diamond;

        [SerializeField] private GameObject decoTicket;
        [SerializeField] private TMP_Text decoTicketCount;
        [SerializeField] private GoodsItemView decoTicketItemView;

        [SerializeField] private GameObject normalTicket;
        [SerializeField] private TMP_Text normalTicketCount;
        [SerializeField] private GoodsItemView normalTicketItemView;

        [SerializeField] private GameObject eventTicket;
        [SerializeField] private TMP_Text eventTicketCount;
        [SerializeField] private GoodsItemView eventTicketItemView;

        [SerializeField] private GameObject mileage;
        [SerializeField] private TMP_Text mileageCount;
        [SerializeField] private GoodsItemView mileageItemView;

        [SerializeField] private GameObject mailBox;
        [SerializeField] private GoodsItemView mailBoxItemView;

        [SerializeField] private Image heartIconImage;

        [SerializeField] private CanvasGroup getGoldCanvas;
        [SerializeField] private Animation getGoldAnim;
        [SerializeField] private TMP_Text getGoldCount;
        [SerializeField] private GameObject goodsBg;

        public Vector3 plus;
                

        public Transform GoldTextPos => this.gold.transform.Find("Count");
        public Transform HeartTextPos => this.heart.transform.Find("Time");
        //public Transform GoldBgPos => this.gold.transform.Find("Background");
        public Transform GoldIconPos => this.gold.transform.Find("Icon");
        //public Transform GoldPointPos => this.gold.transform.Find("Point");
        public Transform HeartIconPos => this.heart.transform.Find("Icon");
        public Transform FreeDiamondIconPos => this.diamond.transform.Find("Icon");
        
        public Image HeartIconImage => this.heartIconImage;
        private void Awake()
        {            
            Instance = this;
        }
        public void SceneChangeRefresh(SceneController.Scene scene)
        {            
            switch (scene)
            {
                case SceneController.Scene.Lobby:
                    this.gameObject.SetActive(true);
                    this.OnHeartGoldDiaMode(new Vector2(10, 5));                    
                    break;

                case SceneController.Scene.SelectCard:
                    this.gameObject.SetActive(true);
                    break;

                // case SceneController.Scene.InGame:
                case SceneController.Scene.MyCard:
                    /*if(GameStorage.MyCardForcedView == MyCardMainView.ViewState.Decoration)
                    {
                        this.gameObject.SetActive(true);
                    }
                    else
                    {
                        this.gameObject.SetActive(false);
                    }*/
                    this.CheckMyCardView();
                    break;
                case SceneController.Scene.ArtBook:
                    this.gameObject.SetActive(false);
                    break;

                case SceneController.Scene.Shop:
                    this.gameObject.SetActive(true);
                    //this.mailBox.gameObject.SetActive(false);
                    ShopView();
                    break;
            }
        }

        public void ShowGetGold(string count)
        {
            this.getGoldCount.text = count;
            this.getGoldAnim.Play();
        }
        public delegate void completeCallback();
        public void SetGoldPoint(GameObject copyObj,string count, completeCallback callback=null)
        {
            copyObj.GetComponent<TextMeshProUGUI>().text = count;
        }
        public void SetDiaPoint(GameObject copyObj, string count, completeCallback callback = null)
        {
            copyObj.GetComponent<TextMeshProUGUI>().text = count;
        }

        public void HideGetGold()
        {
            if(getGoldAnim != null && this.getGoldAnim.isPlaying)
                this.getGoldAnim.Stop();

            if (getGoldCanvas != null)
            {
                this.getGoldCanvas.alpha = 0;
            }
        }

      /*  public void HideGetGold()
        {
            StartCoroutine(HideGetGoldCo());
        }

        IEnumerator HideGetGoldCo()
        {
            yield return new WaitForSeconds(3f);
            this.getGoldCanvas.alpha = 0;
        }*/

        /// <summary>
        /// 다이아, 티켓, 마일리지
        /// </summary>
        /// <param name="type"></param>
        public void OnDiaTicketMileageMode(int type)
        {
            this.horizontalLayoutGroup
                //.GetComponent<RectTransform>().anchoredPosition = new Vector2(-270, -10);
                .GetComponent<RectTransform>().anchoredPosition = new Vector2(10, 5);
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            goodsBg.GetComponent<RectTransform>().sizeDelta = new Vector2(670.0f, 100.0f);

            switch ((GachaType)type)
            {
                //TODO : AssetData와 연동하여 현재 페이지가 노말 뽑기인지 스페셜 뽑기인지 구분해야함.
                //임의로 4번 페이지를 스페셜 뽑기로 가정하고 처리함
                case GachaType.Event:
                    this.OnDiaTicketMileageMode(PaymentItem.EventTicket);
                    this.eventTicketCount.text = playerStorage.EventTicket.ConvertCommaString();
                    break;
                default:
                    this.OnDiaTicketMileageMode(PaymentItem.NormalTicket);
                    this.normalTicketCount.text = playerStorage.NormalTicket.ConvertCommaString();
                    break;
            }
            this.mailBox.gameObject.SetActive(false);
        }

        /// <summary>
        /// 하트,골드, 마일리지
        /// </summary>
        public void OnHeartGoldMileageMode()
        {
            this.horizontalLayoutGroup
                //.GetComponent<RectTransform>().anchoredPosition = new Vector2(-386, -10);
                .GetComponent<RectTransform>().anchoredPosition = new Vector2(10, 5);
            goodsBg.GetComponent<RectTransform>().sizeDelta = new Vector2(670.0f, 100.0f);
            this.heartItemView.gameObject.SetActive(true);
            this.goldItemView.gameObject.SetActive(true);
            this.mileageItemView.gameObject.SetActive(true);
            this.mileage.GetComponent<RectTransform>().anchoredPosition = new Vector2(380.0f, 41.5f);

            this.diamond.gameObject.SetActive(false);
            this.normalTicketItemView.gameObject.SetActive(false);
            this.eventTicketItemView.gameObject.SetActive(false);
            this.decoTicketItemView.gameObject.SetActive(false);
            this.mailBox.gameObject.SetActive(false);            
        }

        /// <summary>
        /// 카드뽑기 화면 [다이아, 티켓, 마일리지 표시]
        /// </summary>
        public void OnDiaTicketMileageMode(PaymentItem ticketType)
        {
            this.horizontalLayoutGroup
                //.GetComponent<RectTransform>().anchoredPosition = new Vector2(-358, -10);
                .GetComponent<RectTransform>().anchoredPosition = new Vector2(10, 5);
            goodsBg.GetComponent<RectTransform>().sizeDelta = new Vector2(670.0f, 100.0f);
            this.diamondItemView.gameObject.SetActive(true);
            this.mileageItemView.gameObject.SetActive(true);
            this.mileage.GetComponent<RectTransform>().anchoredPosition = new Vector2(610.0f, 41.5f);//610
            
            this.decoTicketItemView.gameObject.SetActive(PaymentItem.DecoTicket == ticketType);
            this.eventTicket.gameObject.SetActive(PaymentItem.EventTicket == ticketType);
            this.normalTicket.gameObject.SetActive(PaymentItem.NormalTicket == ticketType);
            
            this.heartItemView.gameObject.SetActive(false);
            this.goldItemView.gameObject.SetActive(false);
            this.mailBoxItemView.gameObject.SetActive(false);
        }

        /// <summary>
        /// 로비 화면 [하트, 골드, 다이아 표시]
        /// </summary>
        public void OnHeartGoldDiaMode(Vector2 panelPos)
        {
            this.horizontalLayoutGroup
                .GetComponent<RectTransform>().anchoredPosition = panelPos;
            this.horizontalLayoutGroup.GetComponent<HorizontalLayoutGroup>().spacing = 5;
            goodsBg.GetComponent<RectTransform>().sizeDelta = new Vector2(750.0f, 100.0f);
            this.ToggleAllCanvasOverridingSort(false);
            
            this.heartItemView.gameObject.SetActive(true);
            this.goldItemView.gameObject.SetActive(true);
            this.diamondItemView.gameObject.SetActive(true);
            this.mailBox.gameObject.SetActive(true);
            
            this.heartItemView.ToggleGraphicRaycaster(true);
            this.diamondItemView.ToggleGraphicRaycaster(true);
            this.goldItemView.ToggleGraphicRaycaster(true);
            this.mailBoxItemView.ToggleGraphicRaycaster(true);
            
            this.heartItemView.ToggleCanvasOverridingSort(false);
            this.diamondItemView.ToggleCanvasOverridingSort(false);
            this.goldItemView.ToggleCanvasOverridingSort(false);
            this.mailBoxItemView.ToggleCanvasOverridingSort(false);
            
            this.heartItemView.ToggleButton(true);
            this.diamondItemView.ToggleButton(true);
            this.goldItemView.ToggleButton(true);
            this.mailBoxItemView.ToggleButton(true);
            
            //티켓 비활성화
            this.decoTicketItemView.gameObject.SetActive(false);
            this.normalTicketItemView.gameObject.SetActive(false);
            this.eventTicket.gameObject.SetActive(false);
            
            //마일리지 비활성화
            this.mileage.gameObject.SetActive(false);
        }

        /// <summary>
        /// 팝업 등장 모드 [하트, 골드, 다이아 표시]
        /// </summary>
        public void OnPopupAppearMode()
        {
            this.ToggleCanvasOverridingSort(PaymentItem.Gold, true);
            this.ToggleCanvasOverridingSort(PaymentItem.Heart, true);
            this.ToggleCanvasOverridingSort(PaymentItem.FreeDiamond, true);
            
            this.ToggleButton(PaymentItem.Gold, false);
            this.ToggleButton(PaymentItem.Heart, false);
            this.ToggleButton(PaymentItem.FreeDiamond, false);
            goodsBg.GetComponent<RectTransform>().sizeDelta = new Vector2(670.0f, 100.0f);

            this.decoTicketItemView.gameObject.SetActive(false);
            this.normalTicketItemView.gameObject.SetActive(false);
            this.eventTicket.gameObject.SetActive(false);
            this.mileage.gameObject.SetActive(false);
            this.mailBox.gameObject.SetActive(false);
        }

        /// <summary>
        /// 카드 꾸미기 모드 [골드, 꾸미기 티켓]
        /// </summary>
        public void OnGoldDecoMode()
        {
            this.horizontalLayoutGroup
    //.GetComponent<RectTransform>().anchoredPosition = new Vector2(-330, -10);
    .GetComponent<RectTransform>().anchoredPosition = new Vector2(10, 5);
            goodsBg.GetComponent<RectTransform>().sizeDelta = new Vector2(670.0f, 100.0f);

            this.gameObject.SetActive(true);
            
            this.goldItemView.gameObject.SetActive(true);
            this.decoTicketItemView.gameObject.SetActive(true);
            
            this.heartItemView.gameObject.SetActive(false);
            this.diamondItemView.gameObject.SetActive(true);
            this.normalTicketItemView.gameObject.SetActive(false);
            this.eventTicketItemView.gameObject.SetActive(false);
            this.mileage.gameObject.SetActive(false);
            this.mailBox.gameObject.SetActive(false);
        }

        /// <summary>
        /// 추천 상품 [하트, 다이아, 골드]
        /// </summary>
        public void Suggestion()
        {
            
            this.horizontalLayoutGroup.GetComponent<RectTransform>().anchoredPosition = new Vector3(10f, 5, 0);
            goodsBg.GetComponent<RectTransform>().sizeDelta = new Vector2(670.0f, 100.0f);
            this.gameObject.SetActive(true);

            this.heartItemView.gameObject.SetActive(true);
            this.diamondItemView.gameObject.SetActive(true);
            this.goldItemView.gameObject.SetActive(true);

            this.decoTicketItemView.gameObject.SetActive(false);
            this.normalTicketItemView.gameObject.SetActive(false);
            this.eventTicketItemView.gameObject.SetActive(false);
            this.mileageItemView.gameObject.SetActive(false);
            this.mailBoxItemView.gameObject.SetActive(false);
        }

        public void Resource()
        {
            this.horizontalLayoutGroup.GetComponent<RectTransform>().anchoredPosition = new Vector3(10f, 5, 0);
            goodsBg.GetComponent<RectTransform>().sizeDelta = new Vector2(670.0f, 100.0f);
            this.heartItemView.gameObject.SetActive(true);
            this.diamondItemView.gameObject.SetActive(true);
            this.goldItemView.gameObject.SetActive(true);

            this.decoTicketItemView.gameObject.SetActive(false);
            this.normalTicketItemView.gameObject.SetActive(false);
            this.eventTicketItemView.gameObject.SetActive(false);
            this.mileageItemView.gameObject.SetActive(false);
            this.mailBoxItemView.gameObject.SetActive(false);

        }

        public void ShopView()
        {
            Debug.Log("ddddddd");
            this.horizontalLayoutGroup.GetComponent<RectTransform>().anchoredPosition = new Vector3(10f, 5, 0);
            goodsBg.GetComponent<RectTransform>().sizeDelta = new Vector2(670.0f, 100.0f);
            this.heartItemView.gameObject.SetActive(true);
            this.diamondItemView.gameObject.SetActive(true);
            this.goldItemView.gameObject.SetActive(true);

            this.decoTicketItemView.gameObject.SetActive(false);
            this.normalTicketItemView.gameObject.SetActive(false);
            this.eventTicketItemView.gameObject.SetActive(false);
            this.mileageItemView.gameObject.SetActive(false);
            this.mailBoxItemView.gameObject.SetActive(false);
        }

        public void OffPopupAppearMode()
        {
            this.ToggleCanvasOverridingSort(PaymentItem.Gold, false);
            this.ToggleCanvasOverridingSort(PaymentItem.Heart, false);
            this.ToggleCanvasOverridingSort(PaymentItem.FreeDiamond, false);
            
            this.ToggleButton(PaymentItem.Gold, true);
            this.ToggleButton(PaymentItem.Heart, true);
            this.ToggleButton(PaymentItem.FreeDiamond, true);
        }

        public void ToggleAllCanvasOverridingSort(bool isOn)
        {
            this.heartItemView.ToggleCanvasOverridingSort(isOn);
            this.goldItemView.ToggleCanvasOverridingSort(isOn);
            this.diamondItemView.ToggleCanvasOverridingSort(isOn);
            
            this.mileageItemView.ToggleCanvasOverridingSort(isOn);
            
            this.decoTicketItemView.ToggleCanvasOverridingSort(isOn);
            this.normalTicketItemView.ToggleCanvasOverridingSort(isOn);
            this.eventTicketItemView.ToggleCanvasOverridingSort(isOn);
        }

        public void ToggleButton(PaymentItem paymentItem, bool isOn)
        {
            switch (paymentItem)
            {
                case PaymentItem.Heart:
                    this.heartItemView.ToggleButton(isOn);
                    break;
                case PaymentItem.Gold:
                    this.goldItemView.ToggleButton(isOn);
                    break;
                case PaymentItem.FreeDiamond:
                    this.diamondItemView.ToggleButton(isOn);
                    break;
                
                case PaymentItem.Mileage:
                    this.mileageItemView.ToggleButton(isOn);
                    break;
                
                case PaymentItem.NormalTicket:
                    this.normalTicketItemView.ToggleButton(isOn);
                    break;
                case PaymentItem.DecoTicket:
                    this.decoTicketItemView.ToggleButton(isOn);
                    break;
                case PaymentItem.EventTicket:
                    this.eventTicketItemView.ToggleButton(isOn);
                    break;
            }
        }

        public void ToggleCanvasOverridingSort(PaymentItem paymentItem, bool isOn)
        {
            switch (paymentItem)
            {
                case PaymentItem.Gold:
                    this.goldItemView.ToggleCanvasOverridingSort(isOn);
                    break;
                case PaymentItem.Heart:
                    this.heartItemView.ToggleCanvasOverridingSort(isOn);
                    break;
                case PaymentItem.FreeDiamond:
                    this.diamondItemView.ToggleCanvasOverridingSort(isOn);
                    break;
                
                case PaymentItem.Mileage:
                    this.mileageItemView.ToggleCanvasOverridingSort(isOn);
                    break;
                
                case PaymentItem.DecoTicket:
                    this.decoTicketItemView.ToggleCanvasOverridingSort(isOn);
                    break;
                case PaymentItem.NormalTicket:
                    this.normalTicketItemView.ToggleCanvasOverridingSort(isOn);
                    break;
                case PaymentItem.EventTicket:
                    this.eventTicketItemView.ToggleCanvasOverridingSort(isOn);
                    break;
            }
        }

        public void UpdateTimerText(string msg)
        {
            this.remainTime.text = msg;
        }

        public void RefreshGoldCount(int value, int? maxValue)
        {
            if (maxValue.HasValue)
            {
                if (value > maxValue.Value)
                    value = maxValue.Value;
            }

            this.goldCount.text = value.ConvertCommaString();
        }

        public void RefreshDiamondCount(int value, int? maxValue)
        {
            if (maxValue.HasValue)
            {
                if (value > maxValue.Value)
                    value = maxValue.Value;
            }

            this.diamondCount.text = value.ConvertCommaString();
        }

        public void RefreshMileageCount(int value, int? maxValue)
        {
            if (maxValue.HasValue)
            {
                if (value > maxValue.Value)
                    value = maxValue.Value;
            }

            this.mileageCount.text = value.ConvertCommaString();
        }

        public void RefreshNormalTicketCount(int value, int? maxValue)
        {
            if (maxValue.HasValue)
            {
                if (value > maxValue.Value)
                    value = maxValue.Value;
            }

            this.normalTicketCount.text = value.ConvertCommaString();
        }

        public void RefreshEventTicketCount(int value, int? maxValue)
        {
            if (maxValue.HasValue)
            {
                if (value > maxValue.Value)
                    value = maxValue.Value;
            }

            this.eventTicketCount.text = value.ConvertCommaString();
        }

        public void RefreshDecoTicketCount(int value, int? maxValue)
        {
            if (maxValue.HasValue)
            {
                if (value > maxValue.Value)
                    value = maxValue.Value;
            }

            this.decoTicketCount.text = value.ConvertCommaString();
        }


        public void OnHeart(GameObject go)
        {
            if(SceneController.currentSceneSceneId == SceneController.Scene.InGame) return;
            
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Heart, go);
        }

        public void OnGold(GameObject go)
        {
            if(SceneController.currentSceneSceneId == SceneController.Scene.InGame) return;
            
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Gold, go);
        }

        public void OnDiamond(GameObject go)
        {
            if(SceneController.currentSceneSceneId == SceneController.Scene.InGame) return;
            
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Diamond, go);
        }
        public void OnMail()
        {
            LobbyView.instance.OnMailBoxBtn();
        }
        public void GoldCount(PaymentItem goods,int count)
        {
            switch (goods)
            {
                case PaymentItem.Gold:
                    PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                    var playerGold = (int)playerStorage.Gold;
                    playerGold = playerGold + count;

                    UpdateText(PaymentItem.Gold,goldCount, playerGold);
                    break;
                case PaymentItem.Heart:
                    playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                    var playerHeart = (int)playerStorage.Heart;
                    playerHeart = playerHeart + count;

                    //UpdateText(PaymentItem.Gold, goldCount, playerHeart);
                    break;
                case PaymentItem.FreeDiamond:
                    playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                    var playerDia = (int)playerStorage.Diamond;
                    playerDia = playerDia + count;

                    UpdateText(PaymentItem.FreeDiamond,diamondCount, playerDia);
                    break;

            }
        }

        private void CheckMyCardView()
        {
            if (GameStorage.MyCardForcedView == MyCardMainView.ViewState.Decoration)
            {
                this.gameObject.SetActive(true);
                GameStorage.MyCardForcedView = MyCardMainView.ViewState.MyCard;
            }
            else
            {
                this.gameObject.SetActive(false);
            }
        }
        private void Update()
        {            
            if(Input.GetKeyDown(KeyCode.J))
            {
                Debug.Log("eeeeeeeee");
                PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                var playerGold = (int)playerStorage.Gold;
                //UpdateText(g,playerGold);                
            }

            if(Input.GetKeyDown(KeyCode.U))
            {                
                           
            }
        }

        public void UpdateText(PaymentItem goods,TMP_Text goodsText,int newValue)
        {
            StartCoroutine(CountText(goods,goodsText, newValue));
        }


        public int countFPS = 30;
        public float duration = 1f;
        private string NumberFormat = "N0";
        IEnumerator CountText(PaymentItem goods,TMP_Text goodsText,int newValue)
        {
            WaitForSeconds Wait = new WaitForSeconds(1f / countFPS);
            int previousValue;
            switch (goods)
            {
                case PaymentItem.Gold:
                    previousValue= (int)GameStorage.PlayerStorage.Gold;
                    break;
                case PaymentItem.FreeDiamond:
                    previousValue = (int)GameStorage.PlayerStorage.Diamond;
                    break;
                default:
                    previousValue = (int)GameStorage.PlayerStorage.Heart;
                    break;
            }
            //if(goods==PaymentItem.Gold)
            //{
            //    previousValue = (int)GameStorage.PlayerStorage.Gold;
            //}
            //else
            //{
            //    previousValue = (int)GameStorage.PlayerStorage.Diamond;
            //}
            int stepAmount;

            if (newValue - previousValue < 0)
            {
                stepAmount = Mathf.FloorToInt((newValue - previousValue) / (countFPS * duration));
            }
            else
            {
                stepAmount = Mathf.CeilToInt((newValue - previousValue) / (countFPS * duration));
            }

            if (previousValue < newValue)
            {
                while (previousValue < newValue)
                {
                    previousValue += stepAmount;

                    if (previousValue > newValue)
                    {
                        previousValue = newValue;
                    }

                    goodsText.SetText(previousValue.ToString(NumberFormat));

                    yield return Wait;
                }
            }
            else
            {
                while (previousValue > newValue)
                {
                    previousValue += stepAmount;

                    if (previousValue > newValue)
                    {
                        previousValue = newValue;
                    }

                    goodsText.SetText(previousValue.ToString(NumberFormat));

                    yield return Wait;
                }
            }
        }

    }
}

