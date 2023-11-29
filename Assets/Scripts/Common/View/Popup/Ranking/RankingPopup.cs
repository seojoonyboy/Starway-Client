using System;
using System.Collections.Generic;
using Assets.Scripts.Particle;
using Snowballs.Client.Model;
using UnityEngine;

using EnhancedUI.EnhancedScroller;
using Snowballs.Network.Dto;
using DG.Tweening;
using NaughtyAttributes;
using TMPro;

public class RankingPopup : Popup, IEnhancedScrollerDelegate
{
    private List<Item> _data;
    public float cellViewSize;
 
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("로비->랭킹 버튼 클릭시 // 랭킹 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("RankingItem을 사용 해 같이 수정 해야 합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;

    [SerializeField] private RankingItemView myRankView;
    [SerializeField] private GameObject sceneAppearEffectImage;                 //SWAT
    [SerializeField] private GameObject blur;                                   //SWAT
    [SerializeField] private TextMeshProUGUI overallRanking;                    //SWEB
    //[SerializeField] private GameObject blur;


    public static RankPlayerDto _player = null;
    public new class Params : Popup.Params
    {
        public RankDto rankDto;
    }
    
    private void Start()
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                break;
            
            default:
                //MoveEffect.PopupFadeEffect(sceneAppearEffectImage,1f);
                break;
        }
    }
    
    public override void OnOpen()
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                this.InitLocalizeTextSettings();
                break;

            default:
                this.InitLocalizeTextSettings();
                break;
        }


        base.OnOpen();
        
        scroller.Delegate = this;
        this.LoadData();
    }

    private void LoadData()
    {
        Params pB = this.paramBuffer as RankingPopup.Params;
        
        //내 랭킹
        var player = pB.rankDto.player;

        _player = player;

        Item myItem = new Item();
        myItem.no = player.no;
        myItem.nickName = player.name;
        myItem.rankNum = player.rank;
        if (player.stage > 0)
        {
            myItem.level = player.stage;
        }
        else
        {
            myItem.level = 1;
        }
        myItem.starWayScore = player.challenge;
        myItem.profileCode = player.profile;
        myItem.myRankNum = false;
        myItem.myRankBG = true;
        
        this.myRankView.SetData(myItem, this);

        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                this.overallRanking.text = LocaleController.GetSystemLocale(40001);       
                break;
        }
        
        //1 ~ 100 랭킹 정보
        _data = new List<Item>();
        var players = pB.rankDto.players;
        if (players != null)
        {
            if(players.Length > 10)
            {
                switch (CommonProcessController.GetNameString())
                {
                    case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                        break;
                    
                    default:
                        if(blur != null) blur.gameObject.SetActive(true);
                        break;
                }
            }
            for (int i = 0; i < players.Length; i++)
            {
                Item otherPlayerItem = new Item();
                otherPlayerItem.no = players[i].no;                
                otherPlayerItem.nickName = players[i].name;               
                otherPlayerItem.rankNum = players[i].rank;
                otherPlayerItem.starWayScore = players[i].challenge;       //도전모드(스타웨이) 레벨
                otherPlayerItem.level = players[i].stage;
                otherPlayerItem.profileCode = players[i].profile;
                if (otherPlayerItem.nickName == myItem.nickName)
                {
                    otherPlayerItem.myRankNum = true;
                    otherPlayerItem.myRankBG = true;
                }
                else
                {
                    otherPlayerItem.myRankNum = false;
                    otherPlayerItem.myRankBG = false;
                }
                _data.Add(otherPlayerItem);                
            }
        }
        
        this.scroller.ReloadData();
    }

    private void InitLocalizeTextSettings()
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
            case CommonProcessController.IKONINFO:
                if (GameStorage.PlayerStorage.Locale == "jp" || GameStorage.PlayerStorage.Locale == "en")
                {
                    this.overallRanking.fontSize = 30;
                }
                else
                {
                    this.overallRanking.fontSize = 46;
                }
                break;
        }        
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return _data.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return cellViewSize;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        // first, we get a cell from the scroller by passing a prefab.
        // if the scroller finds one it can recycle it will do so, otherwise
        // it will create a new cell.
        RankingItemView cellView = scroller.GetCellView(cellViewPrefab) as RankingItemView;
        
        // set the name of the game object to the cell's data index.
        // this is optional, but it helps up debug the objects in
        // the scene hierarchy.
        cellView.name = "Cell " + dataIndex.ToString();

        // in this example, we just pass the data to our cell's view which will update its UI
        cellView.SetData(_data[dataIndex], this);

        // return the cell to the scroller
        return cellView;
    }

    public override void Close()
    {
        base.Close();

        DOTween.Kill("popupFade");
    }

    public class Item
    {
        public Int64 no;
        public string nickName;
        public Int32 rankNum;
        public Int32? starWayScore;
        public Int32 level;
        public Int32 profileCode;
        public bool myRankNum;
        public bool myRankBG;
    }
}
