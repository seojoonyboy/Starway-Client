using System;
using System.Collections;
using SuperScrollView;
using UnityEngine;

namespace Snowballs.Client.View.Lobby
{
    public class RhythmLobbyMusicView : View
    {
        public LoopListView2 loopListView;

        // 더미 데이터
        public int dataMaxCount = 5; // 생성될 데이터 수에서 2를 뺀다
        
        public Action<GameObject> clickDelegate;

        public int curSnapNearestItemIndex;

        public AudioClip[] musicAudio;

        float time = 0;

        bool test;

        private void Start()
        {
            // 기존 데이터 갯수 + 4 무조건
            loopListView.InitListView(dataMaxCount + 4, OnGetItemByIndex);

            test = true;            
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
                itemScript.BindEvent(RhythmLobbyMusicCellView.EVENT.Click, (evt, arg) => { clickDelegate((GameObject)arg); });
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
        
        void LateUpdate()
        {
            loopListView.UpdateAllShownItemSnapData();
            int count = loopListView.ShownItemCount;
            time += Time.deltaTime;       
            for (int i = 0; i < count; ++i)
            {
                LoopListViewItem2 item = loopListView.GetShownItemByIndex(i);
                RhythmLobbyMusicCellView itemScript = item.GetComponent<RhythmLobbyMusicCellView>();
                if (itemScript != null)
                {
                    // 선택된 셀 이외 나머지 스케일 + alpha값조정
                    float scale = 1 - Mathf.Abs(item.DistanceWithViewPortSnapCenter) / 400f;
                    scale = Mathf.Clamp(scale, 0.4f, 1);
                    itemScript.MainIcon.GetComponent<CanvasGroup>().alpha = scale;
                    itemScript.MainIcon.transform.localScale = new Vector3(scale, scale, 1);
                    itemScript.preview.gameObject.SetActive((loopListView.CurSnapNearestItemIndex == itemScript.di + 2) && !loopListView.IsDraging);
                    if(test && !itemScript.preview.playOnAwake)
                    {
                        Debug.Log("111111");
                        itemScript.preview.PlayDelayed(1.0f);
                        Debug.Log("222222");
                        test = false;                        
                        Debug.Log("33333");
                    }
                    //itemScript.preview.playOnAwake = true;
                }
            }                            
        }        
    }
}
