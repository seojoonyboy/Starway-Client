using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using DG.Tweening;
using Snowballs.Network.Dto;
using UnityEngine;
using Random = UnityEngine.Random;

public class PassEffect : MonoBehaviour
{
    [SerializeField] GameObject[] keyIconPrefab;
    [SerializeField] Vector3[] wayPoints;


    [SerializeField] private RectTransform[] dummyWayPointRects;
    
    Queue<GameObject> KeyIconsQueue = new Queue<GameObject>();
    
    [Space]
    [Header("Animation settings")]
    [SerializeField] [Range(0.1f, 5f)] float minAnimDuration;
    [SerializeField] [Range(0.1f, 5f)] float maxAnimDuration;

    [SerializeField] Ease easeType;

    [SerializeField] float spread;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F9))
        {
            this.DoDummyEffect();
        }
    }

    private void DoDummyEffect()
    {
        this.Reset();
        
        GameObject keyIcon = this.KeyIconsQueue.Dequeue();
        keyIcon.SetActive(true);
        
        float duration = Random.Range(minAnimDuration, maxAnimDuration);
        
        this.wayPoints = new Vector3[3];
        this.wayPoints.SetValue(this.dummyWayPointRects[0].localPosition, 0);
        this.wayPoints.SetValue(this.dummyWayPointRects[1].localPosition + new Vector3(Random.Range(0, spread), 0f, 0f), 1);
        this.wayPoints.SetValue(this.dummyWayPointRects[2].localPosition, 2);

        keyIcon.transform.localPosition = this.dummyWayPointRects[0].localPosition;
        keyIcon.transform
            .DOLocalPath(this.wayPoints, duration, PathType.CatmullRom)
            .SetLookAt(new Vector3(0, 0, 0))
            .SetEase(easeType)
            .OnComplete(
                () =>
                {
                    keyIcon.SetActive(false);
                    this.KeyIconsQueue.Enqueue(keyIcon);
                }
            );
    }

    private IngameEventStackStorage.PassStateChangeEventInfo eventInfo;
    private GameObject passIconObj;
    private GameObject startButtonObj;
    
    public void ShowEffect(
        IngameEventStackStorage.PassStateChangeEventInfo eventInfo, 
        GameObject passIconObj, 
        GameObject startButtonObj,
        Action cb = null)
    {
        this.Reset();
    
        if (passIconObj == null) return;
    
        this.startButtonObj = startButtonObj;
        this.passIconObj = passIconObj;
        this.eventInfo = eventInfo;
        
        this.wayPoints = new Vector3[3];
    
        RectTransform startPointRect = this.startButtonObj.GetComponent<RectTransform>();
    
        this.dummyWayPointRects[1].position = this.passIconObj.transform.position;
        
        this.wayPoints.SetValue(startPointRect.localPosition, 0);
        this.wayPoints.SetValue(startPointRect.localPosition + new Vector3(100, 300f), 1);
        this.wayPoints.SetValue(this.dummyWayPointRects[1].localPosition, 2);
        
        //1. 열쇠 날라가는 이펙트
        //2. 로비 아이콘 게이지 상승
        //3. 레벨업 표시
        //4. 획득 가능한 보상 수량 갱신
        StartCoroutine(MainTask(cb));
        
        IEnumerator MainTask(Action cb)
        {
            yield return TailEffect();
            yield return GaugeProgressEffect();
            yield return LevelupProgressEffect();
            yield return ReceivableRewardNumberUpdate();
            
            cb?.Invoke();
        }
    
        IEnumerator TailEffect()
        {
            bool isFinished = false;
            
            GameObject keyIcon = this.KeyIconsQueue.Dequeue();
            keyIcon.SetActive(true);
            keyIcon.transform.localPosition = this.startButtonObj.transform.localPosition;
            
            // float duration = Random.Range(minAnimDuration, maxAnimDuration);
            float duration = 1;
            keyIcon.transform
                .DOLocalPath(this.wayPoints, duration, PathType.CatmullRom)
                .SetLookAt(new Vector3(0, 0, 0))
                .SetEase(easeType).OnComplete(
                    () =>
                    {
                        keyIcon.SetActive(false);
                        this.KeyIconsQueue.Enqueue(keyIcon);
    
                        isFinished = true;
                    }
                );
    
            yield return new WaitUntil(() => isFinished);
            Debug.Log(string.Format("PassEffect {0} finished...", "TailEffect"));
        }
    
        IEnumerator GaugeProgressEffect()
        {
            bool isFinished = false;
            LobbySubMenuButtonView buttonView = this.passIconObj.GetComponent<LobbySubMenuButtonView>();
            buttonView.TweenGauge(this.eventInfo.prevPassDto.exp, this.eventInfo.nextPassDto.exp, () =>
            {
                isFinished = true;
            });
            
            yield return new WaitUntil(() => isFinished);
            Debug.Log(string.Format("PassEffect {0} finished...", "GaugeProgressEffect"));
        }
    
        IEnumerator LevelupProgressEffect()
        {
            yield return null;
        }
    
        IEnumerator ReceivableRewardNumberUpdate()
        {
            yield return null;
        }
    }

    public void Reset()
    {
        GameObject coin;
        for (int i = 0; i < keyIconPrefab.Length; i++)
        {
            coin = keyIconPrefab[i];
            coin.transform.localPosition = Vector3.zero;
            coin.SetActive(false);
            KeyIconsQueue.Enqueue(coin);
        }
    }
}
