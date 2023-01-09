using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.view;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Util;

using DG.Tweening;
using TMPro;
using System.Collections.Generic;
using Snowballs.Sheets;

public class TestProfile : Popup
{
    [SerializeField] private DOTweenAnimation closeBtnAnim;
    [SerializeField] private DOTweenAnimation configBtnAnim;

    [SerializeField] private GameObject profileItem;
    [SerializeField] private Transform profileScrollContent;

    private DOTweenAnimation doTweenAnim;

    [SerializeField] private MyInfoSubPanelView subPanelView;

    private void Start()
    {
        this.doTweenAnim = GetComponent<DOTweenAnimation>();

        subPanelView.Refresh();

        if (subPanelView is ProfilePanelView)
            (subPanelView as ProfilePanelView).SetPopup(this);

        //BroadcastTunnel<string, int>.Add("com.snowballs.SWAT.ProfileChanged", this.OnProfileChanged);
    }

    public override void Close()
    {
        base.Close();

        //BroadcastTunnel<string, int>.Remove("com.snowballs.SWAT.ProfileChanged", this.OnProfileChanged);
    }
    public void OnConfigBtn()
    {
        configBtnAnim.DOPlay();
        configBtnAnim.onComplete.AddListener(() =>
        {
            this.OnTriggerOk();
        });
    }
}
