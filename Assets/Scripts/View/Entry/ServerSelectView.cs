using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.view;
using UnityEngine;

public class ServerSelectView : MonoBehaviour
{
    [SerializeField] private EntryView entryView;
    public string uri;
    
    public void OnSelect()
    {
        entryView.OnTriggerSelectServerEvent(this.uri);
        entryView.DeActiveSelectServerModal();
    }
}
