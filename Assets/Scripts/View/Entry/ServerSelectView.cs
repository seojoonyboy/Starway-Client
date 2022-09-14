using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.view;
using TMPro;
using UnityEngine;

public class ServerSelectView : MonoBehaviour
{
    [SerializeField] private EntryView entryView;
    [SerializeField] private TextMeshProUGUI descriptionText;

    public string keyword;
    public string uri;

    private void Awake()
    {
        descriptionText.text = keyword + "\n" + uri;
    }

    public void OnSelect()
    {
        entryView.OnTriggerSelectServerEvent(this.uri);
        entryView.DeActiveSelectServerModal();
    }
}
