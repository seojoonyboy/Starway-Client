using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class TestResolution : MonoBehaviour
{
    [SerializeField] 
    private ResolutionControllerBase resolutionController;

    private void Start()
    {
        this.resolutionController.Open();
    }
}
