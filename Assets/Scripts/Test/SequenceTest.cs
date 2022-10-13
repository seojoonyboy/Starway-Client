using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class SequenceTest : MonoBehaviour
{

    Sequence sequence;
    [SerializeField] Ease easeType;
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
            .Append(transform.DOScale(1, 1).SetEase(easeType))
            .SetDelay(0.5f);
    }

    public void DOLocalMoveY()
    {
        sequence = DOTween.Sequence().SetAutoKill(false)
            .OnStart(() =>
            {
                transform.localScale = Vector3.zero;
                transform.localScale = Vector3.up;
                GetComponent<CanvasGroup>().alpha = 0;
            })
            .Append(transform.DOScale(1, 1).SetEase(easeType))
            .SetDelay(0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
