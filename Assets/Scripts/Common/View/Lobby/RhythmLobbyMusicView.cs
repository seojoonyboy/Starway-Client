using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Snowballs.Client.Controller;
using Snowballs.Client.Foundation;
using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using SuperScrollView;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Snowballs.Client.View.Lobby
{
    public class RhythmLobbyMusicView : View
    {
        private enum State
        {
            Idle,           // 맨 처음 기본상태
            Start,          // 처음에 음악이 정상적인 위치에 도달했을때
            Move,           // 움직일때
            Stop,           // 멈춰있을때
        }

        public enum Event
        {
            Filter,
            Order,
        }
        
        [SerializeField] private LoopListView2 loopListView;
        public LoopListView2 listView => loopListView;
        
        private State state;
        
        public Action<GameObject> clickAction;        
        public Action<GameObject> favoriteAction;        


        // 더미 데이터
        public int dataMaxCount = 0; // 생성될 데이터 수에서 2를 뺀다
        // 지워야함
        public Sprite selectImage;
        public Sprite initImage;
        // 더미
        public List<AudioClip> musicAudio = new List<AudioClip>();

        public Dictionary<int, AudioClip> priveViewMusic = new Dictionary<int, AudioClip>();

        public AnimationType mAnimaionType = AnimationType.Clip;
        
        List<RhythmSongList> rhythmSongList = new List<RhythmSongList>();
        List<RhythmPlayPreviewMusic> previewMusics;

        //public Dictionary<int, int> musicFavorite = new Dictionary<int, int>();

        public GameObject on;
        public GameObject off;

        [SerializeField] Image[] difficultyLock;
        [SerializeField] private Sprite[] difficultyBG;
        [SerializeField] private TMP_Dropdown dropdown;
        [SerializeField] private TMP_Text dropDownText;

        [SerializeField] GameObject[] normalOnOff;
        [SerializeField] GameObject[] hardOnOff;
        [SerializeField] GameObject[] veryOnOff;

        [SerializeField] GameObject rankingRewardBtn;
        [SerializeField] TextMeshProUGUI rankingRewardText;

        [SerializeField] GameObject settingBtn;

        public static RhythmLobbyMusicView Instance = null;

        int albumcode = 0;
        public int AlbumCode => albumcode;

        public string songLevelName;

        RhythmLobbyMusicCellView cellView;

        private List<float> number = new List<float>();

        public bool ismove = true;

        int songpos;

        public GameObject musicMask;
        public GameObject viewPort;

        public GameObject songlock;

        //public bool init = false;        

        public int bundle = 0;
        private void Start()
        {

            if(GameStorage.RhythmGameStorage.TotalCount != null)
            {
                Debug.Log("totalcount : " + GameStorage.RhythmGameStorage.TotalCount.code);
            }
            
            Instance = this;

            if (Screen.height > 2048)
            {                
                musicMask.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 1300f);
                var viewRect = viewPort.GetComponent<RectTransform>();
                viewRect.offsetMin = new Vector2(0, (-200));
                viewRect.offsetMax = new Vector2(-(0), -(-150));
            }
            else
            {
                Debug.Log("height : " + Screen.height);
                musicMask.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 846f);
                var viewRect = viewPort.GetComponent<RectTransform>();
                viewRect.offsetMin = new Vector2(0, (0));
                viewRect.offsetMax = new Vector2(-(0), -(-144));

                var settingPosX = settingBtn.GetComponent<RectTransform>().anchoredPosition.x;
                var settingPosY = settingBtn.GetComponent<RectTransform>().anchoredPosition.y;
                settingBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(settingPosX, settingPosY - 30f);
            }

            if(Screen.width >= 1152 && Screen.height <= 2048)
            {
                var posY = musicMask.GetComponent<RectTransform>().anchoredPosition.y;
                var posX = musicMask.GetComponent<RectTransform>().anchoredPosition.x;
                musicMask.GetComponent<RectTransform>().anchoredPosition = new Vector2(posX, posY);
                musicMask.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 835f);
            }
            else if(Screen.width > 1152 && Screen.height > 2048)
            {
                var posY = musicMask.GetComponent<RectTransform>().anchoredPosition.y;
                var posX = musicMask.GetComponent<RectTransform>().anchoredPosition.x;
                musicMask.GetComponent<RectTransform>().anchoredPosition = new Vector2(posX, posY);
                musicMask.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 1300f);
            }

            GameStorage.MySongSortType = 3;
 
            for (int i = 0; i < 4; i++)
            {                
                this.dropdown.options[i].text = LocaleController.GetSystemLocale(40528 + i);
            }
            this.dropDownText.text = LocaleController.GetSystemLocale(40528 + GameStorage.MySongSortType);
            this.dropdown.value = GameStorage.MySongSortType - 1;
            songlock.SetActive(true);
            rankingRewardText.text = LocaleController.GetSystemLocale(40682);            
        }

        IEnumerator UpdateWeeklyRhythmSongData(int code)
        {
            yield return new WaitForSeconds(1);
            GameStorage.RhythmGameStorage.rhythmSong.UpdateWeeklyRhythmSongData(code);            
        }

        IEnumerator DefaultSelect()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForSeconds(1f);
            DefaultSong();
            Grad();
        }
        void DefaultSong()
        {
            LoopListViewItem2 item = null;
            int count = loopListView.ShownItemCount;                        
            if(count > 0)
            {                
                if(count > 0 && count <= 4) item = loopListView.GetShownItemByIndex(1);
                else if(count > 4) item = loopListView.GetShownItemByIndex(1);
                RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
                if(itemScript != null)
                {
                    RhythmLobbyScene.instance.OnClick(itemScript.gameObject);
                    //loopListView.SetSnapTargetItemIndex(itemScript.di);
                    Volume(itemScript);
                    ismove = false;
                    songlock.SetActive(false);
                }                
            }           
        }
        
        int val = 0;
        public LoopListViewItem2 OnGetItemByIndex(LoopListView2 listView, int index)
        {
            // index == 1 추가하면 앞쪽에 빈 오브젝트 추가됨 // 셀의 앞쪽 오브젝트 추가용
            if (index == 0)
            {
                //if(pushInit)
                //{
                //    StartCoroutine(DefaultSelect());
                //}
                //pushInit = true;
                LoopListViewItem2 itemEmpty = listView.NewListViewItem("dummy");
                return itemEmpty;
            }

            // index == dataMaxCount 추가하면 뒤쪽에 빈 오브젝트 추가됨 // 셀의 뒤쪽 오브젝트 추가용
            if (index == rhythmSongList.Count + 1)
            {
                LoopListViewItem2 itemEmpty = listView.NewListViewItem("dummy");
                return itemEmpty;
            }

            if (index < 0)
            {
                return null;
            }
            
            
            // 데이터 추가!
            RhythmLobbyMusicCellView.Params itemData = null;
            //itemData = GetData(val);
            //if (index <= rhythmSongList.Count)
            //{
            //    itemData = GetData(index);
            //}
            //if (index > 0 && index <= rhythmSongList.Count)
            //    itemData = GetData(index);
            if (index != 0 && index < rhythmSongList.Count + 1)
            {
                // 데이터 추가!
                itemData = GetData(index);
            }
            if (itemData == null)
            {
                return null;
            }
            //get a new item. Every item can use a different prefab, the parameter of the NewListViewItem is the prefab’name. 
            //And all the prefabs should be listed in ItemPrefabList in LoopListView2 Inspector Setting
            LoopListViewItem2 item = listView.NewListViewItem("MusicCell");
            RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
            AddAnimationItem itemScript2 = item.GetComponent<AddAnimationItem>();
            if (item.IsInitHandlerCalled == false)
            {
                item.IsInitHandlerCalled = true;
                // 여기서 만들어진 셀의 대한 Event처리를 해준다.
                itemScript.BindEvent(RhythmLobbyMusicCellView.EVENT.Click, (evt, arg) => 
                {
                    clickAction((GameObject)arg);
                    cellView = ((GameObject)arg).GetComponent<RhythmLobbyMusicCellView>();
                    //Difficulty();
                    //loopListView.SetSnapTargetItemIndex(cellView.di);
                    Volume(cellView);
                });                                
            }
            // 마지막으로 추가한 데이터를 설정해준다.            
            itemScript.SetData(itemData, index);
            itemScript.SetSelect(false);
            itemScript.isSelect = false;
            //cellView = itemScript;
            itemScript2.SetAnimationType(mAnimaionType);
            RhythmLobbyScene.instance.itemScript2 = null;
           
            return item;
        }

        IEnumerator InitItem()
        {            
            yield return new WaitForEndOfFrame();
            yield return new WaitForSeconds(0.3f);
            RhythmLobbyScene.instance.itemScript2.SetSelect(false);
            yield return new WaitForEndOfFrame();
            RhythmLobbyScene.instance.itemScript2.SetSelect(true);
        }

        // 더미데이터..
        private RhythmLobbyMusicCellView.Params GetData(int index)
        {
            RhythmLobbyMusicCellView.Params data = new();
            if (rhythmSongList.Count > 0) GameStorage.RhythmGameStorage.rhythmSong.SongList = rhythmSongList[index - 1];            
            //if (rhythmSongList.Count > 0) GameStorage.RhythmGameStorage.rhythmSong.SongList = rhythmSongList[index];
            //LoadAudioPriveTask().Forget();
            data.code = GameStorage.RhythmGameStorage.rhythmSong.SongList.Code;            
            data.data = "비버";
            data.image = this.initImage;
            data.title = GameStorage.RhythmGameStorage.rhythmSong.TitleSongLocale;
            

            GameStorage.RhythmGameStorage.rhythmSong.musicCode = data.code;

            int level = 0;
            if(GameStorage.RhythmGameStorage.rhythmSong.SongList.APattenAddress != null)
            {
                level++;
            }
            if(GameStorage.RhythmGameStorage.rhythmSong.SongList.BPattenAddress != null)
            {
                level++;
            }
            if (GameStorage.RhythmGameStorage.rhythmSong.SongList.CPattenAddress != null)
            {
                level++;
            }
            if (GameStorage.RhythmGameStorage.rhythmSong.SongList.DPattenAddress != null)
            {
                level++;
            }            
            data.level = level;
            data.alumCode = GameStorage.RhythmGameStorage.rhythmSong.SongList.RhythmAlbumSong;
            data.levelName = songLevelName;            
            data.view = this;
            data.songRrade = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade;
            data.favorite = GameStorage.RhythmGameStorage.rhythmSong.Favorate;
            var mv = GameStorage.RhythmGameStorage.rhythmSong.SongList.GetRhythmBackground().Find(x => x.PlayBackgroundType == 1);
            var noraml = GameStorage.RhythmGameStorage.rhythmSong.SongList.GetRhythmBackground().Find(x => x.PlayBackgroundType == 2);
            var stage = GameStorage.RhythmGameStorage.rhythmSong.SongList.GetRhythmBackground().Find(x => x.PlayBackgroundType == 3);            
            data.MV = mv != null;
            data.Normal = noraml != null;
            data.Stage = stage != null;
            data.clearCount = GameStorage.RhythmGameStorage.rhythmSong.CleraCount;
            data.bundle = GameStorage.RhythmGameStorage.rhythmSong.SongList.RhythmSongRankingBundle;
            return data;
        }
       
        public void Grad()
        {
            loopListView.UpdateAllShownItemSnapData();
            int count = loopListView.ShownItemCount;
            for (int i = 0; i < count; ++i)
            {
                LoopListViewItem2 item = loopListView.GetShownItemByIndex(i);

                RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
                if (itemScript != null)
                {
                    GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                    if (GameStorage.RhythmDifficulty == 1)
                    {
                        if (GameStorage.RhythmGameStorage.rhythmSong.ClaerNormal == Type.RhythmLeaderCardsGrade.None)
                        {
                            itemScript.rankImage.gameObject.SetActive(false);
                            itemScript.rank_count = 0;
                        }
                        else
                        {
                            itemScript.SetRankImage((int)GameStorage.RhythmGameStorage.rhythmSong.ClaerNormal);
                            itemScript.rank_count = (int)GameStorage.RhythmGameStorage.rhythmSong.ClaerNormal;
                        }

                        if (GameStorage.RhythmGameStorage.rhythmSong.highScoreNormal == 0)
                        {
                            itemScript.highScorText.text = "-";
                        }                            
                        else itemScript.highScorText.text = GameStorage.RhythmGameStorage.rhythmSong.highScoreNormal.ConvertCommaString();
                    }
                    else if (GameStorage.RhythmDifficulty == 2)
                    {
                        if (GameStorage.RhythmGameStorage.rhythmSong.ClaerHard == Type.RhythmLeaderCardsGrade.None)
                        {
                            itemScript.rankImage.gameObject.SetActive(false);
                            itemScript.rank_count = 0;
                        }
                        else
                        {
                            itemScript.SetRankImage((int)GameStorage.RhythmGameStorage.rhythmSong.ClaerHard);
                            itemScript.rank_count = (int)GameStorage.RhythmGameStorage.rhythmSong.ClaerHard;
                        }

                        if (GameStorage.RhythmGameStorage.rhythmSong.highScoreHard == 0)
                            itemScript.highScorText.text = "-";
                        else itemScript.highScorText.text = GameStorage.RhythmGameStorage.rhythmSong.highScoreHard.ConvertCommaString();
                    }
                    else if (GameStorage.RhythmDifficulty == 3)
                    {
                        if (GameStorage.RhythmGameStorage.rhythmSong.ClaerVerHard == Type.RhythmLeaderCardsGrade.None)
                        {
                            itemScript.rankImage.gameObject.SetActive(false);
                            itemScript.rank_count = 0;
                        }
                        else
                        {
                            itemScript.SetRankImage((int)GameStorage.RhythmGameStorage.rhythmSong.ClaerVerHard);
                            itemScript.rank_count = (int)GameStorage.RhythmGameStorage.rhythmSong.ClaerVerHard;
                        }

                        if (GameStorage.RhythmGameStorage.rhythmSong.highScoreVerHard == 0)
                            itemScript.highScorText.text = "-";
                        else itemScript.highScorText.text = GameStorage.RhythmGameStorage.rhythmSong.highScoreVerHard.ConvertCommaString();
                    }
                    else if (GameStorage.RhythmDifficulty == 4)
                    {
                        if (GameStorage.RhythmGameStorage.rhythmSong.ClaerExtreme == Type.RhythmLeaderCardsGrade.None)
                        {
                            itemScript.rankImage.gameObject.SetActive(false);
                            itemScript.rank_count = 0;
                        }
                        else
                        {
                            itemScript.SetRankImage((int)GameStorage.RhythmGameStorage.rhythmSong.ClaerExtreme);
                            itemScript.rank_count = (int)GameStorage.RhythmGameStorage.rhythmSong.ClaerExtreme;
                        }

                        if (GameStorage.RhythmGameStorage.rhythmSong.highScoreExtreme == 0)
                            itemScript.highScorText.text = "-";
                        else itemScript.highScorText.text = GameStorage.RhythmGameStorage.rhythmSong.highScoreExtreme.ConvertCommaString();
                    }
                }
            }                        
        }

        public void Volume(RhythmLobbyMusicCellView itemScript)
        {
            GameScene.Instance.AudioController.GetRhythmPreviewAudioClip(itemScript.idCode);
            CommonProcessController.PlayEffectSound("Lobby", 5, 1f);
            var volume = GameScene.Instance.AudioController.GetRhythmBGM(AudioController.VoiceBundle.RhythmInGame);
            //var volume = 0;
            GameScene.Instance.AudioController.PlayRhythmPreviewBGM(itemScript.idCode, volume, 100f);
        }

        public void MusicRefresh(int index)
        {
            albumcode = index;
            GameStorage.MySongSortType = 3;
            GameStorage.RhythmSongPos = 1;
            this.dropDownText.text = LocaleController.GetSystemLocale(40530);
            this.dropdown.value = GameStorage.MySongSortType - 1;

            rhythmSongList.Clear();

            InitFilter();

            loopListView.UpdateAllShownItemSnapData();

            //loopListView.SetListItemCount(-1);
            loopListView.SetListItemCount((rhythmSongList.Count + 2), true);


            loopListView.MovePanelToItemIndex(0, 0);

            //inIt();

            StartCoroutine(Init());

            loopListView.FinishSnapImmediately();

            StartCoroutine(DefaultSelect());
        }

        IEnumerator InitSelect()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForSeconds(1.5f);
            yield return new WaitForEndOfFrame();            
            DefaultSong();
            Grad();
            //StartCoroutine(UpdateWeeklyRhythmSongData(cellView.bundle));            
        }


        IEnumerator isMove()
        {            
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            yield return new WaitForSeconds(0.5f);
            if (ismove)
            {
                LoopListViewItem2 item = null;
                item = loopListView.GetShownItemByIndex(1);
                RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
                RhythmLobbyScene.instance.OnClick(itemScript.gameObject);
                Volume(itemScript);
                ismove = false;
                loopListView.SetSnapTargetItemIndex(itemScript.di);
            }
        }        

        public void OnReward()
        {
            //return null;
            CommonProcessController.PlayEffectSound("Common", 1);
            RhythmRankingRewardPopup.Params p = new RhythmRankingRewardPopup.Params();
            p.rhythmCode = cellView.bundle;
            Popup.Load("Ranking/RhythmRankingRewardPopup", p, (popup, result) =>
            {
            });
        }

        public void InitMusic()
        {            
            previewMusics = GameStorage.RhythmGameStorage.rhythmSong.previewMusics;

            albumcode = 1;
           
            for (int i = 0; i < difficultyLock.Length; i++)
            {
                if (i == 0)
                {
                    difficultyLock[i].sprite = difficultyBG[0];
                    songLevelName = difficultyLock[i].gameObject.name;
                }
                else
                {
                    difficultyLock[i].sprite = difficultyBG[1];
                }
            }


            InitFilter();


            loopListView.InitListView((rhythmSongList.Count) + 2, OnGetItemByIndex);
            //loopListView.MovePanelToItemIndex(0, 0);
            //LoadingIndicator.Hide();
            StartCoroutine(Init());
            StartCoroutine(InitSelect());
            //inIt();
            //Grad();

            //OnDifficulty(GameStorage.RhythmDifficulty - 1);
        }

        void InitFilter()
        {

            GameStorage.MySongSortType = 3;

            GameStorage.RhythmGameStorage.AddSongData(GameStorage.RhythmAlbum);


            ViewController.GetMusicListSorting(GameStorage.RhythmGameStorage.songData, (SongSortType)GameStorage.MySongSortType, (OrderType)GameStorage.MySongOrderType);

            foreach (var song in GameStorage.RhythmGameStorage.songData)
            {
                this.rhythmSongList.Add(song.songData);
            }
        }

        IEnumerator Init()
        {
            yield return new WaitForEndOfFrame();
            inIt();            
        }

        void inIt()
        {
            //loopListView.UpdateAllShownItemSnapData();
            //if(GameStorage.RhythmSongPos == 0) loopListView.MovePanelToItemIndex(0, 0);
            //else loopListView.MovePanelToItemIndex(GameStorage.RhythmSongPos, 0);
            //loopListView.MovePanelToItemIndex(0, 0);
            int count = loopListView.ShownItemCount;
            state = State.Idle;
            for (int i = 0; i < count; ++i)
            {
                LoopListViewItem2 item = loopListView.GetShownItemByIndex(i);

                RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
                if (itemScript != null)
                {                    
                    itemScript.musicView = this;                    
                    if ((GameStorage.RhythmSongPos == itemScript.di))
                    {
                        cellView = itemScript;
                        GameStorage.RhythmCode = itemScript.idCode;
                        difficultyLock[0].gameObject.SetActive((0 <= itemScript.difficulty - 1));
                        difficultyLock[1].gameObject.SetActive((1 <= itemScript.difficulty - 1));
                        difficultyLock[2].gameObject.SetActive((2 <= itemScript.difficulty - 1));
                        difficultyLock[3].gameObject.SetActive((3 <= itemScript.difficulty - 1));                        
                        OnDifficulty(GameStorage.RhythmDifficulty - 1);
                        albumcode = itemScript.albumSong;
                    }                    
                }
            }            
        }

        //즐겨찾기 Off
        public void switchOff()
        {
            off.SetActive(true);
            on.SetActive(false);
            MusicRefresh(albumcode);
        }

        //즐겨찾기 On
        public void switchOn()
        {
            off.SetActive(false);
            on.SetActive(true);
            MusicRefresh(albumcode);
        }

        public void OnSetting()
        {
            CommonProcessController.PlayEffectSound("Common", 1);
            RhythmSettingPopup.Params setting = new RhythmSettingPopup.Params();
           
            Popup.Load("Rhythm/SettingPopup", setting, (popup, result) => { });
        }

        public void OnDifficulty(int number)
        {
            switch (number)
            {
                case 0:
                    difficultyLock[0].sprite = difficultyBG[0];
                    difficultyLock[1].sprite = difficultyBG[1];
                    difficultyLock[2].sprite = difficultyBG[1];
                    difficultyLock[3].sprite = difficultyBG[1];
                    songLevelName = difficultyLock[0].gameObject.name;
                    normalOnOff[0].SetActive(true);
                    normalOnOff[1].SetActive(false);
                    hardOnOff[1].SetActive(true);
                    hardOnOff[0].SetActive(false);
                    veryOnOff[1].SetActive(true);
                    veryOnOff[0].SetActive(false);
                    GameStorage.RhythmCode = cellView.idCode;
                    GameStorage.RhythmDifficulty = 1;
                    GameStorage.RhythmGameStorage.rhythmSong.musicCode = cellView.idCode;                    
                    Grad();                    
                    rankingRewardBtn.SetActive(false);
                    break;
                case 1:
                    difficultyLock[0].sprite = difficultyBG[1];
                    difficultyLock[1].sprite = difficultyBG[0];
                    difficultyLock[2].sprite = difficultyBG[1];
                    difficultyLock[3].sprite = difficultyBG[1];
                    songLevelName = difficultyLock[1].gameObject.name;
                    GameStorage.RhythmCode = cellView.idCode;
                    GameStorage.RhythmDifficulty = 2;
                    normalOnOff[0].SetActive(false);
                    normalOnOff[1].SetActive(true);
                    hardOnOff[0].SetActive(true);
                    hardOnOff[1].SetActive(false);
                    veryOnOff[0].SetActive(false);
                    veryOnOff[1].SetActive(true);
                    Grad();                    
                    rankingRewardBtn.SetActive(false);
                    break;
                case 2:
                    difficultyLock[0].sprite = difficultyBG[1];
                    difficultyLock[1].sprite = difficultyBG[1];
                    difficultyLock[2].sprite = difficultyBG[0];
                    difficultyLock[3].sprite = difficultyBG[1];
                    songLevelName = difficultyLock[2].gameObject.name;
                    GameStorage.RhythmCode = cellView.idCode;
                    GameStorage.RhythmDifficulty = 3;
                    normalOnOff[0].SetActive(false);
                    normalOnOff[1].SetActive(true);
                    hardOnOff[0].SetActive(false);
                    hardOnOff[1].SetActive(true);
                    veryOnOff[0].SetActive(true);
                    veryOnOff[1].SetActive(false);
                    Grad();                    
                    rankingRewardBtn.SetActive(true);
                    break;
                case 3:
                    difficultyLock[0].sprite = difficultyBG[1];
                    difficultyLock[1].sprite = difficultyBG[1];
                    difficultyLock[2].sprite = difficultyBG[1];
                    difficultyLock[3].sprite = difficultyBG[0];
                    songLevelName = difficultyLock[3].gameObject.name;
                    GameStorage.RhythmCode = cellView.idCode;
                    GameStorage.RhythmDifficulty = 4;
                    Grad();                    
                    rankingRewardBtn.SetActive(false);
                    break;
            }
        }

        bool init = false;
        public void RefreshSongList(List<RhythmGameStorage.SongData> songDataList)
        {
            this.rhythmSongList = null;
            this.rhythmSongList = new();

            foreach (var song in songDataList)
            {
                this.rhythmSongList.Add(song.songData);
            }

            //loopListView.UpdateAllShownItemSnapData();
            loopListView.SetListItemCount((rhythmSongList.Count + 2), true);
            loopListView.RefreshAllShownItem();
            //inIt();
            if(init)
            {
                StartCoroutine(DefaultSelect());
            }
            init = true;
        }

        public void isReward(int code)
        {
            //var active = GameStorage.RhythmGameStorage.rhythmSong.isReward(code);
            //rankingRewardBtn.SetActive(active);
        }

        public void RefreshFavorate(List<RhythmSongList> favorateSongList)
        {
            this.rhythmSongList = null;
            this.rhythmSongList = new();
            //this.rhythmSongList.Clear();
            foreach (var song in favorateSongList)
            {
                this.rhythmSongList.Add(song);
            }

            loopListView.SetListItemCount((rhythmSongList.Count + 2), true);

            loopListView.RefreshAllShownItem();
            StartCoroutine(DefaultSelect());
        }

        public void Favort()
        {
            rhythmSongList.Clear();

            foreach (RhythmSongList rhythmSong in SBDataSheet.Instance.RhythmSongList.Values)
            {
                if (albumcode == rhythmSong.RhythmAlbumSong)
                {
                    rhythmSongList.Add(rhythmSong);
                }
            }

            for (int i = rhythmSongList.Count - 1; i >= 0; i--)
            {
                //GameStorage.RhythmGameStorage.rhythmSong.SongList = rhythmSongList[i];
                GameStorage.RhythmGameStorage.rhythmSong.musicCode = rhythmSongList[i].Code;
                if (!GameStorage.RhythmGameStorage.rhythmSong.Favorate)
                {
                    rhythmSongList.RemoveAt(i);
                }
            }

            loopListView.UpdateAllShownItemSnapData();
            loopListView.SetListItemCount((rhythmSongList.Count + 2), true);
            loopListView.MovePanelToItemIndex(0, 0);
            loopListView.FinishSnapImmediately();

            //StartCoroutine(DefaultSelect());

        }
        
        public void SetDropDownText(TMP_Dropdown select)
        {
            this.dropDownText.text = select.options[select.value].text;
        }
        
        public void OnFilter(TMP_Dropdown go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(Event.Filter,go);
        }
        
        public void OnOrder(SwitchToggle go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(Event.Order,go);
        }
    }
}
