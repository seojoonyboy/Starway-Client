using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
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


        // 더미 데이터
        public int dataMaxCount = 0; // 생성될 데이터 수에서 2를 뺀다
        // 지워야함
        public Texture2D testImage;
        public Texture2D initImage;
        // 더미
        public AudioClip[] musicAudio;

        public AnimationType mAnimaionType = AnimationType.Clip;

        List<RhythmSongList> rhythmSongList = new List<RhythmSongList>();

        int albumcode = 0;

        private void Start()
        {

            foreach (RhythmSongList rhythmSong in SBDataSheet.Instance.RhythmSongList.Values)
            {
                rhythmSongList.Add(rhythmSong);
            }

            state = State.Idle;

            // 기존 데이터 갯수 + 4 무조건
            loopListView.InitListView((rhythmSongList.Count) + 2, OnGetItemByIndex);
            //loopListView.InitListView(dataMaxCount, OnGetItemByIndex);

            loopListView.mOnEndDragAction += () => { state = State.Move; };
            loopListView.mOnBeginDragAction += () => { state = State.Move; };
            
            // 움직임기 끝났을때 Idle상태면 Start상태로 바꿔주고 아니라면 Stop상태로 바꿔준다.
            loopListView.mOnSnapItemFinished += (arg,_) => { state = state == State.Idle ? State.Start : State.Stop; };
            
            StartSettingMusic().Forget();
        }

        public LoopListViewItem2 OnGetItemByIndex(LoopListView2 listView, int index)
        {

            Debug.Log("index : " + index);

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
                       
            if(albumcode == rhythmSongList[index-1].RhythmAlbumSong)
            {                
                data.code = rhythmSongList[index - 1].Code;
                data.data = "비버";
                data.image = this.initImage;
                data.title = SBDataSheet.Instance.RhythmSongLocale[rhythmSongList[index - 1].RhythmSongLocale].KoKR;
                data.previewMusic = musicAudio[index - 1];
                //data.title = rhythmSongList[index - 1].RhythmSongLocale.ToString();
            }            
            //if (musicAudio.Length - 2 < index)
            //{
            //    data.previewMusic = null;
            //}
            //else
            //    data.previewMusic = musicAudio[index + 1];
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
                    itemScript.MainIcon.GetComponent<RawImage>().texture = this.testImage;
                    itemScript.preview.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    itemScript.selectSong.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);

                    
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
                    itemScript.MainIcon.GetComponent<RawImage>().texture = this.testImage;
                    itemScript.preview.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di + 2) && !loopListView.IsDraging);
                    itemScript.preview.PlayDelayed(1.0f);
                    dataMaxCount = 0;
                    state = State.Idle;
                }
            }
        }
       
    }
}
