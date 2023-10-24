using DG.Tweening;
using TMPro;
using UnityEngine;

public class FlowTitleDotween : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI mainText;
    
    private bool isInit = false;
    private void Start()
    {
        var pos = this.gameObject.transform.localPosition;
        
        Sequence initSequence = DOTween.Sequence();
        
        if (!isInit)
        {
            initSequence.Append(mainText.transform.DOLocalMove(new Vector3(pos.x - 200.0f, pos.y, 0), 5.0f)
                .SetEase(Ease.Linear)).OnComplete(() =>
            {
                isInit = true;
                if (isInit)
                {
                    LoopStart(pos);
                }
                
            });
        }
    }

    private void LoopStart(Vector3 pos)
    {
        Sequence loopSequence = DOTween.Sequence();
        
        mainText.transform.localPosition = new Vector3(pos.x + 200.0f, pos.y, 0);

        loopSequence.Append(mainText.transform.DOLocalMove(new Vector3(pos.x - 200.0f, pos.y, 0), 5.0f)
            .SetEase(Ease.Linear)).SetLoops(-1, LoopType.Restart);
    }
}
