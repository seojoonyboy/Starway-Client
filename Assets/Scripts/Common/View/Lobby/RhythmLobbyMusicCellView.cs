using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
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
            Select,
        }
        
        // 더미..
        public class Params
        {
            public int code;
            public string data;
            public AudioClip previewMusic;
            public Sprite image;
            public string title;            
            public bool MV;
            public bool Normal;
            public bool Stage;
            public int level;
            public int alumCode;
            public string levelName;
            public int isfavorite;
            public RhythmLobbyMusicView view;
            public RhythmLeaderCardsGrade songRrade;
            public bool favorite;
            public int highScore;
            public List<int> clearCount;
        }

        [SerializeField] private GameObject mainIcon;
        public GameObject MainIcon => this.mainIcon;        

        public GameObject selectSong;
        public GameObject ranking;

        //public TextMeshProUGUI rankText;
        public TextMeshProUGUI musicTitle;
        public TextMeshProUGUI highScorText;

        [SerializeField] private GameObject playListOff;
        [SerializeField] private GameObject playListOn;

        //[SerializeField] private Image[] claerDiffculty;
        //[SerializeField] private Sprite[] isClaer;

        //[SerializeField] public GameObject songSelect;
        [SerializeField] private FlowTitle flowTitle;


        public RhythmLobbyMusicView musicView;

        public GameObject mvImage;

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

        //public GameObject BG;

        public bool isMv;
        public bool isNormal;
        public bool isStage;

        public bool isFavorite;

        public bool isSelect;

        public string ranktext;
        public int rank_count;

        //public int[] clear;

        //Rhythm_bg_08
        public Sprite selectImage;
        public Sprite initImage;

        [SerializeField] Sprite[] rankImages;
        public Image rankImage;

        public void SetData(Params data, int itemIndex)
        {
            musicData = data;
            mItemDataIndex = itemIndex;            
            MainIcon.GetComponent<Image>().sprite = data.image;
            InitTextUI(data);
            //musicTitle.text = data.title;
            idCode = data.code;            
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

            //if(data.highScore == 0)
            //{
            //    highScorText.text = "-";
            //}
            //else
            //{
            //    highScorText.text  = String.Format("{0: #,###0}", data.highScore);

            //}
                         
            mvImage.SetActive(isMv);
            isMv = data.MV;
            isNormal = data.Normal;
            isStage = data.Stage;
            rank_count = (int)data.songRrade;
            isFavorite = data.favorite;
            //if (data.songRrade == RhythmLeaderCardsGrade.None)
            //{
            //    //rankText.text = "-";
            //    rankImage.gameObject.SetActive(false);
            //}
            //else
            //{
            //    //rankText.text = data.songRrade.ToString();
            //    rankImage.gameObject.SetActive(true);
            //    rankImage.sprite = rankImages[rank_count - 1];
            //}

            ranktext = data.songRrade.ToString();

            //initClaerDiffculty();
            //rhythmClaerDiffculty(data);

            //claerDiffculty[0].gameObject.SetActive(0 <= difficulty - 1);
            //claerDiffculty[1].gameObject.SetActive(1 <= difficulty - 1);
            //claerDiffculty[2].gameObject.SetActive(2 <= difficulty - 1);
            //claerDiffculty[3].gameObject.SetActive(3 <= difficulty - 1);            
        }

        public void SetRankImage(int count)
        {
            rankImage.gameObject.SetActive(true);
            rankImage.sprite = rankImages[count - 1];
        }

        private void InitTextUI(Params data)
        {
            this.flowTitle.SetText(data.title);
        }

        //void initClaerDiffculty()
        //{
        //    claerDiffculty[0].sprite = isClaer[1];
        //    claerDiffculty[1].sprite = isClaer[1];
        //    claerDiffculty[2].sprite = isClaer[1];
        //    claerDiffculty[3].sprite = isClaer[1];
        //}

        //void rhythmClaerDiffculty(Params data)
        //{
        //    for (int i = 0; i < data.clearCount.Count; i++)
        //    {
        //        if (data.clearCount.Count > 0)
        //        {
        //            if (data.clearCount[i] == 1) claerDiffculty[0].sprite = isClaer[0];
        //            else if (data.clearCount[i] == 2) claerDiffculty[1].sprite = isClaer[0];
        //            else if (data.clearCount[i] == 3) claerDiffculty[2].sprite = isClaer[0];
        //            else if (data.clearCount[i] == 4) claerDiffculty[3].sprite = isClaer[0];
        //        }
        //        else
        //        {
        //            claerDiffculty[0].sprite = isClaer[1];
        //            claerDiffculty[1].sprite = isClaer[1];
        //            claerDiffculty[2].sprite = isClaer[1];
        //            claerDiffculty[3].sprite = isClaer[1];
        //        }
        //    }
        //}
              
        public void OnClick(GameObject go)
        {
            this.DoEvent(EVENT.Click, go);
        }

        //public void OnSelectSong(GameObject go)
        //{
        //    this.DoEvent(EVENT.Select, go);
        //}

        public void OnSelectSong(GameObject arg)
        {
            var itemView = arg.GetComponent<RhythmLobbyMusicCellView>();
            RhythmPopup.Params param = new RhythmPopup.Params();
            param.Title = itemView.musicTitle.text;
            param.code = itemView.idCode;
            param.albumName = LocaleController.GetLocale(SBDataSheet.Instance.RhythmAlbumLocale[itemView.albumSong]);
            param.difficultyLock = musicView.songLevelName;
            param.rank = itemView.ranktext;
            param.score = itemView.highScorText.text;
            param.albumCode = itemView.albumSong;
            param.isMV = itemView.isMv;
            param.isNormal = itemView.isNormal;
            param.isStage = itemView.isStage;
            param.albumCode = itemView.albumSong;
            param.texture = TextureController.GetTexturePath(SBDataSheet.Instance.RhythmAlbumCoverResource[itemView.albumSong]);

            List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();
            pathList.Add(param.texture);

            TextureController.PreloadTexture(pathList, (b =>
            {
                Popup.Load("Rhythm/RhythmPopup", param, (popup, result) =>
                {
                    if (result.isOnOk) RhythmLobbyScene.instance.OnRhythmStart();
                    else { }
                });
            }));
        }


        public void OnReward()
        {
            RhythmRankingRewardPopup.Params p = new RhythmRankingRewardPopup.Params();
            p.rhythmCode = GameStorage.RhythmCode;
            Popup.Load("Ranking/RhythmRankingRewardPopup", p, (popup, result) =>
            {                
            });
        }

        public void OnSongRanking(GameObject go)
        {                        
            LoadingIndicator.Show();
            var networkManager2 = GameScene.Instance.NetworkManager;
            CodeDto dto = new CodeDto(idCode);
            RequestDto<CodeDto> requestDto =
               new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
            networkManager2.GetRhythmRank(requestDto, (response) =>
            {
                LoadingIndicator.Hide();
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    RhythmRankingPopup.Params param = new RhythmRankingPopup.Params();
                    param.headerText = "랭킹";
                    param.songTitleText = musicTitle.text;
                    param.RhythmAlbumSong = albumSong;
                    param.difficultyLock = difficulty;
                    param.texture = TextureController.GetTexturePath(SBDataSheet.Instance.RhythmAlbumCoverResource[this.albumSong]);
                    
                    List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();
                    pathList.Add(param.texture);
                    
                    GameStorage.RhythmGameStorage.RhythmRank = response.data;
                    param.musicCode = this.idCode;
                    param.rhythmRankDto = response.data;
                    TextureController.PreloadTexture(pathList,(b =>
                    {
                        Popup.Load("Rhythm/RhythmRankingPopup", param, (popup, result) => { });
                    } ));
                    
                }
            });
            



            //Popup.Load("Rhythm/RhythmRankingPopup", param, (popup, result) => { });
        }

        void initFavorite()
        {
            //if (musicView.musicFavorite[idCode] == 0)
            //{
            //    playListOff.SetActive(true);
            //    playListOn.SetActive(false);
            //}
            //else
            //{
            //    playListOff.SetActive(false);
            //    playListOn.SetActive(true);
            //}

            if(isFavorite)
            {
                playListOn.SetActive(true);
                playListOff.SetActive(false);
            }
            else
            {
                playListOn.SetActive(false);
                playListOff.SetActive(true);
            }

        }

        public void OnPlayList()
        {
            action = !isFavorite;
            playListOff.SetActive(!action);
            playListOn.SetActive(action);            
            
            var networkManager = GameScene.Instance.NetworkManager;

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
                    Debug.Log(GameStorage.RhythmFavorate);                    
                }
            });

            if (playListOn.activeSelf) GameStorage.RhythmGameStorage.rhythmSong.favorite.Add(idCode);
            else
            {
                for(int i = GameStorage.RhythmGameStorage.rhythmSong.favorite.Count - 1; i >= 0; i--)
                {
                    if(idCode == GameStorage.RhythmGameStorage.rhythmSong.favorite[i])
                    {
                        GameStorage.RhythmGameStorage.rhythmSong.favorite.RemoveAt(i);
                        break;
                    }
                    
                }                          
            }
            isFavorite = !isFavorite;
        }

        public void Refresh(Params data, int itemIndex)
        {
            musicData = data;
            mItemDataIndex = itemIndex;            
        }                
    }
}
