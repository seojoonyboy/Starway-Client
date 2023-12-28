using System;
using UnityEngine;

using Snowballs.Client.Scene;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Network.Dto;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using System.Diagnostics;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Type;
using Snowballs.Sheets;
using Snowballs.Util;
using Debug = UnityEngine.Debug;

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
        loginView.SetVersion(Application.version);
        loginView.ActiveBILogo(GameStorage.UserAccountLanguage);
#if ENABLE_SELECT_SERVER
        loginView.SetServer(GameScene.Instance.NetworkManager.GetAccessInfoURL);
#endif
        LoginCheck();
        
        loginView.loginButton.onClick.RemoveAllListeners();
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
        //test code
        // LoadingIndicator.Hide();
        // CommonProcessController.OpenTutorialVoiceSelectPopup((isSuccess) => { });
        // return;
        //end test code
        
        LoginView loginView = (LoginView)this.mainSceneView;
        loginView.loginButton.gameObject.SetActive(false);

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
                LoadingIndicator.Hide();
#if UNITY_EDITOR
                this.OnClickLoginButton();
#else
                //로그인 버튼 활성화
                Debug.Log("SJW #1-1 isAuthExist false");
                loginView.loginButton.gameObject.SetActive(true);
#endif
            }
        });
    }

    public void OnClickLoginButton()
    {
        Debug.Log("SJW #2 OnClickLoginButton");
        LoginView loginView = (LoginView)this.mainSceneView;   
        
        var networkManager = GameScene.Instance.NetworkManager;
        networkManager.LoginProcess((response, response2) =>
        {
            if ((ResponseCode)response.code == ResponseCode.OK)
            {
                if (response.data.uid != 0)
                {
                    GameStorage.UID = (int)response.data.uid;
#if APP_GUARD
                AppGuardUnityManager.Instance.setUserId(GameStorage.UID.ToString());
#endif
                    IronSource.Agent.setUserId(GameStorage.UID.ToString());
                }

                //GameStorage.Instance.OpenSubStorage(new PlayerStorage(response.data));

                if ((ResponseCode)response2.code == ResponseCode.OK)
                {
                    GameStorage.Instance.OpenSubStorage(new MagazineStorage());

                    GameStorage.Instance.OpenSubStorage(new PlayerStorage(response.data, response2.data));

                    GameStorage.Instance.OpenSubStorage(new ItemStorage());
                    GameStorage.Instance.OpenSubStorage(new StoreStorage());
                    GameStorage.Instance.OpenSubStorage(new EventStorage());
                    GameStorage.Instance.OpenSubStorage(new ScoreModeStorage());

                    GameStorage.Instance.OpenSubStorage(new ProfileStorage());
                    GameStorage.Instance.OpenSubStorage(new ProfileSonStorage());
                    GameStorage.Instance.OpenSubStorage(new PopupStoreStorage());
                    
                    GameScene.Instance.SetVoiceAudio();

                    GameStorage.PlayerStorage.InitDataSetTime(response.time);

                    GameStorage.Instance.OpenSubStorage(new MyCardStorage(response2.data.sonCards));
                    
                    GameStorage.MagazineStorage.SetMagazineMessageList(response2.data.magazineMessages);


                    GameStorage.Instance.OpenSubStorage(new MissionStorage(response2.data.missions));

                    GameStorage.Instance.OpenSubStorage(new RhythmGameStorage(response2.data.rhythms, response2.data.rhythmFavorite));

                    //GameStorage.Instance.OpenSubStorage(new RhythmGameStorage(response2.data.rhythmFavorite));

                    //  this.GetCardList();
                    LoadingIndicator.instance.InitPortraitDict();

                    this.InitializePurchasing();
                    //   this.GetMagazineList();
                    
                    //튜토리얼 매니저 설정
                    GameScene.Instance.TutorialManager.Open(() => { });

                    //최초 플레이시 튜토리얼 보이스 장착한 프로필 이미지로 기본 세팅
                    //Note. 방식이 좀 애매한데...갑작스러운 추가 사항이라서 급조하기는 했음.. 추후 수정 계획
                    if (GameStorage.IsFirstSelectProfile == 1)
                    {
                        {
                            var networkManager = GameScene.Instance.NetworkManager;

                            var selectedTutorialArtistCode = GameStorage.TutorialProfileStorage.GetSelectedArtistCode();

                            if(selectedTutorialArtistCode == -1)
                            {
                                return;
                            }

                            var targetProfileSon = SBDataSheet.Instance.ProfileSon.Values.First(
                                x => x.ArtistCode == selectedTutorialArtistCode);

                            GameStorage.PlayerStorage.PlayerDto.profile = targetProfileSon.Code;
                            
                            var codeValueDto = new[]
                            {
                                new CodeIndexDto(GameStorage.PlayerStorage.PlayerDto.profile, 0)
                            };
                            var codeDto = new SonPlayerEquipDto(false, EquipType.PROFILE, EquipKind.SON_PROFILE, codeValueDto);
                            var req = new RequestDto<SonPlayerEquipDto>(0, codeDto, Guid.NewGuid().ToString(),
                                SBTime.Instance.ISOServerTime);
                            networkManager.Equip(req, dto =>
                            {
                                GameStorage.IsFirstSelectProfile = 0;
                            });
                        }
                    }
                }
                else
                {
                    LoadingIndicator.Hide();
                }
            }
            else
            {
                LoadingIndicator.Hide();
            }
        }, () =>
        {
            loginView.HideGameObject();
            loginView.loginButton.gameObject.SetActive(false);
        });
    }
    /*public void GetCardList()
    {
        var networkManager = GameScene.Instance.NetworkManager;
        networkManager.GetCardList((response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {         
                
                // 임시용.
                PartDto[] part = new PartDto[]
                {
                new PartDto(6, 7),
                new PartDto(7, 6),
                };

                SonCardDto[] cardDto = new SonCardDto[]
                {
                    new SonCardDto(1, 0, 1, 1, null, null, "", "", "2022-11-03T12:42:11.565Z"),
                    new SonCardDto(4, 0, 3,  1,null, part, "", "", "2022-11-02T12:42:11.565Z"),
                   // new CardDto(11, 0, 1, null, null, "", "", "2022-11-02T12:42:11.565Z"),
                    new SonCardDto(10, 0, 1,  1,null, null, "", "", "2022-11-02T12:42:11.565Z"),
                   // new CardDto(12, 0, 1, null, null, "", "", "2022-11-02T12:42:11.565Z"),
                };
                
                //GameStorage.Instance.OpenSubStorage(new MyCardStorage(cardDto));

               // GameStorage.Instance.OpenSubStorage(new MyCardStorage(response.data.cards));
               // GetMagazineList();
            }
            else
            {
                // 예외처리.
                LoadingIndicator.Hide();
            }
        });
    }*/

    /*public void GetMagazineList()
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
    }*/

    public void InitializePurchasing()
    {       
#if UNITY_EDITOR
        LoadLobbyBackground();
#else
        PurchaseController.InitializePurchasing((success) =>
        {
            if(success)
            {
                StartCoroutine(DelayAction(1f));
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

                        ViewController.OpenRewardPopup(result.AcquiredDto, () =>
                        {
                            GameStorage.ItemStorage.GetReward(result.AcquiredDto);
                            this.LoadLobbyBackground();
                        },false,LocaleController.GetSystemLocale(614));
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        // Ack Fail.
                    }
                }
                /* 다른 방법으로 추후 수정예정. 
                else if (result.ResponseCode == ResponseCode.GameTryOverDailyBuy || result.ResponseCode == ResponseCode.GameTryOverTotalBuy)
                {
                    if (result.isSkipErrorPopup)
                    {
                        this.LoadLobbyBackground();
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        ViewController.OpenConfirmPopup("알림", "상품의 구매 가능 횟수가 초과되었습니다.", (isOk) =>
                        {
                            GameScene.Instance.OnRestart();
                        });
                    }
                }
                else if (result.ResponseCode == ResponseCode.GameNotSellNow)
                {
                    if (result.isSkipErrorPopup)
                    {
                        this.LoadLobbyBackground();
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        ViewController.OpenConfirmPopup("알림", "상품의 구매 가능한 날짜가 지났습니다.", (isOk) =>
                        {
                            GameScene.Instance.OnRestart();
                        });
                    }
                }
                else if (result.ResponseCode == ResponseCode.GameAlreadyPremiumPass)
                {
                    if (result.isSkipErrorPopup)
                    {
                        this.LoadLobbyBackground();
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        ViewController.OpenConfirmPopup("알림", "이미 프리미엄 패스를 구입했습니다.", (isOk) =>
                        {
                            GameScene.Instance.OnRestart();
                        });
                    }
                }*/
                else
                {
                    LoadingIndicator.Hide();
                    // BuyDiamond Fail.
                }
            });
        }
        else
        {
            this.LoadLobbyBackground();
        }
    }


    public void LoadLobbyBackground()
    {
        GameScene.Instance.LoadLobbyBackground(() =>
        {
            CoroutineTaskManager.AddTask(LoadTasks());
        });

        IEnumerator LoadTasks()
        {
            yield return this.LoadLobbyScene();
        }
    }

    IEnumerator LoadLobbyScene()
    {
        bool isSceneLoaded = false;
        SceneController.OpenScene(SceneController.Scene.SelectLobby, () =>
        {
            isSceneLoaded = true;
        });

        yield return new WaitUntil(() => isSceneLoaded);
    }
}
