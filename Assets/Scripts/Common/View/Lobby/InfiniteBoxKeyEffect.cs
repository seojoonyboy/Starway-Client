using Assets.Scripts.Particle;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static EffectsTest;
using Random = UnityEngine.Random;
using Sequence = DG.Tweening.Sequence;

public class InfiniteBoxKeyEffect : MonoBehaviour
{

    [SerializeField] GameObject[] keyIconPrefab;
    [SerializeField] GameObject middlePoint;
    [SerializeField] GameObject stageButton;

    [SerializeField] Vector3[] wayPoints;

    Queue<GameObject> keyQueue = new Queue<GameObject>();

    public static InfiniteBoxKeyEffect Instance = null;

    private GameObject toObj;

    [Space]
    [Header("Animation settings")]
    [SerializeField][Range(0.1f, 5f)] float MinAnimDuration;
    [SerializeField][Range(0.1f, 5f)] float MaxAnimDuration;

    public static GameObject copiedFromObj;
    public static GameObject copiedToObj;

    public void PrepareKey(Vector3 start)
    {
        GameObject key;
        for(int i = 0; i < keyIconPrefab.Length; i++)
        {
            key = keyIconPrefab[i];
            key.transform.localPosition = start;
            key.SetActive(false);
            keyQueue.Enqueue(key);
        }
    }

    public void ModelAnimate(int amount, float speed, Ease EaseType, Vector3 start, Vector3 middle, Vector3 end, bool effect, Action onFinished = null)
    {
        for(int i = 0; i < amount; i++)
        {
            if(keyQueue.Count > 0)
            {
                GameObject key = keyQueue.Dequeue();
                key.SetActive(true);

                key.transform.localPosition = start;
                key.transform.localScale = Vector3.one;
                key.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 100);

                float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                wayPoints = new Vector3[3];

                wayPoints.SetValue(key.transform.localPosition, 0);
                wayPoints.SetValue(middle, 1);
                wayPoints.SetValue(end, 2);

                Sequence keydSequence = DOTween.Sequence();

                DOTween.Init(false, false, LogBehaviour.ErrorsOnly);

                keydSequence                            
                            .Join(key.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))
                            .OnComplete(() =>
                            {                               
                                key.SetActive(false);

                                keyQueue.Enqueue(key);
                                keydSequence.Kill(key);
                                onFinished?.Invoke();                                
                            });

            }
        }
    }

    public void ModelGoods(int amount, float speed, Ease EaseType, Vector3 start, bool effect, Action onFinished = null)
    {        
        Vector3 end = Vector3.zero;
        Vector3 middle = Vector3.zero;
        
        GameObject startObj = new GameObject();
        startObj.name = "start";
        startObj.transform.SetParent(this.transform);
        startObj.transform.localScale = Vector3.one;

        RectTransform rectStart = startObj.AddComponent<RectTransform>();
        rectStart.transform.position = start;

        end = stageButton.transform.position;

        GameObject endObj = new GameObject();
        endObj.name = "end";
        endObj.transform.SetParent(this.transform);
        endObj.transform.localScale = Vector3.one;

        RectTransform rectEnd = endObj.AddComponent<RectTransform>();
        rectEnd.transform.position = end;

        middle = middlePoint.transform.position;

        GameObject middleObj = new GameObject();
        middleObj.name = "middle";
        middleObj.transform.SetParent(this.transform);
        middleObj.transform.localScale = Vector3.one;

        RectTransform rectMiddle = middleObj.AddComponent<RectTransform>();
        rectMiddle.transform.position = middle;

       

        PrepareKey(startObj.transform.localPosition);
        ModelAnimate(amount, speed, EaseType, start, middle, end, effect, () =>
        {
            onFinished?.Invoke();

            //Destroy(startObj);
            //Destroy(endObj);
        });

    }

    public void ShowEffect(Vector3 start, Vector3 end)
    {
        StartCoroutine(Move(start, end));
    }

    IEnumerator Move(Vector3 start, Vector3 end)
    {

        PrepareKey(start);

        GameObject selectedObj = this.keyQueue.Dequeue();
        selectedObj.SetActive(true);

        Transform prevParentTf = selectedObj.transform.parent;
        selectedObj.transform.SetParent(this.transform);

        float time = Time.deltaTime;
        float duration = 1.0f;

        copiedFromObj = new GameObject();
        copiedFromObj.name = "from";
        copiedFromObj.transform.SetParent(this.transform);
        copiedFromObj.transform.localScale = Vector3.one;

        RectTransform rectFromObj = copiedFromObj.AddComponent<RectTransform>();
        rectFromObj.transform.position = start;

        copiedToObj = new GameObject();
        copiedToObj.name = "to";
        copiedToObj.transform.SetParent(this.transform);
        copiedToObj.transform.localScale = Vector3.one;

        RectTransform rectToObj = copiedToObj.AddComponent<RectTransform>();
        rectToObj.transform.position = end;

        Vector2 middleWay = middlePoint.transform.position;
        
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
    }

    private Vector2 Bezier(float t, Vector2 a, Vector2 b, Vector2 c)
    {
        var ab = Vector2.Lerp(a, b, t);
        var bc = Vector2.Lerp(b, c, t);
        return Vector2.Lerp(ab, bc, t);
    }

    // Start is called before the first frame update
    void Start()
    {
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
