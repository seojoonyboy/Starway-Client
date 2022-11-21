using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class IngameAnimController : MonoBehaviour
{
    [SerializeField] private GameObject startAnimObj;
    [SerializeField] private GameObject timeOutAnimObj;
    [SerializeField] private GameObject gameOverAnimObj;
    [SerializeField] private GameObject gameClearAnimObj;

    private float beginX = -2000f;
    private float endX = -540f;

    private Coroutine animCoroutine = null;
    public void AppearStartAnim(Action cb)
    {
        this.animCoroutine = CoroutineTaskManager.AddTask(_task());

        IEnumerator _task()
        {
            yield return new WaitForSeconds(2.0f);

            bool isFinished = false;
            
            this.startAnimObj.SetActive(true);
            var localPosition = this.startAnimObj.transform.localPosition;
            localPosition = new Vector3(beginX, localPosition.y, 0);
            this.startAnimObj.transform.DOLocalMoveX(this.endX, 1.0f)
                .SetEase(Ease.InQuart)
                .OnComplete(() =>
                {
                    isFinished = true;
                }
            );

            yield return new WaitUntil(() => isFinished);
            yield return new WaitForSeconds(1.0f);

            isFinished = false;
            this.startAnimObj.transform.DOLocalMoveX(this.endX + 2000f, 1.0f)
                .SetEase(Ease.OutQuint)
                .OnComplete(() =>
                    {
                        isFinished = true;
                    }
                );
            
            yield return new WaitUntil(() => isFinished);
            yield return new WaitForSeconds(1.0f);
            
            localPosition = new Vector3(beginX, localPosition.y, 0);
            this.startAnimObj.transform.localPosition = localPosition;
            this.startAnimObj.SetActive(false);
            
            cb?.Invoke();
        }
    }

    public void AppearTimeOutAnim(Action cb)
    {
        if(this.animCoroutine != null) CoroutineTaskManager.RemoveTask(this.animCoroutine);
        this.animCoroutine = CoroutineTaskManager.AddTask(_task());

        IEnumerator _task()
        {
            bool isFinished = false;
        
            this.timeOutAnimObj.SetActive(true);
            var localPosition = this.timeOutAnimObj.transform.localPosition;
            localPosition = new Vector3(beginX, localPosition.y, 0);
            this.timeOutAnimObj.transform.DOLocalMoveX(this.endX, 1.0f)
                .SetEase(Ease.OutQuint)
                .OnComplete(() =>
                    {
                        isFinished = true;
                    }
                );
        
            yield return new WaitUntil(() => isFinished);
            yield return new WaitForSeconds(1.0f);
            
            localPosition = new Vector3(beginX, localPosition.y, 0);
            this.timeOutAnimObj.transform.localPosition = localPosition;
            this.timeOutAnimObj.SetActive(false);
            
            cb?.Invoke();
        }
    }

    public void AppearGameOverAnim(Action cb)
    {
        if(this.animCoroutine != null) CoroutineTaskManager.RemoveTask(this.animCoroutine);
        this.animCoroutine = CoroutineTaskManager.AddTask(_task());

        IEnumerator _task()
        {
            bool isFinished = false;
            
            this.gameOverAnimObj.SetActive(true);
            var localPosition = this.gameOverAnimObj.transform.localPosition;
            localPosition = new Vector3(beginX, localPosition.y, 0);
            this.gameOverAnimObj.transform.DOLocalMoveX(this.endX, 0.3f)
                .OnComplete(() =>
                {
                    isFinished = true;
                });
            
            yield return new WaitUntil(() => isFinished);
            yield return new WaitForSeconds(1.0f);
            
            localPosition = new Vector3(beginX, localPosition.y, 0);
            this.gameOverAnimObj.transform.localPosition = localPosition;
            this.gameOverAnimObj.SetActive(false);
            
            cb?.Invoke();
        }
    }

    public void AppearGameClearAnim(Action cb)
    {
        if(this.animCoroutine != null) CoroutineTaskManager.RemoveTask(this.animCoroutine);
        this.animCoroutine = CoroutineTaskManager.AddTask(_task());

        IEnumerator _task()
        {
            bool isFinished = false;
            
            this.gameClearAnimObj.SetActive(true);
            var localPosition = this.gameClearAnimObj.transform.localPosition;
            localPosition = new Vector3(beginX, localPosition.y, 0);
            this.gameClearAnimObj.transform.DOLocalMoveX(this.endX, 0.3f).OnComplete(() =>
            {
                isFinished = true;
            });
            
            yield return new WaitUntil(() => isFinished);
            yield return new WaitForSeconds(1.0f);
            
            localPosition = new Vector3(beginX, localPosition.y, 0);
            this.gameClearAnimObj.transform.localPosition = localPosition;
            this.gameClearAnimObj.SetActive(false);
            
            cb?.Invoke();
        }
    }

    private void OnDisable()
    {
        if(this.animCoroutine != null) 
            CoroutineTaskManager.RemoveTask(this.animCoroutine);
    }
}
