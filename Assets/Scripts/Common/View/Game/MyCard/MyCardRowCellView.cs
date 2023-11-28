using UnityEngine;

using Snowballs.Client.Type;

using DG.Tweening;
using TMPro;
using Sequence = DG.Tweening.Sequence;

namespace Snowballs.Client.View
{
    public class MyCardRowCellView : View
    {
        public enum EVENT
        {
            Item,
        }

        public enum InfoType
        {
            None,
            Level,
            Name,
        }

        [Header("Base")]
        [SerializeField] private CardSmallView card;

        [SerializeField] private GameObject starObj;
        [SerializeField] private GameObject[] stars;

        [SerializeField] private GameObject not;

        [SerializeField] private GameObject equip;
        [SerializeField] private TMP_Text equipIndex;

        [SerializeField] private GameObject newMark;
        [SerializeField] private GameObject redMark;

        [SerializeField] private GameObject infoObj;

        [SerializeField] private GameObject infoLevelObj;
        [SerializeField] private TMP_Text infoLevelText;

        [SerializeField] private GameObject infoNameObj;
        [SerializeField] private TMP_Text infoNameText;

        [SerializeField] private GameObject fullDecoObj;
        [SerializeField] private GameObject selectedDecoObj;
        [SerializeField] private TMP_Text notSelectedText;

        [SerializeField] private GameObject empty;
        [Header("Tween")]
        [SerializeField] private float startPos;
        [SerializeField] private float cardNum;

        [SerializeField] private Ease ease;

        [Header("리듬 스탯 관련")] 
        [SerializeField] private GameObject statObj;

        [SerializeField] private TMP_Text decrease;
        [SerializeField] private TMP_Text decreaseScore;
        
        [SerializeField] private TMP_Text bouns;
        [SerializeField] private TMP_Text bounsScore;
        
        [SerializeField] private TMP_Text total;
        [SerializeField] private TMP_Text totalScore;

        Sequence cardSequence;

        public class Params
        {
            public CardGradeType grade;

            public CardSmallView.Params cardParam;

            public bool isEquip;
            public int equipIndex;

            // 꾸미기 선택에서만 사용.
            public bool isSelectedDeco;
            public bool isFullDecoCard;
            public string notSelectedText;

            public bool isNew;
            public bool isRed;

            public InfoType infoType;
            public MyCardSelectPopup.PopupType popupType;

            public string levelText;
            public string nameText;


            public string decoText;
            public string decoScoreText;
            
            public string themeText;
            public string themeScoreText;
            
            public string levelInfoText;
            public string levelInfoScoreText;
            
            
            public string shieldText;
            public string shieldScoreText;
            
            public string criticalText;
            public string criticalScoreText;
            
