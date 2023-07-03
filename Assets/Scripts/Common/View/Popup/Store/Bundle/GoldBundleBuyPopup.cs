using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.view;
using EnhancedScrollerDemos.FlickSnap;
using EnhancedUI.EnhancedScroller;
using UnityEngine;

public class GoldBundleBuyPopup : Popup, IEnhancedScrollerDelegate
{
    private List<Item> _data;
    public float cellViewSize;
    
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private FlickSnap filickSnap;

    [SerializeField] private RectTransform stretchedFooterPanel;

    public new class Params : Popup.Params
    {
        public List<Item> data;
    }

    public override void OnOpen()
    {
        this.FooterResize();
        
        Params pB = this.paramBuffer as GoldBundleBuyPopup.Params;
        
        scroller.Delegate = this;
        this.LoadData();
    }

    private void FooterResize()
    {
        int screenWidth = Screen.width;
        if (Screen.width < 1080) stretchedFooterPanel.sizeDelta = new Vector2(1080, stretchedFooterPanel.sizeDelta.y);
        else stretchedFooterPanel.sizeDelta = new Vector2(screenWidth, stretchedFooterPanel.sizeDelta.y);
        
        stretchedFooterPanel.pivot = new Vector2(0.5f, 1.0f);
        
        Vector2 bottomPos = PopupRoot.Instance.transform.Find("Bottom").localPosition;
        stretchedFooterPanel.localPosition = new Vector3(
            bottomPos.x, 
            bottomPos.y + stretchedFooterPanel.sizeDelta.y
        );
    }

    private void LoadData()
    {
        _data = new List<Item>();
        for (int i = 0; i < 10; i++)
        {
            var rndIndex = UnityEngine.Random.Range(0, dummyHeader.Length - 1);
            string dummy = dummyHeader[rndIndex];
            Item dummyItem = new Item();
            dummyItem.costText = dummy;
            _data.Add(dummyItem);
        }

        filickSnap.MaxDataElements = _data.Count;
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return _data.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return cellViewSize;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        // first, we get a cell from the scroller by passing a prefab.
        // if the scroller finds one it can recycle it will do so, otherwise
        // it will create a new cell.
        GoldBundleItemView cellView = scroller.GetCellView(cellViewPrefab) as GoldBundleItemView;
        
        // set the name of the game object to the cell's data index.
        // this is optional, but it helps up debug the objects in
        // the scene hierarchy.
        cellView.name = "Cell " + dataIndex.ToString();

        // in this example, we just pass the data to our cell's view which will update its UI
        cellView.SetData(_data[dataIndex]);

        // return the cell to the scroller
        return cellView;
    }

    public class Item
    {
        public string costText;
        public Texture2D icon;
    }
    
    private string[] dummyHeader = new string[]
    {
        "100",
        "1000",
        "10000"
    };
}
