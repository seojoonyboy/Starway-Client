using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Snowballs.Client.Controller;
using Snowballs.Client.Foundation;
using Snowballs.Client.Model;
using Snowballs.Client.Scene;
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

        public static RhythmLobbyMusicView Instance = null;

        int albumcode = 0;
        public int AlbumCode => albumcode;

        public string songLevelName;

        RhythmLobbyMusicCellView cellView;
        
        bool ismove = false;

        int songpos;

        private void Start()
        {            
            Instance = this;
            for(int i = 0; i < GameStorage.RhythmGameStorage.songLists.Count; i++)
            {
                rhythmSongList.Add(GameStorage.RhythmGameStorage.songLists[i]);
            }             
            previewMusics = GameStorage.RhythmGameStorage.rhythmSong.previewMusics;
            
            
            for (int i = 0; i < 3; i++)
            {
                this.dropdown.options[i].text = LocaleController.GetSystemLocale(15012 + i);
            }
            this.dropDownText.text = LocaleController.GetSystemLocale(15011 + GameStorage.MyFrameSortType);
            this.dropdown.value = GameStorage.MyFrameSortType - 1;

            //priveViewMusic.Clear();

            for (int i = 0; i < GameStorage.RhythmGameStorage.songLists.Count; i++)
            {
                if(!priveViewMusic.ContainsKey(GameStorage.RhythmGameStorage.songLists[i].Code))
                {
                    PreviewPlay(GameStorage.RhythmGameStorage.songLists[i].Code);                    
                }
                GameStorage.RhythmCode = rhythmSongList[i].Code;
                if(GameStorage.RhythmDifficulty == 0)
                GameStorage.RhythmDifficulty = 1;
            }            

            for (int i = 0; i < difficultyLock.Length; i++)
            {
                if(i == 0)
                {
                    difficultyLock[i].sprite = difficultyBG[0];
                    songLevelName = difficultyLock[i].gameObject.name;
                }
                else
                {
                    difficultyLock[i].sprite = difficultyBG[1];
                }
            }
            
            state = State.Idle;

            Debug.Log("Nearest : " + loopListView.CurSnapNearestItemIndex);
            Debug.Log("Move : " + loopListView.SnapMoveDefaultMaxAbsVec);
            //loopListView.SetSnapTargetItemIndex(GameStorage.RhythmSongPos);
            //loopListView.SetSnapTargetItemIndex(3, 3400);
            // 기존 데이터 갯수 + 4 무조건
            //loopListView.InitListView(-1, OnGetItemByIndex);
            loopListView.InitListView((rhythmSongList.Count), OnGetItemByIndex);
            

            loopListView.mOnEndDragAction += () => { state = State.Move; };
            loopListView.mOnBeginDragAction += () => { state = State.Move; };
            loopListView.mOnDragingAction += () => 
            {
                if (loopListView.CurSnapNearestItemIndex == 1) songpos = 1; 
                else if (loopListView.CurSnapNearestItemIndex == rhythmSongList.Count - 1) songpos = rhythmSongList.Count;                
            };
            //loopListView.mOnSnapNearestChanged = SetMusicGraphics;
            
            
            // 움직임기 끝났을때 Idle상태면 Start상태로 바꿔주고 아니라면 Stop상태로 바꿔준다.
            loopListView.mOnSnapItemFinished += (arg,_) => 
            {
                if (songpos == 1) FristGraphics();
                else if(songpos == rhythmSongList.Count) EndGraphics();
                state = state == State.Idle ? State.Start : State.Stop; 
                ismove = true;                 
                Debug.Log("Move : " + loopListView.SnapMoveDefaultMaxAbsVec);
                GameStorage.RhythmSongPos = loopListView.CurSnapNearestItemIndex;                                
            };

            StartSettingMusic().Forget();
        }

        int val = 0;
        public LoopListViewItem2 OnGetItemByIndex(LoopListView2 listView, int index)
        {
            // index == 1 추가하면 앞쪽에 빈 오브젝트 추가됨 // 셀의 앞쪽 오브젝트 추가용
            //if (index == 0)
            //{
            //    LoopListViewItem2 itemEmpty = listView.NewListViewItem("dummy");
            //    return itemEmpty;
            //}

            // index == dataMaxCount 추가하면 뒤쪽에 빈 오브젝트 추가됨 // 셀의 뒤쪽 오브젝트 추가용
            //if (index == rhythmSongList.Count + 1)
            //{
            //    LoopListViewItem2 itemEmpty = listView.NewListViewItem("dummy");
            //    return itemEmpty;
            //}

            if (index < 0)
            {
                return null;
            }
            //if (index >= 0)
            //{
            //    val = index % rhythmSongList.Count;
            //}
            //else
            //{
            //    val = rhythmSongList.Count + ((index + 1) % rhythmSongList.Count) - 1;
            //}
            
            // 데이터 추가!
            RhythmLobbyMusicCellView.Params itemData = null;
            //itemData = GetData(val);
            //if(index <= rhythmSongList.Count)
            //{
            //    itemData = GetData(index);
            //}
            if(index > 0 && index <= rhythmSongList.Count)
            itemData = GetData(index);
            //if (index != 0 && index != rhythmSongList.Count)
            //{
            //    // 데이터 추가!
            //    itemData = GetData(index);
            //}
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
                itemScript.BindEvent(RhythmLobbyMusicCellView.EVENT.Click, (evt, arg) => { clickAction((GameObject)arg); });                                
            }            
            // 마지막으로 추가한 데이터를 설정해준다.
            itemScript.SetData(itemData, index);            
            itemScript2.SetAnimationType(mAnimaionType);            

            return item;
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
            //if(GameStorage.RhythmGameStorage.rhythmSong.SongList.Code == GameStorage.RhythmGameStorage.RhythmGameClearData.rhythmClear.musicCode)
            //{

            //}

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
            //data.level = GameStorage.RhythmGameStorage.rhythmSong.SongLevel;
            data.level = level;
            data.alumCode = GameStorage.RhythmGameStorage.rhythmSong.SongList.RhythmAlbumSong;
            data.levelName = songLevelName;
            //if(musicFavorite.ContainsKey(data.code)) data.isfavorite = musicFavorite[data.code];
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
            return data;
        }
        
        async UniTask StartSettingMusic()
        {            
            while (true)
            {
                await UniTask.WaitUntil(() => state != State.Stop );
                SetMusicGraphics();                
            }            
        }

        void FristGraphics()
        {
            LoopListViewItem2 item = loopListView.GetShownItemByIndex(0);

            RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
            if (itemScript != null)
            {
                if (songpos == 1)
                {
                    itemScript.MainIcon.GetComponent<Image>().sprite = this.selectImage;
                    itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(1050f, 145f);
                }                
                itemScript.selectSong.gameObject.SetActive(true);
                itemScript.ranking.SetActive(true);
                itemScript.BG.SetActive(true);
                itemScript.mvImage.SetActive(itemScript.isMv);
                itemScript.highScorText.gameObject.SetActive(true);
                itemScript.difficultyName = songLevelName;
                itemScript.preview.gameObject.SetActive(true);
                itemScript.preview.clip = null;
                itemScript.preview.mute = true;
                itemScript.songSelect.SetActive(true);
                itemScript.preview.Stop();


                if (songpos == 1)
                {
                    cellView = itemScript;
                    GameStorage.RhythmCode = itemScript.idCode;
                    GameStorage.RhythmSongPos = loopListView.CurSnapNearestItemIndex;
                    difficultyLock[0].gameObject.SetActive((0 <= itemScript.difficulty - 1));
                    difficultyLock[1].gameObject.SetActive((1 <= itemScript.difficulty - 1));
                    difficultyLock[2].gameObject.SetActive((2 <= itemScript.difficulty - 1));
                    difficultyLock[3].gameObject.SetActive((3 <= itemScript.difficulty - 1));
                    if (priveViewMusic[itemScript.idCode] != null)
                    {
                        itemScript.preview.clip = priveViewMusic[itemScript.idCode];
                    }

                    if (ismove)
                    {
                        ismove = false;
                        CommonProcessController.PlayEffectSound("Lobby", 5, 1f);
                    }

                    Difficulty();
                    itemScript.preview.volume = GameScene.Instance.AudioController.GetRhythmBGM(AudioController.VoiceBundle.RhythmInGame);
                    itemScript.preview.PlayDelayed(0.1f);
                    itemScript.preview.mute = false;
                    Debug.Log(GameStorage.RhythmCode);
                    Debug.Log(GameStorage.RhythmDifficulty);
                    OnDifficulty(GameStorage.RhythmDifficulty - 1);
                    if (GameStorage.RhythmDifficulty == 1)
                    {
                        GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                        if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                        else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
                    }
                    else if (GameStorage.RhythmDifficulty == 2)
                    {
                        GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                        if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                        else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
                    }
                    else if (GameStorage.RhythmDifficulty == 3)
                    {
                        GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                        if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                        else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
                    }
                    else if (GameStorage.RhythmDifficulty == 4)
                    {
                        GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                        if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                        else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
                    }
                }                
            }
            songpos = 0;
        }

        void EndGraphics()
        {
            LoopListViewItem2 item = loopListView.GetShownItemByIndex(rhythmSongList.Count - 1);

            RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
            if (itemScript != null)
            {
                if (songpos == rhythmSongList.Count)
                {
                    itemScript.MainIcon.GetComponent<Image>().sprite = this.selectImage;
                    itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(1050f, 145f);
                }
                itemScript.selectSong.gameObject.SetActive(true);
                itemScript.ranking.SetActive(true);
                itemScript.BG.SetActive(true);
                itemScript.mvImage.SetActive(itemScript.isMv);
                itemScript.highScorText.gameObject.SetActive(true);
                itemScript.difficultyName = songLevelName;
                itemScript.preview.gameObject.SetActive(true);
                itemScript.preview.clip = null;
                itemScript.preview.mute = true;
                itemScript.songSelect.SetActive(true);
                itemScript.preview.Stop();


                if (songpos == rhythmSongList.Count)
                {
                    cellView = itemScript;
                    GameStorage.RhythmCode = itemScript.idCode;
                    GameStorage.RhythmSongPos = loopListView.CurSnapNearestItemIndex;
                    difficultyLock[0].gameObject.SetActive((0 <= itemScript.difficulty - 1));
                    difficultyLock[1].gameObject.SetActive((1 <= itemScript.difficulty - 1));
                    difficultyLock[2].gameObject.SetActive((2 <= itemScript.difficulty - 1));
                    difficultyLock[3].gameObject.SetActive((3 <= itemScript.difficulty - 1));
                    if (priveViewMusic[itemScript.idCode] != null)
                    {
                        itemScript.preview.clip = priveViewMusic[itemScript.idCode];
                    }

                    if (ismove)
                    {
                        ismove = false;
                        CommonProcessController.PlayEffectSound("Lobby", 5, 1f);
                    }

                    Difficulty();
                    itemScript.preview.volume = GameScene.Instance.AudioController.GetRhythmBGM(AudioController.VoiceBundle.RhythmInGame);
                    itemScript.preview.PlayDelayed(0.1f);
                    itemScript.preview.mute = false;
                    Debug.Log(GameStorage.RhythmCode);
                    Debug.Log(GameStorage.RhythmDifficulty);
                    OnDifficulty(GameStorage.RhythmDifficulty - 1);
                    if (GameStorage.RhythmDifficulty == 1)
                    {
                        GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                        if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                        else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
                    }
                    else if (GameStorage.RhythmDifficulty == 2)
                    {
                        GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                        if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                        else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
                    }
                    else if (GameStorage.RhythmDifficulty == 3)
                    {
                        GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                        if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                        else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
                    }
                    else if (GameStorage.RhythmDifficulty == 4)
                    {
                        GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                        if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                        else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
                    }
                }
            }
            songpos = 0;
        }

        private void SetMusicGraphics()
        {
            loopListView.UpdateAllShownItemSnapData();
            int count = loopListView.ShownItemCount;
            {
                for (int i = 0; i < count; ++i)
                {
                    LoopListViewItem2 item = loopListView.GetShownItemByIndex(i);

                    RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
                    if (itemScript != null && songpos != 1)
                    {
                        if ((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
                        {
                            itemScript.MainIcon.GetComponent<Image>().sprite = this.selectImage;
                            itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(1050f, 145f);
                        }
                        else
                        {
                            itemScript.MainIcon.GetComponent<Image>().sprite = this.initImage;
                            itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(820f, 145f);
                        }

                        itemScript.selectSong.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                        itemScript.ranking.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                        itemScript.BG.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                        itemScript.mvImage.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging && itemScript.isMv);
                        itemScript.highScorText.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                        itemScript.difficultyName = songLevelName;
                        itemScript.preview.gameObject.SetActive(true);
                        itemScript.preview.clip = null;
                        itemScript.preview.mute = true;
                        itemScript.songSelect.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                        itemScript.preview.Stop();


                        if ((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
                        {
                            cellView = itemScript;
                            GameStorage.RhythmCode = itemScript.idCode;
                            GameStorage.RhythmSongPos = loopListView.CurSnapNearestItemIndex;
                            difficultyLock[0].gameObject.SetActive((0 <= itemScript.difficulty - 1));
                            difficultyLock[1].gameObject.SetActive((1 <= itemScript.difficulty - 1));
                            difficultyLock[2].gameObject.SetActive((2 <= itemScript.difficulty - 1));
                            difficultyLock[3].gameObject.SetActive((3 <= itemScript.difficulty - 1));
                            if (priveViewMusic[itemScript.idCode] != null)
                            {
                                itemScript.preview.clip = priveViewMusic[itemScript.idCode];
                            }

                            if (ismove)
                            {
                                ismove = false;
                                CommonProcessController.PlayEffectSound("Lobby", 5, 1f);
                            }

                            Difficulty();
                            itemScript.preview.volume = GameScene.Instance.AudioController.GetRhythmBGM(AudioController.VoiceBundle.RhythmInGame);
                            itemScript.preview.PlayDelayed(0.1f);
                            itemScript.preview.mute = false;
                            Debug.Log(GameStorage.RhythmCode);
                            Debug.Log(GameStorage.RhythmDifficulty);
                            OnDifficulty(GameStorage.RhythmDifficulty - 1);
                            if (GameStorage.RhythmDifficulty == 1)
                            {
                                GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                                if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                                else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
                            }
                            else if (GameStorage.RhythmDifficulty == 2)
                            {
                                GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                                if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                                else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
                            }
                            else if (GameStorage.RhythmDifficulty == 3)
                            {
                                GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                                if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                                else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
                            }
                            else if (GameStorage.RhythmDifficulty == 4)
                            {
                                GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
                                if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                                else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
                            }
                        }
                        switch (state)
                        {
                            case State.Start:
                                itemScript.preview.PlayDelayed(1.0f);
                                state = State.Stop;
                                break;
                            case State.Stop:
                                //ismove = true;                            
                                break;
                        }
                    }
                }
            }            
        }

        public void Difficulty()
        {
            //GameStorage.RhythmGameStorage.rhythmSong.SongList.Code = cellView.idCode;
            GameStorage.RhythmGameStorage.rhythmSong.musicCode = cellView.idCode;            
            if (GameStorage.RhythmDifficulty == 1)
            {                
                if (GameStorage.RhythmGameStorage.rhythmSong.highScoreNormal != 0)
                {
                    cellView.highScorText.text = GameStorage.RhythmGameStorage.rhythmSong.highScoreNormal.ConvertCommaString();
                }                    
                else cellView.highScorText.text = "-";

                if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) cellView.rankText.text = "-";
                else cellView.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
            }
            else if (GameStorage.RhythmDifficulty == 2)
            {
                if (GameStorage.RhythmGameStorage.rhythmSong.highScoreHard != 0)
                    cellView.highScorText.text = GameStorage.RhythmGameStorage.rhythmSong.highScoreHard.ConvertCommaString();
                else cellView.highScorText.text = "-";

                if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) cellView.rankText.text = "-";
                else cellView.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
            }
            else if (GameStorage.RhythmDifficulty == 3)
            {
                if (GameStorage.RhythmGameStorage.rhythmSong.highScoreVerHard != 0)
                    cellView.highScorText.text = GameStorage.RhythmGameStorage.rhythmSong.highScoreVerHard.ConvertCommaString();
                else cellView.highScorText.text = "-";

                if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) cellView.rankText.text = "-";
                else cellView.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
            }
            else if (GameStorage.RhythmDifficulty == 4)
            {
                if (GameStorage.RhythmGameStorage.rhythmSong.highScoreExtreme != 0)
                    cellView.highScorText.text = GameStorage.RhythmGameStorage.rhythmSong.highScoreExtreme.ConvertCommaString();
                else cellView.highScorText.text = "-";

                if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) cellView.rankText.text = "-";
                else cellView.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
            }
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
                        if (GameStorage.RhythmGameStorage.rhythmSong.ClaerNormal == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                        else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.ClaerNormal.ToString();
                    }
                    else if(GameStorage.RhythmDifficulty == 2)
                    {
                        if (GameStorage.RhythmGameStorage.rhythmSong.ClaerHard == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                        else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.ClaerHard.ToString();
                    }
                    else if (GameStorage.RhythmDifficulty == 3)
                    {
                        if (GameStorage.RhythmGameStorage.rhythmSong.ClaerVerHard == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                        else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.ClaerVerHard.ToString();
                    }
                    else if (GameStorage.RhythmDifficulty == 4)
                    {
                        if (GameStorage.RhythmGameStorage.rhythmSong.ClaerExtreme == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
                        else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.ClaerExtreme.ToString();
                    }
                }
            }
        }

        public void PreviewPlay(int musicCode)
        {
            string paths = String.Empty;

            for(int i = 0; i < GameStorage.RhythmGameStorage.songLists.Count; i++)
            {
                if (GameStorage.RhythmGameStorage.songLists[i].Code == musicCode)
                {
                    if (GameStorage.PlayerStorage.Locale == "ko")
                    {
                        var path = AssetPathController.PATH_FOLDER_ASSETS +
                                            GameStorage.RhythmGameStorage.rhythmSong.previewMusics[i].KoKRAddress;
                        paths = (string.Format("file://{0}", path));
                        StartCoroutine(InitPreView(paths, musicCode));
                        break;
                    }
                    else if (GameStorage.PlayerStorage.Locale == "en")
                    {
                        var  path = AssetPathController.PATH_FOLDER_ASSETS +
                                            GameStorage.RhythmGameStorage.rhythmSong.previewMusics[i].EnUSAddress;
                        paths = (string.Format("file://{0}", path));
                        StartCoroutine(InitPreView(paths, musicCode));
                        break;
                    }
                }                
            }            
        }

        public IEnumerator InitPreView(string paths, int musicCode)
        {
            using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(paths, AudioType.OGGVORBIS))
            {
                yield return www.SendWebRequest();                
                if (www.result == UnityWebRequest.Result.Success)
                {
                    AudioClip myClip = DownloadHandlerAudioClip.GetContent(www);

                    musicAudio.Add(myClip);
                    priveViewMusic.Add(musicCode, myClip);
                }
            }
        }


        public void MusicRefresh(int index)
        {
            albumcode = index;
            
            rhythmSongList.Clear();            

            foreach (RhythmSongList rhythmSong in SBDataSheet.Instance.RhythmSongList.Values)
            {
                if (albumcode == rhythmSong.RhythmAlbumSong)
                {
                    rhythmSongList.Add(rhythmSong);
                }
            }


            if (on.activeSelf)
            {
                for(int i = rhythmSongList.Count - 1; i >= 0; i--)
                {                    
                    //GameStorage.RhythmGameStorage.rhythmSong.SongList = rhythmSongList[i];
                    GameStorage.RhythmGameStorage.rhythmSong.musicCode = rhythmSongList[i].Code;
                    if (!GameStorage.RhythmGameStorage.rhythmSong.Favorate)
                    {
                        rhythmSongList.RemoveAt(i);
                    }
                }
            }            
              

            loopListView.UpdateAllShownItemSnapData();

            //loopListView.SetListItemCount(-1);
            loopListView.SetListItemCount((rhythmSongList.Count + 2), true);
                       
            loopListView.MovePanelToItemIndex(0, 0);

            inIt();

            loopListView.FinishSnapImmediately();           
        }

        void inIt()
        {
            loopListView.UpdateAllShownItemSnapData();
            loopListView.MovePanelToItemIndex(GameStorage.RhythmSongPos, 0);
            int count = loopListView.ShownItemCount;
            state = State.Idle;
            for (int i = 0; i < count; ++i)
            {
                LoopListViewItem2 item = loopListView.GetShownItemByIndex(i);

                RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
                if (itemScript != null)
                {
                    if ((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
                    {
                        itemScript.MainIcon.GetComponent<Image>().sprite = this.selectImage;
                        itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(1050f, 145f);
                    }
                    else
                    {
                        itemScript.MainIcon.GetComponent<Image>().sprite = this.initImage;
                        itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(820f, 145f);
                    }
                    itemScript.preview.gameObject.SetActive(true);                    
                    itemScript.selectSong.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    itemScript.ranking.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    itemScript.BG.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    if((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging) itemScript.preview.Play();
                    itemScript.difficultyName = songLevelName;
                    itemScript.mvImage.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging && itemScript.isMv);
                    itemScript.songSelect.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    itemScript.musicView = this;
                    itemScript.preview.Stop();
                    itemScript.preview.clip = null;
                    if ((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
                    {
                        cellView = itemScript;
                        GameStorage.RhythmCode = itemScript.idCode;
                        difficultyLock[0].gameObject.SetActive((0 <= itemScript.difficulty - 1));
                        difficultyLock[1].gameObject.SetActive((1 <= itemScript.difficulty - 1));
                        difficultyLock[2].gameObject.SetActive((2 <= itemScript.difficulty - 1));
                        difficultyLock[3].gameObject.SetActive((3 <= itemScript.difficulty - 1));                        
                        OnDifficulty(GameStorage.RhythmDifficulty - 1);
                    }                    
                }
            }            
        }

        public void PerviewVolume()
        {
            if(cellView != null)
            cellView.preview.volume = GameScene.Instance.AudioController.GetRhythmBGM(AudioController.VoiceBundle.RhythmInGame);                        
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
            RhythmSettingPopup.Params setting = new RhythmSettingPopup.Params();
            setting.headerText = "옵션 설정";
            setting.noteSettingText = "노트 설정";
            setting.noteSpeedText = "노트 속도";
            setting.noteTimingText = "타이밍 판정";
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
                    GameStorage.RhythmCode = cellView.idCode;
                    GameStorage.RhythmDifficulty = 1;
                    Difficulty();
                    Grad();
                    break;
                case 1:
                    difficultyLock[0].sprite = difficultyBG[1];
                    difficultyLock[1].sprite = difficultyBG[0];
                    difficultyLock[2].sprite = difficultyBG[1];
                    difficultyLock[3].sprite = difficultyBG[1];
                    songLevelName = difficultyLock[1].gameObject.name;
                    GameStorage.RhythmCode = cellView.idCode;
                    GameStorage.RhythmDifficulty = 2;
                    Difficulty();
                    Grad();
                    break;
                case 2:
                    difficultyLock[0].sprite = difficultyBG[1];
                    difficultyLock[1].sprite = difficultyBG[1];
                    difficultyLock[2].sprite = difficultyBG[0];
                    difficultyLock[3].sprite = difficultyBG[1];
                    songLevelName = difficultyLock[2].gameObject.name;
                    GameStorage.RhythmCode = cellView.idCode;
                    GameStorage.RhythmDifficulty = 3;
                    Difficulty();
                    Grad();
                    break;
                case 3:
                    difficultyLock[0].sprite = difficultyBG[1];
                    difficultyLock[1].sprite = difficultyBG[1];
                    difficultyLock[2].sprite = difficultyBG[1];
                    difficultyLock[3].sprite = difficultyBG[0];
                    songLevelName = difficultyLock[3].gameObject.name;
                    GameStorage.RhythmCode = cellView.idCode;
                    GameStorage.RhythmDifficulty = 4;
                    Difficulty();
                    Grad();
                    break;
            }
        }


        public void RefreshSongList(List<RhythmGameStorage.SongData> songDataList)
        {
            this.rhythmSongList.Clear();

            foreach (var song in songDataList)
            {
                this.rhythmSongList.Add(song.songData);
            }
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
