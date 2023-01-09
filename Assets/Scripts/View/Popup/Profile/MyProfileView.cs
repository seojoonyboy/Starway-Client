using com.snowballs.SWHJ.client.view;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using UnityEngine;
using Profile = MyProfileView;
public class MyProfileView : Popup, IEnhancedScrollerDelegate
{
    public static MyProfileView instance;

    [Header("EnhancedScroll")]
    [SerializeField] private EnhancedScroller scroller;
    public EnhancedScroller _scroller => this.scroller;
    private const int numberOfCellsPerRow = 4;

    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private float cellHeight = 172.0f;

    [SerializeField] private int screenMaxCount;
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
        instance = this;

        this.scroller.Delegate = this;

        base.OnOpen();
        StartCoroutine(WaitEnhancedScroll());
    }
    private IEnumerator WaitEnhancedScroll()
    {
        // EnhancedScroller이 만들어 지고 나서 EndDataIndex를 가져오기 위해
        yield return null;
        this.screenMaxCount = this.scroller.EndDataIndex * Profile.numberOfCellsPerRow;
    }
    public int GetNumberOfCells(EnhancedScroller scroller) => Mathf.CeilToInt(MyProfileAssist.instance.shareData.Count / (float)Profile.numberOfCellsPerRow);
    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex) => cellHeight;
    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        var cellView = scroller.GetCellView(cellViewPrefab) as ProfileCellView;

        var di = dataIndex * Profile.numberOfCellsPerRow;

        cellView!.name = "Cell " + (di).ToString() + " to " + ((di) + Profile.numberOfCellsPerRow - 1).ToString();

        cellView.SetData(MyProfileAssist.instance.shareData, di);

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