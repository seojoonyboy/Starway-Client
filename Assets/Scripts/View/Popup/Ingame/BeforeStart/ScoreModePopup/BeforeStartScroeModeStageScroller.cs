using System.Collections;
using System.Collections.Generic;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets.Data;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BeforeStartScroeModeStageScroller : MonoBehaviour, IEnhancedScrollerDelegate
{
    private List<Data> _data;
    
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    
    private bool _lastPadderActive;
    private float _lastPadderSize;

    public BeforeStartScoreModePopup scoreModePopup;
    
    public class Data
    {
        public DG.Tweening.Ease tweenType;
        
        public bool isExpanded;
        
        public string headerAreaStageNameHeaderText;
        public string subHeaderText;

        public string startButtonText;

        public string rank1ScoreText;
        public string rank1ScoreHeaderText;
        
        public string myScoreText;
        public string myScoreHeaderText;

        public string missionValueText;

        public float collapsedSize;
        public float expandedSize;
        
        public float tweenTimeExpand;
        public float tweenTimeCollapse;

        public Texture2D typeTexture;
        public Texture2D thumbnailTexture;

        public bool isLock;

        public bool isNotStart;

        public ScoreModeInfoSon scoreModeInfoSon;
        public ScoreModeStageSon stageData;
        public string stageJsonText;
        
        /// <summary>
        /// Calculates the size of the cell based on its expansion state
        /// </summary>
        public float Size
        {
            get
            {
                return isExpanded ? expandedSize : collapsedSize;
            }
        }

        /// <summary>
        /// Calculates the difference in the expanded and collapsed sizes
        /// </summary>
        public float SizeDifference
        {
            get
            {
                return expandedSize - collapsedSize;
            }
        }
    }

    public void Refresh(List<Data> data)
    {
        this._data = data;
        this.scroller.Delegate = this;

        /*var contentSizeFitter = this.scroller.Container.GetComponent<ContentSizeFitter>();
        if (contentSizeFitter == null)
        {
            contentSizeFitter = this.scroller.Container.AddComponent<ContentSizeFitter>();
            contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }*/
        scroller.lookAheadBefore = 1000f;
        scroller.lookAheadAfter = 1000f;
        this.scroller.ReloadData();
    }
    
    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return this._data.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return this._data[dataIndex].Size;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        // first, we get a cell from the scroller by passing a prefab.
        // if the scroller finds one it can recycle it will do so, otherwise
        // it will create a new cell.
        BeforeStartScroeModeStageView cellView = scroller.GetCellView(cellViewPrefab) as BeforeStartScroeModeStageView;

        cellView.name = "Cell " + dataIndex.ToString();

        // pass in a reference to our data 
        cellView.SetData(_data[dataIndex], dataIndex, InitializeTween, TweenUpdated, TweenEnd, (dataIndex) =>
        {
            this.OnClickStartBtn(
                _data[dataIndex].stageData, 
                _data[dataIndex].thumbnailTexture, 
                _data[dataIndex].stageJsonText
            );
        });

        // return the cell to the scroller
        return cellView;
    }

    private void OnClickStartBtn(ScoreModeStageSon scoreModeStageSon, Texture2D thumbnailTexture, string stageJsonText)
    {
        this.scoreModePopup.OnStartButton(scoreModeStageSon, thumbnailTexture, stageJsonText);
    }

    private void TweenEnd(int dataIndex, int cellViewIndex)
    {
        // set the last padder's active state back to what we captured before the tween
        this.scroller.LastPadder.gameObject.SetActive(_lastPadderActive);

        // set the last padder's size back to what we captured before the tween
        this.scroller.LastPadder.minHeight = _lastPadderSize;
    }

    private int prevClickedDataIndex = -1;

    private void TweenUpdated(int dataIndex, int cellViewIndex, float newValue, float delta)
    {
        this.scroller.LastPadder.minHeight -= delta;
    }

    private void InitializeTween(int dataIndex, int cellViewIndex)
    {
        // toggle the cell's expansion
        _data[dataIndex].isExpanded = !_data[dataIndex].isExpanded;

        for (var i = 0; i < _data.Count; i++)
        {
            // if not this cell
            if (i != dataIndex)
            {
                _data[i].isExpanded = false;
            }
        }

        // get the cell's position (using the cell view index in case of looping)
        var cellPosition = scroller.GetScrollPositionForCellViewIndex(cellViewIndex, EnhancedScroller.CellViewPositionEnum.Before);

        // get the offset of the cell from the top of the scroll rect
        var tweenCellOffset = cellPosition - scroller.ScrollPosition;

        // turn off loop jumping so that the scroller will not try to jump to a new location as the cell is expanding / collapsing
        scroller.IgnoreLoopJump(true);

        // reload the scroller to accommodate the new cell sizes
        scroller.ReloadData();

        // get the new position of the cell (using the cell view index in case of looping)
        cellPosition = scroller.GetScrollPositionForCellViewIndex(cellViewIndex, EnhancedScroller.CellViewPositionEnum.Before);

        // set the scroller's position to focus on the cell, using the offset calculated above
        scroller.SetScrollPositionImmediately(cellPosition - tweenCellOffset);

        // turn loop jumping back on
        scroller.IgnoreLoopJump(false);

        // cache the last padder's active state and size for after the tween
        _lastPadderActive = scroller.LastPadder.IsActive();
        _lastPadderSize = scroller.LastPadder.minHeight;

        // manually set the last padder's size so that we can tween the cell
        // size without distorting all the cells' sizes
        if (_data[dataIndex].isExpanded)
        {
            scroller.LastPadder.minHeight += _data[dataIndex].SizeDifference;
        }
        else
        {
            scroller.LastPadder.minHeight -= _data[dataIndex].SizeDifference;
        }

        // make sure the last padder is active so that we can tween its size
        scroller.LastPadder.gameObject.SetActive(true);

        // grab the cell that was clicked so that we can start tweening.
        // note that we cannot just pass in the cell to this method since we
        // are calling ReloadData, which destroys that cell. Grabbing it
        // here is the only way to get an active cell after the reload.
        var cellViewTween = scroller.GetCellViewAtDataIndex(dataIndex) as BeforeStartScroeModeStageView;

        // start the cell's tweening process
        cellViewTween.BeginTween();

        /*if (prevClickedDataIndex != -1)
        {
            if (prevClickedDataIndex != dataIndex)
            {
                var prevCellView = scroller.GetCellViewAtDataIndex(prevClickedDataIndex) as BeforeStartScroeModeStageView;
                prevCellView.ForceToFold();
            }
        }

        prevClickedDataIndex = dataIndex;*/



    }
}
