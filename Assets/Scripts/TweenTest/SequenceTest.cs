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
        sequence = DOTween.Sequence().SetAutoKill(false)
            .OnStart(() =>
            {
                transform.localScale = Vector3.zero;
                GetComponent<CanvasGroup>().alpha = 0;
            })
            .Append(transform.DOScale(1, 1).SetEase(Ease.OutBounce))
            .SetDelay(0.5f);
    }

    void OnEnable()
    {
        sequence.Restart();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
