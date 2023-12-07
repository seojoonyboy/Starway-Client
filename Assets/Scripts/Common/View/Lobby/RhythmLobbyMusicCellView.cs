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
            public int bundle;
        }

        [SerializeField] private GameObject mainIcon;
        public GameObject MainIcon => this.mainIcon;        

        public GameObject selectSong;
        public GameObject ranking;
        
        public TextMeshProUGUI musicTitle;
        public TextMeshProUGUI highScorText;
        public TextMeshProUGUI selectSongText;
        public TextMeshProUGUI rankingText;

        [SerializeField] private GameObject playListOff;
        [SerializeField] private GameObject playListOn;
        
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

        public bool isMv;
        public bool isNormal;
        public bool isStage;

        public bool isFavorite;

        public bool isSelect = false;

        public string ranktext;
        public int rank_count;
        

        //Rhythm_bg_08
        public Sprite selectImage;
        public Sprite initImage;

        [SerializeField] Sprite[] rankImages;
        public Image rankImage;

        public int bundle = 0;
        public void SetData(Params data, int itemIndex)
        {
            musicData = data;
            mItemDataIndex = itemIndex;            
            MainIcon.GetComponent<Image>().sprite = data.image;
            InitTextUI(data);            
            idCode = data.code;            
            difficulty = data.level;
            difficultyName = data.levelName;
            albumSong = data.alumCode;
            if(data.isfavorite == 1) action = true;
            else action = false;
            musicView = data.view;

            highScorText.text = "-";

            isMv = data.MV;
            isNormal = data.Normal;
            isStage = data.Stage;
            rank_count = (int)data.songRrade;
            isFavorite = data.favorite;
            ranktext = data.songRrade.ToString();

            rankingText.text = LocaleController.GetSystemLocale(451);
            selectSongText.text = LocaleController.GetSystemLocale(40079);
            if (musicView != null)
            {
                initFavorite();
            }
            mvImage.SetActive(isMv);
            bundle = data.bundle;
        }

        public void SetRankImage(int count)
        {
            if (count != 0)
            {
                rankImage.gameObject.SetActive(true);
                rankImage.sprite = rankImages[count - 1];
            }            
        }

        public void SetSelect(bool select)
        {
            if(select)
            {
                this.GetComponent<RectTransform>().sizeDelta = new Vector2(1141f, 226f);
                Debug.Log("width : " + Screen.width);
                if(Screen.width > 1152)
                {
                    this.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.GetComponent<RectTransform>().anchoredPosition.x - 120f, this.GetComponent<RectTransform>().anchoredPosition.y + 35f);
                    this.highScorText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-730, 54);
                }
                else
                {
                    this.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.GetComponent<RectTransform>().anchoredPosition.x - 120f, this.GetComponent<RectTransform>().anchoredPosition.y + 35f);
                    this.highScorText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-735, 47);
                }
                Debug.Log("click");
                //this.GetComponent<RectTransform>().localPosition = new Vector3(5f, this.transform.localPosition.y + 35f, 0);
                this.MainIcon.GetComponent<Image>().sprite = musicView.selectImage;                
                this.selectSong.SetActive(true);
                this.ranking.SetActive(true);                
            }
            else
            {
                this.GetComponent<RectTransform>().sizeDelta = new Vector2(872f, 155f);
                if(Screen.width > 1152)
                {
                    this.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.GetComponent<RectTransform>().anchoredPosition.x + 120f, this.GetComponent<RectTransform>().anchoredPosition.y - 35f);
                    this.highScorText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-465f, 15);
                }
                else
                {
                    this.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.GetComponent<RectTransform>().anchoredPosition.x + 120f, this.GetComponent<RectTransform>().anchoredPosition.y - 35f);
                    this.highScorText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-473f, 9);
                }                
                //this.GetComponent<RectTransform>().localPosition = new Vector3(125f, this.transform.localPosition.y - 35f, 0);
                this.MainIcon.GetComponent<Image>().sprite = musicView.initImage;                
                this.selectSong.SetActive(false);
                this.ranking.SetActive(false);
                this.isSelect = false;                
            }
        }

        private void InitTextUI(Params data)
        {
            this.flowTitle.SetText(data.title);
        }
                      
        public void OnClick(GameObject go)
        {
            this.DoEvent(EVENT.Click, go);
        }
        
        public void OnSelectSong(GameObject arg)
        {
            GameStorage.RhythmSongPos = di;
            CommonProcessController.PlayEffectSound("Common", 1);
            var itemView = arg.GetComponent<RhythmLobbyMusicCellView>();
            RhythmPopup.Params param = new RhythmPopup.Params();
            param.Title = itemView.musicTitle.text;
            param.code = itemView.idCode;
            param.albumName = LocaleController.GetLocale(SBDataSheet.Instance.RhythmAlbumLocale[itemView.albumSong]);
            param.difficultyLock = musicView.songLevelName;
            param.rank = itemView.rank_count;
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


        

        public void OnSongRanking(GameObject go)
        {
            CommonProcessController.PlayEffectSound("Common", 1);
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
                    param.headerText = LocaleController.GetSystemLocale(40003);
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
