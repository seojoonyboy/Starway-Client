using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.Scene;
using Snowballs.Client.View.Lobby;
using Snowballs.Network;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;

namespace Snowballs.Client.View
{
    public class LobbyView : View
    {        
        [SerializeField] private RhythmLobbyMusicView musicView;

        public RhythmLobbyMusicView MusicView => this.musicView;

        [SerializeField] private Button profileButton, startButton;
        public GameObject StartButtonObj => this.startButton.gameObject;

        [SerializeField] private Button scoreModeButton;
        public GameObject ScoreModeButtonObj => this.scoreModeButton.gameObject;
        public Button ScoreModeButton => this.scoreModeButton;

        [SerializeField] private RawImage scoreModeButtonImage;

        [SerializeField] private TMPro.TextMeshProUGUI stageLevelText;
        public InfiniteModeButtonView infiniteModeButtonView;

        [SerializeField] private GameObject[] targetToHideUIs;
        [SerializeField] private GameObject testStageBtn;
        [SerializeField] private GameObject testRewardBtn;
        [SerializeField] private GameObject testMagazineRewardBtn;
        [SerializeField] private GameObject testRhythmBtn;

        public LobbySubMenu leftSubMenu;
        public LobbySubMenu rightSubMenu;

        public GameObject passIconObj;
        public Texture2D passKeyIconTexture;

        public List<GameObject> lobbyIconObjs;

        public static LobbyView instance = null;

        public enum EVENT
        {
            IngameBtnClicked = 0,
            MailBoxBtnClicked = 1,
            ProfileBtnClicked = 2,
            PassBtnClicked = 3,
            AttendanceBtnClicked= 4,
            RankingBtnClicked = 5,
            PackageBtnClicked = 6,
            PassIconInit = 7,
            ScoreModeBtnClicked = 8,
            ScoreModeStartBtnClicked = 9,
            NormalMissionBtnClicked = 10,
            EventMissionBtnClicked = 11,
            PopupStoreBtnClicked = 12,
        }
        private void Awake()
        {
            instance = this;
        }

        public GameObject GetLobbyIconObj(int lobbyIconCode)
        {
            var res = lobbyIconObjs.Find(
                x => x.GetComponent<LobbySubMenuButtonView>().lobbyIconData.Code == lobbyIconCode
            );
            return res;
        }

        public GameObject GetPassIconObj(int passID)
        {
            var passIcons = lobbyIconObjs.FindAll(x =>
                x.GetComponent<LobbySubMenuButtonView>().lobbyIconData.LobbyIconType == 4);

            var targetPassIcon =
                passIcons.Find(x => x.GetComponent<LobbySubMenuButtonView>().lobbyIconData.PassID == passID);

            return targetPassIcon;
        }

        public GameObject GetDailyEventObj(int dailyID)
        {
            var dailyIcons = lobbyIconObjs.FindAll(x =>
                x.GetComponent<LobbySubMenuButtonView>().lobbyIconData.LobbyIconType == 3);
            
            var targetDailyIcon =
                dailyIcons.Find(x => x.GetComponent<LobbySubMenuButtonView>().lobbyIconData.DaillyBonusID == dailyID);

            return targetDailyIcon;
        }

        public void SetScoreModeButton(WWWFile.DownloadPath path)
        {
            this.scoreModeButtonImage.SetTexture(path);
        }

        public override void Refresh() { }

        public void OnIngameBtn()
        {
            CommonProcessController.PlayEffectSound("Lobby", 2);
            this.DoEvent(EVENT.IngameBtnClicked);
        }


        private Vector2 prevGoodsViewAnchoredPosition;
        //UI 감추기
        public void HideUI()
        {
            LoadingIndicator.Show();
            RectTransform goodsRect = GameScene.Instance.GoodsView.GetComponent<RectTransform>();
            prevGoodsViewAnchoredPosition = goodsRect.anchoredPosition;
            goodsRect.anchoredPosition = new Vector2(1000000.0f, 0f);
            GameScene.Instance.GoodsView.gameObject.SetActive(false);
            foreach (GameObject uiObj in this.targetToHideUIs)
            {
                uiObj.SetActive(false);
            }
        }

