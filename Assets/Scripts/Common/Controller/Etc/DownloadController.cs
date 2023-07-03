using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DownloadController : MonoBehaviour
{
    [SerializeField] private GaugeBar gaugeBar;
    
    private List<WWWFile.DownloadPath> downloadPathList;

    private void Awake()
    {
        this.downloadPathList = new List<WWWFile.DownloadPath>();
    }
}
