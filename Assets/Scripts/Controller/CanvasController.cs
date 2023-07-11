using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 해당 컨트롤러를 사용하면 Canvas가 자동으로 부착됩니다.
/// 추가적으로 Sorting Layer가 자동으로 TopImage(제일 앞으로 오는 Layer)로 설정됩니다.
/// </summary>


[RequireComponent(typeof(Canvas))]
public class CanvasController : MonoBehaviour
{
    [SerializeField] private string layerName = "TopImage";
    private Canvas canvas;
    
    void Start()
    {
        canvas = this.gameObject.GetComponent<Canvas>();
        canvas.overrideSorting = true;
        var sortingLayerID = SortingLayer.NameToID(layerName);
        this.canvas.sortingLayerID = sortingLayerID;
    }
}
