using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Network.Dto;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View.Lobby
{
    public class RhythmLobbyMusicCellView : View
    {
        public enum EVENT
        {
            Click,
            Favorite,
        }
        
        // 더미..
        public class Params
        {
            public int code;
            public string data;
            public AudioClip previewMusic;
            public Sprite image;
            public string title;
            public int backgroundtype;
            public int level;
            public int alumCode;
            public string levelName;
            public int isfavorite;
            public RhythmLobbyMusicView view;
            public RhythmLeaderCardsGrade songRrade;
        }

        [SerializeField] private GameObject mainIcon;
        public GameObject MainIcon => this.mainIcon;

        public AudioSource preview;

        public GameObject selectSong;
        public GameObject ranking;

        public TextMeshProUGUI rankText;
        public TextMeshProUGUI musicTitle;

        [SerializeField] private GameObject playListOff;
        [SerializeField] private GameObject playListOn;

        [SerializeField] private Image[] claerDiffculty;
        [SerializeField] private Sprite[] isClaer;


        public RhythmLobbyMusicView musicView;

        public GameObject mvImage;

        //public GameObject lockIcon;

        private Params musicData;

        public bool action;

        public int difficulty;

        // 데이터 인덱스 일단 더미
        private int mItemDataIndex = -1;
        public int di => mItemDataIndex;

        public int idCode;

        public int bgType;

        public int albumSong;

        public string difficultyName;

        public GameObject BG;

        public void SetData(Params data, int itemIndex)
        {
            musicData = data;
            mItemDataIndex = itemIndex;
            preview.clip = data.previewMusic;            
            MainIcon.GetComponent<Image>().sprite = data.image;
            musicTitle.text = data.title;
            idCode = data.code;
            bgType = data.backgroundtype;
            difficulty = data.level;
            difficultyName = data.levelName;
            albumSong = data.alumCode;
            if(data.isfavorite == 1) action = true;
            else action = false;
            musicView = data.view;
            if(musicView != null)
            {
                initFavorite();
            }
            
            if(bgType == 1 || bgType == 99) mvImage.SetActive(true);
            else mvImage.SetActive(false);

            rankText.text = data.songRrade.ToString();

            claerDiffculty[0].gameObject.SetActive(0 <= difficulty - 1);
            claerDiffculty[1].gameObject.SetActive(1 <= difficulty - 1);
            claerDiffculty[2].gameObject.SetActive(2 <= difficulty - 1);
            claerDiffculty[3].gameObject.SetActive(3 <= difficulty - 1);

        }
              
        public void OnClick(GameObject go)
        {
            this.DoEvent(EVENT.Click, go);
        }

        public void OnSelectSong(GameObject go)
        {
            this.DoEvent(EVENT.Click, go);
        }

        public void OnSongRanking(GameObject go)
        {            
            RhythmRankingPopup.Params param = new RhythmRankingPopup.Params();
            param.headerText = "랭킹";
            param.songTitleText = musicTitle.text;
            param.RhythmAlbumSong = albumSong;
            param.difficultyLock = difficulty;
            Popup.Load("Rhythm/RhythmRankingPopup", param, (popup, result) => { });
        }

        void initFavorite()
        {
            if (musicView.musicFavorite[idCode] == 0)
            {
                playListOff.SetActive(true);
                playListOn.SetActive(false);
            }
            else
            {
                playListOff.SetActive(false);
                playListOn.SetActive(true);
            }
        }

        public void OnPlayList()
        {
            action = !action;
            playListOff.SetActive(!action);
            playListOn.SetActive(action);            
            //SonPlayerSubDto sonPlayerSubDto;
            //sonPlayerSubDto.rhythmFavorite
            //GameStorage.PlayerStorage.PlayerSubDto.rhythmFavorite;

            var networkManager = GameScene.Instance.NetworkManager;

            //if (action) GameStorage.PlayerStorage.rhythmFavorite.Add(idCode);
            //else GameStorage.PlayerStorage.rhythmFavorite.Remove(idCode);

            //지정은 1 해제는 0
            CodeValueDto codeValue = null;
            if(playListOn.activeSelf) codeValue = new CodeValueDto(idCode, 1);
            else codeValue = new CodeValueDto(idCode, 0);


            RequestDto<CodeValueDto> requestDto = new RequestDto<CodeValueDto>(0, codeValue, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            networkManager.SetRhythmFavorite(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    Debug.Log("코드 : " + response.code);
                }
            });
            if(musicView.musicFavorite[idCode] == 0)
            {
                musicView.musicFavorite.Remove(idCode);
                musicView.musicFavorite.Add(idCode, 1);
                PlayerPrefs.SetInt(idCode.ToString() + "value", 1);
            }
            else
            {
                musicView.musicFavorite.Remove(idCode);
                musicView.musicFavorite.Add(idCode, 0);
                PlayerPrefs.SetInt(idCode.ToString() + "value", 0);
            }            

        }

        public void Refresh(Params data, int itemIndex)
        {
            musicData = data;
            mItemDataIndex = itemIndex;
            preview.clip = null;
        }
    }
}
