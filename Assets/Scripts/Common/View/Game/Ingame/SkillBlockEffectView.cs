using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.Ext.Event;
using UnityEngine;

public class SkillBlockEffectView : MonoBehaviour
{
    [SerializeField] private GameObject act_01_Create;
    [SerializeField] private GameObject act_02_Looping;
    [SerializeField] private GameObject act_03_Trail;

    public int cardSlotIndex;
    
    public enum Type
    {
        CREATE = 0,
        LOOPING = 1,
        TRRAIL = 2
    }

    public void ActiveEffect(int cardSlotIndex)
    {
        this.cardSlotIndex = cardSlotIndex;
        CoroutineTaskManager.AddTask(_Task());

        IEnumerator _Task()
        {
            this._ActiveEffect(Type.CREATE);
            yield return new WaitForSeconds(1.0f);
        
            this._ActiveEffect(Type.LOOPING);
        }
    }

    private void _ActiveEffect(Type type)
    {
        this.act_01_Create.SetActive(false);
        this.act_02_Looping.SetActive(false);
        this.act_03_Trail.SetActive(false);

        switch (type)
        {
            case Type.CREATE:
                this.act_01_Create.SetActive(true);
                break;

            case Type.LOOPING:
                this.act_02_Looping.SetActive(true);
                break;
            
            case Type.TRRAIL:
                this.act_03_Trail.SetActive(true);
                break;
        }
    }

    private void OnDestroy()
    {
        SBDebug.Log("스킬 블록 " + cardSlotIndex + "번째꺼 사용됨");
        
        BroadcastTunnel<string, int>.Notify(
            "com.snowballs.UseSkillCard", 
            cardSlotIndex
        );
    }
}
