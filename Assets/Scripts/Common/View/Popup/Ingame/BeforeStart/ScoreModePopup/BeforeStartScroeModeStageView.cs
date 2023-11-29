using System;
using System.Collections;
using System.Collections.Generic;
using Artistar.Puzzle.Core;
using Snowballs.Client.Model;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using Newtonsoft.Json.Linq;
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

    [SerializeField] private GameObject timeAttackHeaderObj, missionInfoHeaderObj;

    [SerializeField] private TextMeshProUGUI missionHeaderText;

    [SerializeField] private TextMeshProUGUI timeAttackHeaderValueText, missionHeaderValueText;
    
    [SerializeField] private Transform missionIconParent;

    [SerializeField] private GameObject typeIconParentObj, myScoreParentObj;
    [SerializeField] private GameObject dropDownImage1, dropDownImage2;

    [SerializeField] private Button startButton;
    [SerializeField] private Button stageButton;
    [SerializeField] private GameObject lockObj;

    [SerializeField] private TextMeshProUGUI lockText;

    [SerializeField] private Sprite[] Bgs;
    [SerializeField] private Image BG;
    
    private BeforeStartScroeModeStageScroller.Data data;
    
    public Action<int, int> initializeTween;
    public Action<int, int, float, float> updateTween;
    public Action<int, int> endTween;
    private Action<int> onClickStartCallback;
    
    private void Start()
    {
        this.layoutElement = GetComponent<LayoutElement>();

        this.headerAreaMyScoreHeaderText.text = LocaleController.GetSystemLocale(414);
        
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                this.lockText.text = LocaleController.GetSystemLocale(30001);
                break;
        }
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
        this.headerAreaMyScoreValueText.text = data.myScoreText;

        this.missionHeaderValueText.text = data.missionValueText;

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
        this.ToggleSubHeader(data.stageJsonText, data.stageData.StageType);
        
        this.bodyArea.SetActive(data.isExpanded);
        this.BG.sprite = Bgs[0];

        if (data.isExpanded)
        {
            this.typeIconParentObj.SetActive(false);
            this.myScoreParentObj.SetActive(false);
            this.dropDownImage1.SetActive(false);
            this.dropDownImage2.SetActive(true);
            //headerAreaStageNameHeaderText.GetComponent<RectTransform>().sizeDelta = new Vector2(107f, -2f);
        }
        else
        {
            this.typeIconParentObj.SetActive(true);
            this.myScoreParentObj.SetActive(true);
            this.dropDownImage1.SetActive(true);
            this.dropDownImage2.SetActive(false);
            //headerAreaStageNameHeaderText.GetComponent<RectTransform>().sizeDelta = new Vector2(107f, -26f);
        }

        this.startButton.interactable = !data.isNotStart;
        this.stageButton.interactable = !data.isLock;
        this.lockObj.gameObject.SetActive(data.isLock);
    }

    private void ToggleSubHeader(string stageJsonText, int stageType)
    {
        this.missionInfoHeaderObj.SetActive(false);
        this.timeAttackHeaderObj.SetActive(false);
        
        JObject obj = JObject.Parse(stageJsonText);
        
        JObject header = obj["header"] as JObject;
        int stageMode = null != header["mode"] ? (int)header["mode"] : 0;
        JArray clears = obj["clears"] as JArray;
        
        //타임어택 [미션은 없고 타이머만 존재]
        if (stageType == 1)
        {
            this.timeAttackHeaderObj.SetActive(true);

            if (3 < clears.Count)
            {
                int totalSec = (int)clears[3]["total"];
                timeAttackHeaderValueText.text =
                    LocaleController
                        .GetSystemLocale(412)
                        .Replace("{0}", totalSec.ToString()
                    );
            }
        }
        //미션이 있음
        else
        {
            this.missionInfoHeaderObj.SetActive(true);

            this.missionHeaderText.text = LocaleController.GetSystemLocale(458);

            if (clears != null)
            {
                int index = 0;
                foreach (var jToken in clears)
                {
                    if(index > 2) break;
                    
                    var o = (JObject)jToken;
                    Clear clear = new Clear();
                    clear.FromJObject(o);

                    string iconPath = GameStorage.StageStorage.GetClearIconName(clear.type);
                    
                    if (!string.IsNullOrEmpty(iconPath) && (clear.total != 0))
                    {
                        var texture = Resources.Load(
                            "Blocks/MissionIcon/" + GameStorage.StageStorage.GetClearIconName(clear.type), 
                            typeof(Texture2D)) as Texture2D;

                        Transform itemTf = this.missionIconParent.GetChild(index);
                        itemTf.gameObject.SetActive(true);
                        itemTf.Find("Icon").GetComponent<Image>().sprite = Sprite.Create(
                            texture, 
                            new Rect(0, 0, texture.width, texture.height), 
                            new Vector2(0, 0)
                        );
                        itemTf.Find("Num").GetComponent<TextMeshProUGUI>().text = clear.total.ToString();
                    }
                    index++;
                }
            }
        }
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
            CommonProcessController.PlayButtonSound();
            initializeTween(dataIndex, cellIndex);
        }
    }

    private Coroutine expandCoroutine, foldCoroutine;
    public void BeginTween()
    {
        if (!data.isExpanded)
        {
            this.bodyArea.SetActive(false);
            this.BG.sprite = Bgs[0];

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
            this.BG.sprite = Bgs[1];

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
        this.onClickStartCallback?.Invoke(this.dataIndex);
    }

    private void OnDestroy()
    {
        if (this.expandCoroutine != null) StopCoroutine(this.expandCoroutine);
        if (this.foldCoroutine != null) StopCoroutine(this.foldCoroutine);
    }

    public void ForceToFold()
    {
        this.data.isExpanded = false;
        this.layoutElement.minHeight = this.data.collapsedSize;
        
        this.bodyArea.SetActive(false);
        
        this.typeIconParentObj.SetActive(true);
        this.myScoreParentObj.SetActive(true);
        this.dropDownImage1.SetActive(true);
        this.dropDownImage2.SetActive(false);
    }
}
