using System;
using System.Collections;
using System.Threading.Tasks;

using UnityEngine;
using UnityEngine.UI;

using TMPro;
using NaughtyAttributes;

using Snowballs.Client.Foundation;
using Snowballs.Client.Scene;
using Snowballs.Client.View;
using Snowballs.Client.Model;
using Snowballs.Client.Controller;
using Snowballs.Network;
using Snowballs.Network.Dto;
using Snowballs.Network.API;
using Snowballs.Util;
using Snowballs.Sheets;
#if UNITY_ANDROID
using Unity.Notifications.Android;
using UnityEngine.Android;
#endif
using UnityEngine.Serialization;

public class GameConfigPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("내정보 -> 설정 창 클릭시 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("Rect를 안건드리는게 좋을 것 같습니다. 해상도 대응 때문에 잘못 건드리게 되면 문제가 많이 발생합니다..ㅠ",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private Button bgmToggleBtn;                       //배경음 토글
    [SerializeField] private Image bgmToggleBackground;
    [SerializeField] private Image bgmToggleIconImage;                  //SWEB
    [SerializeField] private SpriteMulti bgmToggleSprites;

    [SerializeField] private Button masterVolumeToggleBtn;              //마스터볼륨 토글
    [SerializeField] private Image masterVolumeBackground;
    [SerializeField] private Image masterVolumeIconImage;               //SWEB
    [SerializeField] private SpriteMulti masterVolumeSprites;

    [SerializeField] private Button vibeToggleBtn;                      //진동 토글
    [SerializeField] private Image vibeBackground;
    [SerializeField] private Image vibeIconImage;                       //SWEB
    [SerializeField] private SpriteMulti vibeSprites;

    [SerializeField] private Button languageBtn;                        //언어
    [SerializeField] private Button notifyBtn;                          //공지사항
    [SerializeField] private Button serviceCenterBtn;                   //고객센터
    [SerializeField] private Button ruleBtn;                            //약관,정책
    [SerializeField] private Button couponBtn;

    [SerializeField] private Button accountConnectBtn;                  //계정연동센터
    [SerializeField] private Button logoutBtn;                          //로그아웃
    [SerializeField] private Button leaveBtn;                           //탈퇴

    [SerializeField] private GameObject guest;
    [SerializeField] private GameObject snowball;

    [SerializeField] private GameObject needUpdate;                     //SWAT

    // [SerializeField] private Button closeBtn;               //닫기

    [Header("로케일 대상 텍스트들")]
    //  [SerializeField] private TextMeshProUGUI headerText;

    [SerializeField] private TextMeshProUGUI languageBtnText;
    [SerializeField] private TextMeshProUGUI notifyBtnText;
    [SerializeField] private TextMeshProUGUI serviceBtnText;
    [SerializeField] private TextMeshProUGUI ruleBtnText;

    [SerializeField] private TextMeshProUGUI policyBtnText;

    [SerializeField] private GameObject couponBtnObjParentRowObj;
    [SerializeField] private TextMeshProUGUI couponBtnText;

    [SerializeField] private TextMeshProUGUI accountConnectBtnText;
    [SerializeField] private TextMeshProUGUI logoutBtnText;
    [SerializeField] private TextMeshProUGUI leaveBtnText;

    [SerializeField] private TextMeshProUGUI currentVersionTitle;
    [SerializeField] private TextMeshProUGUI currentVersionValue;
    [SerializeField] private TextMeshProUGUI neeedUpdateText;


    [SerializeField] private TextMeshProUGUI currentAccountTitleText;

    [SerializeField] private TextMeshProUGUI guestText;
    [SerializeField] private TextMeshProUGUI snowballText;

    [SerializeField] private TextMeshProUGUI accountCenterTitleText;

    [SerializeField] private TextMeshProUGUI languageText;

    public new class Params : Popup.Params
    {
        public Int32? languageBtnTextLocaleCode;
        public Int32? notifyBtnTextLocaleCode;
        public Int32? serviceBtnTextLocaleCode;
        public Int32? ruleBtnTextLocaleCode;

        public Int32? PolicyBtnTextLocaleCode;

        public Int32? couponBtnTextLocaleCode;

        public Int32? accountConnectBtnTextLocaleCode;
        public Int32? logoutBtnTextLocaleCode;
        public Int32? leaveBtnTextLocaleCode;

        public Int32? gameConfigBtnLocaleCode;

        public string currentVersionTitle;
        public string currentVersionValue;
        public string neeedUpdateText;
        public bool isNeedUpdate;

        public string currentAccountText;
        public string guestText;
        public string snowballText;

        public bool isSnowballAccount;

        public string accountCenterText;

        public string noticeUrl;
        public string termsUrl;
        public string policyUrl;
        public string serviceUrl;
        public string accountUrl;
    }

    public override void OnOpen()
    {
        base.OnOpen();
        

        Params pB = (Params)this.paramBuffer;

        /*string headerLocaleText = this.GetLocaleHeaderText();
        if (!string.IsNullOrEmpty(headerLocaleText))
        {
            this.headerText.text = headerLocaleText;
        }*/

        if (pB.languageBtnTextLocaleCode.HasValue)
        {
            this.languageBtnText.text = this.GetSystemLocale(pB.languageBtnTextLocaleCode.Value);
        }

        if (pB.notifyBtnTextLocaleCode.HasValue)
        {
            this.notifyBtnText.text = this.GetSystemLocale(pB.notifyBtnTextLocaleCode.Value);
        }

        if (pB.ruleBtnTextLocaleCode.HasValue)
        {
            this.ruleBtnText.text = this.GetSystemLocale(pB.ruleBtnTextLocaleCode.Value);
        }

        if (pB.PolicyBtnTextLocaleCode.HasValue)
        {
            this.policyBtnText.text = this.GetSystemLocale(pB.PolicyBtnTextLocaleCode.Value);
        }

        if (pB.serviceBtnTextLocaleCode.HasValue)
        {
            this.serviceBtnText.text = this.GetSystemLocale(pB.serviceBtnTextLocaleCode.Value);
        }

        if (pB.couponBtnTextLocaleCode.HasValue)
        {
            this.couponBtnText.text = this.GetSystemLocale(pB.couponBtnTextLocaleCode.Value);
        }

        if (pB.logoutBtnTextLocaleCode.HasValue)
        {
            this.logoutBtnText.text = this.GetSystemLocale(pB.logoutBtnTextLocaleCode.Value);
        }

        if (pB.leaveBtnTextLocaleCode.HasValue)
        {
            this.leaveBtnText.text = this.GetSystemLocale(pB.leaveBtnTextLocaleCode.Value);
        }

        if (!string.IsNullOrEmpty(PlayerPrefs.GetString("GUEST")))
        {
            this.logoutBtn.gameObject.SetActive(false);
        }

        this.languageText.text = LocaleController.GetLanguageString(GameStorage.PlayerStorage.PlayerLocale);

        this.currentVersionTitle.text = pB.currentVersionTitle;
        this.currentVersionValue.text = pB.currentVersionValue;
        this.neeedUpdateText.text = pB.neeedUpdateText;
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                break;
            
            default:
                this.needUpdate.gameObject.SetActive(pB.isNeedUpdate);
                break;
        }

        this.currentAccountTitleText.text = pB.currentAccountText;

        this.guestText.text = pB.guestText;
        this.snowballText.text = pB.snowballText;

        this.accountCenterTitleText.text = pB.accountCenterText;

        this.RefreshBGMButton();
        this.RefreshMasterVolumeButton();
        this.RefreshVibeButton();

        this.RefreshAccount(pB.isSnowballAccount);

        this.RefreshCouponButton();
    }

    private void RefreshCouponButton()
    {
        bool isEnableCoupon = false;
#if UNITY_ANDROID || UNITY_EDITOR
        if ((SBDataSheet.Instance.GameConfig == null) || (SBDataSheet.Instance.GameConfig[19] == null))
        {
            isEnableCoupon = false;
        }
        else
        {
            isEnableCoupon = SBDataSheet.Instance.GameConfig[19].booleanValue;      
        }
#elif UNITY_IOS && !UNITY_EDITOR
        if ((SBDataSheet.Instance.GameConfig == null) || (SBDataSheet.Instance.GameConfig[20] == null))
        {
            isEnableCoupon = false;
        }
        else
        {
            isEnableCoupon = SBDataSheet.Instance.GameConfig[20].booleanValue;      
        }
#endif
        this.couponBtnObjParentRowObj.SetActive(isEnableCoupon);
    }

    void RefreshAccount(bool isSnowballAccount)
    {
        if (isSnowballAccount)
        {
            this.guest.gameObject.SetActive(false);
            this.snowball.gameObject.SetActive(true);
        }
        else
        {
            this.guest.gameObject.SetActive(true);
            this.snowball.gameObject.SetActive(false);
        }
    }


    void RefreshBGMButton()
    {
        bool isKwonEunbi = CommonProcessController.GetNameString() == CommonProcessController.KWONEUNBIINFO;

        if (isKwonEunbi)
        {
            int bgIndex = (AudioController.SoundBGMAvailable) ? 1 : 0;
            int iconIndex = (AudioController.SoundBGMAvailable) ? 3 : 2;
            this.bgmToggleBackground.sprite = this.bgmToggleSprites.GetSprite(bgIndex);
            this.bgmToggleIconImage.sprite = this.bgmToggleSprites.GetSprite(iconIndex);
        }
        else
        {
            int value = (AudioController.SoundBGMAvailable) ? 1 : 0;
            this.bgmToggleBackground.sprite = this.bgmToggleSprites.GetSprite(value);
        }
    }

    void RefreshMasterVolumeButton()
    {
        bool isKwonEunbi = CommonProcessController.GetNameString() == CommonProcessController.KWONEUNBIINFO;

        if (isKwonEunbi)
        {
            int bgIndex = (AudioController.SoundEffectAvailable) ? 1 : 0;
            int iconIndex = (AudioController.SoundEffectAvailable) ? 3 : 2;
            this.masterVolumeBackground.sprite = this.masterVolumeSprites.GetSprite(bgIndex);
            this.masterVolumeIconImage.sprite = this.masterVolumeSprites.GetSprite(iconIndex);
        }
        else
        {
            int value = (AudioController.SoundEffectAvailable) ? 1 : 0;
            this.masterVolumeBackground.sprite = this.masterVolumeSprites.GetSprite(value);
        }
    }

    void RefreshVibeButton()
    {
        bool isKwonEunbi = CommonProcessController.GetNameString() == CommonProcessController.KWONEUNBIINFO;

        if (isKwonEunbi)
        {
            int bgIndex = (GameStorage.IsPushNotification) ? 1 : 0;
            int iconIndex = (GameStorage.IsPushNotification) ? 3 : 2;
            this.vibeBackground.sprite = this.vibeSprites.GetSprite(bgIndex);
            this.vibeIconImage.sprite = this.vibeSprites.GetSprite(iconIndex);
        }
        else
        {
            int value = (GameStorage.IsPushNotification) ? 1 : 0;
            this.vibeBackground.sprite = this.vibeSprites.GetSprite(value);
        }
    }

    public void OnLanguageSettingsButton()
    {
        LanguageSettingsPopup.Params p = new LanguageSettingsPopup.Params();

        p.Code = 15;
        p.isCloseBtnNeed = true;

        this.Hide();
        Popup.Load("LanguageSettingsPopup", p, (popup, result1) =>
        {
            this.Show();
        });
    }

    public void OnBGMButton()
    {
        if (AudioController.SoundBGMAvailable)
        {
            GameScene.Instance.StopBGM();
        }
        else
        {
            GameScene.Instance.PlayBGM();
        }

        this.RefreshBGMButton();
    }

    public void OnEffectSoundButton()
    {
        if (AudioController.SoundEffectAvailable)
        {
            GameScene.Instance.StopSoundEffect();
        }
        else
        {
            GameScene.Instance.SetSoundEffectAvailable();
        }

        this.RefreshMasterVolumeButton();
    }

    public void OnNotificationButton()
    {
        SettingDto settingDto = new SettingDto(GameStorage.PlayerStorage.Locale, !GameStorage.IsPushNotification);
        RequestDto<SettingDto> requestDto = new RequestDto<SettingDto>(
            0,
            settingDto,
            Guid.NewGuid().ToString(),
            SBTime.Instance.ISOServerTime
        );

        LoadingIndicator.Show();

        GamePlayer.ChangeSetting(requestDto, dto =>
        {
            SBDebug.Log("Firebase Change Setting Response Code : " + dto.code);
            
            bool isSuccess = (ResponseCode)dto.code == ResponseCode.OK;
            if (isSuccess)
            {
                SBDebug.Log("Firebase GameStorage.IsPushNotification : " + GameStorage.IsPushNotification);
                
                //푸시 ON -> OFF 전환
                if (GameStorage.IsPushNotification)
                {
                    LoadingIndicator.Show();
                    GameStorage.IsPushNotification = false;
                    
                    SBDebug.Log("Firebase UnsubscribeFirebaseCloudMessage");
                    this.UnsubscribeFirebaseCloudMessage(() =>
                    {
                        RefreshVibeButton();

                        this.ShowPushNotificationNoticePopup(() =>
                        {
                            this.Show();
                        });
                        
                        LoadingIndicator.Hide();
                    });
                    
                    GameScene.Instance.HeartAutoCharger.CancelAllNotifications();
                }
                //푸시 OFF -> ON 전환
                else
                {
                    SBDebug.Log("Firebase SubscribeFirebaseCloudMessage");
#if !UNITY_EDITOR && UNITY_ANDROID
                    //Note. Android SDK 가 33 미만인 경우, Permission.HasUserAuthorizedPermission 함수가 호환이 되지 않음
                    //그래서 분기를 나누었음
                    if (GetAndroidSDKVersion() >= 33)
                    {
                        //Android 권한이 없는 경우
                        if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
                        {
                            SBDebug.Log("Firebase SubscribeFirebaseCloudMessage case 01");
                            
                            LoadingIndicator.Show();
                            
                            //Android Native 권한 요청 팝업 띄운다.
                            CoroutineTaskManager.AddTask(
                                AndroidRequestNotificationPermission((isGranted) =>
                                {
                                    GameStorage.IsPushNotification = isGranted;
                                    
                                    //Android Native 권한 요청 허용시
                                    if (isGranted)
                                    {
                                        //FCM subscribe 처리
                                        this.SubscribeFirebaseCloudMessage(() =>
                                        {
                                            LoadingIndicator.Hide();
                                            
                                            SBDebug.Log("Firebase SubscribeFcm line 02-1");
                                            RefreshVibeButton();

                                            this.ShowPushNotificationNoticePopup(() =>
                                            {
                                                SBDebug.Log("Firebase SubscribeFcm line 02-2");
                                                this.Show();
                                            });
                                        });
                                    }
                                    else { LoadingIndicator.Hide(); }
                                }
                            ));
                        }
                        else
                        {
                            //공통
                            SBDebug.Log("Firebase SubscribeFirebaseCloudMessage case 02");
                            
                            LoadingIndicator.Show();
                            
                            GameStorage.IsPushNotification = true;
                            
                            SBDebug.Log("Firebase SubscribeFcm line 02");
                            this.SubscribeFirebaseCloudMessage(() =>
                            {
                                SBDebug.Log("Firebase SubscribeFcm line 02-1");
                                RefreshVibeButton();

                                this.ShowPushNotificationNoticePopup(() =>
                                {
                                    SBDebug.Log("Firebase SubscribeFcm line 02-2");
                                    this.Show();
                                });
                                LoadingIndicator.Hide();
                            });
                        }
                    }
                    //Android SDK가 33 미만인 경우, FCM을 활성화 한다. [어차피 앱 알림 차단을 하는 경우 차단되므로..]
                    else
                    {
                        //공통
                        SBDebug.Log("Firebase SubscribeFirebaseCloudMessage case 02");
                            
                        LoadingIndicator.Show();
                            
                        GameStorage.IsPushNotification = true;
                            
                        SBDebug.Log("Firebase SubscribeFcm line 02");
                        this.SubscribeFirebaseCloudMessage(() =>
                        {
                            SBDebug.Log("Firebase SubscribeFcm line 02-1");
                            RefreshVibeButton();

                            this.ShowPushNotificationNoticePopup(() =>
                            {
                                SBDebug.Log("Firebase SubscribeFcm line 02-2");
                                this.Show();
                            });
                            LoadingIndicator.Hide();
                        });
                    }
#else
                    //iOS side...
                    //FCM subscribe 처리

                    SBDebug.Log("Firebase SubscribeFirebaseCloudMessage case 02");
                    GameStorage.IsPushNotification = true;

                    this.SubscribeFirebaseCloudMessage(() =>
                    {
                        LoadingIndicator.Hide();
                        
                        SBDebug.Log("Firebase SubscribeFcm line 02-1");
                        RefreshVibeButton();

                        this.ShowPushNotificationNoticePopup(() =>
                        {
                            SBDebug.Log("Firebase SubscribeFcm line 02-2");
                            this.Show();
                        });
                    });
#endif
                }
            }
            else
            {
                LoadingIndicator.Hide();
            }
        });
    }
    
    private int GetAndroidSDKVersion()
    {
        using (var version = new AndroidJavaClass("android.os.Build$VERSION")) {
            return version.GetStatic<int>("SDK_INT");
        }
    }
