using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class SequenceTest : MonoBehaviour
{

    Sequence sequence;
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

    void Hide()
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

    void Show()
    {
        sequence = DOTween.Sequence().SetAutoKill(false)
            .OnStart(() =>
            {
                transform.localScale = Vector3.zero;
                GetComponent<CanvasGroup>().alpha = 0;
            })
            .Append(transform.DOScale(1, 1).SetEase(Ease.OutQuad, 1.6f))
            .SetDelay(0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            Hide();          
        }
        if(Input.GetKeyDown(KeyCode.S))
        {
            Show();
        }
    }
}
