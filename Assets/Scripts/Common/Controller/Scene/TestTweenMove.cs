using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace com.snowballs.SWHJ.presenter
{
    public class TestTweenMove : MonoBehaviour
    {
        [SerializeField] private Camera mainCamera;
        [SerializeField] private GameObject targetObj;
        [SerializeField] private GameObject canvasObj;
        void Start()
        {
            Vector3 viewportPos = this.mainCamera.ScreenToWorldPoint(canvasObj.transform.position);
            targetObj.transform.position = viewportPos;
        }

        private void Update()
        {
            
        }
    }
}
