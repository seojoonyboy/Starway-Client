using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using com.snowballs.SWHJ.type;
using Assets.Scripts.Particle;

using com.snowballs.SWHJ.client.view;

using com.snowballs.SWHJ.presenter;

using Random = UnityEngine.Random;

using TMPro;
using static EffectsTest;
using Unity.VisualScripting;
using Sequence = DG.Tweening.Sequence;
using com.snowballs.SWHJ.client.model;
using UnityEngine.UIElements;

public class GoodsEffects : MonoBehaviour
{
    [SerializeField] GameObject[] goldPrefab;
    [SerializeField] GameObject[] heartPrefab;
    [SerializeField] GameObject[] diamondPrefab;
    [SerializeField] private GameObject[] cloverEffectPrefab;

    [SerializeField] Vector3[] wayPoints;

    Queue<GameObject> goldsQueue = new Queue<GameObject>();
    Queue<GameObject> heartQueue = new Queue<GameObject>();
    Queue<GameObject> DiamondQueue = new Queue<GameObject>();

    [Space]
    [Header("Animation settings")]
    [SerializeField][Range(0.1f, 5f)] float MinAnimDuration;
    [SerializeField][Range(0.1f, 5f)] float MaxAnimDuration;
    
    public static GoodsEffects Instance = null;

    // 재화 획득 카운트 변수
    [SerializeField] private int goldsCount;
    [SerializeField] private int heartCount;
    [SerializeField] private int diaCount;

    // 복사될 오브젝트를 담아주는 변수
    GameObject copyGoldPoint;
    GameObject copyHeartPoint;
    GameObject copyDiaPoint;

    public Vector3 plus;

    // 복사할 오브젝트를 한개만 관리할수있도록 해주는 변수
    static bool goldLive = false;
    static bool heartLive = false;
    static bool diaLive = false;

    // Start is called before the first frame update

    private void Awake()
    {
        if(GoodsEffects.Instance != null) return;
            GoodsEffects.Instance = this;
    }

    public void Prepare(PaymentItem goods, Vector3 start)
    {
        switch (goods)
        {
            case PaymentItem.Gold:
                PrepareGold(start);
                break;

            case PaymentItem.Heart:
                PrepareHeart(start);
                break;

            case PaymentItem.FreeDiamond:
                PrepareDiamond(start);
                break;
        }
    }

    public void PrepareGold(Vector3 start)
    {
        goldsCount = 1;
        GameObject gold;
        for (int i = 0; i < goldPrefab.Length; i++)
        {            
                gold = goldPrefab[i];
                gold.transform.localPosition = start;
                gold.SetActive(false);
                goldsQueue.Enqueue(gold);         
        }
    }

    public void PrepareHeart(Vector3 start)
    {
        heartCount = 1;
        GameObject heart;
        for (int i = 0; i < heartPrefab.Length; i++)
        {           
                heart = heartPrefab[i];
                heart.transform.localPosition = start;
                heart.SetActive(false);
                heartQueue.Enqueue(heart);           
        }
    }

    public void PrepareDiamond(Vector3 start)
    {
        diaCount = 1;
        GameObject diamond;
        for (int i = 0; i < diamondPrefab.Length; i++)
        {                        
                diamond = diamondPrefab[i];
                diamond.transform.localPosition = start;
                diamond.SetActive(false);
                DiamondQueue.Enqueue(diamond);            
        }
    }

    public void CopyGoods(PaymentItem item)
    {
        switch (item)
        {
            case PaymentItem.Gold:
                copyGoldPoint = Instantiate(GameScene.Instance._point, GoodsView.Instance._gold.transform);
                copyGoldPoint.transform.localPosition = Vector3.zero;
                // 위치 조절
                copyGoldPoint.transform.localPosition = new Vector3(copyGoldPoint.transform.localPosition.x - 28.0f, copyGoldPoint.transform.localPosition.y + 25.0f, 0);
                // 정적변수로 한개만 만들고 활성/비활성
                goldLive = true;
                break;
            case PaymentItem.Heart:
                copyHeartPoint = Instantiate(GameScene.Instance._point, GoodsView.Instance._heart.transform);
                copyHeartPoint.transform.localPosition = Vector3.zero;
                // 위치 조절
                copyHeartPoint.transform.localPosition = new Vector3(copyHeartPoint.transform.localPosition.x - 28.0f, copyHeartPoint.transform.localPosition.y + 25.0f, 0);
                // 정적변수로 한개만 만들고 활성/비활성
                diaLive = true;
                break;
            case PaymentItem.FreeDiamond:
                copyDiaPoint = Instantiate(GameScene.Instance._point, GoodsView.Instance._dia.transform);
                copyDiaPoint.transform.localPosition = Vector3.zero;
                // 위치 조절
                copyDiaPoint.transform.localPosition = new Vector3(copyDiaPoint.transform.localPosition.x - 28.0f, copyDiaPoint.transform.localPosition.y + 25.0f, 0);
                // 정적변수로 한개만 만들고 활성/비활성
                diaLive = true;
                break;
        }
    }

