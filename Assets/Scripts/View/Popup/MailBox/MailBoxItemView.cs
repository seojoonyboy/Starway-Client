using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BestHTTP.SignalRCore.Messages;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Util;
using com.snowballs.SWHJ.presenter;
#if UNITY_IOS
//using UnityEditor.iOS;
#endif
public class MailBoxItemView : EnhancedScrollerCellView
{
    [SerializeField] private TextMeshProUGUI headerText;
    [SerializeField] private TextMeshProUGUI context;
    [SerializeField] private TextMeshProUGUI remainTime;
    
    [SerializeField] private Image iconImage;

    [SerializeField] private GameObject receiveBtnObj, moveBtnObj, viewBtnObj;
    [SerializeField] private Button receiveBtn, moveBtn, viewBtn;

    [SerializeField] private TextMeshProUGUI receiveText, moveText, viewText;

    private bool isPostItem;
    private PostDto postDto;
    private MailBoxPopup _popup;
    public float value;
    
    public void SetData(MailBoxPopup.Item item)
    {
        this.Reset();

        this.receiveText.text = LocaleController.GetSystemLocale(10004);
        this.moveText.text = LocaleController.GetSystemLocale(10005);
        this.viewText.text = LocaleController.GetSystemLocale(10003);

        PostDto postDto = item.data;
        var postType = postDto.type;
        var buttonType = postDto.action;

        this.InitPostTypeUI(postType, postDto.item);
        this.InitButton(postDto);
        this.InitTextUI(postDto);
        this.InitTimer(item.timeFunc, item.endTime);

        this._popup = item.parentPopup;
        this.isPostItem = item.isPostItem;
        this.postDto = item.data;
    }

