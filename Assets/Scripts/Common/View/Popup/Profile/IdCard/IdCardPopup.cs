using com.snowballs.SWHJ.client.view;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using Id = IdCardPopup;

public class IdCardPopup :Popup,IEnhancedScrollerDelegate
{
    public static IdCardPopup instance;
    
    private const int numberOfCellsPerRow = 2;

    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("로비-> 내정보 -> 명함 오른쪽 아이콘 클릭 // 명함 관리 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("IdCardCellView,IdCardSlot을 사용합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [Header("Icon")]
    [SerializeField] private GameObject filterCheck;
    [SerializeField] private GameObject filterPlus;
    [SerializeField] private GameObject shadowImage;

    [Header("EnhancedScroll")]
    [SerializeField] private EnhancedScroller scroller;
    public EnhancedScroller Scroller => this.scroller;
    
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    
    [SerializeField] private int maxCurrentCell;
    [SerializeField] private double maxRectPerCell;
    
    public enum EVENT
    {
        ClickFilter,
    }
    
    public override void OnOpen()
    {
        Id.instance = this;

        this.scroller.Delegate = this;
        
        base.OnOpen();
        StartCoroutine(WaitEnhancedScroll());
    }
    
    private IEnumerator WaitEnhancedScroll()
    {
        // EnhancedScroller이 만들어 지고 나서 EndDataIndex를 가져오기 위해
        yield return null;
        this.maxCurrentCell = (this.scroller.EndDataIndex+1) * Id.numberOfCellsPerRow;
        this.maxRectPerCell = (System.Math.Truncate(this.scroller.ScrollRectSize / 260)) * Id.numberOfCellsPerRow;
        SetShadow(IdCardAssist.instance.data);
    }
    
    public int GetNumberOfCells(EnhancedScroller scrollerParam) => Mathf.CeilToInt(IdCardAssist.instance.data.Count / (float)Id.numberOfCellsPerRow);

    public float GetCellViewSize(EnhancedScroller scrollerParam, int dataIndex)
    {
        const float idCardCellHeight = 120.0f;

        return idCardCellHeight;
    }
    public EnhancedScrollerCellView GetCellView(EnhancedScroller scrollerParam, int dataIndex, int cellIndex)
    {
        var cellView = scrollerParam.GetCellView(cellViewPrefab) as IdCardCellView;

        var di = dataIndex * Id.numberOfCellsPerRow;

        cellView!.name = "Cell " + (di).ToString() + " to " + ((di) + Id.numberOfCellsPerRow - 1).ToString();

        cellView.SetData(IdCardAssist.instance.data, di);
       
        return cellView;
    }
    public void OpenFilter(GameObject go) => this.DoEvent(EVENT.ClickFilter, go);
    
    public void SetFilter(IdCardAssist.SortType state)
    {
        switch (state)
        {
            case IdCardAssist.SortType.IdCardNone:
                this.filterPlus.SetActive(true);
                this.filterCheck.SetActive(false);
                break;
            case IdCardAssist.SortType.IdCardGet:
            case IdCardAssist.SortType.IdCardNotGet:
            default:
                this.filterPlus.SetActive(false);
                this.filterCheck.SetActive(true);
                break;
        }
    }
    public void SetShadow(List<IdCardAssist.Params> info)
    {
        this.shadowImage.SetActive(info.Count > this.maxCurrentCell && (maxCurrentCell > this.maxRectPerCell));
    }
}