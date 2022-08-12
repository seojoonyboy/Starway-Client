using UnityEngine;

using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using Snowballs.Network.Dto;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using com.snowballs.SWHJ.type;

public class LoginScene : Scene
{
    [SerializeField] private ResolutionControllerBase resolutionController;
    
    
    public enum STATE
    {
        None,
        ResizingCanvas,
        LoginCheck,                 //로그인 체크 (WebView)
        LoginFinished,              //로그인 완료 (WebView)
        AgreementCheck,             //약관 동의 체크 (WebView)
        AgreementCheckFinished,     //약관 동의 완료 (WebView)
        AccountCreate,              //계정 생성
        AccountCreateFinished,      //계정 생성 완료
        DownloadData,               //데이터 다운로드
        DownloadDataFinished,       //데이터 다운로드 완료
        Done                        //모든 절차 완료
    }
    
    private void Awake()
    {
        this.SetState(STATE.None);
        this.ResizingCanvas();
    }

    private void Start()
    {
        this.SetState(STATE.LoginCheck);

        LoginView loginView = (LoginView)this.mainSceneView;
        loginView.SetLoginText(LocaleController.GetBuiltInLocale(4));
        loginView.SetCopyright(LocaleController.GetBuiltInLocale(5));
        loginView.ActiveBILogo(GameStorage.UserAccountLanguage);

        LoginCheck();
        
        loginView.loginButtontn.onClick.RemoveAllListeners();
    }

    private void ResizingCanvas()
    {
        this.SetState(STATE.ResizingCanvas);
            
        resolutionController.Open(() =>
        {
            LoginView loginView = (LoginView)this.mainSceneView;
        });
    }

    /// <summary>
    /// 로그인 체크
    /// </summary>
    private void LoginCheck()
    {
        LoginView loginView = (LoginView)this.mainSceneView;
        loginView.loginButtontn.gameObject.SetActive(false);

        var networkManager = GameScene.Instance.NetworkManager;
        //이전 로그인 정보 체크
        networkManager.CheckAuth((isAuthExist) =>
        {
            //인증 정보가 존재하는 경우
            if (isAuthExist)
            {
                Debug.Log("SJW #1 isAuthExist true");
                this.OnClickLoginButton();
            }
            //인증 정보 존재하지 않는 경우
            else
            {
#if UNITY_EDITOR
                this.OnClickLoginButton();
#else
                //로그인 버튼 활성화
                Debug.Log("SJW #1-1 isAuthExist false");
                loginView.loginButtontn.gameObject.SetActive(true);
#endif
            }
        });
    }

    public void OnClickLoginButton()
    {
        Debug.Log("SJW #2 OnClickLoginButton");
        LoginView loginView = (LoginView)this.mainSceneView;   
        
        var networkManager = GameScene.Instance.NetworkManager;
        networkManager.LoginProcess((response) =>
        {

            if ((ResponseCode)response.code == ResponseCode.OK)
            {
                if (response.data.uid != 0)
                {
                    GameStorage.UID = (int)response.data.uid;
#if APP_GUARD
                AppGuardUnityManager.Instance.setUserId(GameStorage.UID.ToString());
#endif
                }

                GameStorage.Instance.OpenSubStorage(new PlayerStorage(response.data));
                GameStorage.Instance.OpenSubStorage(new ItemStorage());
                GameStorage.Instance.OpenSubStorage(new StoreStorage());
                GameStorage.Instance.OpenSubStorage(new EventStorage());
                GameScene.Instance.SetVoiceAudio();
                this.GetCardList();
            }
           /* else if((ResponseCode)response.code == ResponseCode.AuthNeedInit || (ResponseCode)response.code == ResponseCode.AuthSuspendAccount ||
            (ResponseCode)response.code == ResponseCode.AuthBlockAccount || (ResponseCode)response.code == ResponseCode.AuthDropAccount)
            {
                ViewController.OpenConfirmPopup(94, (isOk) =>
                {
                    CommonProcessController.DeleteUserPlayerPrefs();
                    GameScene.Instance.OnRestart();
                });
            }*/
          //  this.LoadLobbyBackground();
            //GameStorage.Instance.OpenSubStorage(new MyCardStorage(null));
            // SceneController.OpenScene(SceneController.Scene.Lobby);
        }, () =>
        {
            loginView.HideGameObject();
            loginView.loginButtontn.gameObject.SetActive(false);
        });
    }


