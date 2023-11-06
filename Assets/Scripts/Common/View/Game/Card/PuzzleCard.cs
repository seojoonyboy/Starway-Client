using System;
using Snowballs.Client.Ext.Event;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.View;

using NaughtyAttributes;
using Snowballs.Client.Scene;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;

namespace Snowballs.Client.Controller
{
    public partial class PuzzleCard : MonoBehaviour
    {
        #region Info
        [Space(10)]
        [Header("카드 설명")]
        [Space(10)]
        [InfoBox("퍼즐 카드 제어를 담당합니다.")]
        [HorizontalLine(color: EColor.Red)]
        [Header("특이 사항")]
        [Space(10)]
        [InfoBox("카드 자체 수정은 하위 CardSmall 프리팹 내부에서 해주세요." +
                 "\n스킬 아이콘은 Skill 하위 Icon을 수정하면 됩니다.",EInfoBoxType.Warning)]
        [HorizontalLine(color: EColor.Blue)]
        [Space(20)]
        #endregion
        
        [SerializeField] private CardSmallView cardSmallView;
        
        [Tooltip("우측 하단에 표시되는 카드 스킬 패턴 이미지")]
        [SerializeField] private RawImage skillIconImage;
        [SerializeField] private RectTransform skillParentRect;
        
        [Tooltip("인게임 카드 사용 가능 상태가 된 경우 사용되는 Glow Particle Effect")]
        [SerializeField] private GameObject skillCardParticleObj;

        [SerializeField] private Texture2D emptySlotBackground;         //빈 슬롯 배경 이미지
        
        public int CardIndex { get; set; } = 0;
        public CardSmallView CardView => this.cardSmallView;

        [SerializeField] private Button _buttonComp;
        public Button ButtonComp => this._buttonComp;
        
        private Action<GameObject, IngameParams> onClick;
        private InGameController inGameController;
        private string cardSkillDesc;
        
        [SerializeField] private GameObject cardGlowObj;

        [SerializeField] protected RawImage background;

        private IngameParams _params;        

        public class Params
        {
            public int cardIndex;
            public int? cardSkillCode;

            public bool showCardSkillIcon;
            public CardSkillSetSon cardSkillSetSon = null;
            
            public CardSmallView.Params cardViewParams;
            public Texture2D skillIconTexture;
        }

        public class IngameParams : Params
        {
            public InGameController ingameController;
            
            public Action<GameObject, IngameParams> onClick = null;
            
            public string cardSkillDesc;
            
            public GameObject hitPrefab = null;
            public GameObject tailPrefab = null;
            public GameObject flashPrefab = null;
            
            public Texture2D skillBlockTexture;                     //스킬 블록의 텍스쳐
            public Texture2D skillIconTexture;                      //카드 좌측 하단의 스킬 아이콘 텍스쳐
            public Texture2D skillBlockBeforeRemoveEffectTexture;   //블록 제거 직전 깜빡이는 효과 텍스쳐
            
            public Transform cardTransform;
            
            public GameObject blockGlowPrefab;            
        }

        public enum State
        {
            None=0,
            Puzzle,
            Score,
        }
        
        public void OnRefresh(Params p, State isBeforeState=State.None)
        {
            this.CardIndex = p.cardIndex;
            this.cardSmallView.OnRefresh(p.cardViewParams);

            this.skillIconImage.gameObject.SetActive(p.showCardSkillIcon);
            
            if (p.showCardSkillIcon)
            {
                this.SetSkillIcon(p.cardSkillSetSon);
            }

            var cardSmallViewRect = this.cardSmallView.GetComponent<RectTransform>();
            var emptySlotRect = this.background.GetComponent<RectTransform>();
            var skillIconRect = this.skillIconImage.GetComponent<RectTransform>();
            
            switch (isBeforeState)
            {
                case State.None:
                    background.gameObject.SetActive(false);
                    break;
                case State.Puzzle:
                    background.gameObject.SetActive(p.cardSkillSetSon == null);
                    this.ButtonComp.onClick.AddListener(ClickBeforeStartCard);
                    
                    cardSmallViewRect.localScale = Vector3.one;
                    emptySlotRect.localScale = Vector3.one;
                    this.skillParentRect.localScale = Vector3.one;
                    skillIconRect.sizeDelta = new Vector2(80f, 80f);
                    
                    break;
                case State.Score:
                    background.gameObject.SetActive(p.cardSkillSetSon == null);
                    this.ButtonComp.onClick.AddListener(ClickScoreStartCard);

                    cardSmallViewRect.localScale = Vector3.one * 1.2f;
                    emptySlotRect.localScale = Vector3.one * 1.2f;
                    this.skillParentRect.localScale = Vector3.one * 1.2f;
                    skillIconRect.sizeDelta = new Vector2(100f, 100f);
                    
                    break;
                    
            }
        }
        
        public void OnRefresh(IngameParams p)
        {
            PuzzleCard.Params _p = p as PuzzleCard.Params;
            this.OnRefresh(_p);

            this.inGameController = p.ingameController;
            this.onClick = p.onClick;
            this._params = p;
            
            this.ButtonComp.onClick.AddListener(() =>
            {
                ClickButtonEvent(InGameController.isScoreModeSelected);
            });
            
            this.AddCardListeners();
        }

