using Snowballs.Client.Controller;
using Snowballs.Client.Scene;
using UnityEngine;
using Snowballs.Client.View;
using Snowballs.Network.Dto;
using UnityEngine.Serialization;
using UnityEngine.UI;
using TMPro;
using Snowballs.Client.Model;
using Snowballs.Client.Type;

namespace Snowballs.Client.View
{
    public class PuzzleLobbyView : View
    {

        public enum EVENT
        {
            IngameBtnClicked = 0,
            MailBoxBtnClicked = 1,
            ProfileBtnClicked = 2,
            RankingBtnClicked = 4,
            ScoreModeBtnClicked = 7,
            ScoreModeStartBtnClicked = 8,
            StarBoxBtnClicked = 9,
        }

        public new class Params : Popup.Params
        {
            public MissionData[] missionDatas;
            public int stageDifficult;

            public string playerLocale;
            public StageMode stageMode;

            public bool isADAvailable;
        }

        public static PuzzleLobbyView instance = null;
        //public bool isScoreMode = false;

        [SerializeField] private GameObject normalMode;
        [SerializeField] private GameObject scoreMode;
        [SerializeField] private GameObject scoreModeUI;
        [SerializeField] private TextMeshProUGUI scoreModeText;
        [SerializeField] private GameObject scoreModeImage;
        [SerializeField] Sprite[] tabsLeft;
        [SerializeField] Sprite[] tabsRight;

        [SerializeField] private TextMeshProUGUI scoreOn;
        [SerializeField] private TextMeshProUGUI scoreOff;

        [SerializeField] private TextMeshProUGUI normalOn;
        [SerializeField] private TextMeshProUGUI normalOff;

        [SerializeField] private Image normal;
        [SerializeField] private Image score;

        //[SerializeField] public GameObject rankButtonObj;
        [SerializeField] public GameObject starBoxObj;
        [SerializeField] public GameObject starBoxTailTargetObj;

        public Sprite[] scoreRankImage;
        public Sprite[] rankImage;
        public Image rank_img;

        public class MissionData
        {
            public Texture2D missionIconTexture;
            public int amount;

            public MissionData(Texture2D missionIconTexture, int amount)
            {
                this.missionIconTexture = missionIconTexture;
                this.amount = amount;
            }
        }

        public InfiniteModeButtonView infiniteModeButtonView;
        public bool isScoeMode;

        // Start is called before the first frame update
        void Start()
        {
            instance = this;
            scoreOn.text = LocaleController.GetSystemLocale(40061);
            scoreOff.text = LocaleController.GetSystemLocale(40061);
            normalOn.text = LocaleController.GetSystemLocale(40060);
            normalOff.text = LocaleController.GetSystemLocale(40060);
            Debug.Log(LocaleController.GetSystemLocale(40060));
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO:
                    LanguageRank(GameStorage.UserAccountLanguage);
                    break;
            }

        }

        // Update is called once per frame
        void Update()
        {

        }

