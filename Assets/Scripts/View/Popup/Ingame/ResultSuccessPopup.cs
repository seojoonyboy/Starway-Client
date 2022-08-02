using com.snowballs.SWHJ.client.view;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultSuccessPopup : Popup
{
    [SerializeField] private RawImage mainImage;
    
    [SerializeField] private RectTransform stretchedFooterPanel;
    [SerializeField] private Image footerImage;

    [SerializeField] private GameObject[] particleRow1;
    [SerializeField] private GameObject[] particleRow2;
    [SerializeField] private GameObject[] particleRow3;
    [SerializeField] private GameObject[] stageClearIcons;
    
    public override void OnOpen()
    {
        base.OnOpen();

        StartCoroutine(DoParticle());

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        if (playerStorage.Locale == "ko")
        {
            stageClearIcons[0].gameObject.SetActive(true);
        }
        else
        {
            stageClearIcons[1].gameObject.SetActive(true);
        }
    }

    IEnumerator DoParticle()
    {
        yield return new WaitForSeconds(0.8f);
        foreach (var particle in this.particleRow1)
        {
            particle.SetActive(true);
        }

        yield return new WaitForSeconds(0.2f);
        foreach (var particle in this.particleRow2)
        {
            particle.SetActive(true);
        }

        yield return new WaitForSeconds(0.1f);
        foreach (var particle in this.particleRow3)
        {
            particle.SetActive(true);
        }
    }
}