#if UNITY_ANDROID
    private IEnumerator AndroidRequestNotificationPermission(Action<bool> onFinished)
    {
        PermissionCallbacks pCallbacks = new PermissionCallbacks();

        bool isFinished = false;
        bool isGranted = false;
        pCallbacks.PermissionGranted += str =>
        {
            isGranted = true;
            isFinished = true;
        };

        pCallbacks.PermissionDenied += str =>
        {
            isGranted = false;
            isFinished = true;
        };
        
        pCallbacks.PermissionDeniedAndDontAskAgain += str =>
        {
            isGranted = false;
            isFinished = true;
        };
            
        // 권한 요청
        Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS", pCallbacks);
        yield return new WaitUntil(() => isFinished);

        //1. 이미 권한 거부 상태인 경우
        if (!isGranted)
        {
            //Android Native 설정 팝업을 띄운다.
            try
            {
                AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                string packageName = currentActivity.Call<string>("getPackageName");
                AndroidJavaObject packageManager = currentActivity.Call<AndroidJavaObject>("getPackageManager");
                AndroidJavaObject packageInfo = packageManager.Call<AndroidJavaObject>("getPackageInfo", packageName, 0);
                AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent", "android.settings.APP_NOTIFICATION_SETTINGS");
                intent.Call<AndroidJavaObject>("putExtra", "android.provider.extra.APP_PACKAGE", packageName);
                currentActivity.Call("startActivity", intent);
            }
            catch (Exception ex)
            {
                SBDebug.Log("Native android popup error : " + ex.Message);
            }
        }
        
        onFinished?.Invoke(isGranted);
    }
