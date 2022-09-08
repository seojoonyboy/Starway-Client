using System;

using com.snowballs.SWHJ.client.view;

using UnityEngine;
using UnityEngine.UI;

public class IngameCardSmallView : CardView
{
    [SerializeField] private RawImage skillIcon;
    [SerializeField] private Button buttonComp;
    
    private CardView.Params cardViewBaseParam;
    
    private Action<Params> onClick;
    private Params _params;

    public Button ButtonComp => this.buttonComp;
    
    //게임중 한번만 사용할 수 있음
    public bool isUsed = false;
    
    [SerializeField] private Texture2D defaultBg;
    public new class Params : Popup.Params
    {
        public int? skillCode;

        public CardView.Params cardViewBaseParam;
        
        public GameObject hitPrefab;
        public GameObject tailPrefab;
        public GameObject flashPrefab;

        public RawImage skillIcon;
        
        public Texture2D skillIconTexture;
        
        public Transform cardTransform;
        
        public Action<Params> onClick;
    }

    public void Refresh(Params p)
    {
        base.Refresh();

        this._params = p;
        this.cardViewBaseParam = p.cardViewBaseParam;
        
        this.onClick = p.onClick;
        
        this.skillIcon.texture = p.skillIconTexture;

        buttonComp.onClick.AddListener(() =>
        {
            if(this.isUsed) return;
            
            this.isUsed = true;
            this.onClick?.Invoke(this._params);
        });
        
        if ((!this.background.gameObject.activeSelf))
        {
            this.background.gameObject.SetActive(true);
            this.background.gameObject.transform.localScale = new Vector3(0.33f, 0.33f, 0.33f);
            this.background.texture = this.defaultBg;
        }

        _params.skillIcon = this.skillIcon;
        this.isUsed = false;
    }
    
    public void SetEmptySlot()
    {
        this.artist.enabled = false;
        this.border.enabled = false;
        this.decoration.enabled = false;
        this.LT.enabled = false;
        this.RT.enabled = false;
        this.LB.enabled = false;
        this.RB.enabled = false;
        this.skillIcon.enabled = false;
            
        this.background.gameObject.SetActive(true);
        this.background.gameObject.transform.localScale = new Vector3(0.33f, 0.33f, 0.33f);
        this.background.texture = this.defaultBg;
    }
    
    public void SetAvailableState()
    {
        this.buttonComp.interactable = true;
    }

    public void SetUnavailableState()
    {
        this.buttonComp.interactable = false;
    }
}
