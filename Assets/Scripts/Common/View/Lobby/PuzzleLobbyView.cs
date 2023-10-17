using UnityEngine;
using Snowballs.Client.View;
using Snowballs.Network.Dto;
using UnityEngine.Serialization;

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
        }

        public new class Params : Popup.Params
        {
            public MissionData[] missionDatas;
            public int stageDifficult;

            public string playerLocale;
            public StageMode stageMode;

            public bool isADAvailable;
        }

        public bool isScoreMode;

        [SerializeField] private GameObject normalMode;
        [SerializeField] private GameObject scoreMode;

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

        // Start is called before the first frame update
        void Start()
        {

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

        public void OnPuzzleMode(bool isMode)
        {
            isScoreMode = isMode;
            scoreMode.SetActive(isScoreMode);
            normalMode.SetActive(!isScoreMode);
        }

        public void OnScoreModeStartBtn()
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ScoreModeStartBtnClicked, this);
        }

        public void OnProfileBtn()
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ProfileBtnClicked);
        }
    }
}

