using Snowballs.Client.Scene;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnableOnOff : MonoBehaviour
{

    bool isOnOff = true;
    [SerializeField] private Animator profile;
    [SerializeField] private Animator banner;
    [SerializeField] private Animator Dots;

    

    public void OnClickOnOff()
    {
        GameScene.Instance.OnClickEnable();
        //upObject.SetActive(!isOnOff);                        
        if (isOnOff)
        {
            profile.SetBool("isOn", true);
            profile.SetBool("isOff", false);

            banner.SetBool("isOn", true);
            banner.SetBool("isOff", false);

            Dots.SetBool("isOn", true);
            Dots.SetBool("isOff", false);
        }
        else
        {
            profile.SetBool("isOn", false);
            profile.SetBool("isOff", true);

            banner.SetBool("isOn", false);
            banner.SetBool("isOff", true);

            Dots.SetBool("isOn", false);
            Dots.SetBool("isOff", true);
        }
        isOnOff = !isOnOff;
        Debug.Log("isOnOff : " + isOnOff);
    }
}
