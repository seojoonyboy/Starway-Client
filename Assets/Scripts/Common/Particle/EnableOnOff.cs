using Snowballs.Client.Scene;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnableOnOff : MonoBehaviour
{

    bool isOnOff = true;
    [SerializeField] private Animator profile;
    [SerializeField] private Animator banner;
    [SerializeField] private Animator Dots;
    [SerializeField] private Animator RightGroup;
    [SerializeField] private Animator LeftGroup;
    [SerializeField] private GameObject Enable;
    [SerializeField] private GameObject touch;



    public void OnClickOnOff()
    {
        GameScene.Instance.OnClickEnable();
        //upObject.SetActive(!isOnOff);                        
        if (isOnOff)
        {
            //profile.SetBool("isOn", true);
            //profile.SetBool("isOff", false);

            //banner.SetBool("isOn", true);
            //banner.SetBool("isOff", false);

            //Dots.SetBool("isOn", true);
            //Dots.SetBool("isOff", false);

            OnProfile(() => { });
            OnBanner(() => { });
            OnDots(() => { });
            OnRightGroup(() => { });
            OnLeftGroup(() => { });

        }
        else
        {
            //profile.SetBool("isOn", false);
            //profile.SetBool("isOff", true);

            //banner.SetBool("isOn", false);
            //banner.SetBool("isOff", true);

            //Dots.SetBool("isOn", false);
            //Dots.SetBool("isOff", true);
            OffProfile(() => { });
            OffBanner(() => { });
            OffDots(() => { });
            OffRightGroup(() => { });
            OffLeftGroup(() => { });
        }
        isOnOff = !isOnOff;
        Debug.Log("isOnOff : " + isOnOff);

        Enable.SetActive(isOnOff);
        touch.SetActive(!isOnOff);


    }

    public void isTouch()
    {
        Enable.SetActive(true);
        touch.SetActive(false);
    }

    public void OnProfile(Action callback)
    {
        this.profile.Play("ProfileOn", -1, 0);
        StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

        IEnumerator DoAnim(Action onAnimFinished)
        {
            yield return new WaitForSeconds(0.5f);
            //this.profile.Play("Default", -1, 0);
            onAnimFinished?.Invoke();
        }
    }

    public void OffProfile(Action callback)
    {
        this.profile.Play("ProfileOff", -1, 0.5f);
        StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

        IEnumerator DoAnim(Action onAnimFinished)
        {
            yield return new WaitForSeconds(0.5f);            
            onAnimFinished?.Invoke();
        }
    }

    public void OnBanner(Action callback)
    {
        this.banner.Play("BannerOn", -1, 0);
        StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

        IEnumerator DoAnim(Action onAnimFinished)
        {
            yield return new WaitForSeconds(0.5f);            
            onAnimFinished?.Invoke();
        }
    }
    public void OffBanner(Action callback)
    {
        this.banner.Play("BannerOff", -1, 0.5f);
        StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

        IEnumerator DoAnim(Action onAnimFinished)
        {
            yield return new WaitForSeconds(0.5f);
            onAnimFinished?.Invoke();
        }
    }

    public void OnDots(Action callback)
    {
        this.Dots.Play("DotsOn", -1, 0);
        StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

        IEnumerator DoAnim(Action onAnimFinished)
        {
            yield return new WaitForSeconds(0.5f);
            onAnimFinished?.Invoke();
        }
    }
    public void OffDots(Action callback)
    {
        this.Dots.Play("DotsOff", -1, 0.5f);
        StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

        IEnumerator DoAnim(Action onAnimFinished)
        {
            yield return new WaitForSeconds(0.5f);
            onAnimFinished?.Invoke();
        }
    }

    public void OnRightGroup(Action callback)
    {
        this.RightGroup.Play("RightGroupOn", -1, 0);
        StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

        IEnumerator DoAnim(Action onAnimFinished)
        {
            yield return new WaitForSeconds(0.5f);
            onAnimFinished?.Invoke();
        }
    }
    public void OffRightGroup(Action callback)
    {
        this.RightGroup.Play("RightGroupOff", -1, 0.5f);
        StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

        IEnumerator DoAnim(Action onAnimFinished)
        {
            yield return new WaitForSeconds(0.5f);
            onAnimFinished?.Invoke();
        }
    }

    public void OnLeftGroup(Action callback)
    {
        this.LeftGroup.Play("LeftGroupOn", -1, 0);
        StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

        IEnumerator DoAnim(Action onAnimFinished)
        {
            yield return new WaitForSeconds(0.5f);
            onAnimFinished?.Invoke();
        }
    }
    public void OffLeftGroup(Action callback)
    {
        this.LeftGroup.Play("LeftGroupOff", -1, 0.5f);
        StartCoroutine(DoAnim(() => { callback?.Invoke(); }));

        IEnumerator DoAnim(Action onAnimFinished)
        {
            yield return new WaitForSeconds(0.5f);
            onAnimFinished?.Invoke();
        }
    }
}
