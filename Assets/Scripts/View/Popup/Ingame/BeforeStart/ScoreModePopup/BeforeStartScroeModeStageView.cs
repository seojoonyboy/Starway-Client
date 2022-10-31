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

    //Header 영역
    [SerializeField] private TextMeshProUGUI headerAreaStageNameHeaderText, headerAreaMyScoreHeaderText;
    [SerializeField] private TextMeshProUGUI headerAreaMyScoreValueText;
    
    [SerializeField] private TextMeshProUGUI subHeaderText;
    [SerializeField] private TextMeshProUGUI startButtonText;
    
    [SerializeField] private TextMeshProUGUI rank1ScoreHeaderText, rank1ScoreValueText;
    [SerializeField] private TextMeshProUGUI myScoreHeaderText, myScoreValueText;

    [SerializeField] private Image typeImage, mainImage;

    [SerializeField] private GameObject headerArea, bodyArea;
    [SerializeField] private Sprite timeAttackIcon, playIcon;
    
    private BeforeStartScroeModeStageScroller.Data data;
    
    public Action<int, int> initializeTween;
    public Action<int, int, float, float> updateTween;
    public Action<int, int> endTween;
    private Action<int> onClickStartCallback;
    
    private void Start()
    {
        this.layoutElement = GetComponent<LayoutElement>();
    }
    
    public void SetData(
        BeforeStartScroeModeStageScroller.Data data, 
        int dataIndex,
        Action<int, int> initializeTween, 
        Action<int, int, float, float> updateTween, 
        Action<int, int> endTween,
        Action<int> onClickToStart)
    {
        this.dataIndex = dataIndex;
        this.initializeTween = initializeTween;
        this.updateTween = updateTween;
        this.endTween = endTween;
        this.onClickStartCallback = onClickToStart;
        
        this.data = data;
        
        this.headerAreaStageNameHeaderText.text = data.headerAreaStageNameHeaderText;
        
        this.rank1ScoreHeaderText.text = data.rank1ScoreHeaderText;
        this.rank1ScoreValueText.text = data.rank1ScoreText;
        
        this.myScoreHeaderText.text = data.myScoreHeaderText;
        this.myScoreValueText.text = data.myScoreText;

        this.startButtonText.text = data.startButtonText;

        float width = 515f;
        float height = 625f;
        this.mainImage.sprite = Sprite
            .Create(
                data.thumbnailTexture, 
                new Rect(0.0f, 0.0f, width, height), 
                new Vector2(0.5f, 0.5f)
            );

        this.ToggleTypeIcon(data.stageData.StageType);
        this.bodyArea.SetActive(data.isExpanded);
    }

    private void ToggleTypeIcon(int stageType)
    {
        if (stageType == 1) this.typeImage.sprite = this.timeAttackIcon;
        else if (stageType == 2) this.typeImage.sprite = this.playIcon;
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
            this.bodyArea.SetActive(false);
            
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
            this.bodyArea.SetActive(true);
            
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

    public void OnClickStartBtn()
    {
        int dummyStage = 0;
        this.onClickStartCallback?.Invoke(dummyStage);
    }

    private void OnDestroy()
    {
        if (this.expandCoroutine != null) StopCoroutine(this.expandCoroutine);
        if (this.foldCoroutine != null) StopCoroutine(this.foldCoroutine);
    }
}
