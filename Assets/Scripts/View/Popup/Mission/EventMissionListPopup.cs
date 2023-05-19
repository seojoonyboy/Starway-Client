using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static MissionPopup;

public class EventMissionListPopup : Popup, IEnhancedScrollerDelegate
{

    private List<Info> _data;
    public float cellViewSize;

    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private RawImage titleImage;
    [SerializeField] private TextMeshProUGUI bottomText;
    [SerializeField] private TextMeshProUGUI missionRewardTitle;
    [SerializeField] private GameObject missionList;

    public new class Params : Popup.Params
    {
        public List<MissionStorage.MissionBundleData> datas;
        public string _helpLocale;
        public WWWFile.DownloadPath titleImage;
        public string _bottomLocale;
        public string _missionRewardTitle;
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
        Params pB = this.paramBuffer as EventMissionListPopup.Params;
        titleImage.SetTexture(pB.titleImage);
        bottomText.text = pB._bottomLocale;
        missionRewardTitle.text = pB._missionRewardTitle;

        if(null == pB._missionRewardTitle)
        {
            missionList.SetActive(false);
            this.scroller.GetComponent<RectTransform>().sizeDelta = new Vector2(this.scroller.GetComponent<RectTransform>().sizeDelta.x, 50f);
        }

        Debug.Log("sizeDelta : " + this.scroller.GetComponent<RectTransform>().sizeDelta);
        this.LoadData();
    }

    private void LoadData()
    {
        _data = new List<Info>();
        Params pB = this.paramBuffer as EventMissionListPopup.Params;
        for (int i = 0; i < pB.datas.Count; i++)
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
        Params pB = this.paramBuffer as EventMissionListPopup.Params;
        p._Help = pB._helpLocale;
        Popup.Load("Mission/EventDetailPopup", p, (popup, result) => { });
    }
}
