using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;
using TMPro;

using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.type;
using System.Collections;
using com.snowballs.SWHJ.presenter;

namespace com.snowballs.SWHJ.client.view
{
    public class GoodsView : View
    {
        public enum EVENT
        {
            Heart,
            Gold,
            Diamond,
            Clover,
        }
        
        public enum ViewMode
        {
            None = 0,
            HeartGoldDia = 1,
            NormalTicketGoldDia = 2,
            EventTicketGoldDia = 3,
            EventTicketDiaMileage = 4,
            DecoTicketDiaMileage = 5,
            DecoTicketGoldDia = 6,
            CloverGoldDia = 7,
            TicketGoldDia = 8,
            HeartGoldMileage = 9
        }

        [SerializeField] private HorizontalLayoutGroup horizontalLayoutGroup;

        [SerializeField] private TextMeshProUGUI remainTime;
        public TextMeshProUGUI RemainTimeText => this.remainTime;

        [SerializeField] private GameObject heart;
        public GameObject _heart => this.heart;
        [SerializeField] private TextMeshProUGUI heartCount;
        [SerializeField] private GoodsItemView heartItemView;

        [SerializeField] private GameObject clover;
        public GameObject Clover => this.clover;
        [SerializeField] private TextMeshProUGUI cloverCount;
        public TextMeshProUGUI CloverCount => this.cloverCount;
        [SerializeField] private TextMeshProUGUI cloverRemainTime;
        public TextMeshProUGUI CloverRemainTimeText => this.cloverRemainTime;

        public static GoodsView Instance = null;

        public TextMeshProUGUI RemainHeartCountText => this.heartCount;

        [SerializeField] private GameObject gold;
        public GameObject _gold => this.gold;
        [SerializeField] private TMP_Text goldCount;
        public TMP_Text _goldCount => this.goldCount;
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
        public GameObject MailBox => this.mailBox;
        
        [SerializeField] private GoodsItemView mailBoxItemView;

        [SerializeField] private Image heartIconImage;

        [SerializeField] private CanvasGroup getGoldCanvas;
        [SerializeField] private Animation getGoldAnim;
        [SerializeField] private TMP_Text getGoldCount;
        [SerializeField] private GameObject goodsBg;
        [SerializeField] private GameObject goldStartPos;

        [SerializeField] private TMP_Text heartGetCount;
        [SerializeField] private Animation getHeartAnim;

        public Vector3 plus;
        
        public Transform GoldTextPos => this.gold.transform.Find("Count");
        public Transform HeartTextPos => this.heart.transform.Find("Time");
        public Vector3 GoldIconPos
        {
            get
            {
                Vector3 iconPos = this.gold.transform.Find("Icon").position;
                return new Vector3(iconPos.x - 0.1f, iconPos.y, 0);
            }
        }
        
        public Transform HeartIconPos => this.heart.transform.Find("Icon");
        public Transform FreeDiamondIconPos => this.diamond.transform.Find("Icon");
        public Transform CloverIconPos => this.clover.transform.Find("Icon");
        public Transform NormalButtonPos => GoodsEffects.instance.transform.Find("LocalPosGroup/StartButton");
        

        public Transform GoldStartPos => this.goldStartPos.transform;

        [SerializeField] private RectTransform panelBgRect;
        public RectTransform PanelBgRect => panelBgRect;
        
        [SerializeField] private Transform[] iconPosArray;
        
        public Image HeartIconImage => this.heartIconImage;

        [SerializeField] private long totalGoldChangeAmount = 0;

        public void AddGoldChangeAmount(long count)
        {
            totalGoldChangeAmount += count;
        }

        private void Awake()
        {            
            Instance = this;
            canChangeView = true;
        }

        public void HideHeartPlusIcon()
        {
            this.heart.transform.Find("Plus").gameObject.SetActive(false);
            this.heart.GetComponent<Button>().interactable = false;
        }

