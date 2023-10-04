using System;
using Cysharp.Threading.Tasks;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View.Lobby
{
    public class RhythmLobbyMusicView : View
    {
        private enum State
        {
            Start,          // 처음시작할때
            StartMoving,    // 드래그를 시작할때
            EndMoving,      // 드래그가 끝날때
            Stop,           // 멈춰있을때
        }
        
        [SerializeField] private LoopListView2 loopListView;
        
        private State state;
        
        public Action<GameObject> clickAction;
        
        
        // 더미 데이터
        public int dataMaxCount = 5; // 생성될 데이터 수에서 2를 뺀다
        // 지워야함
        public Texture2D testImage;
        // 더미
        public AudioClip[] musicAudio;
        
        private void Start()
        {
            state = State.Start;
            
            // 기존 데이터 갯수 + 4 무조건
            loopListView.InitListView(dataMaxCount + 4, OnGetItemByIndex);
            
            loopListView.mOnEndDragAction += () => { state = State.EndMoving; };
            loopListView.mOnBeginDragAction += () => { state = State.StartMoving; };
            
            StartSettingMusic().Forget();
        }
        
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
            index = index - 2;
            
            // index == dataMaxCount 추가하면 뒤쪽에 빈 오브젝트 추가됨 // 셀의 뒤쪽 오브젝트 추가용
            if (index == dataMaxCount+1)
            {
                LoopListViewItem2 itemEmpty = listView.NewListViewItem("dummy");
                return itemEmpty;
            }
            
            // 데이터 추가!
            RhythmLobbyMusicCellView.Params itemData = GetData(index);
            if (itemData == null)
            {
                return null;
            }
            //get a new item. Every item can use a different prefab, the parameter of the NewListViewItem is the prefab’name. 
            //And all the prefabs should be listed in ItemPrefabList in LoopListView2 Inspector Setting
            LoopListViewItem2 item = listView.NewListViewItem("MusicCell");
            RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
            if (item.IsInitHandlerCalled == false)
            {
                item.IsInitHandlerCalled = true;
                // 여기서 만들어진 셀의 대한 Event처리를 해준다.
                itemScript.BindEvent(RhythmLobbyMusicCellView.EVENT.Click, (evt, arg) => { clickAction((GameObject)arg); });
            }
            // 마지막으로 추가한 데이터를 설정해준다.
            itemScript.SetData(itemData, index);

            return item;
        }
        
        // 더미데이터..
        private RhythmLobbyMusicCellView.Params GetData(int index)
        {
            RhythmLobbyMusicCellView.Params data = new();

            data.code = index;
            data.data = "비버";

            SBDebug.Log(index);

            if (musicAudio.Length - 2 < index)
            {
                data.previewMusic = null;
            }
            else
                data.previewMusic = musicAudio[index + 1];                      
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
                    // 선택된 셀 이외 나머지 스케일 + alpha값조정
                    float scale = 1 - Mathf.Abs(item.DistanceWithViewPortSnapCenter) / 400f;
                    scale = Mathf.Clamp(scale, 0.4f, 1);
                    if (scale > 0.99f && state==State.EndMoving)
                    {
                        state = State.Stop;
                    }
                    
                    itemScript.MainIcon.GetComponent<CanvasGroup>().alpha = scale;
                    itemScript.MainIcon.transform.localScale = new Vector3(scale, scale, 1);
                    itemScript.MainIcon.GetComponent<RawImage>().texture = this.testImage;
                    itemScript.preview.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di + 2) && !loopListView.IsDraging);
                    if (state==State.Start && scale>0.99f)
                    {
                        state = State.Stop;
                        itemScript.preview.PlayDelayed(1.0f);
                    }

                    itemScript.preview.Play();
                }
            }   
        }
    }
}
