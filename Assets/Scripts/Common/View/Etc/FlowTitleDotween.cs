using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class FlowTitleDotween : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI mainText;

    private Sequence loopSequence;
    private Sequence initSequence;
    
    private bool isInit = false;
    public void StartFlow()
    {
        var pos = this.gameObject.transform.localPosition;
        
        if (!isInit)
        {
            initSequence = DOTween.Sequence();
            
            initSequence.Append(mainText.transform.DOLocalMove(new Vector3(pos.x - 150.0f, pos.y, 0), 5.0f)
                .SetEase(Ease.Linear)).OnComplete(() =>
            {
                isInit = true;
                if (isInit)
                {
                    LoopStart(pos);
                }
                
            });
        }
        else
        {
            initSequence.Append(mainText.transform.DOLocalMove(new Vector3(pos.x - 150.0f, pos.y, 0), 5.0f)
                .SetEase(Ease.Linear)).OnComplete(() =>
                {
                    isInit = true;
                    if (isInit)
                    {
                        Restart();
                    }
                
                });
        }
    }

    private void LoopStart(Vector3 pos)
    {
        loopSequence = DOTween.Sequence();
        
        mainText.transform.localPosition = new Vector3(pos.x + 150.0f, pos.y, 0);
        
        loopSequence.Append(mainText.transform.DOLocalMove(new Vector3(pos.x - 150.0f, pos.y, 0), 5.0f).SetEase(Ease.Linear)).SetLoops(-1, LoopType.Restart);
    }

    public void ReSet()
    {
        initSequence.Rewind();
        loopSequence.Rewind();
    }
    public void Restart()
    {
        initSequence.Restart();
        loopSequence.Restart();
    }
}
