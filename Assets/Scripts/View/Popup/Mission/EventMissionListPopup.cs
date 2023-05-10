using com.snowballs.SWHJ.client.view;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static MissionPopup;

public class EventMissionListPopup : Popup, IEnhancedScrollerDelegate
{

    private List<Info> _data;
    public float cellViewSize;

    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;

    public new class Params : Popup.Params
    {

    }

    // Start is called before the first frame update
    void Start()
    {
        
    }


    // Update is called once per frame
    public override void OnOpen()
    {
        base.OnOpen();

        scroller.Delegate = this;

        this.LoadData();
    }

    private void LoadData()
    {
        _data = new List<Info>();

        for (int i = 0; i < 8; i++)
        {
            Info otherPlayerItem = new Info();
            _data.Add(otherPlayerItem);
        }
    }


    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        // first, we get a cell from the scroller by passing a prefab.
        // if the scroller finds one it can recycle it will do so, otherwise
        // it will create a new cell.
        EventMissionListItemView cellView = scroller.GetCellView(cellViewPrefab) as EventMissionListItemView;

        // set the name of the game object to the cell's data index.
        // this is optional, but it helps up debug the objects in
        // the scene hierarchy.
        cellView.name = "Cell " + dataIndex.ToString();

        // in this example, we just pass the data to our cell's view which will update its UI        

        cellView.SetData(_data[dataIndex], this);

        // return the cell to the scroller
        return cellView;
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return _data.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return cellViewSize;
    }

    public class Info
    {
       
    }

    public void AllClose()
    {
        this.result.args = true;
        this.OnTriggerX();        
    }

    public void Detail()
    {
        EventDetailPopup.Params p = new EventDetailPopup.Params();
        Popup.Load("Mission/EventDetailPopup", p, (popup, result) => { });
    }
}
