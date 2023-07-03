using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using EnhancedUI.EnhancedScroller;
using EnhancedScrollerDemos.FlickSnap;

public class EventAlarmPopup : Popup, IEnhancedScrollerDelegate
{
    private List<Item> _data;
    public float cellViewSize;
    
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private FlickSnap filickSnap;
    
    public new class Params : Popup.Params
    {
        public List<Item> data;
    }
    
    public override void OnOpen()
    {
        Params pB = this.paramBuffer as EventAlarmPopup.Params;
        
        scroller.Delegate = this;
        this.LoadData();
    }
    
    private void LoadData()
    {
        _data = new List<Item>();
        for (int i = 0; i < 10; i++)
        {
            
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
        EventAlarmItemView cellView = scroller.GetCellView(cellViewPrefab) as EventAlarmItemView;
        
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
        public string header;
        public string context;
        public Texture2D icon;
    }
}
