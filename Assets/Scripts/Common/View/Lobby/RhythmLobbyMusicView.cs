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

        public static RhythmLobbyMusicView Instance = null;

        int albumcode = 0;
        public int AlbumCode => albumcode;

        public string songLevelName;

        RhythmLobbyMusicCellView cellView;

        private List<float> number = new List<float>();

        public bool ismove = true;

        int songpos;

        public GameObject musicMask;

        private void Start()
        {            
            Instance = this;

            if (Screen.height > 2048)
            {
                Debug.Log("dddd");
                musicMask.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 1170f);
            }
            else
            {
                Debug.Log("height : " + Screen.height);
                musicMask.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 820f);
            }



            GameStorage.MySongSortType = 3;

            //state = State.Idle;

            //loopListView.SetSnapTargetItemIndex(GameStorage.RhythmSongPos);
            //loopListView.SetSnapTargetItemIndex(3, 3400);
            // 기존 데이터 갯수 + 4 무조건
            //loopListView.InitListView(-1, OnGetItemByIndex);
            //loopListView.InitListView((rhythmSongList.Count) + 2, OnGetItemByIndex);


            //loopListView.mOnEndDragAction += () => { state = State.Move; };
            //loopListView.mOnBeginDragAction += () => { state = State.Move; };
            //loopListView.mOnDragingAction += () => 
            //{
            //if (loopListView.CurSnapNearestItemIndex == 1) songpos = 1; 
            //else if (loopListView.CurSnapNearestItemIndex == rhythmSongList.Count) songpos = rhythmSongList.Count;                     
            //};
            //loopListView.mOnSnapNearestChanged = SetMusicGraphics;
            //loopListView.MovePanelToItemIndex(0, 0);
            //loopListView.FinishSnapImmediately();           

            // 움직임기 끝났을때 Idle상태면 Start상태로 바꿔주고 아니라면 Stop상태로 바꿔준다.
            loopListView.mOnSnapItemFinished += (arg, _) =>
            {
                //state = state == State.Idle ? State.Start : State.Stop;
                //ismove = true;                
                if (ismove)
                {
                    StartCoroutine(DefaultSelect());
                }                
            };

            loopListView.mOnDragingAction += () =>
            {
                Debug.Log("index : " + loopListView.CurSnapNearestItemIndex);
                //if (loopListView.CurSnapNearestItemIndex > rhythmSongList.Count)
                //{
                //    Release();
                //}
            };


            for (int i = 0; i < 4; i++)
            {
                //if (i == 3)
                //{
                //    this.dropdown.options[i].text = "즐겨찾기";
                //}
                //else
                this.dropdown.options[i].text = LocaleController.GetSystemLocale(40528 + i);

            }
            this.dropDownText.text = LocaleController.GetSystemLocale(40528 + GameStorage.MySongSortType);
            this.dropdown.value = GameStorage.MySongSortType - 1;                  
        }

        IEnumerator DefaultSelect()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForSeconds(0.2f);
            DefaultSong();
            Grad();
        }
        void DefaultSong()
        {
            LoopListViewItem2 item = null;
            int count = loopListView.ShownItemCount;
            if(count > 0 && count < 4)
            item = loopListView.GetShownItemByIndex(1);
            else item = loopListView.GetShownItemByIndex(1);
            RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
            RhythmLobbyScene.instance.OnClick(itemScript.gameObject);
            loopListView.SetSnapTargetItemIndex(itemScript.di);
            Volume(itemScript);
            ismove = false;
        }

        void Release()
        {
            int count = loopListView.ShownItemCount;
            LoopListViewItem2 item = null;
            for(int i = 0; i < count; i++)
            {
                item = loopListView.GetShownItemByIndex(i);
                RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
                if(itemScript != null)
                {
                    if(itemScript.isSelect)
                    {
                        itemScript.SongRelease();
                        //GameScene.Instance.AudioController.StopPreviewMusic();                        
                    }                    
                }                
            }
        }

        int val = 0;
        public LoopListViewItem2 OnGetItemByIndex(LoopListView2 listView, int index)
        {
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
                    loopListView.SetSnapTargetItemIndex(cellView.di);
                    Volume(cellView);
                });                                
            }            
            // 마지막으로 추가한 데이터를 설정해준다.
            itemScript.SetData(itemData, index);
            //cellView = itemScript;
            itemScript2.SetAnimationType(mAnimaionType);

            if (RhythmLobbyScene.instance.itemScript2 != null)
            {
                StartCoroutine(InitItem());
            }

            return item;
        }

        IEnumerator InitItem()
        {            
            yield return new WaitForEndOfFrame();
            yield return new WaitForSeconds(0.3f);
            RhythmLobbyScene.instance.itemScript2.SongRelease();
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
            return data;
        }
       
        //private void SetMusicGraphics()
        //{
        //    loopListView.UpdateAllShownItemSnapData();
        //    int count = loopListView.ShownItemCount;

        //     for (int i = 0; i < count; ++i)
        //    {
        //        LoopListViewItem2 item = loopListView.GetShownItemByIndex(i);

        //        RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
        //        if (itemScript != null)
        //        {
        //            if ((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
        //            {
        //                itemScript.MainIcon.GetComponent<Image>().sprite = this.selectImage;
        //                itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(1050f, 145f);
        //                itemScript.highScorText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-418, 40);
        //                GameStorage.RhythmSongPos = itemScript.di;
        //            }
        //            else
        //            {
        //                itemScript.MainIcon.GetComponent<Image>().sprite = this.initImage;
        //                itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(820f, 145f);
        //                itemScript.highScorText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-170, 40);
        //            }

        //            itemScript.selectSong.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
        //            itemScript.ranking.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
        //            itemScript.BG.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
        //            itemScript.mvImage.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging && itemScript.isMv);
        //            //itemScript.highScorText.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
        //            itemScript.difficultyName = songLevelName;
        //            itemScript.preview.gameObject.SetActive(true);
        //            itemScript.preview.clip = null;
        //            itemScript.preview.mute = true;
        //            itemScript.songSelect.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
        //            itemScript.preview.Stop();
        //            GameScene.Instance.AudioController.GetRhythmPreviewAudioClip(itemScript.idCode);

        //            if ((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
        //            {
        //                cellView = itemScript;
        //                GameStorage.RhythmCode = itemScript.idCode;
        //                GameStorage.RhythmSongPos = loopListView.CurSnapNearestItemIndex;
        //                difficultyLock[0].gameObject.SetActive((0 <= itemScript.difficulty - 1));
        //                difficultyLock[1].gameObject.SetActive((1 <= itemScript.difficulty - 1));
        //                difficultyLock[2].gameObject.SetActive((2 <= itemScript.difficulty - 1));
        //                difficultyLock[3].gameObject.SetActive((3 <= itemScript.difficulty - 1));
        //                //if (priveViewMusic[itemScript.idCode] != null)
        //                //{
        //                //    itemScript.preview.clip = priveViewMusic[itemScript.idCode];
        //                //}                        

        //                if (ismove)
        //                {
        //                    ismove = false;
        //                    CommonProcessController.PlayEffectSound("Lobby", 5, 1f);
        //                }

        //                Difficulty();
        //                itemScript.preview.volume = GameScene.Instance.AudioController.GetRhythmBGM(AudioController.VoiceBundle.RhythmInGame);
        //                //itemScript.preview.PlayDelayed(0.1f);
        //                GameScene.Instance.AudioController.PlayRhythmPreviewBGM(itemScript.idCode, itemScript.preview.volume, 100f);
        //                itemScript.preview.mute = false;
        //                Debug.Log(GameStorage.RhythmCode);
        //                Debug.Log(GameStorage.RhythmDifficulty);
        //                OnDifficulty(GameStorage.RhythmDifficulty - 1);
        //                if (GameStorage.RhythmDifficulty == 1)
        //                {
        //                    GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
        //                    if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
        //                    else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
        //                }
        //                else if (GameStorage.RhythmDifficulty == 2)
        //                {
        //                    GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
        //                    if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
        //                    else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
        //                }
        //                else if (GameStorage.RhythmDifficulty == 3)
        //                {
        //                    GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
        //                    if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
        //                    else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
        //                }
        //                else if (GameStorage.RhythmDifficulty == 4)
        //                {
        //                    GameStorage.RhythmGameStorage.rhythmSong.musicCode = itemScript.idCode;
        //                    if (GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade == Type.RhythmLeaderCardsGrade.None) itemScript.rankText.text = "-";
        //                    else itemScript.rankText.text = GameStorage.RhythmGameStorage.rhythmSong.rhythmClaerGrade.ToString();
        //                }
        //            }
        //            switch (state)
        //            {
        //                case State.Start:
        //                    itemScript.preview.PlayDelayed(1.0f);
        //                    state = State.Stop;
        //                    break;
        //                case State.Stop:
        //                    //ismove = true;                            
        //                    break;
        //            }
        //        }
        //    }
        //}

        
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
                        if (GameStorage.RhythmGameStorage.rhythmSong.ClaerNormal == Type.RhythmLeaderCardsGrade.None) itemScript.rankImage.gameObject.SetActive(false);
                        else itemScript.SetRankImage((int)GameStorage.RhythmGameStorage.rhythmSong.ClaerNormal);

                        if (GameStorage.RhythmGameStorage.rhythmSong.highScoreNormal == 0) 
                            itemScript.highScorText.text = "-";
                        else itemScript.highScorText.text = GameStorage.RhythmGameStorage.rhythmSong.highScoreNormal.ConvertCommaString();
                    }
                    else if (GameStorage.RhythmDifficulty == 2)
                    {
                        if (GameStorage.RhythmGameStorage.rhythmSong.ClaerHard == Type.RhythmLeaderCardsGrade.None) itemScript.rankImage.gameObject.SetActive(false);
                        else itemScript.SetRankImage((int)GameStorage.RhythmGameStorage.rhythmSong.ClaerNormal);

                        if (GameStorage.RhythmGameStorage.rhythmSong.highScoreHard == 0)
                            itemScript.highScorText.text = "-";
                        else itemScript.SetRankImage((int)GameStorage.RhythmGameStorage.rhythmSong.ClaerNormal);
                    }
                    else if (GameStorage.RhythmDifficulty == 3)
                    {
                        if (GameStorage.RhythmGameStorage.rhythmSong.ClaerVerHard == Type.RhythmLeaderCardsGrade.None) itemScript.rankImage.gameObject.SetActive(false);
                        else itemScript.SetRankImage((int)GameStorage.RhythmGameStorage.rhythmSong.ClaerNormal);

                        if (GameStorage.RhythmGameStorage.rhythmSong.highScoreVerHard == 0)
                            itemScript.highScorText.text = "-";
                        else itemScript.highScorText.text = GameStorage.RhythmGameStorage.rhythmSong.highScoreVerHard.ConvertCommaString();
                    }
                    else if (GameStorage.RhythmDifficulty == 4)
                    {
                        if (GameStorage.RhythmGameStorage.rhythmSong.ClaerExtreme == Type.RhythmLeaderCardsGrade.None) itemScript.rankImage.gameObject.SetActive(false);
                        else itemScript.SetRankImage((int)GameStorage.RhythmGameStorage.rhythmSong.ClaerNormal);

                        if (GameStorage.RhythmGameStorage.rhythmSong.highScoreExtreme == 0)
                            itemScript.highScorText.text = "-";
                        else itemScript.highScorText.text = GameStorage.RhythmGameStorage.rhythmSong.highScoreExtreme.ConvertCommaString();
                    }
                }
            }                        
        }

        //public void PreviewPlay(int musicCode)
        //{
        //    string paths = String.Empty;

        //    for(int i = 0; i < GameStorage.RhythmGameStorage.songLists.Count; i++)
        //    {
        //        if (GameStorage.RhythmGameStorage.songLists[i].Code == musicCode)
        //        {
        //            if (GameStorage.PlayerStorage.Locale == "ko")
        //            {
        //                var path = AssetPathController.PATH_FOLDER_ASSETS +
        //                                    GameStorage.RhythmGameStorage.rhythmSong.previewMusics[i].KoKRAddress;
        //                paths = (string.Format("file://{0}", path));
        //                StartCoroutine(InitPreView(paths, musicCode));
        //                break;
        //            }
        //            else if (GameStorage.PlayerStorage.Locale == "en")
        //            {
        //                var  path = AssetPathController.PATH_FOLDER_ASSETS +
        //                                    GameStorage.RhythmGameStorage.rhythmSong.previewMusics[i].EnUSAddress;
        //                paths = (string.Format("file://{0}", path));
        //                StartCoroutine(InitPreView(paths, musicCode));
        //                break;
        //            }
        //        }                
        //    }            
        //}

        //public IEnumerator InitPreView(string paths, int musicCode)
        //{
        //    using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(paths, AudioType.OGGVORBIS))
        //    {
        //        yield return www.SendWebRequest();                
        //        if (www.result == UnityWebRequest.Result.Success)
        //        {
        //            AudioClip myClip = DownloadHandlerAudioClip.GetContent(www);

        //            musicAudio.Add(myClip);
        //            priveViewMusic.Add(musicCode, myClip);
        //        }
        //    }
        //}

        public void Volume(RhythmLobbyMusicCellView itemScript)
        {
            GameScene.Instance.AudioController.GetRhythmPreviewAudioClip(itemScript.idCode);
            CommonProcessController.PlayEffectSound("Lobby", 5, 1f);
            var volume = GameScene.Instance.AudioController.GetRhythmBGM(AudioController.VoiceBundle.RhythmInGame);
            GameScene.Instance.AudioController.PlayRhythmPreviewBGM(itemScript.idCode, volume, 100f);
        }

        public void MusicRefresh(int index)
        {
            albumcode = index;
            
            rhythmSongList.Clear();

            //foreach (RhythmSongList rhythmSong in SBDataSheet.Instance.RhythmSongList.Values)
            //{
            //    if (albumcode == rhythmSong.RhythmAlbumSong)
            //    {
            //        rhythmSongList.Add(rhythmSong);
            //    }
            //}


            //if (on.activeSelf)
            //{
            //    for(int i = rhythmSongList.Count - 1; i >= 0; i--)
            //    {                    
            //        //GameStorage.RhythmGameStorage.rhythmSong.SongList = rhythmSongList[i];
            //        GameStorage.RhythmGameStorage.rhythmSong.musicCode = rhythmSongList[i].Code;
            //        if (!GameStorage.RhythmGameStorage.rhythmSong.Favorate)
            //        {
            //            rhythmSongList.RemoveAt(i);
            //        }
            //    }
            //}            

            InitFilter();

            loopListView.UpdateAllShownItemSnapData();

            //loopListView.SetListItemCount(-1);
            loopListView.SetListItemCount((rhythmSongList.Count + 2), true);


            loopListView.MovePanelToItemIndex(0, -1);

            //inIt();

            StartCoroutine(Init());

            loopListView.FinishSnapImmediately();

            int count = loopListView.ShownItemCount;

            if(count < 5)
            {
                if (ismove)
                {
                    LoopListViewItem2 item = null;
                    item = loopListView.GetShownItemByIndex(1);
                    RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
                    RhythmLobbyScene.instance.OnClick(itemScript.gameObject);
                    Volume(itemScript);
                    ismove = false;
                }
            }
        }

        public void OnReward()
        {
            CommonProcessController.PlayEffectSound("Common", 1);
            RhythmRankingRewardPopup.Params p = new RhythmRankingRewardPopup.Params();
            p.rhythmCode = GameStorage.RhythmCode;
            Popup.Load("Ranking/RhythmRankingRewardPopup", p, (popup, result) =>
            {
            });
        }

        public void InitMusic()
        {

            //for (int i = 0; i < GameStorage.RhythmGameStorage.songLists.Count; i++)
            //{
            //    if(GameStorage.RhythmGameStorage.songLists[i].RhythmAlbumSong == 1)
            //    rhythmSongList.Add(GameStorage.RhythmGameStorage.songLists[i]);
            //}
            previewMusics = GameStorage.RhythmGameStorage.rhythmSong.previewMusics;

            

            albumcode = 1;
           

            //priveViewMusic.Clear();

            //for (int i = 0; i < GameStorage.RhythmGameStorage.songLists.Count; i++)
            //{
            //    if (!priveViewMusic.ContainsKey(GameStorage.RhythmGameStorage.songLists[i].Code))
            //    {
            //        PreviewPlay(GameStorage.RhythmGameStorage.songLists[i].Code);
            //    }
            //}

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
            loopListView.UpdateAllShownItemSnapData();
            //if(GameStorage.RhythmSongPos == 0) loopListView.MovePanelToItemIndex(0, 0);
            //else loopListView.MovePanelToItemIndex(GameStorage.RhythmSongPos, 0);
            loopListView.MovePanelToItemIndex(0, 0);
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
                    break;
            }
        }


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

            StartCoroutine(DefaultSelect());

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
