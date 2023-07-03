using System.Collections.Generic;
using UnityEngine;

using TMPro;

using EnhancedUI.EnhancedScroller;
using com.snowballs.SWHJ.client.view;

public class SeasonDetailMyCardListScroller : View
{
    [SerializeField] private TextMeshProUGUI headerText;

    //[SerializeField] private EnhancedScroller scroller;
    //[SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    List<MyCardRowCellView> rowCellViews;
    [SerializeField] private MyCardRowCellView temp;

    [SerializeField] private GameObject background;

    [SerializeField] private TextMeshProUGUI deckText;
    //  private MyCardCellView.OnEventListener onEventListener;

    // 한줄에 아이템 개수.
    // [SerializeField] private int numberOfCellsPerRow = 5;

    // 기본 Cell의 높이 값.
    //[SerializeField] private float cellHeight;

    // 총 아이템 개수.
    private int maxCount;

    public class Params
    {
        public List<MyCardRowCellView.Params> items;

        public void Dispose()
        {

        }
    }


    public void Start()
    {
       // this.scroller.Delegate = this;
        this.InitLocales();
    }

    private void InitLocales()
    {
        this.headerText.text = LocaleController.GetSystemLocale(454);
        this.deckText.text = LocaleController.GetSystemLocale(141);
    }

    public void SetMyCardItem(Params param)
    {
        if (rowCellViews == null)
        {
            rowCellViews = new List<MyCardRowCellView>();

            for (int i = 0; i < param.items.Count; i++)
            {
                var go = Instantiate(temp.gameObject);
                go.transform.gameObject.SetActive(true);
                go.transform.SetParent(background.transform);
                go.transform.localPosition = Vector3.zero;
                go.transform.localRotation = Quaternion.identity;
                go.transform.localScale = new Vector3(0.65f, 0.65f, 0.65f);

                rowCellViews.Add(go.GetComponent<MyCardRowCellView>());
            }
        }

        for (var i = 0; i < rowCellViews.Count; i++)
        {
            rowCellViews[i].gameObject.name = (i).ToString();
            rowCellViews[i].refresh(param.items[i]);
        }
    }
  /*  public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return Mathf.CeilToInt(((float)this.maxCount / (float)numberOfCellsPerRow));
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return this.cellHeight;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        throw new System.NotImplementedException();
    }*/
}
