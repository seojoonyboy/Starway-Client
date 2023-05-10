using Assets.Scripts.Particle;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissionPopup : Popup, IEnhancedScrollerDelegate
{

    public float cellViewSize;

    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private MissionItemView AllMissionView;

    [SerializeField] private GameObject sceneAppearEffectImage;

    public GameObject sceneAppear => sceneAppearEffectImage;

    private List<Info> _data;


    public new class Params : Popup.Params
    {

    }

    // Start is called before the first frame update
    void Start()
    {
        MoveEffect.PopupFadeEffect(sceneAppearEffectImage, 1f);
    }

    public override void OnOpen()
    {
        base.OnOpen();

        scroller.Delegate = this;

        this.LoadData();
    }

    private void LoadData()
    {
        _data = new List<Info>();
        
        for(int i =0; i < 8; i++)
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
        MissionItemView cellView = scroller.GetCellView(cellViewPrefab) as MissionItemView;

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
        public string Title;
        public WWWFile.DownloadPath icon;
        public WWWFile.DownloadPath rewardIcon;
        public WWWFile.DownloadPath rewardImage;
        public string rewardinfo;
        public string progress;
        public Rewardstatus reward;
    }

    public enum Rewardstatus
    {
        Non = 1,
        Complete = 2,
        receive = 3,
    }
}
