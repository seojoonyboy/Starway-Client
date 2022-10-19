using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using UnityEngine;
using UnityEngine.UI;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.presenter;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;

using TMPro;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.client.view;
using Snowballs.Network.Dto;
using com.snowballs.SWHJ.view;
using EnhancedUI.EnhancedScroller;
using EnhancedUI;

public class MyCardFilterPopup : Popup, IEnhancedScrollerDelegate
{
    public EnhancedScroller scroller;

    public EnhancedScrollerCellView headerCellViewPrefab;
    public EnhancedScrollerCellView row2CellViewPrefab;
    public EnhancedScrollerCellView row3CellViewPrefab;
    public EnhancedScrollerCellView footerCellViewPrefab;

    private SmallList<Data> _data;


    public GameObject obj;

    public GameObject objParent;

    public new class Params : Popup.Params
    {

    }


    void Start()
    {
        scroller.Delegate = this;
    }

    public override void OnOpen()
    {
        base.OnOpen();
        Params param = (Params)this.paramBuffer;

        LoadData();
        /*for (int i = 0; i < 100; i++)
        {
            var go = Instantiate(obj.gameObject);
            go.transform.SetParent(objParent.transform);
            go.transform.localPosition = Vector3.zero;
            go.transform.localEulerAngles = Vector3.zero;
            go.transform.localScale = Vector3.one;
        }*/
    }

    private void LoadData()
    {
        // create some data
        // note we are using different data class fields for the header, row, and footer rows. This works due to polymorphism.

        _data = new SmallList<Data>();

        _data.Add(new HeaderData() { title = "돌파" });
        _data.Add(new Row3Data() { text1 = "1★" , text2 = "2★", text3 = "3★" });
        _data.Add(new Row3Data() { text1 = "4★" });
        _data.Add(new FooterData());

        _data.Add(new HeaderData() { title = "레벨" });
        _data.Add(new Row3Data() { text1 = "1단계", text2 = "2단계", text3 = "3단계" });
        _data.Add(new Row3Data() { text1 = "4단계" });
        _data.Add(new FooterData());

        _data.Add(new HeaderData() { title = "멤버" });
        _data.Add(new Row3Data() { text1 = "멤버1", text2 = "멤버2", text3 = "멤버3" });
        _data.Add(new Row3Data() { text1 = "멤버4", text2 = "멤버5", text3 = "멤버6" });
        _data.Add(new Row3Data() { text1 = "멤버7", text2 = "멤버8"});
        _data.Add(new FooterData());

        _data.Add(new HeaderData() { title = "테마" });
        _data.Add(new Row2Data() { text1 = "테마1", text2 = "테마1" });
        _data.Add(new Row2Data() { text1 = "테마1", text2 = "테마1" });
        _data.Add(new Row2Data() { text1 = "테마1", text2 = "테마1" });
        _data.Add(new Row2Data() { text1 = "테마1", text2 = "테마1" });
        _data.Add(new Row2Data() { text1 = "테마1", text2 = "테마1" });
        _data.Add(new Row2Data() { text1 = "테마1", text2 = "테마1" });
        _data.Add(new Row2Data() { text1 = "테마1", text2 = "테마1" });
        _data.Add(new FooterData());

        // tell the scroller to reload now that we have the data
        scroller.ReloadData();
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
            // header views
            return 70f;
        }
        else if (_data[dataIndex] is Row2Data || _data[dataIndex] is Row3Data)
        {
            // row views
            return 100f;
        }
        else
        {
            // footer views
            return 90f;
        }
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        CellView cellView;

        if (_data[dataIndex] is HeaderData)
        {
            cellView = scroller.GetCellView(headerCellViewPrefab) as CellViewHeader;

            //     cellView.name = dataIndex.ToString();
            if (cellView != null)
            {
                cellView.dataIndex = dataIndex;
                cellView.cellIndex = cellIndex;
            }

            //cellView.SetData(this.onGetParamDelegate, this.onClickDelegate);

        }
        else if (_data[dataIndex] is Row2Data)
        {
            cellView = scroller.GetCellView(row2CellViewPrefab) as CellViewRow2;

            //      cellView.name = dataIndex.ToString();
            if (cellView != null)
            {
                cellView.dataIndex = dataIndex;
                cellView.cellIndex = cellIndex;
            }

            //    cellView.SetData(this.onGetParamDelegate, this.onClickDelegate);

        }
        else if (_data[dataIndex] is Row3Data)
        {
            cellView = scroller.GetCellView(row3CellViewPrefab) as CellViewRow3;

            //    cellView.name = dataIndex.ToString();
            if (cellView != null)
            {
                cellView.dataIndex = dataIndex;
                cellView.cellIndex = cellIndex;
            }

            //    cellView.SetData(this.onGetParamDelegate, this.onClickDelegate);

        }
        else if (_data[dataIndex] is FooterData)
        {
            cellView = scroller.GetCellView(footerCellViewPrefab) as CellViewFooter;

            //
            // cellView.name = dataIndex.ToString();
            if (cellView != null)
            {
                cellView.dataIndex = dataIndex;
                cellView.cellIndex = cellIndex;
            }

            //    cellView.SetData(this.onGetParamDelegate, this.onClickDelegate);
          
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

        if(cellView!=null)
            cellView.SetData(_data[dataIndex]);

        return cellView;
    }

}