        public void OnScoreModeBtn()
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ScoreModeBtnClicked, this);
        }

        public void OnRankingBtn()
        {
            CommonProcessController.PlayEffectSound("Lobby", 3);
            this.DoEvent(EVENT.RankingBtnClicked);
        }

        public void LanguageRank(Language language)
        {
            if (language == Language.ko)
            {
                if(isScoeMode)
                {
                    rank_img.sprite = scoreRankImage[0];
                }
                else
                {
                    rank_img.sprite = rankImage[0];
                }
            }
            else
            {
                if (isScoeMode)
                {
                    rank_img.sprite = scoreRankImage[1];
                }
                else
                {
                    rank_img.sprite = rankImage[1];
                }
            }
        }

        public void OnPuzzleMode(bool isMode)
        {
            isScoeMode = isMode;
            
            //기획팀 긴급 요청 사항 [임시]
            //스코어 모드에서는 랭킹버튼 보이지 않게 처리
            //this.rankButtonObj.SetActive(!isScoeMode);
            
            if(isScoeMode)
            {
                GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.CloverGoldDia,true);
                
                GameScene.Instance.TutorialManager.PlayTutorial(9);
                
                if(GameStorage.ScoreModeStorage.NotExpiredSeasons.Count > 0)
                {
                    scoreMode.transform.localPosition = new Vector3(0, -90, 0);
                    normalMode.transform.localPosition = new Vector3(10000, 0, 0);
                    scoreOn.gameObject.SetActive(true);
                    scoreOff.gameObject.SetActive(false);
                    normalOff.gameObject.SetActive(true);
                    normalOn.gameObject.SetActive(false);
                    scoreModeText.gameObject.SetActive(false);
                    scoreModeUI.gameObject.SetActive(true);
                    scoreModeImage.SetActive(false);
                    score.sprite = tabsRight[0];
                    normal.sprite = tabsLeft[1];

                    score.transform.SetSiblingIndex(-1);
                    normal.transform.SetSiblingIndex(0);
                }
                else
                {                    
                    scoreMode.transform.localPosition = new Vector3(0, -90, 0);
                    normalMode.transform.localPosition = new Vector3(10000, 0, 0);
                    scoreOn.gameObject.SetActive(true);
                    scoreOff.gameObject.SetActive(false);
                    normalOff.gameObject.SetActive(true);
                    normalOn.gameObject.SetActive(false);
                    scoreModeImage.SetActive(true);
                    scoreModeUI.SetActive(false);
                    scoreModeText.gameObject.SetActive(true);
                    scoreModeText.text = LocaleController.GetSystemLocale(40081);

                    score.sprite = tabsRight[0];
                    normal.sprite = tabsLeft[1];

                    score.transform.SetSiblingIndex(-1);
                    normal.transform.SetSiblingIndex(0);
                }
                              
            }
            else
            {
                GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.HeartGoldDia,true);
                
                GameScene.Instance.TutorialManager.PlayTutorial(12);
                
                scoreMode.transform.localPosition = new Vector3(10000, 0, 0);
                normalMode.transform.localPosition = new Vector3(0, -90, 0);
                scoreOn.gameObject.SetActive(false);
                scoreOff.gameObject.SetActive(true);
                normalOff.gameObject.SetActive(false);
                normalOn.gameObject.SetActive(true);
                score.sprite = tabsRight[1];
                normal.sprite = tabsLeft[0];
                
                score.transform.SetSiblingIndex(0);
                normal.transform.SetSiblingIndex(-1);

                var stageClearEventInfo = this.PeekStageClearEventInfo();
                if (stageClearEventInfo != null)
                {
                    this.UpdateMagazineReceivePopupInfo(stageClearEventInfo);
                    this.OpenStageClearEventPopups();
                }
            }

            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO:
                    LanguageRank(GameStorage.UserAccountLanguage);
                    break;
            }
        }

        private EventStackStorage.StageClearEventInfo PeekStageClearEventInfo()
        {
            EventStackStorage eventStackStorage = GameStorage.Instance.GetStorage<EventStackStorage>();
            var stageClearEvent = eventStackStorage.GetEvent(EventStackStorage.EventType.StageClear);
            if (stageClearEvent == null) { SBDebug.Log("쌓인 이벤트가 없음"); }
            else
            {
                var clearInfo = stageClearEvent as EventStackStorage.StageClearEventInfo;
                return clearInfo;
            }
            return null;
        }

        private void UpdateMagazineReceivePopupInfo(EventStackStorage.StageClearEventInfo stageClearEventInfo)
        {
            EventStackStorage eventStackStorage = GameStorage.EventStackStorage;
            if (stageClearEventInfo.stageMode == StageMode.NORMAL)
            {
                //Note. 클리어한 스테이지가 아닌, 해당 레벨에 도달 했을 때 해금되기 때문에 클리어 레벨에 + 1을 해준다.
                //아직 클리어 하지 않은 다음 스테이지
                GameStorage.MagazineStorage.StackMagazineReceiveInfo(stageClearEventInfo.stageNum + 1);
                GameStorage.MagazineStorage.StackMagazinePictureReceiveInfo(stageClearEventInfo.stageNum + 1);
            }
                    
            eventStackStorage.RemoveEvent(stageClearEventInfo);
        }

        private void OpenStageClearEventPopups()
        {
            GameStorage.MagazineStorage.OpenMagaZineRewardPopup();
        }

        public void OnScoreModeStartBtn()
        {
            // CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ScoreModeStartBtnClicked, this);
        }

        public void OnProfileBtn()
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ProfileBtnClicked);
        }

        public void OnStarBtn()
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.StarBoxBtnClicked, this);
        }
    }
}

