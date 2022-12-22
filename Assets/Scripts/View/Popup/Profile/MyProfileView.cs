using com.snowballs.SWHJ.client.view;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using UnityEngine;

public class MyProfileView : Popup, IEnhancedScrollerDelegate
{
    public static MyProfileView instance = null;

    [Header("EnhancedScroll")]
    [SerializeField] private EnhancedScroller scroller;
    public EnhancedScroller _scroller => this.scroller;

    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private int numberOfCellsPerRow = 4;
    [SerializeField] private float cellHeight = 172.0f;

    [SerializeField] private int screenMaxCount = 0;
    public int ScreenMaxCount => this.screenMaxCount;

    [Header("Icon")]
    [SerializeField] private GameObject filterCheck;
    public GameObject FilterCheck => this.filterCheck;

    [SerializeField] private GameObject filterPlus;
    public GameObject FilterPlus=>this.filterPlus;

    [SerializeField] private GameObject shadowImage;
    public GameObject ShadowImage=>this.shadowImage;

    public enum EVENT
    {
        ClickFilter,
    }
    public new class Params : Popup.Params
    {
        public Int32 profileCode;
    }
    public override void OnOpen()
    {
        var param = paramBuffer;
        instance = this;

        this.scroller.Delegate = this;

        base.OnOpen();
        StartCoroutine(WaitEnhancedScroll());
    }
    IEnumerator WaitEnhancedScroll()
    {
        // EnhancedScroller이 만들어 지고 나서 EndDataIndex를 가져오기 위해
        yield return null;
        screenMaxCount = scroller.EndDataIndex * numberOfCellsPerRow;
    }
    public int GetNumberOfCells(EnhancedScroller scroller) => Mathf.CeilToInt((float)MyProfileAssist.Instance.data.Count / (float)numberOfCellsPerRow);

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex) => cellHeight;

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        ProfileCellView cellView = scroller.GetCellView(cellViewPrefab) as ProfileCellView;

        var di = dataIndex * this.numberOfCellsPerRow;

        cellView.name = "Cell " + (di).ToString() + " to " + ((di) + this.numberOfCellsPerRow - 1).ToString();

        cellView.SetData(MyProfileAssist.Instance.data, di);

        return cellView;
    }

    public void OpenProfileFilter(GameObject go)
    {
        this.DoEvent(EVENT.ClickFilter, go);
    }
    public override void OnTriggerX()
    {
        base.OnTriggerX();

        GoodsView.Instance.Hide();
    }

    public override void OnTriggerOk()
    {
        base.OnTriggerOk();

        GoodsView.Instance.Hide();
    }
}