    public void GetCardList()
    {
        var networkManager = GameScene.Instance.NetworkManager;
        networkManager.GetCardList((response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                GameStorage.Instance.OpenSubStorage(new MyCardStorage(response.data.cards));
                GetMagazineList();
               // this.LoadLobbyBackground();
            }
            else
            {
                // 예외처리.
                LoadingIndicator.Hide();
            }
        });
    }

    public void GetMagazineList()
    {
        var networkManager = GameScene.Instance.NetworkManager;
        networkManager.GetMagazineList((response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                GameStorage.Instance.OpenSubStorage(new MagazineStorage(response.data));

                this.InitializePurchasing();
            }
            else
            {
                // 예외처리.
                LoadingIndicator.Hide();
            }
        });
    }

    public void InitializePurchasing()
    {       
#if UNITY_EDITOR
        LoadLobbyBackground();
#else
        PurchaseController.InitializePurchasing((success) =>
        {
            if(success)
            {
                StartCoroutine(DelayAction(0.6f));
            }
            else
            {
                // 예외처리. 그냥 넘어간다.
                LoadLobbyBackground();
            }
        });
#endif
    }

    IEnumerator DelayAction(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);

        PurchasingFinishTransaction();
    }

    // Pending 된 상품이 있으면 FinishTransaction 처리.
    public void PurchasingFinishTransaction()
    {
        if (PurchaseController.IsPendingProduct)
        {
            CommonProcessController.AckType ackType = CommonProcessController.AckType.None;

            PurchaseController.PurchasingFinishTransaction((sku, purchaseData, appAccountToken, cb) =>
            {
                if (GameStorage.StoreStorage.GetDiamondProductBySku(sku) != null)
                {
                    // 구글, 애플 결제 완료 후 우리 게임서버로 전달.
                    ackType = CommonProcessController.AckType.Diamond;
                    CommonProcessController.BuyDiamond(GameStorage.StoreStorage.GetDiamondProductBySku(sku), sku, purchaseData, appAccountToken, cb);
                }
                else if (GameStorage.StoreStorage.GetRecommendProductBySku(sku) != null)
                {
                    // 구글, 애플 결제 완료 후 우리 게임서버로 전달.
                    ackType = CommonProcessController.AckType.Recommend;
                    CommonProcessController.BuyFromRecommend(GameStorage.StoreStorage.GetRecommendProductBySku(sku), 0, sku, purchaseData, appAccountToken, cb);
                }
            }, (buyNo, dataCode, cb) =>
            {
                // Ack 처리.
                CommonProcessController.Ack(ackType, buyNo, dataCode, cb);
            }, (result) =>
            {
                if (result.ResponseCode == ResponseCode.OK)
                {
                    if (result.AckResponseCode == ResponseCode.OK)
                    {
                        LoadingIndicator.Hide();

                        List<VariationItemDto> items = result.AcquiredDto.acquiredItems.ToList();

                        ViewController.OpenRewardPopup(items, () =>
                        {
                            GameStorage.ItemStorage.GetReward(result.AcquiredDto);

                            // Tapjoy Custom Event.
                            if (result.AcquiredDto != null && result.AcquiredDto.acquiredItems != null)
                            {
                                for (int i = 0; i < result.AcquiredDto.acquiredItems.Length; i++)
                                {
                                    var data = result.AcquiredDto.acquiredItems[i];
                                    if ((PaymentItem)data.code == PaymentItem.FreeDiamond)
                                    {
                                        CommonProcessController.TrackEvent("Economy", "earn_dia", "in_app_product", value: data.count);
                                    }
                                    else if ((PaymentItem)data.code == PaymentItem.Gold)
                                    {
                                        CommonProcessController.TrackEvent("Economy", "earn_gold", "in_app_product", value: data.count);
                                    }
                                    else if ((PaymentItem)data.code == PaymentItem.Heart)
                                    {
                                        CommonProcessController.TrackEvent("Economy", "earn_heart", "in_app_product", value: data.count);
                                    }
                                }
                            }

                            LoadLobbyBackground();
                        });
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        // Ack Fail.
                    }
                }
                else
                {
                    LoadingIndicator.Hide();
                    // BuyDiamond Fail.
                }
            });
        }
        else
        {
            LoadLobbyBackground();
        }
    }


    public void LoadLobbyBackground()
    {
        GameScene.Instance.LoadLobbyBackground(() =>
        {
            SceneController.OpenScene(SceneController.Scene.Lobby);
        });
    }
}
