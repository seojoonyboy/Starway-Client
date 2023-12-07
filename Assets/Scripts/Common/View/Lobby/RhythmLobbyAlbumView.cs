using System;
using Cysharp.Threading.Tasks;
using Snowballs.Sheets.Data;
using Snowballs.Sheets;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Snowballs.Client.Scene;
using Snowballs.Client.Model;
using TMPro;
using System.Collections;

namespace Snowballs.Client.View.Lobby
{
    public class RhythmLobbyAlbumView : View
    {

        private enum State
        {
            Idle,           // 맨 처음 기본상태
            Start,          // 처음에 음악이 정상적인 위치에 도달했을때
            Move,           // 움직일때
            Stop,           // 멈춰있을때
        }

        public LoopListView2 loopListView;
                        
        public Action<GameObject> clickAction;
        public Action onTutorialAction;

        [SerializeField] RhythmLobbyMusicView rhythmLobbyMusic;

        [SerializeField] TextMeshProUGUI albumTitleText;

        // 지워야함
        public Texture2D testImage;

        public Texture2D[] images;

        //List<RhythmAlbumTheme> rhythmAlbumTheme = new List<RhythmAlbumTheme>();
        List<RhythmAlbumTheme> rhythmAlbumTheme;
               
        private State state;

        int musicIndex = 1;

        bool ismove = true;

        int isClick = 0;

        private void Awake()
        {
            GameStorage.RhythmGameStorage.RankingReset();
        }

        private void Start()
        {

            state = State.Idle;

            rhythmAlbumTheme = GameStorage.RhythmGameStorage.RhythmAlbum;
            //foreach (RhythmAlbumTheme rhythmAlbum in SBDataSheet.Instance.RhythmAlbumTheme.Values)
            //{
            //    rhythmAlbumTheme.Add(rhythmAlbum);
            //}

            //dataMaxCount = rhythmAlbumTheme.Count;            
            //dataMaxCount = dataMaxCount - 2;
            // 기존 데이터 갯수 + 4 무조건
            loopListView.InitListView((rhythmAlbumTheme.Count) + 2, OnGetItemByIndex);


            loopListView.mOnEndDragAction += () => { state = State.Move; };
            loopListView.mOnBeginDragAction += () => { state = State.Move; ismove = true; };            

            rhythmLobbyMusic.InitMusic();

            loopListView.mOnSnapItemFinished += (arg, _) => 
            { 
                state = state == State.Idle ? State.Start : State.Stop;
                //musicIndex = musicIndex + 1;
                if (state == State.Stop)
                {
                    rhythmLobbyMusic.ismove = true;
                    GameStorage.RhythmAlbum = musicIndex;
                    rhythmLobbyMusic.MusicRefresh(musicIndex);
                    rhythmLobbyMusic.songlock.SetActive(true);                                  
                }                    
            };

            //StartCoroutine(SelectMusic());
                                 
            StartSettingAlbum().Forget();
        }

        IEnumerator SelectMusic()
        {
            yield return new WaitForEndOfFrame();
            rhythmLobbyMusic.listView.MovePanelToItemIndex(0, 0);
        }
        
        // SuperScroll 기본함수
        LoopListViewItem2 OnGetItemByIndex(LoopListView2 listView, int index)
        {
            if (index < 0)
            {
                return null;
            }
            
            // index == 1 추가하면 앞쪽에 빈 오브젝트 추가됨 // 셀의 앞쪽 오브젝트 추가용
            if(index == 0 )
            {
                LoopListViewItem2 itemEmpty = listView.NewListViewItem("dummy");
                return itemEmpty;
            }
            
            // index == dataMaxCount 추가하면 뒤쪽에 빈 오브젝트 추가됨 // 셀의 뒤쪽 오브젝트 추가용
            if (index == rhythmAlbumTheme.Count + 1 )
            {
                LoopListViewItem2 itemEmpty = listView.NewListViewItem("dummy");
                return itemEmpty;
            }

            RhythmLobbyAlbumCellView.Params itemData = null;
            if (index != 0 && index != rhythmAlbumTheme.Count + 1)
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
            LoopListViewItem2 item = listView.NewListViewItem("AlbumCell");
            RhythmLobbyAlbumCellView itemScript = item.GetComponent<RhythmLobbyAlbumCellView>();
            if (item.IsInitHandlerCalled == false)
            {
                item.IsInitHandlerCalled = true;
                // 여기서 만들어진 셀의 대한 Event처리를 해준다.
                itemScript.BindEvent(RhythmLobbyAlbumCellView.EVENT.Click, (evt, arg) => 
                {
                    //albumTitleText.text = itemScript.title;
                    //musicIndex = itemScript.code;
                    //itemScript.BG.SetActive(true);
                    //CommonProcessController.PlayEffectSound("Lobby", 5, 1f);
                    //itemScript.MainIcon.GetComponent<CanvasGroup>().alpha = 1;
                    //itemScript.MainIcon.transform.localScale = new Vector3(1, 1, 1);
                    loopListView.SetSnapTargetItemIndex(itemScript.di);
                    isClick = itemScript.di;
                    AlbumClick(isClick);
                });
            }
            // 마지막으로 추가한 데이터를 설정해준다.
            itemScript.SetData(itemData, index);

            return item;
        }