        //UI 보이기
        public void ShowUI()
        {
            LoadingIndicator.Hide();
            RectTransform goodsRect = GameScene.Instance.GoodsView.GetComponent<RectTransform>();
            goodsRect.anchoredPosition = this.prevGoodsViewAnchoredPosition;
            GameScene.Instance.GoodsView.gameObject.SetActive(true);
            foreach (GameObject uiObj in this.targetToHideUIs)
            {
                uiObj.SetActive(true);
            }
        }

        public void ShowUIChangeScene()
        {
            RectTransform goodsRect = GameScene.Instance.GoodsView.GetComponent<RectTransform>();
            goodsRect.anchoredPosition = this.prevGoodsViewAnchoredPosition;
            foreach (GameObject uiObj in this.targetToHideUIs)
            {
                uiObj.SetActive(true);
            }
        }


        public void OnMailBoxBtn()
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.MailBoxBtnClicked);
        }

        public void OnProfileBtn()
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ProfileBtnClicked);
        }

        public void OnTestMaskBtn()
        {
            GameScene.Instance.MaskController.OnFadeIn(true);
        }

        public void OnPassBtn(LobbyIcon lobbyIcon)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.PassBtnClicked, lobbyIcon);
        }

        public void OnAttendanceBtn(LobbyIcon lobbyIcon)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.AttendanceBtnClicked, lobbyIcon);
        }

        public void OnRankingBtn()
        {
            CommonProcessController.PlayEffectSound("Lobby",3);
            this.DoEvent(EVENT.RankingBtnClicked);
        }

        public void OnPackageBtn(LobbyIcon lobbyIcon)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.PackageBtnClicked, lobbyIcon);
        }

        public void OnScoreModeBtn()
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ScoreModeBtnClicked, this);
        }

        public void OnScoreModeStartBtn()
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ScoreModeStartBtnClicked, this);
        }

        public void OnNormalMissionBtn(LobbyIcon lobbyIcon)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.NormalMissionBtnClicked, lobbyIcon);
        }

        public void OnEventMissionBtn(LobbyIcon lobbyIcon)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.EventMissionBtnClicked, lobbyIcon);
        }

        public void OnPopupStoreBtn(LobbyIcon lobbyIcon)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.PopupStoreBtnClicked, lobbyIcon);
        }

        public void SetPassResource(int passID, GameObject passIconObj)
        {
            this.passIconObj = passIconObj;

            var passInfo = SBDataSheet.Instance.PassInfo[passID];

            EventResource iconRes = passInfo.GetEventResourceByIconRes();
            WWWFile.DownloadPath downloadPath = TextureController.GetTexturePath(iconRes);

            TextureController.GetTexture(downloadPath, false, (isSuccess, newTexture) =>
            {
                this.passKeyIconTexture = newTexture;
                this.DoEvent(EVENT.PassIconInit);
            });
        }
        
        public void InitTestStageBtn()
        {
#if ENABLE_SELECT_SERVER
            var isLiveServer = SBConfigs.Instance.AccessInfoUrl.ToLower().Contains("live");
            this.testStageBtn.SetActive(!isLiveServer);
#else
            this.testStageBtn.SetActive(false);
#endif
        }

        public void InitTestRewardBtn()
        {
#if ENABLE_SELECT_SERVER
            var isLiveServer = SBConfigs.Instance.AccessInfoUrl.ToLower().Contains("live");
            this.testRewardBtn.SetActive(!isLiveServer);
#else
            this.testRewardBtn.SetActive(false);
#endif
        }

        public void InitTestRhythmBtn()
        {
#if ENABLE_SELECT_SERVER
            var isLiveServer = SBConfigs.Instance.AccessInfoUrl.ToLower().Contains("live");
            this.testRhythmBtn.SetActive(!isLiveServer);
#else
            this.testRhythmBtn.SetActive(false);
#endif
        }

        public void InitTestMagazineRewardBtn()
        {
#if ENABLE_SELECT_SERVER
            var isLiveServer = SBConfigs.Instance.AccessInfoUrl.ToLower().Contains("live");
            this.testMagazineRewardBtn.SetActive(!isLiveServer);
#else
            this.testMagazineRewardBtn.SetActive(false);
#endif
        }

        public void OnClickTestRewardBtn()
        {
            ViewController.OpenTestRewardPopup();
        }

        public void OnClickTestMagazineRewardBtn()
        {
            ViewController.OpenTestMagazinePopup();
        }                
    }
}