            public string noteLevelText;
            public string noteLevelScoreText;

        }
        private void Awake()
        {
            string result = string.Empty;

            string input = this.name;
            int cnt = 1;

            // 카드 선택 팝업에서 오류 나서 일단 임시로 주석처리.
            /*
            if (cnt <= input.Length)
                result = input.Substring(input.Length - cnt, cnt);
            startPos = -400.0f + (float.Parse(result) * -200.0f);

         
            MoveEffect.SlideMoveYFadeEffect(cardSequence,this.gameObject, startPos);
            */
        }
        public void refresh(MyCardRowCellView.Params param)
        {
            if (param.cardParam != null)
            {
                this.card.gameObject.SetActive(true);
                this.card.Refresh(param.cardParam);

                if(this.empty != null)
                {
                    this.empty.gameObject.SetActive(false);
                }

                if (param.grade == CardGradeType.None)
                {
                    this.not.gameObject.SetActive(true);          
                    this.equip.gameObject.SetActive(false);
                    this.redMark.gameObject.SetActive(false);
                    this.newMark.gameObject.SetActive(false);
                    this.starObj.gameObject.SetActive(false);

                    if (this.fullDecoObj != null)
                    {
                        this.fullDecoObj.gameObject.SetActive(false);
                    }
                    if (this.selectedDecoObj != null)
                    {
                        this.selectedDecoObj.gameObject.SetActive(false);
                    }
                }
                else
                {
                    this.not.gameObject.SetActive(false);

                    this.starObj.gameObject.SetActive(true);

                    for(int i = 0; i < this.stars.Length; i++)
                    {
                        if(i < (int)param.grade)
                        {
                            this.stars[i].gameObject.SetActive(true);
                        }
                        else
                        {
                            this.stars[i].gameObject.SetActive(false);
                        }
                    }

                    this.newMark.gameObject.SetActive(param.isNew);
                    this.redMark.gameObject.SetActive(param.isRed);

                    if (param.isEquip)
                    {
                        this.equip.gameObject.SetActive(true);
                        this.equipIndex.text = (param.equipIndex + 1).ToString();

                        if (statObj != null && param.popupType == MyCardSelectPopup.PopupType.RhythmMode)
                        {
                            this.statObj.SetActive(true);

                            this.SetStatsInfo(param);
                        }
                    }
                    else
                    {
                        if (statObj != null)
                        {
                            this.statObj.SetActive(false);
                        }

                        this.equip.gameObject.SetActive(false);
                    }

                    if (this.selectedDecoObj != null)
                    {
                        this.selectedDecoObj.gameObject.SetActive(param.isSelectedDeco);
                    }

                    if (param.isFullDecoCard)
                    {
                        if (fullDecoObj != null)
                        {
                            this.fullDecoObj.gameObject.SetActive(true);
                            this.notSelectedText.text = param.notSelectedText;
                        }
                    }
                    else
                    {
                        if (fullDecoObj != null)
                        {
                            this.fullDecoObj.gameObject.SetActive(false);
                        }
                    }
                }


                switch (param.infoType)
                {
                    case InfoType.None:
                        this.infoObj.gameObject.SetActive(false);
                        break;

                    case InfoType.Level:
                        this.infoObj.gameObject.SetActive(true);
                        this.infoLevelObj.gameObject.SetActive(true);
                        this.infoLevelText.text = param.levelText;
                        this.infoNameObj.gameObject.SetActive(false);
                        break;

                    case InfoType.Name:
                        this.infoObj.gameObject.SetActive(true);
                        this.infoLevelObj.gameObject.SetActive(false);
                        this.infoNameObj.gameObject.SetActive(true);
                        this.infoNameText.text = param.nameText;
                        break;
                }
            }
            else
            {
                if (this.empty != null)
                {
                    this.empty.gameObject.SetActive(true);
                }

                this.card.gameObject.SetActive(false);
                this.starObj.gameObject.SetActive(false);
                this.not.gameObject.SetActive(false);
                this.newMark.gameObject.SetActive(false);
                this.redMark.gameObject.SetActive(false);
                this.infoObj.gameObject.SetActive(false);
                this.equip.gameObject.SetActive(false);
                if (this.fullDecoObj != null)
                {
                    this.fullDecoObj.gameObject.SetActive(false);
                }
                if (this.selectedDecoObj != null)
                {
                    this.selectedDecoObj.gameObject.SetActive(false);
                }
            }
        }

        private void SetStatsInfo(MyCardRowCellView.Params param)
        {
            this.decrease.text = param?.shieldText;
            this.bouns.text = param?.criticalText;
            this.total.text = param?.levelInfoText;

            var lifeDecrease = param?.shieldScoreText;
            var decreaseScoreLocale = LocaleController.GetSystemLocale(40104);
            this.decreaseScore.text = decreaseScoreLocale.Replace("{s}", lifeDecrease?.ToString());

            var cardCritical = param?.criticalScoreText;
            var plusScoreLocale = LocaleController.GetSystemLocale(40106);
            this.bounsScore.text = plusScoreLocale.Replace("{c}", cardCritical?.ToString());

            var cardBonus = param?.levelInfoScoreText;
            var totalLevelLocale = LocaleController.GetSystemLocale(40108);
            this.totalScore.text = totalLevelLocale.Replace("{v}", cardBonus?.ToString());
        }
        
        public void OnCard(GameObject go)
        {
            Debug.Log("######### OnCard #########");
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Item, go);
        }
    }
}