    private void InitPostTypeUI(PostType postType, Int32 itemProductionCode)
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
        Sprite sprite = null;
        switch (postType)
        {
            case PostType.MESSAGE:
                sprite = Resources.Load<Sprite>("UI/Lobby/Ver3/pop_mail_icon_message");
                break;
            //notice는 webview임
            case PostType.NOTICE:
                sprite = Resources.Load<Sprite>("UI/Lobby/Ver3/pop_mail_icon_notice");
                break;
            case PostType.EVENT:
                sprite = Resources.Load<Sprite>("UI/Lobby/Ver3/pop_mail_icon_event");
                break;
            case PostType.ITEM:
                Int32 iconImageCode = SBDataSheet.Instance.ItemProduction[itemProductionCode].IconImage;
                string iconLocaleAddress = String.Empty;
                if (playerStorage.Locale == "ko")
                {
                    iconLocaleAddress = SBDataSheet.Instance.ItemResource[iconImageCode].KoKRAddress;
                }
                else if (playerStorage.Locale == "en")
                {
                    iconLocaleAddress = SBDataSheet.Instance.ItemResource[iconImageCode].EnUSAddress;
                }
                else
                {
                    iconLocaleAddress = SBDataSheet.Instance.ItemResource[iconImageCode].KoKRAddress;
                }

                string filePath = AssetPathController.PATH_FOLDER_ASSETS + iconLocaleAddress;
                if (File.Exists(filePath))
                {
                    var tex = new Texture2D(1, 1);
                    tex.LoadImage(File.ReadAllBytes(filePath));
                    sprite = Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height),
                        new Vector2(0.5f, 0.5f), 100.0f
                        );
                }
                break;
            case PostType.PURCHASE:
                sprite = Resources.Load<Sprite>("UI/Lobby/Ver3/pop_mail_icon_goods");
                break;
            case PostType.AD:
                sprite = Resources.Load<Sprite>("UI/Lobby/Ver2/pop_mail_icon_ad");
                break;
        }

        if (sprite != null)
        {
            this.iconImage.sprite = sprite;
        }


        Sprite GetPaymentItemResource(Int32? paymentItemCode)
        {
            if(!paymentItemCode.HasValue) return null;

            PaymentItem paymentItem = (PaymentItem)paymentItemCode.Value;
            var icon = IconResource.Instance.GetIcon(paymentItem);
            Sprite iconSprite = Sprite.Create(
                icon,
                new Rect(0.0f, 0.0f, icon.width, icon.height),
                new Vector2(0.5f, 0.5f), 100.0f
            );
            return iconSprite;
        }
    }

    private void InitButton(PostDto postDto)
    {
        PostActionType buttonType = postDto.action;
        switch (buttonType)
        {
            //버튼 없음
            case PostActionType.NONE:
                this.ToggleButton(this.viewBtnObj);
                this.viewBtn.onClick.RemoveAllListeners();
                this.OffAllToggleButton();
                break;
            //확인 버튼 누르면 삭제
            case PostActionType.CONFIRM:
                this.ToggleButton(this.viewBtnObj);
                this.viewBtn.onClick.RemoveAllListeners();
                this.viewBtn.onClick.AddListener(() =>
                {
                    //this.ConfirmAndDestroy(postDto);
                    this.OnItemReceive(postDto);
                });
                break;
            //누르면 URI로 이동하고 해당 메시지는 계속 유지
            case PostActionType.URI_ALWAYS_ON:
                this.ToggleButton(this.moveBtnObj);
                this.moveBtn.onClick.RemoveAllListeners();
                this.moveBtn.onClick.AddListener(() =>
                {
                    this.MoveToURI(postDto);
                });
                break;
            //누르면 URI로 이동 후 삭제
            case PostActionType.URI_AFTER_DELETE:
                this.ToggleButton(this.receiveBtnObj);
                this.receiveBtn.onClick.RemoveAllListeners();
                this.receiveBtn.onClick.AddListener(() =>
                {
                    this.OnItemReceive(postDto);
                });
                break;
            //아이템 수령 버튼
            case PostActionType.ITEM_RECEIVE:
                this.ToggleButton(this.receiveBtnObj);
                this.receiveBtn.onClick.RemoveAllListeners();
                this.receiveBtn.onClick.AddListener(() =>
                {
                    this.OnItemReceive(postDto);
                });
                break;
            //광고 버튼
            case PostActionType.AD:
                this.ToggleButton(this.viewBtnObj);
                this.receiveBtn.onClick.RemoveAllListeners();
                this.receiveBtn.onClick.AddListener(() =>
                {
                    this.OnAd(postDto);
                });
                break;
        }
    }

    private void InitTextUI(PostDto postDto)
    {
        this.headerText.text = postDto.title;
        this.context.text = postDto.content;
    }

    private void InitTimer(Func<DateTime> timeFunc, DateTime endTime)
    {
        TimerParam param = new TimerParam();
        param.timeFunc = timeFunc;
        param.endTime = endTime;

        var now = param.timeFunc();
        var remainingTime = param.endTime - now;

        if (param.endTime == DateTime.MaxValue)
        {
            this.remainTime.gameObject.SetActive(false);
        }
        else if (remainingTime.Days > 0)
        {
            this.remainTime.gameObject.SetActive(true);
            this.remainTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.DayHour), remainingTime.Days, remainingTime.Hours);
        }
        else
        {
            this.remainTime.gameObject.SetActive(true);
            var signal = new CancellableSignal(() =>
            {
                return this == null;
            });

            CoroutineTaskManager.AddTask(this._RemainTimeTask(signal, param));
        }
    }

    public class TimerParam
    {
        public Func<DateTime> timeFunc;
        public DateTime endTime;
    }
    
    IEnumerator _RemainTimeTask(CancellableSignal signal, TimerParam param)
    {
        var wfef = new WaitForEndOfFrame();
        
        DateTime now;
        TimeSpan remainingTime;
        
        do
        {
            now = param.timeFunc();

            if (now <= param.endTime)
            {
                remainingTime = param.endTime - now ;
                this.UpdateSeasonRemainingTime(remainingTime);
            }
            
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= param.endTime);

        _popup.RefreshData();
        _popup.ShowRefreshToast();
    }
    
    void UpdateSeasonRemainingTime(TimeSpan time)
    {
        if (time.Hours >= 1)
        {
            this.remainTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.HourMinute), time.Hours, time.Minutes);
        }
        else
        {
            this.remainTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.MinuteSecond), time.Minutes, time.Seconds);
        }
    }

    private void ToggleButton(GameObject targetObj)
    {
        this.viewBtnObj.SetActive(this.viewBtnObj == targetObj);
        this.moveBtnObj.SetActive(this.moveBtnObj == targetObj);
        this.receiveBtnObj.SetActive(this.receiveBtnObj == targetObj);

        this.CheckButton();
    }

    private void OffAllToggleButton()
    {
        this.viewBtn.gameObject.SetActive(false);
        this.moveBtn.gameObject.SetActive(false);
        this.receiveBtnObj.gameObject.SetActive(false);

        this.CheckButton();
    }

    private void Reset()
    {
        this.headerText.text = String.Empty;
        this.context.text = String.Empty;
        
        this.receiveBtnObj.SetActive(false);
        this.moveBtnObj.SetActive(false);
        this.viewBtnObj.SetActive(false);

        this.CheckButton();
    }

    public void CheckButton()
    {
        if(this.receiveBtnObj.activeInHierarchy || this.moveBtnObj.activeInHierarchy || this.viewBtnObj.activeInHierarchy)
        {
            this.remainTime.gameObject.transform.localPosition = new Vector3(-52, 80, 0);
        }
        else
        {
            this.remainTime.gameObject.transform.localPosition = Vector3.zero;
        }
    }

    //URI로 이동시키기
    public void MoveToURI(PostDto postDto)
    {
        _popup.Hide();
        CommonProcessController.OnOpenUri(postDto.uri, () =>
        {
            _popup.Show();
        });
        //_popup.Close();
        // 여기에 위 코드 추가 말고 아래 isUriAfterClose 여기에 케이스를 추가 해야합니다.

        if (CommonProcessController.isUriAfterClose(postDto.uri))
        {
            _popup.Close();
        }
        //notice는 웹뷰라고 가정함.
        /*if (postDto.type == PostType.NOTICE)
        {
#if UNITY_EDITOR
            //SBDebug.Log("Unity Editor에서는 Webview를 볼 수 없습니다!");
#elif UNITY_ANDROID || UNITY_IPHONE || UNITY_IOS
            //this.ShowTermsWebView(url, (isSucess) => { });
#endif
        }
        else
        {
            string uri = postDto.uri;
            string[] split = uri.Split(':');
        
            if(split == null) return;
            if(split.Length == 0) return;

            if (split[0] == "Store")
            {
                //팝업 닫고 씬 이동
                this._popup.OnTriggerX();
                SceneController.OpenScene(SceneController.Scene.Shop);
            }
        }*/
    }

    //TODO WebView용 팝업 띄우기
    /*private void ShowWebView(string url, Action<bool> cb)
    {
        var webViewGameObject = new GameObject("UniWebView");
        var webView = webViewGameObject.AddComponent<UniWebView>();
        webView.AddUrlScheme("sbauth");
        webView.Load(url);
        webView.Frame = new Rect(0, 0, Screen.width, Screen.height);
        webView.Show(true, UniWebViewTransitionEdge.Bottom, 0.35f);

        webView.OnMessageReceived += (view, message) =>
        {
            if (message.Scheme == "sbauth")
            {
                if (message.Path == "success")
                {
                    Destroy(webView);
                    webView = null;
                    cb(true);
                    return;
                }
                else if (message.Path == "fail")
                {
                    String code = message.Args["code"];
                    String msg = message.Args["msg"];
                    cb(false);
                }
                Destroy(webView);
                webView = null;
            }
        };

        webView.OnShouldClose += (view) =>
        {
            if (webView != null)
            {
                Destroy(webView);
                webView = null;
            }
            return true;
        };
    }*/

    //URI로 이동시키고 삭제
    /*public void MoveToURIAndDestroy(PostDto postDto)
    {
        string uri = postDto.uri;
        string[] split = uri.Split(':');
        
        if(split == null) return;
        if(split.Length == 0) return;

        if (split[0] == "Store")
        {
            //팝업 닫고 씬 이동
            this._popup.OnTriggerX();
            _popup.RefreshData();
            SceneController.OpenScene(SceneController.Scene.Shop);
        }
    }*/

    //확인 버튼 클릭시 삭제
    public void ConfirmAndDestroy(PostDto postDto)
    {
        _popup.RefreshData();
    }

    //광고 활성화
    public void OnAd(PostDto postDto)
    {
        
    }

    //아이템 수령
    public void OnItemReceive(PostDto postDto)
    {
        if (this.postDto.item != 0 && this.postDto.quantity != 0)
        {
            if (GameStorage.ItemStorage.IsMaxCount((PaymentItem)this.postDto.item, (int)this.postDto.quantity))
            {
                string text = LocaleController.GetLocale(SBDataSheet.Instance.ItemProduction[this.postDto.item].GetItemLocaleByNameLocale());

                string text2 = string.Format(LocaleController.GetSystemLocale(10), text);
                Toast.Active(text2, 0.8f);
                return;
            }
        }

        OnReceiveItemBtn(() =>
        {
            if (string.IsNullOrEmpty(postDto.uri))
            {
                _popup.RefreshData();
            }
            else
            {
                _popup.Close();
                CommonProcessController.OnOpenUri(postDto.uri);
            }
        });
    }

    public void OnReceiveItemBtn(Action cb)
    {
        if (this.isPostItem)
        {
            LoadingIndicator.Show();
        
            CodeDto codeDto = new CodeDto((int)this.postDto.no);
            string hashVal = Guid.NewGuid().ToString();
            RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(
                no: 1,
                data: codeDto,
                hash: hashVal,
                time: SBTime.Instance.ISOServerTime
            );
        
            HistoryDto historyDto = new HistoryDto("Post", this.postDto.no);
            RequestDto<HistoryDto> historyReqDto = new RequestDto<HistoryDto>(
                0, historyDto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
            GamePost.Open(requestDto, (responseDto) =>
            {
                if ((ResponseCode)responseDto.code == ResponseCode.OK)
                {
                    // 보상이 없는 우편.
                    if (responseDto.data.acquiredItems == null)
                    {
                        LoadingIndicator.Hide();

                        _popup.Show();
                        cb?.Invoke();
                    }
                    else
                    {
                        var networkManager = GameScene.Instance.NetworkManager;
                        networkManager.Ack(historyReqDto, (ackRes) =>
                        {
                            LoadingIndicator.Hide();

                            if ((ResponseCode)ackRes.code == ResponseCode.OK)
                            {
                                //수령 완료 팝업
                                _popup.Hide();
                                ViewController.OpenRewardPopup(responseDto.data, () =>
                                {
                                    // 얻은 상품을 셋팅한다.
                                    GameStorage.ItemStorage.GetReward(responseDto.data);
                                    _popup.Show();
                                    cb?.Invoke();
                                });
                            }
                            else
                            {
                                cb?.Invoke();

                                //에러 팝업
                                if (ackRes.error.needPrint)
                                {

                                }
                                Debug.LogWarning(
                                    "GameHistory.Ack Error 발생 : Response Code : " + ackRes.code);
                            }
                        });
                    }
                }
                else
                {                
                    LoadingIndicator.Hide();

                    if ((ResponseCode)responseDto.code == ResponseCode.GameTimeToReceiveHasPassed)
                    {
                        _popup.Hide();
                        ViewController.OpenConfirmPopup(10, (isOk) =>
                        {
                            _popup.Show();
                            cb?.Invoke();
                        });
                    }
                    else
                    {
                        cb?.Invoke();
                    }
                }
            });
        }
    }

}