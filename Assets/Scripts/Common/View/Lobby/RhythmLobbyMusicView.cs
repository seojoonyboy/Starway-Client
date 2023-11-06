using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Snowballs.Client.Controller;
using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using SuperScrollView;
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
        [SerializeField] private LoopListView2 loopListView;
        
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

        //List<RhythmSongList> rhythmSongList = new List<RhythmSongList>();
        List<RhythmSongList> rhythmSongList;
        List<RhythmPlayPreviewMusic> previewMusics;

        public Dictionary<int, int> musicFavorite = new Dictionary<int, int>();

        public GameObject on;
        public GameObject off;

        [SerializeField] Image[] difficultyLock;
        [SerializeField] private Sprite[] difficultyBG;

        public static RhythmLobbyMusicView Instance = null;

        int albumcode = 0;

        public string songLevelName;

        RhythmLobbyMusicCellView cellView;

        private void Start()
        {            
            Instance = this;
            rhythmSongList = GameStorage.RhythmGameStorage.songLists;
            previewMusics = GameStorage.RhythmGameStorage.rhythmSong.previewMusics;

            for(int i = 0; i < GameStorage.RhythmGameStorage.songLists.Count; i++)
            {
                PreviewPlay(rhythmSongList[i].Code);
            }            

            //if (musicFavorite.Count == 0)
            //{
            //    for(int i = 0; i < rhythmSongList.Count; i++)
            //    {
            //        if(PlayerPrefs.HasKey(rhythmSongList[i].Code.ToString()) && PlayerPrefs.HasKey(rhythmSongList[i].Code.ToString() + "value"))
            //        {
            //            musicFavorite.Add(PlayerPrefs.GetInt(rhythmSongList[i].Code.ToString()), PlayerPrefs.GetInt(rhythmSongList[i].Code.ToString() + "value"));
            //        }
            //        else
            //        {
            //            PlayerPrefs.SetInt(rhythmSongList[i].Code.ToString(), rhythmSongList[i].Code);
            //            PlayerPrefs.SetInt(rhythmSongList[i].Code.ToString() + "value", 0);
            //            musicFavorite.Add(PlayerPrefs.GetInt(rhythmSongList[i].Code.ToString()), PlayerPrefs.GetInt(rhythmSongList[i].Code.ToString() + "value"));
            //        }                    
            //    }
            //}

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
            

            // 기존 데이터 갯수 + 4 무조건
            loopListView.InitListView((rhythmSongList.Count) + 2, OnGetItemByIndex);
            

            loopListView.mOnEndDragAction += () => { state = State.Move; };
            loopListView.mOnBeginDragAction += () => { state = State.Move; };
            
            // 움직임기 끝났을때 Idle상태면 Start상태로 바꿔주고 아니라면 Stop상태로 바꿔준다.
            loopListView.mOnSnapItemFinished += (arg,_) => { state = state == State.Idle ? State.Start : State.Stop; };
            
            StartSettingMusic().Forget();            
        }

        public LoopListViewItem2 OnGetItemByIndex(LoopListView2 listView, int index)
        {            

            if (index < 0)
            {
                return null;
            }

            // index == 1 추가하면 앞쪽에 빈 오브젝트 추가됨 // 셀의 앞쪽 오브젝트 추가용
            if (index == 0)
            {
                LoopListViewItem2 itemEmpty = listView.NewListViewItem("dummy");
                return itemEmpty;
            }
            
            // index == dataMaxCount 추가하면 뒤쪽에 빈 오브젝트 추가됨 // 셀의 뒤쪽 오브젝트 추가용
            if (index == rhythmSongList.Count + 1)
            {
                LoopListViewItem2 itemEmpty = listView.NewListViewItem("dummy");
                return itemEmpty;
            }

            // 데이터 추가!
            RhythmLobbyMusicCellView.Params itemData = null;
            if (index != 0 && index != rhythmSongList.Count + 1)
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
            //LoadAudioPriveTask().Forget();
            data.code = GameStorage.RhythmGameStorage.rhythmSong.SongList.Code;            
            data.data = "비버";
            data.image = this.initImage;
            data.title = GameStorage.RhythmGameStorage.rhythmSong.TitleSongLocale;
            //data.previewMusic = musicAudio[index - 1]; PreviewMusic
            //if(priveViewMusic.ContainsKey(GameStorage.RhythmGameStorage.rhythmSong.SongList.Code))
            //{
            //    data.previewMusic = priveViewMusic[GameStorage.RhythmGameStorage.rhythmSong.SongList.Code];
            //}                 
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
            if(musicFavorite.ContainsKey(data.code)) data.isfavorite = musicFavorite[data.code];
            data.view = this;
            data.songRrade = (Type.RhythmLeaderCardsGrade)GameStorage.RhythmGameStorage.rhythmSong.SongList.RhythmStartRank;
            data.favorite = GameStorage.RhythmGameStorage.rhythmSong.Favorate;
            var mv = GameStorage.RhythmGameStorage.rhythmSong.SongList.GetRhythmBackground().Find(x => x.PlayBackgroundType == 1);
            var noraml = GameStorage.RhythmGameStorage.rhythmSong.SongList.GetRhythmBackground().Find(x => x.PlayBackgroundType == 2);
            var stage = GameStorage.RhythmGameStorage.rhythmSong.SongList.GetRhythmBackground().Find(x => x.PlayBackgroundType == 3);            
            data.MV = mv != null;
            data.Normal = noraml != null;
            data.Stage = stage != null;

            //if (priveViewMusic != null)
            //{
            //    data.previewMusic = priveViewMusic[data.code];
            //}
            return data;
        }

        //public async UniTask LoadAudioPriveTask()
        //{            
        //    await LoadAudioAsync(GameStorage.RhythmGameStorage.rhythmSong.PreviePath);
        //}
        //async UniTask LoadAudioAsync(string path)
        //{
        //    bool isResult = false;

        //    using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(path, AudioType.OGGVORBIS))
        //    {
        //        await www.SendWebRequest();

        //        if (www.result == UnityWebRequest.Result.ConnectionError)
        //        {
        //            SBDebug.Log(www.error);
        //        }
        //        else
        //        {
        //            AudioClip audioClip = DownloadHandlerAudioClip.GetContent(www);
        //            if(!priveViewMusic.ContainsKey(GameStorage.RhythmGameStorage.rhythmSong.SongList.Code))
        //            {
        //                priveViewMusic.Add(GameStorage.RhythmGameStorage.rhythmSong.SongList.Code, audioClip);
        //            }                    
        //        }

        //        isResult = true;
        //    }

        //    await UniTask.WaitUntil(() => isResult);
        //}

        async UniTask StartSettingMusic()
        {            
            while (true)
            {
                await UniTask.WaitUntil(() => state != State.Stop );
                SetMusicGraphics();
            }
        }
        
        private void SetMusicGraphics()
        {
            loopListView.UpdateAllShownItemSnapData();
            int count = loopListView.ShownItemCount;
            for (int i = 0; i < count; ++i)
            {
                LoopListViewItem2 item = loopListView.GetShownItemByIndex(i);
                
                RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
                if (itemScript != null)
                {
                    //float scale = 1 - Mathf.Abs(item.DistanceWithViewPortSnapCenter) / 400f;
                    
                    //scale = Mathf.Clamp(scale, 0.4f, 1);

                    //itemScript.MainIcon.GetComponent<CanvasGroup>().alpha = scale;
                    //itemScript.MainIcon.transform.localScale = new Vector3(scale, scale, 1);                    
                    if ((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
                    {
                        itemScript.MainIcon.GetComponent<Image>().sprite = this.selectImage;
                        itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(1100f, 145f);
                    }
                    else
                    {
                        itemScript.MainIcon.GetComponent<Image>().sprite = this.initImage;
                        itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(870f, 145f);
                    }
                    
                    itemScript.preview.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    //PreviewPlay(itemScript.idCode);
                    //itemScript.preview.clip = musicAudio;
                    itemScript.selectSong.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    itemScript.ranking.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    itemScript.BG.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    itemScript.mvImage.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging && itemScript.isMv);
                    itemScript.difficultyName = songLevelName;

                    if((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
                    {                        
                        difficultyLock[0].gameObject.SetActive((0 <= itemScript.difficulty - 1));
                        difficultyLock[1].gameObject.SetActive((1 <= itemScript.difficulty - 1));
                        difficultyLock[2].gameObject.SetActive((2 <= itemScript.difficulty - 1));
                        difficultyLock[3].gameObject.SetActive((3 <= itemScript.difficulty - 1));
                        itemScript.preview.clip = priveViewMusic[itemScript.idCode];
                        itemScript.preview.Play();
                        itemScript.preview.volume = GameScene.Instance.AudioController.GetRhythmBGM(AudioController.VoiceBundle.RhythmInGame);
                        cellView = itemScript;
                        OnDifficulty(0);
                    }

                    switch (state)
                    {
                        case State.Start :
                            itemScript.preview.PlayDelayed(1.0f);
                            state = State.Stop;
                            break;
                        case State.Move :                                                        
                            break;
                    }                    
                }
            }                        
        }

        public void PreviewPlay(int musicCode)
        {
            string paths = String.Empty;

            for(int i = 0; i < previewMusics.Count; i++)
            {
                if (previewMusics[i].Code == musicCode)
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

                // SBDebug.Log("InitLobbyBGM res : " + www.result);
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
            //musicAudio.Clear();
            //for(int i = 0; i < GameStorage.RhythmGameStorage.songLists.Count; i++)
            //{
            //    if(albumcode == GameStorage.RhythmGameStorage.songLists[i].RhythmAlbumSong)
            //    {
            //        rhythmSongList.Add(GameStorage.RhythmGameStorage.songLists[i]);
            //    }
            //}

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
                    //if (musicFavorite.Count != 0)
                    //{
                    //    if (musicFavorite[rhythmSongList[i].Code] == 0)
                    //    {
                    //        rhythmSongList.RemoveAt(i);
                    //    }
                    //}
                    GameStorage.RhythmGameStorage.rhythmSong.SongList = rhythmSongList[i];
                    if(!GameStorage.RhythmGameStorage.rhythmSong.Favorate)
                    {
                        rhythmSongList.RemoveAt(i);
                    }
                }
            }            
              

            loopListView.UpdateAllShownItemSnapData();

            loopListView.SetListItemCount((rhythmSongList.Count+ 2), true);
                       
            loopListView.MovePanelToItemIndex(0, 0);
            
            inIt();

            loopListView.FinishSnapImmediately();           
        }

        void inIt()
        {
            loopListView.UpdateAllShownItemSnapData();
            int count = loopListView.ShownItemCount;
            state = State.Idle;
            for (int i = 0; i < count; ++i)
            {
                LoopListViewItem2 item = loopListView.GetShownItemByIndex(i);

                RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
                if (itemScript != null)
                {
                    //float scale = 1 - Mathf.Abs(item.DistanceWithViewPortSnapCenter) / 400f;

                    //scale = Mathf.Clamp(scale, 0.4f, 1);

                    //itemScript.MainIcon.GetComponent<CanvasGroup>().alpha = scale;
                    //itemScript.MainIcon.transform.localScale = new Vector3(scale, scale, 1);
                    if ((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
                    {
                        itemScript.MainIcon.GetComponent<Image>().sprite = this.selectImage;
                    }
                    else
                    {
                        itemScript.MainIcon.GetComponent<Image>().sprite = this.initImage;
                    }
                    itemScript.preview.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);                    
                    itemScript.selectSong.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    itemScript.ranking.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    itemScript.BG.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    if((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging) itemScript.preview.Play();
                    itemScript.difficultyName = songLevelName;
                    itemScript.mvImage.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging && itemScript.isMv);
                    //if (musicFavorite[itemScript.idCode] == 0) itemScript.action = false;
                    //else itemScript.action = true;

                    itemScript.musicView = this;

                    if ((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
                    {
                        difficultyLock[0].gameObject.SetActive((0 <= itemScript.difficulty - 1));
                        difficultyLock[1].gameObject.SetActive((1 <= itemScript.difficulty - 1));
                        difficultyLock[2].gameObject.SetActive((2 <= itemScript.difficulty - 1));
                        difficultyLock[3].gameObject.SetActive((3 <= itemScript.difficulty - 1));
                    }                    
                }
            }

            OnDifficulty(0);
        }

        public void PerviewVolume()
        {

            cellView.preview.volume = GameScene.Instance.AudioController.GetRhythmBGM(AudioController.VoiceBundle.RhythmInGame);

            //int count = loopListView.ShownItemCount;
            //for (int i = 0; i < count; ++i)
            //{
            //    LoopListViewItem2 item = loopListView.GetShownItemByIndex(i);
            //    RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
            //    if ((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
            //    {
            //        itemScript.preview.volume = GameScene.Instance.AudioController.GetRhythmBGM(AudioController.VoiceBundle.RhythmInGame);
            //    }
            //}
            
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
                    break;
                case 1:
                    difficultyLock[0].sprite = difficultyBG[1];
                    difficultyLock[1].sprite = difficultyBG[0];
                    difficultyLock[2].sprite = difficultyBG[1];
                    difficultyLock[3].sprite = difficultyBG[1];
                    songLevelName = difficultyLock[1].gameObject.name;
                    break;
                case 2:
                    difficultyLock[0].sprite = difficultyBG[1];
                    difficultyLock[1].sprite = difficultyBG[1];
                    difficultyLock[2].sprite = difficultyBG[0];
                    difficultyLock[3].sprite = difficultyBG[1];
                    songLevelName = difficultyLock[2].gameObject.name;
                    break;
                case 3:
                    difficultyLock[0].sprite = difficultyBG[1];
                    difficultyLock[1].sprite = difficultyBG[1];
                    difficultyLock[2].sprite = difficultyBG[1];
                    difficultyLock[3].sprite = difficultyBG[0];
                    songLevelName = difficultyLock[3].gameObject.name;
                    break;
            }
        }
    }
}