    public void ModelAnimate(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, Vector3 middle, Vector3 end, bool effect, Action onFinished = null)
    {
        for (int i = 0; i < amount; i++)
        {
            switch (goods)
            {
                case PaymentItem.Gold:
                    if (goldsQueue.Count > 0)
                    {                        
                        GameObject gold = goldsQueue.Dequeue();
                        gold.SetActive(true);

                        gold.transform.localPosition = start;
                        gold.transform.localScale = Vector3.one * 0.45f;
                        gold.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 100);

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(gold.transform.localPosition + new Vector3(Random.Range(-speed * .01f, speed * .01f), 0, 0), 0);
                        wayPoints.SetValue(middle, 1);
                        wayPoints.SetValue(end, 2);
                        if (effect)
                        {
                            GoodsMove.ShowTailEffect(PaymentItem.Gold, GameScene.Instance._goodsTailEffect, gold, wayPoints[2]);
                        }

                        Sequence goldSequence = DOTween.Sequence();
                        
                        DOTween.Init(false, false, LogBehaviour.ErrorsOnly);
                      
                        goldSequence
                            .Join(gold.transform.DOLocalRotate(new Vector3(0, 1440, 0), 0.86f, RotateMode.FastBeyond360).SetEase(EaseType))
                            .Join(gold.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))                            
                            .OnComplete(() =>
                            {
                                goldsCount++;
                                if(effect)
                                {
                                    GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._goldHitEffect, GoodsView.Instance.GoldIconPos.position + new Vector3(-0.1f, 0, 0));
                                } 

                                gold.SetActive(false);

                                // 점수를 프리팹으로 제작해 
                                // 해당 Goods 위치에 한개만 복사해 제작후
                                // 활성화 여부로 관리
                                if (goldsCount == amount)
                                {
                                    if (!goldLive)
                                    {
                                        CopyGoods(PaymentItem.Gold);
                                    }
                                    MoveEffect.MoveYEffect(MoveEffect.MOVETYPE.Points, copyGoldPoint, 0);

                                    GoodsView.Instance.SetGoldPoint(copyGoldPoint, "+" + string.Format("{0:#,0}", GameStorage.PlayerStorage.StageClearGoldCount), () =>
                                    {
                                        GameStorage.PlayerStorage.StageClearGoldCount = 0;
                                    });
                                    
                                    goldsQueue.Enqueue(gold);
                                    goldSequence.Kill(gold);
                                    onFinished?.Invoke();
                                }
                                
                            });
                        
                    }
                    break;

                case PaymentItem.Heart:
                    if (heartQueue.Count > 0)
                    {
                        GameObject heart = heartQueue.Dequeue();
                        heart.SetActive(true);

                        heart.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);
                        
                        heart.transform.localScale = Vector3.one;

                        heart.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(84, 95.15f);

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(heart.transform.localPosition, 0);
                        wayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        wayPoints.SetValue(end, 2);

                        GoodsMove.ShowTailEffect(PaymentItem.Heart, GameScene.Instance._heartTailEffect, heart, wayPoints[2]);

                        Sequence heartSequence = DOTween.Sequence();
                        DOTween.Init(false, false, LogBehaviour.ErrorsOnly);