        public void ShowHeartPlusIcon()
        {
            this.heart.transform.Find("Plus").gameObject.SetActive(true);
            this.heart.GetComponent<Button>().interactable = true;
        }

        public void HidePlusIcon()
        {
            this.heart.transform.Find("Plus").gameObject.SetActive(false);
            this.gold.transform.Find("Plus").gameObject.SetActive(false);
            this.diamond.transform.Find("Plus").gameObject.SetActive(false);
            
            this.heart.GetComponent<Button>().interactable = false;
            this.gold.GetComponent<Button>().interactable = false;
            this.diamond.GetComponent<Button>().interactable = false;
        }

        public void ShowPlusIcon()
        {
            this.heart.transform.Find("Plus").gameObject.SetActive(true);
            this.gold.transform.Find("Plus").gameObject.SetActive(true);
            this.diamond.transform.Find("Plus").gameObject.SetActive(true);
            
            this.heart.GetComponent<Button>().interactable = true;
            this.gold.GetComponent<Button>().interactable = true;
            this.diamond.GetComponent<Button>().interactable = true;
        }

        public void ShowGetGold(string count)
        {
            this.getGoldCount.text = count;
            this.getGoldAnim.Play();
        }

        public void ShowGetHeart(string count)
        {
            this.heartGetCount.text = count;
            this.getHeartAnim.Play();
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

        public void RefreshGoldCount(int value, int? maxValue)
        {
            if (maxValue.HasValue)
            {
                if (value > maxValue.Value)
                    value = maxValue.Value;
            }
            
            this.goldCount.text = (GameStorage.PlayerStorage.changeGoldCount != 0 && !LobbyScene.lobbySceneGoldEffect) ? GameStorage.PlayerStorage.changeGoldCount.ConvertCommaString() : value.ConvertCommaString();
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


        public void OnClover(GameObject go)
        {
            if (SceneController.currentSceneSceneId == SceneController.Scene.InGame) return;

            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Clover, go);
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

        private void CheckMyCardView() { }
        
        private void Update()
        {            
            if(Input.GetKeyDown(KeyCode.J))
            {
                   
            }

            if(Input.GetKeyDown(KeyCode.U))
            {
                
            }
        }

        public void UpdateGoldText()
        {
            StartCoroutine(CountText(PaymentItem.Gold, this.goldCount, (int)totalGoldChangeAmount));
        }

        public void UpdateText(PaymentItem goods,TMP_Text goodsText,int newValue)
        {
            StartCoroutine(CountText(goods,goodsText, newValue));
            totalGoldChangeAmount = 0;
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

        public class ShowParam
        {
            public List<PaymentItem> showList;

            public void AddShowList(PaymentItem itemType)
            {
                if (this.showList == null) this.showList = new List<PaymentItem>();
                
                this.showList.Add(itemType);
            }
        }

        public bool canChangeView = true;

        public void ChangeTopView(ViewMode viewMode, bool isActiveMailBox = false)
        {
            // SBDebug.Log("Test ChangeTopView : {0}", viewMode);
            ShowParam sP = new ShowParam();
            
            switch (viewMode)
            {
                case ViewMode.None:
                default:
                    break;
                
                case ViewMode.HeartGoldDia:
                    sP.AddShowList(PaymentItem.Heart);
                    sP.AddShowList(PaymentItem.Gold);
                    sP.AddShowList(PaymentItem.FreeDiamond);
                    break;
                
                case ViewMode.HeartGoldMileage:
                    sP.AddShowList(PaymentItem.Heart);
                    sP.AddShowList(PaymentItem.Gold);
                    sP.AddShowList(PaymentItem.Mileage);
                    break;
                
                case ViewMode.DecoTicketDiaMileage:
                    sP.AddShowList(PaymentItem.DecoTicket);
                    sP.AddShowList(PaymentItem.FreeDiamond);
                    sP.AddShowList(PaymentItem.Mileage);
                    break;
                
                case ViewMode.DecoTicketGoldDia:
                    sP.AddShowList(PaymentItem.DecoTicket);
                    sP.AddShowList(PaymentItem.Gold);
                    sP.AddShowList(PaymentItem.FreeDiamond);
                    break;
                
                case ViewMode.NormalTicketGoldDia:
                    sP.AddShowList(PaymentItem.NormalTicket);
                    sP.AddShowList(PaymentItem.Gold);
                    sP.AddShowList(PaymentItem.FreeDiamond);
                    break;
                
                case ViewMode.EventTicketGoldDia:
                    sP.AddShowList(PaymentItem.EventTicket);
                    sP.AddShowList(PaymentItem.Gold);
                    sP.AddShowList(PaymentItem.FreeDiamond);
                    break;
                
                case ViewMode.CloverGoldDia:
                    sP.AddShowList(PaymentItem.Clover);
                    sP.AddShowList(PaymentItem.Gold);
                    sP.AddShowList(PaymentItem.FreeDiamond);
                    break;
            }
            
            this.mailBox.SetActive(isActiveMailBox);
            this.Show(sP);
        }

        public void Show(ShowParam p)
        {
            if(!canChangeView) return;
            if (p.showList == null) p.showList = new List<PaymentItem>();
            
            if(p != null) this.transform.localScale = p.showList.Count > 0 ? 
                Vector3.one : 
                Vector3.zero;
            
            this.gold.transform.localScale = Vector3.zero;
            this.heart.transform.localScale = Vector3.zero;
            this.mileage.transform.localScale = Vector3.zero;
            this.diamond.transform.localScale = Vector3.zero;
            this.decoTicket.transform.localScale = Vector3.zero;
            this.eventTicket.transform.localScale = Vector3.zero;
            this.normalTicket.transform.localScale = Vector3.zero;
            this.clover.transform.localScale = Vector3.zero;
            
            //130, 380, 495
            float[] goodsPos = new float[] { -245, 5, 120 };
            int arrIndex = 0;
            
            foreach (PaymentItem paymentItem in p.showList)
            {
                if (arrIndex > 2) arrIndex = 2;
                
                switch (paymentItem)
                {
                    case PaymentItem.Gold:
                        this.gold.transform.localPosition = this.iconPosArray[arrIndex].localPosition;
                        this.gold.transform.localScale = Vector3.one;
                        break;
                    case PaymentItem.Heart:
                        this.heart.transform.localPosition = this.iconPosArray[arrIndex].localPosition;
                        this.heart.transform.localScale = Vector3.one;
                        break;
                    case PaymentItem.Mileage:
                        this.mileage.transform.localPosition = this.iconPosArray[arrIndex].localPosition;
                        this.mileage.transform.localScale = Vector3.one;
                        break;
                    case PaymentItem.FreeDiamond:
                        this.diamond.transform.localPosition = this.iconPosArray[arrIndex].localPosition;
                        this.diamond.transform.localScale = Vector3.one;
                        break;
                    case PaymentItem.DecoTicket:
                        this.decoTicket.transform.localPosition = this.iconPosArray[arrIndex].localPosition;
                        this.decoTicket.transform.localScale = Vector3.one;
                        break;
                    case PaymentItem.EventTicket:
                        this.eventTicket.transform.localPosition = this.iconPosArray[arrIndex].localPosition;
                        this.eventTicket.transform.localScale = Vector3.one;
                        break;
                    case PaymentItem.NormalTicket:
                        this.normalTicket.transform.localPosition = this.iconPosArray[arrIndex].localPosition;
                        this.normalTicket.transform.localScale = Vector3.one;
                        break;
                    case PaymentItem.Clover:
                        this.clover.transform.localPosition = this.iconPosArray[arrIndex].localPosition;
                        this.clover.transform.localScale = Vector3.one;
                        break;
                }

                arrIndex++;
            }
        }

        public void ForcedActive(bool isShow)
        {
            if(isShow)
            {
                this.goodsBg.transform.localScale = Vector3.one;
            }
            else
            {
                this.goodsBg.transform.localScale = Vector3.zero;
            }
        }
    }
}

