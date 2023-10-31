using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Snowballs.Client.Model;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using SuperScrollView;
using UnityEngine;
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
        public AudioClip[] musicAudio;

        public AnimationType mAnimaionType = AnimationType.Clip;

        //List<RhythmSongList> rhythmSongList = new List<RhythmSongList>();
        List<RhythmSongList> rhythmSongList;        

        public Dictionary<int, int> musicFavorite = new Dictionary<int, int>();

        public GameObject on;
        public GameObject off;

        [SerializeField] Image[] difficultyLock;
        [SerializeField] private Sprite[] difficultyBG;
        

        int albumcode = 0;

        public string songLevelName;

        private void Start()
        {            
            rhythmSongList = GameStorage.RhythmGameStorage.songLists;

            if (musicFavorite.Count == 0)
            {
                for(int i = 0; i < rhythmSongList.Count; i++)
                {
                    if(PlayerPrefs.HasKey(rhythmSongList[i].Code.ToString()) && PlayerPrefs.HasKey(rhythmSongList[i].Code.ToString() + "value"))
                    {
                        musicFavorite.Add(PlayerPrefs.GetInt(rhythmSongList[i].Code.ToString()), PlayerPrefs.GetInt(rhythmSongList[i].Code.ToString() + "value"));
                    }
                    else
                    {
                        PlayerPrefs.SetInt(rhythmSongList[i].Code.ToString(), rhythmSongList[i].Code);
                        PlayerPrefs.SetInt(rhythmSongList[i].Code.ToString() + "value", 0);
                        musicFavorite.Add(PlayerPrefs.GetInt(rhythmSongList[i].Code.ToString()), PlayerPrefs.GetInt(rhythmSongList[i].Code.ToString() + "value"));
                    }                    
                }
            }

            for(int i = 0; i < difficultyLock.Length; i++)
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
            //loopListView.InitListView(dataMaxCount, OnGetItemByIndex);

            loopListView.mOnEndDragAction += () => { state = State.Move; };
            loopListView.mOnBeginDragAction += () => { state = State.Move; };
            
            // 움직임기 끝났을때 Idle상태면 Start상태로 바꿔주고 아니라면 Stop상태로 바꿔준다.
            loopListView.mOnSnapItemFinished += (arg,_) => { state = state == State.Idle ? State.Start : State.Stop; };

            //if (GameStorage.PlayerStorage.rhythmFavorite != null)
            //{
            //    for (int i = 0; i < GameStorage.PlayerStorage.rhythmFavorite.Count; i++)
            //    {
            //        Debug.Log("리스트 : " + GameStorage.PlayerStorage.rhythmFavorite[i]);
            //    }
            //}
            //else Debug.Log("내용이 없음");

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
            //index = index - 2;

            // index == dataMaxCount 추가하면 뒤쪽에 빈 오브젝트 추가됨 // 셀의 뒤쪽 오브젝트 추가용
            if (index == rhythmSongList.Count + 1)
            {
                LoopListViewItem2 itemEmpty = listView.NewListViewItem("dummy");
                return itemEmpty;
            }

            //if (index < 0 || index >= dataMaxCount)
            //{
            //    return null;
            //}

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

            GameStorage.RhythmGameStorage.rhythmSong.SongList = rhythmSongList[index - 1];

            data.code = GameStorage.RhythmGameStorage.rhythmSong.SongList.Code;
            data.data = "비버";
            data.image = this.initImage;
            data.title = GameStorage.RhythmGameStorage.rhythmSong.TitleSongLocale;
            data.previewMusic = musicAudio[index - 1];
            data.level = GameStorage.RhythmGameStorage.rhythmSong.SongLevel;
            data.alumCode = GameStorage.RhythmGameStorage.rhythmSong.SongList.RhythmAlbumSong;
            data.levelName = songLevelName;
            data.isfavorite = musicFavorite[data.code];
            data.view = this;
            data.songRrade = (Type.RhythmLeaderCardsGrade)GameStorage.RhythmGameStorage.rhythmSong.SongList.RhythmStartRank;
            data.backgroundtype = GameStorage.RhythmGameStorage.rhythmSong.PlayBackgroundType;
            //if (albumcode == rhythmSongList[index - 1].RhythmAlbumSong)
            //{
            //    data.code = rhythmSongList[index - 1].Code;
            //    data.data = "비버";
            //    data.image = this.initImage;                

            //    data.title = LocaleController.GetLocale(SBDataSheet.Instance.RhythmSongList[data.code].GetRhythmSongLocaleByRhythmSongLocale());
                
            //    data.previewMusic = musicAudio[index - 1];
            //    //data.level = rhythmSongList[index - 1].RhythmSongLevel;
            //    data.level = rhythmSongList[index - 1].GetRhythmLevelTypeByRhythmSongLevel().Code;
            //    data.alumCode = albumcode;
            //    data.levelName = songLevelName;
            //    data.isfavorite = musicFavorite[data.code];
            //    var rhythmSong = rhythmSongList[index - 1];
            //    data.view = this;
            //    data.songRrade = (Type.RhythmLeaderCardsGrade)rhythmSongList[index - 1].RhythmStartRank;
            //    foreach (var bundle in SBDataSheet.Instance.RhythmBackgroundBundle.Values)
            //    {
            //        if(rhythmSong.RhythmBackground == bundle.Bundle)
            //        {
            //            data.backgroundtype = bundle.PlayBackgroundType;
            //            break;
            //        }
            //    }                
            //}                       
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
                    float scale = 1 - Mathf.Abs(item.DistanceWithViewPortSnapCenter) / 400f;
                    
                    scale = Mathf.Clamp(scale, 0.4f, 1);

                    itemScript.MainIcon.GetComponent<CanvasGroup>().alpha = scale;
                    itemScript.MainIcon.transform.localScale = new Vector3(scale, scale, 1);                    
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
                    itemScript.selectSong.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    itemScript.ranking.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    itemScript.BG.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    itemScript.mvImage.SetActive(itemScript.bgType == 1);
                    itemScript.difficultyName = songLevelName;

                    if((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
                    {                        
                        difficultyLock[0].gameObject.SetActive((0 <= itemScript.difficulty - 1));
                        difficultyLock[1].gameObject.SetActive((1 <= itemScript.difficulty - 1));
                        difficultyLock[2].gameObject.SetActive((2 <= itemScript.difficulty - 1));
                        difficultyLock[3].gameObject.SetActive((3 <= itemScript.difficulty - 1));

                        OnDifficulty(0);
                    }

                    




                    switch (state)
                    {
                        case State.Start :
                            itemScript.preview.PlayDelayed(1.0f);
                            state = State.Stop;
                            break;
                        case State.Move :
                            //itemScript.preview.playOnAwake = true;
                            itemScript.preview.Play();                            
                            break;
                    }                    
                }
            }            
            //state = State.Stop;
        }

        public void MusicRefresh(int index)
        {
            albumcode = index;
            //for (int i = 0; i < rhythmSongList.Count; ++i)
            //{
            //    if (index == rhythmSongList[i].RhythmAlbumSong)
            //    {
            //        ++dataMaxCount;
            //    }

            //}

            rhythmSongList.Clear();



            foreach (RhythmSongList rhythmSong in SBDataSheet.Instance.RhythmSongList.Values)
            {
                if (albumcode == rhythmSong.RhythmAlbumSong)
                {
                    rhythmSongList.Add(rhythmSong);
                }
            }

           
            if(on.activeSelf)
            {
                for(int i = rhythmSongList.Count - 1; i >= 0; i--)
                {
                    if (musicFavorite.Count != 0)
                    {
                        if (musicFavorite[rhythmSongList[i].Code] == 0)
                        {
                            rhythmSongList.RemoveAt(i);
                        }
                    }
                }
            }


            //dataMaxCount = index+1;            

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
                    float scale = 1 - Mathf.Abs(item.DistanceWithViewPortSnapCenter) / 400f;

                    scale = Mathf.Clamp(scale, 0.4f, 1);

                    itemScript.MainIcon.GetComponent<CanvasGroup>().alpha = scale;
                    itemScript.MainIcon.transform.localScale = new Vector3(scale, scale, 1);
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
                    itemScript.preview.Play();
                    itemScript.difficultyName = songLevelName;
                    itemScript.mvImage.SetActive(itemScript.bgType == 1);                    
                    if (musicFavorite[itemScript.idCode] == 0) itemScript.action = false;
                    else itemScript.action = true;

                    itemScript.musicView = this;

                    if ((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
                    {
                        difficultyLock[0].gameObject.SetActive((0 <= itemScript.difficulty - 1));
                        difficultyLock[1].gameObject.SetActive((1 <= itemScript.difficulty - 1));
                        difficultyLock[2].gameObject.SetActive((2 <= itemScript.difficulty - 1));
                        difficultyLock[3].gameObject.SetActive((3 <= itemScript.difficulty - 1));
                    }

                    //state = State.Idle;
                }
            }

            OnDifficulty(0);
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
