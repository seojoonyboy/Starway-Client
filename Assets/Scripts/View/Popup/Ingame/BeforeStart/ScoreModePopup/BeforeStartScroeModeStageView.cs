using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BeforeStartScroeModeStageView : EnhancedScrollerCellView
{
    private DG.Tweening.Ease tweenType;
    private LayoutElement layoutElement;

    [SerializeField] private TextMeshProUGUI headerText;
    [SerializeField] private TextMeshProUGUI subHeaderText;
    [SerializeField] private TextMeshProUGUI rank1ScoreValueText;
    [SerializeField] private TextMeshProUGUI myScoreValueText;

    private BeforeStartScroeModeStageScroller.Data data;
    
    public Action<int, int> initializeTween;
    public Action<int, int, float, float> updateTween;
    public Action<int, int> endTween;
    
    private void Start()
    {
        this.layoutElement = GetComponent<LayoutElement>();
    }
    
    public void SetData(
        BeforeStartScroeModeStageScroller.Data data, 
        int dataIndex,
        Action<int, int> initializeTween, 
        Action<int, int, float, float> updateTween, 
        Action<int, int> endTween)
    {
        this.dataIndex = dataIndex;
        this.initializeTween = initializeTween;
        this.updateTween = updateTween;
        this.endTween = endTween;
        
        this.data = data;

        this.headerText.text = data.headerText;
        this.rank1ScoreValueText.text = data.rank1ScoreText;
        this.myScoreValueText.text = data.myScoreText;
    }

    public void OnCellButtonClicked()
    {
        if (initializeTween != null)
        {
            // start the tweening process by telling the controller
            // to prepare all the cells
            initializeTween(dataIndex, cellIndex);
        }
    }

    private Coroutine expandCoroutine, foldCoroutine;
    public void BeginTween()
    {
        if (!data.isExpanded)
        {
            this.foldCoroutine = StartCoroutine(
                this.TweenToFold(0.3f, data.tweenType, () => 
                    {
                        this.TweenCompleted();
                    }
                )
            );
        }
        else
        {
            
            this.expandCoroutine = StartCoroutine(
                this.TweenToExpand(0.3f, data.tweenType, () =>
                    {
                        this.TweenCompleted();
                    }
                )
            );
        }
    }

    IEnumerator TweenToFold(float duration, DG.Tweening.Ease easeType, Action onFinished)
    {
        bool isFinished = false;
        
        float val = this.data.expandedSize;
        DOTween
            .To(
                () => val,
                x => val = x,
                this.data.collapsedSize,
                duration
            )
            .OnUpdate(
                () =>
                {
                    this.layoutElement.minHeight = val;
                }
            )
            .OnComplete(
                () =>
                {
                    this.layoutElement.minHeight = this.data.collapsedSize;
                    isFinished = true;
                }
            )
            .SetEase(easeType);
        yield return new WaitUntil(() => isFinished);
        onFinished?.Invoke();
    }

    IEnumerator TweenToExpand(float duration, DG.Tweening.Ease easeType, Action onFinished)
    {
        bool isFinished = false;
        
        float val = this.data.collapsedSize;
        DOTween
            .To(
                () => val,
                x => val = x,
                this.data.expandedSize,
                duration
            )
            .OnUpdate(
                () =>
                {
                    this.layoutElement.minHeight = val;
                }
            )
            .OnComplete(
                () =>
                {
                    this.layoutElement.minHeight = this.data.expandedSize;
                    isFinished = true;
                }
            )
            .SetEase(easeType);
        yield return new WaitUntil(() => isFinished);
        onFinished?.Invoke();
    }
    
    /// <summary>
    /// Called when the cell's size changes
    /// </summary>
    /// <param name="newValue">The new cell size</param>
    /// <param name="delta">The change in the cell's size</param>
    private void TweenUpdated(float newValue, float delta)
    {
        // update the size of the cell view
        layoutElement.minHeight += delta; // newValue;

        if (updateTween != null)
        {
            // call the update tween on the controller
            // in order to update the last padder
            updateTween(dataIndex, cellIndex, newValue, delta);
        }
    }

    /// <summary>
    /// Called when the cell size has finished tweening
    /// </summary>
    private void TweenCompleted()
    {
        if (endTween != null)
        {
            // tween is completed, so now we can reload the scroller
            endTween(dataIndex, cellIndex);
        }
    }

    private void OnDestroy()
    {
        if (this.expandCoroutine != null) StopCoroutine(this.expandCoroutine);
        if (this.foldCoroutine != null) StopCoroutine(this.foldCoroutine);
    }
}
