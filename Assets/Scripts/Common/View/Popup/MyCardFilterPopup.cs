using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Snowballs.Client.Type;
using Snowballs.Client.View;
using EnhancedUI.EnhancedScroller;
using EnhancedUI;
using NaughtyAttributes;
using TMPro;

public class MyCardFilterPopup : Popup, IEnhancedScrollerDelegate
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("(카드,프로필,명함등등)모든 필터창에서 공통적으로 사용하고 있습니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("CellViewHeader, CellViewRow2, CellViewRow3, CellViewFooter 를 사용해서 함께 바꿔줘야 합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    public EnhancedScroller scroller;

    public EnhancedScrollerCellView headerCellViewPrefab;
    public EnhancedScrollerCellView row2CellViewPrefab;
    public EnhancedScrollerCellView row3CellViewPrefab;
    public EnhancedScrollerCellView footerCellViewPrefab;

    [HideInInspector]
    public SmallList<Data> _data;

    [SerializeField] private TMP_Text resetText;

    public new class Params : Popup.Params
    {
        public SmallList<Data> datas;
        public Dictionary<FilterType, List<int>> selectedList;
    }

    public enum RowType
    {
        Row2,
        Row3,
        RowT,
    }


    void Start()
    {
        scroller.Delegate = this;
        resetText.text = LocaleController.GetSystemLocale(395);
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;

        this.LoadData(param);
    }

    public Params GetParam()
    {
        Params param = (Params)this.paramBuffer;

        return param;
    }

    private void LoadData(Params param)
    {
        _data = param.datas;

        this.scroller.ReloadData();
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        // in this example, we just pass the number of our data elements
        return _data.Count;
    }


    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        // we will determine the cell height based on what kind of row it is

        if (_data[dataIndex] is HeaderData)
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    return 100f;
                
                default:
                    return 86f;
            }
        }
        else if (_data[dataIndex] is Row2Data || _data[dataIndex] is Row3Data)
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    return 100f;
                
                default:
                    return 84f;
            }
        }
        else
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    return 90f;

                default:
                    return 88f;
            }
        }
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        CellView cellView;

        if (_data[dataIndex] is HeaderData)
        {
            cellView = scroller.GetCellView(headerCellViewPrefab) as CellViewHeader;

            if (cellView != null)
            {
                cellView.dataIndex = dataIndex;
                cellView.cellIndex = cellIndex;
            }
        }
        else if (_data[dataIndex] is Row2Data)
        {
            cellView = scroller.GetCellView(row2CellViewPrefab) as CellViewRow2;

            if (cellView != null)
            {
                cellView.dataIndex = dataIndex;
                cellView.cellIndex = cellIndex;
            }
        }
        else if (_data[dataIndex] is Row3Data)
        {
            cellView = scroller.GetCellView(row3CellViewPrefab) as CellViewRow3;

            if (cellView != null)
            {
                cellView.dataIndex = dataIndex;
                cellView.cellIndex = cellIndex;
            }
        }
        else if (_data[dataIndex] is FooterData)
        {
            cellView = scroller.GetCellView(footerCellViewPrefab) as CellViewFooter;

            if (cellView != null)
            {
                cellView.dataIndex = dataIndex;
                cellView.cellIndex = cellIndex;
            }
        }
        else
        {
            cellView = scroller.GetCellView(footerCellViewPrefab) as CellViewFooter;

            if (cellView != null)
            {
                cellView.dataIndex = dataIndex;
                cellView.cellIndex = cellIndex;
            }
        }

        if (cellView != null)
        {
            cellView.SetData(_data[dataIndex], (type, index, isOn, group) =>
            {
                Params param = (Params)this.paramBuffer;

                SBDebug.Log("type = " + type);
                SBDebug.Log("index = " + index);
                SBDebug.Log("isOn = " + isOn);
                SBDebug.Log("group = " + group);
                if (isOn)
                {
                    if (group > 0)
                    {
                        this.RefreshGroupData(type, index, group);
                        param.selectedList[type].Clear();
                    }

                    if (!param.selectedList[type].Contains(index))
                    {
                        param.selectedList[type].Add(index);
                    }
                }
                else
                {
                    if (param.selectedList[type].Contains(index))
                    {
                        param.selectedList[type].Remove(index);
                    }
                }
            });
        }

        return cellView;
    }


    public void OnClickReset()
    {
        CommonProcessController.PlayEffectSound("Common", 1);
        
        Params param = (Params)this.paramBuffer;

        foreach (var list in param.selectedList)
        {
            list.Value.Clear();
        }

        for (int i = 0; i < _data.Count; i++)
        {
            if (_data[i] is Row2Data)
            {
                var rowData = _data[i] as Row2Data;
                rowData.isOn1 = false;
                rowData.isOn2 = false;
            }
            else if (_data[i] is Row3Data)
            {
                var rowData = _data[i] as Row3Data;
                rowData.isOn1 = false;
                rowData.isOn2 = false;
                rowData.isOn3 = false;
            }
        }

        this.scroller.RefreshActiveCellViews();

    }

    public void RefreshGroupData(FilterType type, int index, int group)
    {
        for (int i = 0; i < _data.Count; i++)
        {
            if (_data[i] is Row2Data)
            {
                var rowData = _data[i] as Row2Data;
                if (rowData.type1 == type && rowData.toggleGroup1 == group)
                {
                    if (rowData.index1 != index)
                    {
                        rowData.isOn1 = false;
                    }
                }

                if (rowData.type2 == type && rowData.toggleGroup2 == group)
                {
                    if (rowData.index2 != index)
                    {
                        rowData.isOn2 = false;
                    }
                }
            }
            else if (_data[i] is Row3Data)
            {
                var rowData = _data[i] as Row3Data;
                if (rowData.type1 == type && rowData.toggleGroup1 == group)
                {
                    if (rowData.index1 != index)
                    {
                        rowData.isOn1 = false;
                    }
                }

                if (rowData.type2 == type && rowData.toggleGroup2 == group)
                {
                    if (rowData.index2 != index)
                    {
                        rowData.isOn2 = false;
                    }
                }

                if (rowData.type3 == type && rowData.toggleGroup3 == group)
                {
                    if (rowData.index3 != index)
                    {
                        rowData.isOn3 = false;
                    }
                }
            }
        }

        this.scroller.RefreshActiveCellViews();
    }
}
