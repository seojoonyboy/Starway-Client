using System;
using com.snowballs.SWHJ.client.view;
using System.Collections;
using System.Collections.Generic;
using EnhancedScrollerDemos.FlickSnap;
using EnhancedUI.EnhancedScroller;
using UnityEngine;
using com.snowballs.SWHJ.view;

public class LobbyBannerView : View, IEnhancedScrollerDelegate
{    
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private LobbyBannerItemFlickSnap flickSnap;

    [SerializeField] private Texture2D[] dummyTextures;

    LobbyBannerItemView.OnGetParamDelegate onGetParamDelegate;
    LobbyBannerItemView.OnClickDelegate onClickDelegate;

    // 기본 Cell의 너비 값.
    [SerializeField] private float cellWidth;

    // 총 아이템 개수.
    private int maxCount;

    [SerializeField] private GameObject dotParent;
    [SerializeField] private GameObject dot;

    List<DotView> dots = new List<DotView>();

    private void Start()
    {
        scroller.Delegate = this;
    }


    float time;

    void Update()
    {
        if (isPaused)
            return;

        if (!this.isLoad || this.maxCount <= 1)
            return;

        if(PopupRoot.Instance != null)
        {
            if (PopupRoot.Instance.IsPopupExist())
                return;
        }

        time += Time.deltaTime;

        if (this.refreshTime < time)
        {
            time = 0;
            this.JumpToDataIndex(this.pageIndex + 1);
        }
    }

    bool isPaused = false;

    void OnApplicationPause(bool pauseStatus)
    {
        isPaused = pauseStatus;
    }

    bool isLoad;
    int pageIndex;
    readonly float refreshTime = 7f;

    void JumpToDataIndex(int dataIndex)
    {
        dataIndex = (dataIndex < 0) ? this.scroller.NumberOfCells - 1 : (dataIndex < this.scroller.NumberOfCells) ? dataIndex : 0;

        var jumpToOffset = this.scroller.snapJumpToOffset;
        var cellCenterOffset = this.scroller.snapCellCenterOffset;
        var tweenType = this.scroller.snapTweenType;
        var tweenTime = 0.1f;

        this.flickSnap.IsTween = true;

        this.scroller.JumpToDataIndex(dataIndex, jumpToOffset, cellCenterOffset, true, tweenType, tweenTime, () =>
        {
            this.pageIndex = dataIndex;
            this.flickSnap.IsTween = false;
            this.RefreshDot();
        });
    }

    public void SetData(int maxCount, float width, LobbyBannerItemView.OnGetParamDelegate onGetParamDelegate, LobbyBannerItemView.OnClickDelegate onClickDelegate)
    {
        this.cellWidth = width;

        this.maxCount = maxCount;

        this.onGetParamDelegate = onGetParamDelegate;
        this.onClickDelegate = onClickDelegate;

        this.flickSnap.PageJumpComplete = (index) =>
        {
            this.pageIndex = index;
            time = 0;
            this.RefreshDot();
        };

        flickSnap.MaxDataElements = this.maxCount;
    

        this.scroller.ReloadData();

        this.scroller.ScrollRect.horizontal = false;

        this.isLoad = true;

        this.SetDot();
        this.RefreshDot();

        time = 0;
    }

    public void SetDot()
    {
        for (int i = 0; i < this.maxCount; i++)
        {
            var go = (GameObject)Instantiate(this.dot);
            go.transform.SetParent(this.dotParent.transform);
            go.transform.name = i.ToString();
            go.transform.localPosition = new Vector3(0, 0, 0);
            go.transform.localScale = Vector3.one;

            dots.Add(go.GetComponent<DotView>());
        }
    }

    public void RefreshDot()
    {
        for (int i = 0; i < this.dots.Count; i++)
        {
            this.dots[i].RefreshDot(this.pageIndex == i);
        }
    }

    /*public void Init(List<Item> data)
    {
        this._data = new List<Item>();
        
        int index = 0;
        foreach (Item item in data)
        {
            if (item.icon == null)
            {
                item.icon = dummyTextures[index];

                if (index > data.Count - 1)
                    index = data.Count - 1;
                else
                    index++;
            }
            this._data.Add(item);
        }
        
        this.flickSnap.PageJumpComplete = (index) =>
        {
            
        };
        flickSnap.MaxDataElements = this._data.Count;
        this.scroller.ScrollRect.horizontal = false;
    }*/

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return this.maxCount;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return this.cellWidth;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        // first, we get a cell from the scroller by passing a prefab.
        // if the scroller finds one it can recycle it will do so, otherwise
        // it will create a new cell.
        LobbyBannerItemView cellView = scroller.GetCellView(cellViewPrefab) as LobbyBannerItemView;
        
        // set the name of the game object to the cell's data index.
        // this is optional, but it helps up debug the objects in
        // the scene hierarchy.
        cellView.name = dataIndex.ToString();

        cellView.dataIndex = dataIndex;
        cellView.cellIndex = cellIndex;

        // in this example, we just pass the data to our cell's view which will update its UI
        cellView.SetData(this.onGetParamDelegate, onClickDelegate);

        // return the cell to the scroller
        return cellView;
    }
    
    public class Item
    {
        public Texture2D icon;
    }
}
