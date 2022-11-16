using Assets.Scripts.Particle;
using com.snowballs.SWHJ.client.view;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Assets.Scripts.Particle.MoveEffect;

public class RewardReceivePopup : Popup
{

    [SerializeField] private List<RewardItemView> items;
    [SerializeField] private VerticalLayoutGroup parentLayout;

    [SerializeField] private HorizontalLayoutGroup row1;
    [SerializeField] private HorizontalLayoutGroup row2;
    [SerializeField] private GameObject popup;
    [SerializeField] private ParticleSystem particle;
    public float value;

    public new class Params : Popup.Params
    {
        public List<RewardItemView.Param> rewardParams;
    }

    private void Start()
    {
        
    }

    public override void OnOpen()
    {
        
        Params param = (Params)this.paramBuffer;

        base.OnOpen();
        MoveEffect.ScreenChangeEffect(MoveEffect.SCENETYPE.POPUPAPPEAR, 1, popup);
        //StartCoroutine(DelayAction(value));

        switch (param.rewardParams.Count)
        {
            case 1:
            case 2:
            case 3:
            case 4:
                this.row2.gameObject.SetActive(false);
                break;

            case 5:
            case 6:
                this.row2.gameObject.SetActive(true);

                items[4].transform.SetParent(row2.transform);
                items[4].transform.SetAsFirstSibling();
                items[4].transform.localScale = Vector3.one;

                items[3].transform.SetParent(row2.transform);
                items[3].transform.SetAsFirstSibling();
                items[3].transform.localScale = Vector3.one;

                break;


            case 7:
            case 8:
                items[3].transform.SetParent(row1.transform);
                items[3].transform.SetAsLastSibling();
                items[3].transform.localScale = Vector3.one;

                items[4].transform.SetParent(row2.transform);
                items[4].transform.SetAsLastSibling();
                items[4].transform.localScale = Vector3.one;
                break;
        }


        for(int i = 0; i < items.Count; i++)
        {
            if (i < param.rewardParams.Count)
            {
                this.items[i].gameObject.SetActive(true);
                this.items[i].RefreshItem(param.rewardParams[i]);
            }
            else
            {
                this.items[i].gameObject.SetActive(false);
            }
        }

        

    }

    public void UpdateContext(string contextMsg)
    {
        this.context.text = contextMsg;
    }

    IEnumerator DelayAction(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        this.particle.Play();
    }

}
