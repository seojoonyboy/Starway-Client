using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using DG.Tweening;
using Snowballs.Network.Dto;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class PassEffect : MonoBehaviour
{
    [SerializeField] GameObject[] keyIconPrefab;
    Queue<GameObject> KeyIconsQueue = new Queue<GameObject>();
    
    [Space]
    [Header("Animation settings")]
    [SerializeField] [Range(0.1f, 5f)] float minAnimDuration;
    [SerializeField] [Range(0.1f, 5f)] float maxAnimDuration;

    [SerializeField] Ease easeType;
    [SerializeField] float spread;

    private IngameEventStackStorage.PassStateChangeEventInfo eventInfo;
    private GameObject toObj;
    private GameObject fromObj;
    private int amount;

    public class EffectParam
    {
        public IngameEventStackStorage.PassStateChangeEventInfo eventInfo;

        public Action callback = null;
    }

    public void Init(GameObject fromObj, GameObject toObj, Texture2D iconTexture)
    {
        this.toObj = toObj;
        this.fromObj = fromObj;

        foreach (GameObject keyIconObj in this.keyIconPrefab)
        {
            keyIconObj.GetComponent<Image>().sprite = Sprite.Create(
                iconTexture, 
                new Rect(0, 0, iconTexture.width, iconTexture.height), 
                new Vector2(0.5f, 0.5f), 
                100f
            );

            keyIconObj.GetComponent<RectTransform>().sizeDelta = new Vector2(120f, 80f);
            keyIconObj.GetComponent<Image>().preserveAspect = true;
        }
    }

    public void ShowEffect(EffectParam effectParam)
    {
        this.Reset();
        
        this.eventInfo = effectParam.eventInfo;
        this.amount = this.eventInfo.amount;
        
        //1. 열쇠 날라가는 이펙트
        //2. 로비 아이콘 게이지 상승
        //3. 레벨업 표시
        //4. 획득 가능한 보상 수량 갱신
        StartCoroutine(MainTask(effectParam.callback));
        
        IEnumerator MainTask(Action cb)
        {
            yield return TailEffect();
            yield return GaugeProgressEffect();
            yield return ReceivableRewardNumberUpdate();
            
            cb?.Invoke();
        }
    
        IEnumerator TailEffect()
        {
            Coroutine[] routines = new Coroutine[this.amount];
            for (int i = 0; i < amount; i++)
            {
                routines[i] = StartCoroutine(_Taks());
                yield return new WaitForSeconds(0.2f);
            }
            
            foreach (Coroutine routine in routines)
            {
                yield return routine;
            }

            IEnumerator _Taks()
            {
                float time = Time.deltaTime;
                float duration = 1.0f;
            
                GameObject copiedFromObj = new GameObject();
                copiedFromObj.name = "from";
                copiedFromObj.transform.SetParent(this.transform);
                copiedFromObj.transform.localScale = Vector3.one;
            
                RectTransform rectFromObj = copiedFromObj.AddComponent<RectTransform>();
                if(this.fromObj == null) yield break;
                
                rectFromObj.transform.position = this.fromObj.transform.position;

                GameObject copiedToObj = new GameObject();
                copiedToObj.name = "to";
                copiedToObj.transform.SetParent(this.transform);
                copiedToObj.transform.localScale = Vector3.one;
            
                RectTransform rectToObj = copiedToObj.AddComponent<RectTransform>();
                rectToObj.transform.position = this.toObj.transform.position;

                bool isToIconRightSide = this.toObj.transform.position.x > 0;
                
                GameObject selectedObj = this.KeyIconsQueue.Dequeue();
                selectedObj.SetActive(true);
            
                Transform prevParentTf = selectedObj.transform.parent;
                selectedObj.transform.SetParent(this.transform);

                float rndOffsetX = 0;
                float rndOffsetY = 0;
                if (isToIconRightSide)
                {
                    rndOffsetX = Random.Range(-500f, -200f);
                    rndOffsetY = Random.Range(200f, 400f);
                }
                else
                {
                    rndOffsetX = Random.Range(500f, 200f);
                    rndOffsetY = Random.Range(200f, 400f);
                }
                
                Vector2 middleWay = new Vector2(
                    rectToObj.localPosition.x + rndOffsetX, 
                    rectToObj.localPosition.y + rndOffsetY
                );

                GameObject tailObj = selectedObj.transform.Find("Tail").gameObject;
                tailObj.SetActive(true);
                
                while (time < duration)
                {
                    var targetPos = Bezier(time, rectFromObj.localPosition, middleWay, rectToObj.localPosition);
                    selectedObj.transform.localPosition = new Vector3(targetPos.x, targetPos.y, 0);
            
                    time += Time.deltaTime;
                    yield return null;
                }

                tailObj.SetActive(false);
                
                GameObject hitObj = selectedObj.transform.Find("Hit").gameObject;
                hitObj.SetActive(true);
                yield return new WaitForSeconds(0.3f);
                hitObj.SetActive(false);
                
                selectedObj.transform.SetParent(prevParentTf);
                selectedObj.SetActive(false);
            
                Destroy(copiedFromObj);
                Destroy(copiedToObj);
            }
        }

        IEnumerator GaugeProgressEffect()
        {
            bool isFinished = false;
            LobbySubMenuButtonView buttonView = this.toObj.GetComponent<LobbySubMenuButtonView>();

            buttonView.DoScaleBounce();

            bool isLevelUp = this.eventInfo.prevPassDto.exp > this.eventInfo.nextPassDto.exp;
            //레벨업 발생 없음
            if (!isLevelUp)
            {
                buttonView.TweenGauge(
                    this.eventInfo.prevPassDto.exp, 
                    this.eventInfo.nextPassDto.exp, 
                    2.0f,
                    () =>
                    {
                        isFinished = true;
                    });
            }
            //레벨업 발생
            else
            {
                //꽉 채우고
                buttonView.TweenGauge(
                    this.eventInfo.prevPassDto.exp, 
                    this.eventInfo.nextPassDto.totalExp, 
                    0.5f,
                    () =>
                    {
                        isFinished = true;
                    });
            }
            
            yield return new WaitUntil(() => isFinished);

            if (isLevelUp)
            {
                isFinished = false;
                
                //0부터 다시 남은값까지 채워주기
                buttonView.TweenGauge(
                    0,
                    this.eventInfo.nextPassDto.exp, 
                    0.2f,
                    () =>
                    {
                        isFinished = true;
                    });
            }
            
            yield return new WaitUntil(() => isFinished);
            Debug.Log(string.Format("PassEffect {0} finished...", "GaugeProgressEffect"));
        }
    
        IEnumerator ReceivableRewardNumberUpdate()
        {
            EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
            int receivableCount = eventStorage.GetPassUnReceivedRewardCount(this.eventInfo.nextPassDto.code);

            LobbySubMenuButtonView buttonView = this.toObj.GetComponent<LobbySubMenuButtonView>();
            if(receivableCount == 0) buttonView.DeActiveNewMark();
            else buttonView.ActiveNewMark(receivableCount);
            
            SBDebug.Log(string.Format("Receivable Count : {0}", receivableCount));
            yield return null;
        }
    }
    
    /// <summary>
    /// Bezier 곡선 그리기
    /// </summary>
    /// <param name="t">시간 값</param>
    /// <param name="a">시작점</param>
    /// <param name="b">중간점</param>
    /// <param name="c">끝점</param>
    /// <returns></returns>
    private Vector2 Bezier(float t, Vector2 a, Vector2 b, Vector2 c)
    {
        var ab = Vector2.Lerp(a,b,t);
        var bc = Vector2.Lerp(b,c,t);
        return Vector2.Lerp(ab,bc,t);
    }

    public void Reset()
    {
        GameObject passIcon;
        for (int i = 0; i < keyIconPrefab.Length; i++)
        {
            passIcon = keyIconPrefab[i];
            passIcon.transform.localPosition = Vector3.zero;
            passIcon.SetActive(false);
            KeyIconsQueue.Enqueue(passIcon);
        }
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }
}
