using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class SequenceTest : MonoBehaviour
{

    Sequence sequence;
    [SerializeField] Ease easeType;
    [SerializeField] AnimationCurve curve;
    // Start is called before the first frame update
    void Start()
    {
        //sequence = DOTween.Sequence().SetAutoKill(false)
        //    .OnStart(() =>
        //    {
        //        transform.localScale = Vector3.zero;
        //        GetComponent<CanvasGroup>().alpha = 0;
        //    })
        //    .Append(transform.DOScale(1, 1).SetEase(Ease.OutElastic))
        //    .SetDelay(0.5f);

    }

    void OnEnable()
    {
        sequence.Restart();        
    }

    public void Hide()
    {
        sequence = DOTween.Sequence().SetAutoKill(false)
            .OnStart(() =>
            {
                transform.localScale = Vector3.one;
                GetComponent<CanvasGroup>().alpha = 1;
            })
            .Append(transform.DOScale(0, 1.5f).SetEase(Ease.InBack, 1.6f))
            .SetDelay(0.5f);
    }

    public void Show()
    {
        sequence = DOTween.Sequence().SetAutoKill(false)
            .OnStart(() =>
            {
                transform.localScale = Vector3.zero;
                GetComponent<CanvasGroup>().alpha = 0;
            })
            .Append(transform.DOScale(1, 0.9f).SetEase(curve))
            .SetDelay(0.5f);
    }

    public void DOLocalMoveY()
    {
        //sequence = DOTween.Sequence().SetAutoKill(false)
        //    .OnStart(() =>
        //    {
        //        transform.localScale = Vector3.one;
        //        //transform.localPosition = Vector3.zero;
        //        GetComponent<CanvasGroup>().alpha = 0;
        //    })
        //    .Append(transform.DOLocalMoveY(0, 0.7f).From(-2000, true, true).SetEase(easeType))
        //    .SetDelay(0.5f);
        sequence = DOTween.Sequence().SetAutoKill(false)
            .OnStart(() =>
            {
                transform.localScale = Vector3.zero;                
                GetComponent<CanvasGroup>().alpha = 0;
            })
            .Join(transform.DOLocalMoveY(0, 0.7f).From(2000, true, true).SetEase(curve))
            .Join(transform.DOScale(1,1).SetEase(curve))
            .SetDelay(0.5f);
    }

    public void DOLocalMoveX()
    {
        sequence = DOTween.Sequence().SetAutoKill(false)
            .OnStart(() =>
            {
                transform.localScale = Vector3.zero;
                GetComponent<CanvasGroup>().alpha = 0;
            })
            .Join(transform.DOLocalMoveX(0, 0.4f).From(-1200, true, true).SetEase(curve))
            .Join(transform.DOScale(1, 0.5f).SetEase(curve))
            .SetDelay(0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
