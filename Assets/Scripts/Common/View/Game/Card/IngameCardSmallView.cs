using System;

using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Ext.Event;
using DG.Tweening;
using Snowballs.Sheets.Data;
using UnityEngine;
using UnityEngine.UI;

public class IngameCardSmallView : CardView
{
    [SerializeField] private RawImage skillIcon;
    [SerializeField] private Button buttonComp;

    public RawImage SkillIcon => this.skillIcon;
    
    private CardView.Params cardViewBaseParam;
    
    private Action<GameObject, Params> onClick;
    private Params _params;
    private int cardSlotIndex;

    public Button ButtonComp => this.buttonComp;

    private InGameController inGameController;
    private string cardSkillDesc;
    
    //게임중 한번만 사용할 수 있음
    public bool isUsed = false;
    
    [SerializeField] private DOTweenAnimation bounceAnimation;
    [SerializeField] private Texture2D defaultBg;

    [SerializeField] private GameObject cardGlowObj;
    
    public new class Params : Popup.Params
    {
        public InGameController ingameController;
        
        public int cardSlotIndex;
        public int? cardSkillCode;                              //CardSkill Table의 Code 값
        public CardSkillSetSon cardSkillSet;                       //CardSkillSet Table의 해당 Raw
        public string cardSkillDesc;
        
        public Texture2D skillBlockTexture;                     //스킬 블록의 텍스쳐
        public Texture2D skillIconTexture;                      //카드 좌측 하단의 스킬 아이콘 텍스쳐
        public Texture2D skillBlockBeforeRemoveEffectTexture;   //블록 제거 직전 깜빡이는 효과 텍스쳐
        
        public CardView.Params cardViewBaseParam;
        
        public GameObject blockGlowPrefab;

        public RawImage skillIcon;

        public Transform cardTransform;
        
        public Action<GameObject, Params> onClick;
    }

    public void Refresh(Params p)
    {
        base.Refresh();

        this._params = p;
        this.cardSlotIndex = p.cardSlotIndex;
        
        this.cardViewBaseParam = p.cardViewBaseParam;
        this.cardSkillDesc = p.cardSkillDesc;
        
        this.onClick = p.onClick;

        this.skillIcon.texture = p.skillIconTexture;

        buttonComp.onClick.AddListener(() =>
        {
            ClickButtonEvent(InGameController.isScoreModeSelected);
        });
        
        if ((!this.background.gameObject.activeSelf))
        {
            this.background.gameObject.SetActive(true);
            this.background.gameObject.transform.localScale = new Vector3(0.33f, 0.33f, 0.33f);
            this.background.texture = this.defaultBg;
        }

        _params.cardTransform = transform;
        _params.skillIcon = this.skillIcon;
        this.isUsed = false;
        this.inGameController = p.ingameController;
        
        BroadcastTunnel<string, int>.Add("com.snowballs.UseSkillCard", this.OnCardSkillUse);
        BroadcastTunnel<string, int>.Add("com.snowballs.CancelSkillCard", this.OnCancelCardSkill);
    }

    private void OnCancelCardSkill(int cardSlotIndex)
    {
        if (cardSlotIndex == this._params.cardSlotIndex)
        {
            this.CancelGrayCard();
        }
    }

    private void OnCardSkillUse(int cardSlotIndex)
    {
        if (cardSlotIndex == this._params.cardSlotIndex)
        {
            DeActiveGlowEffect();
            
            if (!InGameController.isScoreModeSelected)
            {
                this.GrayCard();
            }
        }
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
        
        if(this.isUsed) return;                              
        if(!this.inGameController.CanSkillActive) return;

        if ((!scoreModeSelected && inGameController.StageController.isIdling) || scoreModeSelected)
        {
            this.onClick?.Invoke(gameObject, this._params);
        }
        if (scoreModeSelected) this.isUsed = true;
    }
    
    public CardSkillSetSon GetCardSkillSetSon()
    {
        return this._params?.cardSkillSet;
    }
    
    public void SetEmptySlot()
    {
        this.artist.enabled = false;
        this.backgroundSub.enabled = false;
        this.decoration.enabled = false;
        this.LT.enabled = false;
        this.RT.enabled = false;
        this.LB.enabled = false;
        this.RB.enabled = false;
        this.skillIcon.enabled = false;
            
        this.background.gameObject.SetActive(true);
        this.background.texture = this.defaultBg;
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

    //일반 모드인 경우 사용함
    public void SetUsedState()
    {
        this.isUsed = true;
    }

    private void GrayCard()
    {
        if(this == null) return;
        
        this.skillIcon.material = this.inGameController.MaterialGrey;
        this.background.material = this.inGameController.MaterialGrey;
        this.backgroundSub.material = this.inGameController.MaterialGrey;
        this.artist.material = this.inGameController.MaterialGrey;
        this.decoration.material = this.inGameController.MaterialGrey;
        this.LT.material = this.inGameController.MaterialGrey;
        this.RT.material = this.inGameController.MaterialGrey;
        this.LB.material = this.inGameController.MaterialGrey;
        this.RB.material = this.inGameController.MaterialGrey;
    }

    private void CancelGrayCard()
    {
        if(this == null) return;
        
        this.skillIcon.material = null;
        this.background.material = null;
        this.backgroundSub.material = null;
        this.artist.material = null;
        this.decoration.material = null;
        this.LT.material = null;
        this.RT.material = null;
        this.LB.material = null;
        this.RB.material = null;
    }

    public string GetCardSkillDesc()
    {
        return this.cardSkillDesc;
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
}
