using System;
using System.Collections;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.type;
using UnityEngine;
using UnityEngine.UI;

using DG.Tweening;
using Random = UnityEngine.Random;
using System.Management.Instrumentation;

public class TweenEffectController : MonoBehaviour
{
    [SerializeField] private GameObject poolingObjectPrefab;
    [SerializeField] private Transform poolingParent;
    [SerializeField] private Transform wayPointsParent;     //WayPoint 객체가 생성될 부모 객체
    private int poolingIndex = 0;

    public int maxGenNum = 10;      //몇개까지 Pooling Object를 생성할 것인지
    
    [SerializeField] private Sprite testImage;

    [SerializeField] public Sprite goldIcon;
    [SerializeField] public Sprite diaIcon;
    [SerializeField] public Sprite heartIcon;

    [SerializeField] private Transform heartEffectPoolParent;
    [SerializeField] private Transform goldEffectPoolParent;
    [SerializeField] private Transform diaEffectPoolParent;

    [SerializeField] private Transform testFrom, testTo;

    [Header("파티클 이펙트 프리팹")] 
    [SerializeField] private GameObject heartStartPointEffect;  //하트 시작점 이펙트
    [SerializeField] private GameObject heartTailEffect;        //하트 꼬리 이펙트
    [SerializeField] private GameObject heartEndPointEffect;    //하트 도달시 이펙트
    [SerializeField] private GameObject passKeyEffectPrefab;    //패스의 획득 이펙트
    
    void Start()
    {
        Initialize(maxGenNum);
    }

    //테스트용
    public void OnTestBtn()
    {
        this.ResourceAddEffect(
            PaymentItem.Heart, 
            new Vector2(100, 100), 
            5, 
            testFrom.position, 
            testTo.position, 
            () => { }
        );
    }

    private void Initialize(int initCount)
    {
        for (int i = 0; i < initCount; i++)
        {
            CreateNewObject();
        }
        poolingIndex = 0;
    }

    private GameObject CreateNewObject()
    {
        GameObject obj = Instantiate(poolingObjectPrefab, poolingParent);
        obj.SetActive(false);
        return obj;
    }

    private GameObject GetPoolObj()
    {
        GameObject selectedObj = null;
        foreach (Transform poolObj in poolingParent)
        {
            if (!poolObj.gameObject.activeSelf)
            {
                poolObj.gameObject.SetActive(true);
                selectedObj = poolObj.gameObject;
                selectedObj.transform.DOKill();
                break;
            }
        }
        return selectedObj;
    }

    private void ReturnParticleEffectObj(GameObject effectObj, string effectType)
    {
        effectObj.SetActive(false);
    }

    private void ReturnToPool(GameObject obj)
    {
        obj.transform.SetParent(poolingParent);
        obj.transform.localPosition = Vector3.zero;
        obj.GetComponent<RectTransform>().sizeDelta = new Vector2(10, 10);
        obj.transform.GetComponent<Image>().sprite = null;

        foreach (Transform objChild in obj.transform)
        {
            Destroy(objChild.gameObject);
        }
        
        obj.SetActive(false);
    }
    
    public void ResourceAddEffect(PaymentItem itemCode, Vector2 imageSize, int amount, Vector2 from, Vector2 to, Action callback = null)
    {
        GameObject fromObj = new GameObject();
        fromObj.name = "from";
        fromObj.transform.SetParent(this.transform);
        fromObj.transform.localScale = Vector3.one;
        
        RectTransform rectFromObj = fromObj.AddComponent<RectTransform>();
        rectFromObj.transform.position = from;

        GameObject toObj = new GameObject();
        toObj.name = "to";
        toObj.transform.SetParent(this.transform);
        toObj.transform.localScale = Vector3.one;
        
        RectTransform rectToObj = toObj.AddComponent<RectTransform>();
        rectToObj.transform.position = to;
        
        StartCoroutine(MainTask(() =>
        {
            callback?.Invoke();
        }));

        IEnumerator MainTask(Action cb)
        {
            Coroutine[] routines = new Coroutine[amount];
            for (int i = 0; i < amount; i++)
            {
                var selectedObj = GetPoolObj();
                selectedObj.transform.SetParent(transform);
                selectedObj.transform.position = fromObj.transform.position;
                selectedObj.GetComponent<RectTransform>().sizeDelta = imageSize;
                
                GameObject startFxObj = null;
                GameObject tailFxObj = null;
                switch (itemCode)
                {
                    case PaymentItem.Heart:
                        startFxObj = this.heartStartPointEffect;
                        tailFxObj = this.heartTailEffect;
                        
                        selectedObj.transform.GetComponent<Image>().sprite = heartIcon;
                        selectedObj.transform.GetComponent<Image>().SetNativeSize();
                        break;
                }
                
                // 1. 시작점 이펙트 보여주고
                if (startFxObj != null)
                {
                    var obj = Instantiate(startFxObj, selectedObj.transform);
                    obj.transform.localPosition = Vector3.zero;
                }
                
                // 2. Tail 붙이고
                if (tailFxObj != null)
                {
                    var tailObj = Instantiate(tailFxObj, selectedObj.transform);
                    tailObj.transform.localPosition = Vector3.zero;
                }

                routines[i] = StartCoroutine(SubTask(itemCode, selectedObj));
            }

            foreach (Coroutine routine in routines)
            {
                yield return routine;
            }
            
            Destroy(toObj);
            Destroy(fromObj);
            
            cb();
        }
        
        IEnumerator SubTask(PaymentItem resourceType, GameObject selectedObj)
        {
            //시작 이펙트 보여주는 동안 잠시 정지
            yield return new WaitForSeconds(0.8f);
            
            float time = Time.deltaTime;
            float duration = 1.0f;
            
            int rndDirection = Random.Range(-1, 1);
            float rndOffsetX = Random.Range(-500, 500);
            float rndOffsetY = Random.Range(500, 1000);
            
            while (time < duration)
            {
                var targetPos = Bezier(time, rectFromObj.localPosition, new Vector2(rndOffsetX * rndDirection, rndOffsetY), rectToObj.localPosition);
                selectedObj.transform.localPosition = new Vector3(targetPos.x, targetPos.y, 0);
            
                time += Time.deltaTime;
                // Debug.Log(time);
                yield return null;
            }
            
            //도착시 이펙트 처리
            switch (resourceType)
            {
                case PaymentItem.Heart:
                    GameObject endPointEffect = 
                        Instantiate(this.heartEndPointEffect, selectedObj.transform);
                    endPointEffect.transform.localPosition = Vector3.zero;
                    break;
            }

            yield return new WaitForSeconds(0.4f);
            
            this.ReturnToPool(selectedObj);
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
}
