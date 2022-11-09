using System.Collections.Generic;
using UnityEngine;

using TMPro;

using EnhancedUI.EnhancedScroller;
using com.snowballs.SWHJ.client.view;

public class SeasonDetailBuffListScroller : View, IEnhancedScrollerDelegate
{
    [SerializeField] private TextMeshProUGUI headerText;
    
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    
    private MyCardCellView.OnEventListener onEventListener;
    
    // 한줄에 아이템 개수.
    [SerializeField] private int numberOfCellsPerRow = 5;
    
    // 기본 Cell의 높이 값.
    [SerializeField] private float cellHeight;
    
    // 총 아이템 개수.
    private int maxCount;
    
    public float CellHeight
    {
        get
        {
            return this.cellHeight;
        }
    }
    
    public void Start()
    {
        this.scroller.Delegate = this;
        this.InitLocales();
    }
    
    private void InitLocales()
    {
        this.headerText.text = LocaleController.GetSystemLocale(452);
    }
    
    public void SetData(int maxCount, MyCardCellView.OnEventListener eventListener)
    {
        this.maxCount = maxCount;
        this.onEventListener = eventListener;
        this.scroller.ReloadData();
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return Mathf.CeilToInt(((float)this.maxCount / (float)numberOfCellsPerRow));
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return this.cellHeight;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        MyCardCellView cellView = scroller.GetCellView(cellViewPrefab) as MyCardCellView;
        
        var di = dataIndex * this.numberOfCellsPerRow;
        cellView.name = "Cell " + (di).ToString() + " to " + ((di) + this.numberOfCellsPerRow - 1).ToString();
        cellView.dataIndex = dataIndex;
        cellView.cellIndex = cellIndex;
        
        // pass in a reference to our data set with the offset for this cell
        cellView.SetData(this.onEventListener, di, (rowCellView) =>
        {
            rowCellView.BindEvent(MyCardRowCellView.EVENT.Item, (evt, arg) =>
            {
                CommonProcessController.PlayButtonSound();
                int index = int.Parse(((GameObject)arg).name);
            });
        });

        // return the cell to the scroller
        return cellView;
    }
}
