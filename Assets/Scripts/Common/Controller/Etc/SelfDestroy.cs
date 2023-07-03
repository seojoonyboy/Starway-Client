using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelfDestroy : MonoBehaviour
{
    public float interval = 1.5f;

    private void Start()
    {
        StartCoroutine(DestroyAfter(interval));
    }

    IEnumerator DestroyAfter(float interval)
    {
        yield return new WaitForSeconds(interval);
        Destroy(gameObject);
    }
}