        void AlbumClick(int idCode)
        {
            loopListView.UpdateAllShownItemSnapData();
            int count = loopListView.ShownItemCount;
            for (int i = 0; i < count; ++i)
            {
                LoopListViewItem2 item = loopListView.GetShownItemByIndex(i);
                RhythmLobbyAlbumCellView itemScript = item.GetComponent<RhythmLobbyAlbumCellView>();
                if(itemScript != null)
                {
                    if(idCode == itemScript.di)
                    {
                        albumTitleText.text = itemScript.title;
                        musicIndex = itemScript.code;
                        itemScript.MainIcon.GetComponent<CanvasGroup>().alpha = 1;
                        itemScript.MainIcon.transform.localScale = new Vector3(1, 1, 1);
                        itemScript.BG.SetActive(true);
                    }
                    else
                    {                                               
                        itemScript.MainIcon.GetComponent<CanvasGroup>().alpha = 0.75f;
                        itemScript.MainIcon.transform.localScale = new Vector3(0.75f, 0.75f, 1);
                        itemScript.BG.SetActive(false);
                    }
                }
            }
        }

        // 더미데이터..
        private RhythmLobbyAlbumCellView.Params GetData(int index)
        {
            RhythmLobbyAlbumCellView.Params data = new();

            if (rhythmAlbumTheme.Count > 0) GameStorage.RhythmGameStorage.rhythmSong.AlbumList = rhythmAlbumTheme[index - 1];
            

            data.code = SBDataSheet.Instance.RhythmAlbumTheme[index].RhythmAlbumOder;
            data.data = "비버";
            index = index - 1;            
            data.albumTitle = LocaleController.GetLocale(rhythmAlbumTheme[index].GetRhythmAlbumLocaleByRhythmAlbumLocale());
            data.texture = TextureController.GetTexturePath(GameStorage.RhythmGameStorage.rhythmSong.AlbumCover);
            //musicIndex = index;
            return data;
        }

        async UniTask StartSettingAlbum()
        {
            while (true)
            {
                await UniTask.WaitUntil(() => state != State.Stop);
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
                RhythmLobbyAlbumCellView itemScript = item.GetComponent<RhythmLobbyAlbumCellView>();
                if (itemScript != null)
                {
                    // 선택된 셀 이외 나머지 스케일 + alpha값조정
                    float scale = 1 - Mathf.Abs(item.DistanceWithViewPortSnapCenter) / 400f;
                    scale = Mathf.Clamp(scale, 0.75f, 1);                   
                    itemScript.MainIcon.GetComponent<CanvasGroup>().alpha = scale;
                    itemScript.MainIcon.transform.localScale = new Vector3(scale, scale, 1);
                    itemScript.BG.SetActive(false);
                    //if(itemScript.di == 1)
                    //{
                    //    itemScript.MainIcon.GetComponent<RawImage>().texture = this.images[0];
                    //    //itemScript.MainIcon.GetComponent<RawImage>() = TextureController.GetTexturePath(rhythmAlbumTheme[i].GetRhythmAlbumCoverResourceByRhythmAlbumCoverResource());
                    //}
                    //else if(itemScript.di == 2)
                    //{
                    //    itemScript.MainIcon.GetComponent<RawImage>().texture = this.images[1];
                    //}
                    //else
                    //{
                    //    itemScript.MainIcon.GetComponent<RawImage>().texture = this.testImage;
                    //}                    
                    //itemScript.albumTitle.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    //itemScript.albumBG.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);
                    //itemScript.albumTitleBG.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging);

                    if ((loopListView.CurSnapNearestItemIndex == itemScript.di) && !loopListView.IsDraging)
                    {
                        albumTitleText.text = itemScript.title;
                        musicIndex = itemScript.code;
                        itemScript.BG.SetActive(true);
                    }
                                     
                    switch (state)
                    {
                        case State.Start:                            
                            state = State.Stop;                                                                                    
                            break;
                        case State.Move:
                            if (ismove)
                            {                                
                                CommonProcessController.PlayEffectSound("Lobby", 5, 1f);
                                ismove = false;
                            }
                            break;
                        case State.Stop:
                            var loopMusic = rhythmLobbyMusic.GetComponent<LoopListView2>();
                            loopMusic.RefreshAllShownItem();
                            //ismove = true;
                            break;
                        case State.Idle:                            
                            break;
                    }                                        
                }
            }
        }                     
    }
}
