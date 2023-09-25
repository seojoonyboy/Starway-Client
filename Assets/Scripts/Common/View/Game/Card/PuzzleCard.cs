using com.snowballs.SWHJ.Ext.Event;
using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.View;

using NaughtyAttributes;
using UnityEngine.Serialization;

namespace Snowballs.Client.Controller
{
    public partial class PuzzleCard : MonoBehaviour
    {
        #region Info
        [Space(10)]
        [Header("카드 설명")]
        [Space(10)]
        [InfoBox("퍼즐 인게임 카드 제어를 담당합니다.")]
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
        
        [Tooltip("인게임 카드 사용 가능 상태가 된 경우 사용되는 Glow Particle Effect")]
        [SerializeField] private GameObject skillCardParticleObj;

        [SerializeField] private Texture2D emptySlotBackground;         //빈 슬롯 배경 이미지
        
        public int CardIndex { get; set; } = 0;
        public CardSmallView CardView => this.cardSmallView;
        
        public class Params
        {
            public int cardIndex;
            public int? cardSkillCode;

            public bool showCardSkillIcon;
            
            public CardSmallView.Params cardViewParams;
            public Texture2D skillIconTexture;

            public GameObject hitPrefab = null;
            public GameObject tailPrefab = null;
            public GameObject flashPrefab = null;
        }
        
        public void OnRefresh(Params p)
        {
            this.cardSmallView.OnRefresh(p.cardViewParams);

            if (p.showCardSkillIcon)
            {
                this.skillIconImage.gameObject.SetActive(true);
                this.skillIconImage.texture = p.skillIconTexture;
            }
            else
            {
                this.skillIconImage.gameObject.SetActive(false);
            }
        }
        
        public void OnClickCard()
        {
            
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
            if (cardSlotIndex != this.CardIndex) return;
            
        }

        /// <summary>
        /// 인게임 빈카드 세팅
        /// </summary>
        public void SetEmptyCard()
        {
            this.cardSmallView.SetEmptyCardFormat(this.emptySlotBackground);
        }

        public void RemoveCardListeners()
        {
            BroadcastTunnel<string, int>.Remove("com.snowballs.UseSkillCard", this.OnCardSkillUse);
            BroadcastTunnel<string, int>.Remove("com.snowballs.CancelSkillCard", this.OnCardSkillUse);
        }

        private void OnDestroy()
        {
            this.RemoveCardListeners();
        }
    }
}
