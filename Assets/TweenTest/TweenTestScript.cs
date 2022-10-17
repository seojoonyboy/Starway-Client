using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Net.PeerToPeer.Collaboration;
using UnityEngine;

public class TweenTestScript : MonoBehaviour
{
    float time = 0;
    public float fadeTime = 1f;
    float speed = 1.0f;
    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.DOLocalMoveX(5, 20).SetEase(Ease.OutCubic);
        
        
        //FadeOut();
    }
    public void FadeOut()
    {
        if (time < fadeTime)
        {
            GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1f - time / fadeTime);
        }
        else
        {
            resetAnim();
            time = 0;
            this.gameObject.SetActive(false);
        }
        time += Time.deltaTime;
    }

    public void resetAnim()
    {
        GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
        this.gameObject.SetActive(true);
    }
}
