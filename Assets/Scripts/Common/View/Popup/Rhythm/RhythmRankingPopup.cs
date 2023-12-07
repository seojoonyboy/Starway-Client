using EnhancedUI.EnhancedScroller;
using NaughtyAttributes;
using Snowballs.Client.Model;
using Snowballs.Client.Type;
using Snowballs.Network.Dto;
using Snowballs.Sheets.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RhythmRankingPopup : Popup, IEnhancedScrollerDelegate
{

    private List<Item> _data;
    public float cellViewSize;
    private int code;

    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("리듬 로비->곡 랭킹 버튼 클릭시 // 랭킹 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("RankingItem을 사용 해 같이 수정 해야 합니다.", EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]

    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;
    //[SerializeField] private RankingItemView myRankView;
    [SerializeField] private RhythmRankingItemView myRankView;

    [SerializeField] private TextMeshProUGUI songTitle;
    [SerializeField] private RawImage albumImage;
    [SerializeField] private GameObject[] normalOnOff;
    [SerializeField] private GameObject[] hardOnOff;
    [SerializeField] private GameObject[] veryHardOnOff;
    [SerializeField] private TextMeshProUGUI overallRanking;
    
    //[SerializeField] private Sprite[] albumBG;

    public static RhythmRankPlayerDto _player = null;
    public new class Params : Popup.Params
    {
        public string headerText;
        public string songTitleText;
        public int RhythmAlbumSong;
        public int difficultyLock;
        public int musicCode;
        public RhythmRankDto rhythmRankDto;
        public WWWFile.DownloadPath texture;
    }

    public override void OnOpen()
    {
        Params pB = (Params)this.paramBuffer;
        this.headerText.text = pB.headerText;
        this.songTitle.text = pB.songTitleText;
        albumImage.SetTexture(pB.texture,true);
        code = pB.musicCode;

        //InitDifficulty(pB);
        scroller.Delegate = this;
        LoadData(pB);
        InitLocalizeTextSettings();
        OnDifficulty(GameStorage.RhythmDifficulty - 1);
    }

    public class Item
    {
        public string nickName;
        public RhythmLeaderCardsGrade grade;
        public int rank;
        public int score;
        public Int32 profileCode;
        public bool myRankBG;
        public bool myRankNum;
        public Int64 no;
        public Int32 rankNum;
    }

    public void OnDifficulty(int number)
    {
        Params pB = (Params)this.paramBuffer;
        switch (number)
        {
            case 0:               
                GameStorage.RhythmCode = code;
                GameStorage.RhythmDifficulty = 1;
                normalOnOff[0].SetActive(true);
                normalOnOff[1].SetActive(false);
                hardOnOff[0].SetActive(false);
                hardOnOff[1].SetActive(true);
                veryHardOnOff[0].SetActive(false);
                veryHardOnOff[1].SetActive(true);
                LoadData(pB);
                break;
            case 1:               
                GameStorage.RhythmCode = code;
                GameStorage.RhythmDifficulty = 2;
                normalOnOff[0].SetActive(false);
                normalOnOff[1].SetActive(true);
                hardOnOff[0].SetActive(true);
                hardOnOff[1].SetActive(false);
                veryHardOnOff[0].SetActive(false);
                veryHardOnOff[1].SetActive(true);
                LoadData(pB);
                break;
            case 2:               
                GameStorage.RhythmCode = code;
                GameStorage.RhythmDifficulty = 3;
                normalOnOff[0].SetActive(false);
                normalOnOff[1].SetActive(true);
                hardOnOff[0].SetActive(false);
                hardOnOff[1].SetActive(true);
                veryHardOnOff[0].SetActive(true);
                veryHardOnOff[1].SetActive(false);
                LoadData(pB);
                break;
            case 3:                
                GameStorage.RhythmCode = code;
                GameStorage.RhythmDifficulty = 4;
                normalOnOff[0].SetActive(false);
                normalOnOff[1].SetActive(true);
                hardOnOff[0].SetActive(false);
                hardOnOff[1].SetActive(true);
                veryHardOnOff[0].SetActive(false);
                veryHardOnOff[1].SetActive(true);
                LoadData(pB);
                break;
        }
    }

    void LoadData(Params pB)
    {
        RhythmRankPlayerDto player = null;
        RhythmRankPlayerDto[] players = null;

        if (pB.rhythmRankDto.difficulty.Length > 0)
        {
            for (int i = 0; i < pB.rhythmRankDto.difficulty.Length; i++)
            {
                if (pB.rhythmRankDto.difficulty[i].difficult == GameStorage.RhythmDifficulty)
                {
                    player = pB.rhythmRankDto.difficulty[i].player;
                    players = pB.rhythmRankDto.difficulty[i].players;
                    break;
                }
            }
        }

        _player = player;
        Item myItem = new Item();

        myItem.no = player.no;
        myItem.nickName = player.name;
        myItem.grade = (RhythmLeaderCardsGrade)player.grade;
        myItem.score = player.score;
        myItem.profileCode = player.profile;
        myItem.rankNum = player.rank;
        myItem.myRankNum = true;
        myItem.myRankBG = true;

        this.myRankView.SetData(myItem, this);

        _data = new List<Item>();
        if (players != null)
        {
            for (int i = 0; i < players.Length; i++)
            {
                Item otherPlayerItem = new Item();
                otherPlayerItem.no = players[i].no;
                otherPlayerItem.nickName = players[i].name;
                otherPlayerItem.rankNum = players[i].rank; // 랭킹에 대한 순위
                otherPlayerItem.grade = (RhythmLeaderCardsGrade)players[i].grade;       //클리어한 등급
                otherPlayerItem.score = players[i].score; // 클리어한 최고 높은 점수
                otherPlayerItem.profileCode = players[i].profile;
                //if (otherPlayerItem.nickName == myItem.nickName)
                //{
                //    otherPlayerItem.myRankNum = true;
                //    otherPlayerItem.myRankBG = true;
                //}
                //else
                //{
                //    otherPlayerItem.myRankNum = false;
                //    otherPlayerItem.myRankBG = false;
                //}
                _data.Add(otherPlayerItem);
            }
        }

        this.scroller.ReloadData();
    }

    private void InitLocalizeTextSettings()
    {
        this.overallRanking.text = LocaleController.GetSystemLocale(40003);
        //switch (CommonProcessController.GetNameString())
        //{
        //    case CommonProcessController.KWONEUNBIINFO:
        //    case CommonProcessController.IKONINFO:
        //        if (GameStorage.PlayerStorage.Locale == "jp" || GameStorage.PlayerStorage.Locale == "en")
        //        {
        //            this.overallRanking.fontSize = 30;
        //        }
        //        else
        //        {
        //            this.overallRanking.fontSize = 46;
        //        }
        //        break;
        //}
        this.headerText.text = LocaleController.GetSystemLocale(40003);
    }

    //void InitDifficulty(Params pB)
    //{
    //    //difficulty[0].gameObject.SetActive((0 <= pB.difficultyLock - 1));                
    //}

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
        RhythmRankingItemView cellView = scroller.GetCellView(cellViewPrefab) as RhythmRankingItemView;

        // set the name of the game object to the cell's data index.
        // this is optional, but it helps up debug the objects in
        // the scene hierarchy.
        cellView.name = "Cell " + dataIndex.ToString();

        // in this example, we just pass the data to our cell's view which will update its UI
        cellView.SetData(_data[dataIndex], this);

        // return the cell to the scroller
        return cellView;
    }
}