        private void SetSkillIcon(CardSkillSetSon cardSkillSetSon)
        {
            CardSkill cardSkill = cardSkillSetSon.GetCardSkillBySkillType();

            string localeAddress = SBDataSheet.Instance
                .CardExtraResource[cardSkill.IconImage]
                .Address;
            string fileAddress = AssetPathController.PATH_FOLDER_ASSETS + localeAddress;
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, fileAddress);
            TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
            {
                if (boolRes)
                {
                    this.skillIconImage.texture = texture;
                }
            });
        }
        
        private void ClickButtonEvent(bool scoreModeSelected)
        {
            if (!scoreModeSelected)
            {
                if (!DOTween.IsTweening(this.transform) && !this.transform.parent.name.Contains("Highlight"))
                {
                    this.transform.DOPunchScale(
                        new Vector3(0.2f, -0.2f, -0.2f),
                        0.2f,
                        1,
                        0.2f);
                }
            }
        
            if(this.IsUsed) return;                              
            if(!this.inGameController.CanSkillActive) return;

            if ((!scoreModeSelected && inGameController.StageController.isIdling) || scoreModeSelected)
            {
                this.onClick?.Invoke(gameObject, this._params);
            }
            if (scoreModeSelected) this.IsUsed = true;
        }

        private void ClickBeforeStartCard()
        {
            MyCardScene.myCardForcedState = MyCardScene.ViewState.ClickCard;
            BroadcastTunnel<string, int>.Notify("com.snowballs.SWAT.BeforeStartScoreModeDetailPopup", 0);
            
            SceneController.OpenScene(SceneController.Scene.MyCard,(() => { }));
        }
        private void ClickScoreStartCard()
        {
            MyCardScene.myCardForcedState = MyCardScene.ViewState.ClickScoreCard;
            
            BroadcastTunnel<string, int>.Notify("com.snowballs.SWAT.BeforeStartScoreModeDetailPopup", 0);
            SceneController.OpenScene(SceneController.Scene.MyCard,(() => { }));
        }
    }

    //퍼즐 인게임 카드 관련 [함수, 변수]
    public partial class PuzzleCard
    {
        private bool _isUsed = false;
        public bool IsUsed
        {
            get
            {
                return this._isUsed;
            }
            set
            {
                SBDebug.Log("Card 사용");
                this._isUsed = value;
            }
        }
        
        public void AddCardListeners()
        {
            BroadcastTunnel<string, int>.Add("com.snowballs.UseSkillCard", this.OnCardSkillUse);
            BroadcastTunnel<string, int>.Add("com.snowballs.CancelSkillCard", this.OnCancelCardSkill);
        }

        private void OnCancelCardSkill(int cardSlotIndex)
        {
            if (cardSlotIndex != this.CardIndex) return;
            
        }

        private void OnCardSkillUse(int cardSlotIndex)
        {
            if (cardSlotIndex == this.CardIndex)
            {
                DeActiveGlowEffect();
            
                if (!InGameController.isScoreModeSelected)
                {
                    this.GrayCard();                    
                }
            }
        }

        /// <summary>
        /// 인게임 빈카드 세팅
        /// </summary>
        public void SetEmptyCard()
        {
            this.cardSmallView.SetEmptyCardFormat(this.emptySlotBackground);
            background.gameObject.SetActive(true);
            background.texture = this.emptySlotBackground;
        }

        public void RemoveCardListeners()
        {
            BroadcastTunnel<string, int>.Remove("com.snowballs.UseSkillCard", this.OnCardSkillUse);
            BroadcastTunnel<string, int>.Remove("com.snowballs.CancelSkillCard", this.OnCancelCardSkill);
        }

        private void OnDestroy()
        {
            this.RemoveCardListeners();
        }
        
        public void SetUsedState()
        {
            this.IsUsed = true;
        }
        
        public void ActiveGlowEffect()
        {
            if(this.cardGlowObj == null) return;
        
            this.cardGlowObj.SetActive(true);
        }

        private void DeActiveGlowEffect()
        {
            if(this.cardGlowObj == null) return;
        
            this.cardGlowObj.SetActive(false);
        }

        private void GrayCard()
        {
            if(this == null) return;

            this.skillIconImage.material = inGameController.MaterialGrey;
            this.cardSmallView.SetGrayCard(inGameController.MaterialGrey);
        }
        
        public string GetCardSkillDesc()
        {
            return this.cardSkillDesc;
        }
        
        public void SetAvailableState()
        {
            var clipInfo = GetComponent<Animator>().GetCurrentAnimatorClipInfo(0);
        
            if(clipInfo.Length == 0) return;
            if (clipInfo[0].clip.name != "Glow")
            {
                GetComponent<Animator>().Play("Glow");
            }
        }

        public void SetUnavailableState()
        {
            var clipInfo = GetComponent<Animator>().GetCurrentAnimatorClipInfo(0);
        
            if(clipInfo.Length == 0) return;
            if (clipInfo[0].clip.name != "Default")
            {
                GetComponent<Animator>().Play("Default");
            }
        }
    }
}