                        if(effect)
                        { 
                            heartSequence
                            .Append(heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))                            
                            .OnComplete(() =>
                            {
                                SBDebug.Log(heartCount);
                                heartCount++;
                                GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._heartHitEffect, GoodsView.Instance.HeartIconPos.position);
                                heart.SetActive(false);

                                // 임시 상수 지정
                                if (heartCount == amount)
                                {
                                    if (!heartLive)
                                    {
                                        CopyGoods(PaymentItem.Heart);
                                    }
                                    MoveEffect.MoveYEffect(MoveEffect.MOVETYPE.Points, copyHeartPoint,0);

                                    GoodsView.Instance.SetGoldPoint(copyHeartPoint,"+" + string.Format("{0:#,0}", heartCount * 100));
                                }
                                heartQueue.Enqueue(heart);
                                heartSequence.Kill(true);
                            });
                        }                        
                        else
                        {
                            heartSequence
                           .Append(heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))
                           .Join(heart.transform.DOScale(0.5f, 0.4f).SetEase(EaseType).SetDelay(0.2f))
                           .Join(heart.transform.DOScale(1.0f, 0.4f).SetEase(EaseType).SetDelay(0.2f))
                           .OnComplete(() =>
                           {
                               GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._heartHitEffect, GoodsView.Instance.HeartIconPos.position);
                               heart.SetActive(false);
                               heartSequence.Kill(true);
                           });
                        }                                                                                             
                    }
                    break;

                case PaymentItem.FreeDiamond:
                    if (DiamondQueue.Count > 0)
                    {
                        GameObject diamond = DiamondQueue.Dequeue();
                        diamond.SetActive(true);

                        diamond.transform.localPosition = start + new Vector3(Random.Range(-speed, speed), 0f, 0f);

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(diamond.transform.localPosition, 0);
                        wayPoints.SetValue(middle + new Vector3(Random.Range(-speed, speed), 0f, 0f), 1);
                        wayPoints.SetValue(end, 2);

                        Sequence diamondSequence = DOTween.Sequence();
                        DOTween.Init(false, false, LogBehaviour.ErrorsOnly);
                        
                        if(effect)
                        {
                            GoodsMove.ShowTailEffect(PaymentItem.FreeDiamond, GameScene.Instance._goodsTailEffect, diamond, wayPoints[2]);
                        }                        

                        diamondSequence
                            .Append(diamond.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))
                            .OnComplete(() =>
                            {
                                diaCount++;
                                if (effect)
                                {
                                    GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._diaHitEffect, GoodsView.Instance.FreeDiamondIconPos.position);
                                }

                                if (diaCount == amount)
                                {
                                    if (!diaLive)
                                    {
                                        CopyGoods(PaymentItem.FreeDiamond);
                                    }
                                    MoveEffect.MoveYEffect(MoveEffect.MOVETYPE.Points, copyDiaPoint, 0);

                                    GoodsView.Instance.SetDiaPoint(copyDiaPoint, "+" + string.Format("{0:#,0}", GameScene.dummyDiaCount), () =>
                                    {
                                        GameScene.dummyDiaCount = 0;
                                    });

                                    DiamondQueue.Enqueue(diamond);
                                    diamondSequence.Kill(true);
                                }

                                diamond.SetActive(false);                                
                                diamondSequence.Kill(diamond);
                            });                       

                    }
                    break;
            }
        }
    }

    public void StageAnimate(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, Vector3 middle, Vector3 end, bool effect, Action onFinished = null)
    {
        for (int i = 0; i < amount; i++)
        {
            switch (goods)
            {
                case PaymentItem.Heart:
                    if (heartQueue.Count > 0)
                    {
                        GameObject heart = heartQueue.Dequeue();
                        heart.SetActive(true);

                        heart.transform.localPosition = start;

                        heart.transform.localScale = Vector3.one;
                        heart.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 100);                            

                        float duration = Random.Range(MinAnimDuration, MaxAnimDuration);

                        wayPoints = new Vector3[3];
                        wayPoints.SetValue(heart.transform.localPosition, 0);
                        wayPoints.SetValue(middle, 1);
                        wayPoints.SetValue(end, 2);


                        Sequence heartSequence = DOTween.Sequence();
                        DOTween.Init(false, false, LogBehaviour.ErrorsOnly);

                        if (effect)
                        {
                            GoodsMove.ShowTailEffect(PaymentItem.Heart, GameScene.Instance._heartTailEffect, heart, heart.transform.position);
                            GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._heartHitEffect, GoodsView.Instance.HeartIconPos.position);

                            heartSequence
                            .Append(heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))
                            .OnComplete(() =>
                            {
                                GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._heartHitEffect, heart.transform.position);
                                heart.SetActive(false);
                                heartSequence.Kill(heart);
                                
                                onFinished?.Invoke();
                            });
                        }
                        else
                        {
                            heartSequence
                           .Append(heart.transform.DOLocalPath(wayPoints, duration, PathType.CatmullRom).SetEase(EaseType))
                           .Join(heart.transform.DOScale(0.5f, 0.4f).SetEase(EaseType).SetDelay(0.2f))
                           .Join(heart.transform.DOScale(1.0f, 0.4f).SetEase(EaseType).SetDelay(0.2f))
                           .OnComplete(() =>
                           {
                               GoodsMove.ShowHitEffect(goods, GameScene.Instance.GoodsView, GameScene.Instance._heartHitEffect, GoodsView.Instance.HeartIconPos.position);
                               heart.SetActive(false);
                               heartSequence.Kill(heart);
                               
                               onFinished?.Invoke();
                           });
                        }
                    }
                    break;
                
                case PaymentItem.Clover:
                    
                    break;
            }
        }
    }

    
    public void ModelGoods(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, bool effect, Action onFinished = null)
    {
        Vector3 end = Vector3.zero;
        Vector3 middle = Vector3.zero;

        GameObject startObj = new GameObject();
        startObj.name = "start";
        startObj.transform.SetParent(this.transform);
        startObj.transform.localScale = Vector3.one;

        RectTransform rectStart = startObj.AddComponent<RectTransform>();        
        rectStart.transform.position = start;
        
        switch (goods)
        {
            case PaymentItem.FreeDiamond:
                end = new Vector3(293f, 894.5f, 0f);
                break;
            case PaymentItem.Heart:
                end = new Vector3(-247.6f, 894f, 0f);
                break;
            case PaymentItem.Gold:
                //end = new Vector3(2, 894, 0f);
                //end = GoodsView.Instance.GoldIconPos.localPosition + new Vector3(80, 945, 0);
                end = GoodsView.Instance.GoldIconPos.position + new Vector3(-0.11f, 0, 0);
                break;                
        }

        GameObject endObj = new GameObject();
        endObj.name = "end";
        endObj.transform.SetParent(this.transform);
        endObj.transform.localScale = Vector3.one;

        RectTransform rectEnd = endObj.AddComponent<RectTransform>();
        rectEnd.transform.position = end;


        middle = new Vector3((startObj.transform.localPosition.x + endObj.transform.localPosition.x) / 2, (startObj.transform.localPosition.y + endObj.transform.localPosition.y) / 2, 0);

        if (goods == PaymentItem.Gold)
        {
            middle.x = middle.x + Random.Range(-speed, speed);
        }
        
        Prepare(goods, startObj.transform.localPosition);
        ModelAnimate(amount, goods, speed, EaseType, startObj.transform.localPosition, middle, endObj.transform.localPosition, effect, () =>
        {
            onFinished?.Invoke();

            Destroy(startObj);
            Destroy(endObj);
        });        
    }

    public void StageHeartUseEffect(int amount, PaymentItem goods, float speed, Ease EaseType, Vector3 start, Vector3 end, bool effect, Action onFinished = null)
    {
        GameObject startObj = new GameObject();
        startObj.name = "start";
        startObj.transform.SetParent(this.transform);
        startObj.transform.localScale = Vector3.one;

        RectTransform rectStart = startObj.AddComponent<RectTransform>();
        rectStart.transform.position = start;
                
        GameObject endObj = new GameObject();
        endObj.name = "end";
        endObj.transform.SetParent(this.transform);
        endObj.transform.localScale = Vector3.one;

        RectTransform rectEnd = endObj.AddComponent<RectTransform>();
        rectEnd.transform.position = end;
        
        Vector3 middle = new Vector3((startObj.transform.localPosition.x + endObj.transform.localPosition.x) / 2, (startObj.transform.localPosition.y + endObj.transform.localPosition.y) / 2, 0);

        middle.x = middle.x + Random.Range(-300, 400);
        
        Prepare(goods, startObj.transform.localPosition);
        StageAnimate(amount, goods, speed, EaseType, startObj.transform.localPosition, middle, endObj.transform.localPosition, effect, () =>
            {
                onFinished?.Invoke();
                
                Destroy(startObj);
                Destroy(endObj);
            }
        );
    }

    public void StageCloverUseEffect(float speed, Transform from, Transform to, Ease EaseType, Action onFinished = null)
    {
        CoroutineTaskManager.AddTask(MainTask(onFinished));
        
        IEnumerator MainTask(Action cb)
        {
            yield return TailEffect();
            cb?.Invoke();
        }
        
        IEnumerator TailEffect()
        {
            float time = Time.deltaTime;
            float duration = 1.0f;
        
            GameObject copiedFromObj = new GameObject();
            copiedFromObj.name = "from";
            copiedFromObj.transform.SetParent(this.transform);
            copiedFromObj.transform.localScale = Vector3.one;
        
            RectTransform rectFromObj = copiedFromObj.AddComponent<RectTransform>();
            rectFromObj.transform.position = from.transform.position;

            GameObject copiedToObj = new GameObject();
            copiedToObj.name = "to";
            copiedToObj.transform.SetParent(this.transform);
            copiedToObj.transform.localScale = Vector3.one;
        
            RectTransform rectToObj = copiedToObj.AddComponent<RectTransform>();
            rectToObj.transform.position = to.transform.position;

            bool isToIconRightSide = to.transform.position.x > 0;

            GameObject selectedObj = this.cloverEffectPrefab[0];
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
            
            while (time < duration)
            {
                var targetPos = Bezier(time, rectFromObj.localPosition, middleWay, rectToObj.localPosition);
                selectedObj.transform.localPosition = new Vector3(targetPos.x, targetPos.y, 0);
            
                time += Time.deltaTime;
                yield return null;
            }
            
            // GameObject hitObj = selectedObj.transform.Find("Hit").gameObject;
            // hitObj.SetActive(true);
            yield return new WaitForSeconds(0.4f);
            // hitObj.SetActive(false);
            
            selectedObj.transform.SetParent(prevParentTf);
            selectedObj.SetActive(false);
            
            Destroy(copiedFromObj);
            Destroy(copiedToObj);

            yield return new WaitForSeconds(1.0f);
        }
    }

    public void StageHeartGetEffect(float duration, Transform from, Transform to, Ease EaseType, Action onFinished = null)
    {
        CoroutineTaskManager.AddTask(MainTask(onFinished));
        
        IEnumerator MainTask(Action cb)
        {
            var prevHeart = GameStorage.PlayerStorage.Heart - 1;
            if (prevHeart < 0) prevHeart = 0;
            
            SBDebug.Log("QQQ 02 prevHeart : " + prevHeart);
            GameScene.Instance.HeartAutoCharger.heartAmountText.text = prevHeart.ToString();
            
            yield return TailEffect();
            GameScene.Instance.HeartAutoCharger.heartAmountText.text = GameStorage.PlayerStorage.Heart.ToString();
            
            cb?.Invoke();
        }
        
        IEnumerator TailEffect()
        {
            float time = Time.deltaTime;
        
            GameObject copiedFromObj = new GameObject();
            
            RectTransform rectFromObj = copiedFromObj.AddComponent<RectTransform>();
            
            copiedFromObj.name = "from";
            copiedFromObj.transform.SetParent(this.transform);
            copiedFromObj.transform.localScale = Vector3.zero;
            
            rectFromObj.anchorMin = new Vector2(1, 0);
            rectFromObj.anchorMax = new Vector2(1, 0);
            rectFromObj.transform.position = from.position;

            GameObject copiedToObj = new GameObject();
            RectTransform rectToObj = copiedToObj.AddComponent<RectTransform>();
            copiedToObj.name = "to";
            copiedToObj.transform.SetParent(this.transform);
            copiedToObj.transform.localScale = Vector3.zero;
            copiedToObj.transform.position = GoodsView.Instance.HeartIconPos2.position;
            
            GameObject selectedObj = this.heartPrefab[0];
            Vector3 prevHeartScale = selectedObj.transform.localScale;
            selectedObj.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);

            bool isToIconRightSide = to.transform.position.x > 0;

            selectedObj.SetActive(true);
            Transform prevParentTf = selectedObj.transform.parent;
            selectedObj.transform.SetParent(this.transform);
            selectedObj.transform.localPosition = copiedFromObj.transform.localPosition;
            selectedObj.transform.position = copiedFromObj.transform.position;
            
            float rndOffsetX = 0;
            float rndOffsetY = 0;
            if (isToIconRightSide)
            {
                rndOffsetX = Random.Range(-200f, -200f);
                rndOffsetY = 0;
            }
            else
            {
                rndOffsetX = Random.Range(200f, 200f);
                rndOffsetY = 0;
            }
            
            Vector2 middleWay = new Vector2(
                rectToObj.localPosition.x + rndOffsetX, 
                rectToObj.localPosition.y + rndOffsetY
            );
            
            while (time < duration)
            {
                var targetPos = Bezier(time, rectFromObj.localPosition, middleWay, rectToObj.localPosition);
                selectedObj.transform.localPosition = new Vector3(targetPos.x, targetPos.y, 0);
            
                time += Time.deltaTime;
                yield return null;
            }
            
            yield return new WaitForSeconds(0.4f);
            
            selectedObj.transform.SetParent(prevParentTf);
            selectedObj.transform.localScale = prevHeartScale;
            selectedObj.transform.localPosition = Vector3.zero;
            selectedObj.SetActive(false);
            
            Destroy(copiedFromObj);
            Destroy(copiedToObj);
        }
    }
    
    private Vector2 Bezier(float t, Vector2 a, Vector2 b, Vector2 c)
    {
        var ab = Vector2.Lerp(a,b,t);
        var bc = Vector2.Lerp(b,c,t);
        return Vector2.Lerp(ab,bc,t);
    }
}