#endif
    
    public void ShowPushNotificationNoticePopup(Action callback)
    {
        Popup.Params popup = new Popup.Params();
        popup.Code = (GameStorage.IsPushNotification) ? 13 : 14;

        var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

        popup.dummyContext = SBTime.Instance.ServerTime.ToString(LocaleController.GetSystemLocale(data[0].DesLocale));
        popup.sideContextLocaleCode = data[1].DesLocale;
        popup.yesBtnLocaleCode = data[2].DesLocale;

        this.Hide();
        Popup.Load("NotificationNoticePopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback();
            
            this.Show();
        });
    }

    private async Task RefreshFirebaseToken()
    {
        var deleteToken = Firebase.Messaging.FirebaseMessaging.DeleteTokenAsync();
        await deleteToken;
        
        var getToken = Firebase.Messaging.FirebaseMessaging.GetTokenAsync();
        await getToken;
        
        if (getToken.IsCompleted)
        {
            SBDebug.Log("GetToken is completed " + getToken.Result);
        }
    }

    private async void SubscribeFirebaseCloudMessage(Action cb)
    {
        await this.RefreshFirebaseToken();
        FirebaseManager.SubscribeTopicMessage(cb);
    }

    private async void UnsubscribeFirebaseCloudMessage(Action cb)
    {
        FirebaseManager.UnSubscribeTopicMessage(cb);
    }

    public void OnNoticeButton()
    {
        Params param = (Params)this.paramBuffer;

        string noticeUrl = GameScene.Instance.NetworkManager.GetNoticeUrl + "?lang=" + GameStorage.PlayerStorage.Locale;

        GameScene.Instance.OpenWebView(noticeUrl);
    }

    public void OnTermButton()
    {
        Params param = (Params)this.paramBuffer;
        GameScene.Instance.OpenWebView(param.termsUrl);
    }

    public void OnPolicyButton()
    {
        Params param = (Params)this.paramBuffer;
        GameScene.Instance.OpenWebView(param.policyUrl);
    }

    public void OnServiceButton()
    {
        Params param = (Params)this.paramBuffer;
        Debug.Log("OnServiceButton");
        GameScene.Instance.OpenWebView(param.serviceUrl);
    }

    public void OnAccountCenterButton()
    {
        //Params param = (Params)this.paramBuffer;
        Debug.Log("OnAccountCenterButton");
        //GameScene.Instance.OpenWebView(param.accountUrl);

        //게스트가 게스트면.
        if (!string.IsNullOrEmpty(PlayerPrefs.GetString("GUEST")))
        {
            LoadingIndicator.Show();
            var networkManager = GameScene.Instance.NetworkManager;
            networkManager.GetConnectUrl((response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    Debug.Log(response.data);
                    ConnectProcess(response.data);
                }
                else
                {
                    // 예외처리.
                    LoadingIndicator.Hide();
                }
            });
        }
        else
        {
            LoadingIndicator.Show();
            var networkManager = GameScene.Instance.NetworkManager;
            networkManager.GetMyUrl((response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    Debug.Log(response.data);
                    MyUrlProcess(response.data);
                }
                else
                {
                    // 예외처리.
                    LoadingIndicator.Hide();
                }
            });
        }
    }

    public void OnCouponButton()
    {
        var networkManager = GameScene.Instance.NetworkManager;
        
        GameCoupon.GetCouponUrl((response) =>
        {
            if (response.code == (int)ResponseCode.OK)
            {
                string webViewUrl = response.data + "&lang=" + GameStorage.PlayerStorage.Locale;
                SBDebug.Log("coupon url : " + webViewUrl);
                
                networkManager.ShowCouponWebView(webViewUrl, (isSuccess) =>
                {
                    if(isSuccess) GameScene.Instance.NewMark.SetActive(true);
                    
                    SBDebug.Log("ShowCouponWebView callback : " + isSuccess);
                });
            }
        });
    }

    public void OnLogoutButton()
    {
        CommonProcessController.DeleteUserPlayerPrefs();

        GameScene.Instance.OnRestart();
    }

    public void OnLeaveButton()
    {
        this.Hide();
        ViewController.OpenYesNoPopup(82, (isOk) =>
        {
            if (isOk)
            {
                ViewController.OpenYesNoPopup(83, (isOk) =>
                    {
                if (isOk)
                {
                    if (!string.IsNullOrEmpty(PlayerPrefs.GetString("GUEST")))
                    {
                        OnLogoutButton();
                    }
                    else
                    {
                        LoadingIndicator.Show();
                        var networkManager = GameScene.Instance.NetworkManager;
                        networkManager.GetLeaveUrl((response) =>
                        {
                            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                            {
                                Debug.Log(response.data);
                                LeaveProcess(response.data);
                            }
                            else
                            {
                                // 예외처리.
                                LoadingIndicator.Hide();
                            }
                        });
                    }
                }
                else
                {
                    this.Show();
                }
            });
            }
            else
            {
                this.Show();
            }
        });
    }

    public async void ConnectProcess(string url)
    {
        var webViewSrc = new TaskCompletionSource<SBHttp.SSOResultResponse>();

        var networkManager = GameScene.Instance.NetworkManager;

        bool isRestart = false;

        networkManager.ShowConnectWebView(url, (responseCode, response) =>
        {
            if (responseCode == ResponseCode.OK)
            {
                isRestart = true;
            }
            webViewSrc.TrySetResult(null);
        });

        SBHttp.SSOResultResponse result = await webViewSrc.Task;       //웹뷰 처리하는 동안 대기

        LoadingIndicator.Hide();

        if (isRestart)
        {
            Debug.Log("isRestart");

            this.Hide();
            ViewController.OpenConfirmPopup(96, (isOk) =>
            {
                StartCoroutine(OnReStartWithOutAllDelete());
            });
        }
        else
        {
            this.Show();
        }
    }


    public async void MyUrlProcess(string url)
    {
        var webViewSrc = new TaskCompletionSource<SBHttp.SSOResultResponse>();

        var networkManager = GameScene.Instance.NetworkManager;

        networkManager.ShowMyWebView(url, (success) =>
        {
            webViewSrc.TrySetResult(null);
        });

        SBHttp.SSOResultResponse result = await webViewSrc.Task;       //웹뷰 처리하는 동안 대기

        LoadingIndicator.Hide();

        this.Show();
    }


    public async void LeaveProcess(string url)
    {
        var webViewSrc = new TaskCompletionSource<SBHttp.SSOResultResponse>();

        var networkManager = GameScene.Instance.NetworkManager;

        bool isDelete = false;

        networkManager.ShowLeaveWebView(url, (delete) =>
        {
            isDelete = delete;
            webViewSrc.TrySetResult(null);
        });

        SBHttp.SSOResultResponse result = await webViewSrc.Task;       //웹뷰 처리하는 동안 대기

        LoadingIndicator.Hide();

        if (isDelete)
        {

            StartCoroutine(OnReStart());
        }
        else
        {
            this.Show();
        }
    }



    IEnumerator OnReStart()
    {
        yield return new WaitForSeconds(0.5f);

        CommonProcessController.DeleteUserPlayerPrefs();

        GameScene.Instance.OnRestart();
    }

    IEnumerator OnReStartWithOutAllDelete()
    {
        yield return new WaitForSeconds(0.5f);

        PlayerPrefs.DeleteKey("GUEST");

        GameScene.Instance.OnRestart();
    }

}
