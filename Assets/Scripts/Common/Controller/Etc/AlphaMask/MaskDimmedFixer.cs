using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class MaskDimmedFixer : MonoBehaviour
{
    private RectTransform rect;

    private void Awake()
    {
        this.rect = GetComponent<RectTransform>();
    }

    // Start is called before the first frame update
    void Start()
    {
        this.UpdatePosition().Forget();   
    }
    
    public async UniTask UpdatePosition()
    {
        for (;;)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(0.01f));
            if(this == null) return;
            
            this.rect.position = transform.parent.parent.position;
        }
    }
}
