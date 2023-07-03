using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearController : BaseController
{
    public GameObject BLACK;

    [HideInInspector]
    public bool isShowed = false;

    private void Start()
    {
        // 반투명 검정바탕을 화면 스케일에 맞춰 넣어준다.
        // this.BLACK.transform.localScale = new Vector3(1080f, Screen.height * 1080f / Screen.width, 1f);
    }

    public void Show()
    {
        this.isShowed = true;
        this.gameObject.SetActive(true);
        StartCoroutine(this.CoShow());
    }

    private IEnumerator CoShow()
    {
        // const float duration = 0.5f;
        // float tick = 0f;
        // while (tick <= duration) {
        //     SpriteRenderer sr = this.BLACK.GetComponent<SpriteRenderer>();
        //     Color color = sr.color;
        //     color.a = EasingFunction.EaseOutSine(0, 200f/255f, tick/duration);
        //     sr.color = color;
        //     tick += Time.deltaTime;
        //     yield return null;
        // }

        // SpriteRenderer sr = this.BLACK.GetComponent<SpriteRenderer>();
        // Color color = sr.color;
        // color.a = 1;
        // sr.color = color;
        yield return null;
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
        this.isShowed = false;
    }

}
