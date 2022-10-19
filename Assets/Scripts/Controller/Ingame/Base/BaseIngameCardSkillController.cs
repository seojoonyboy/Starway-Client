using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using UnityEngine;

public class BaseIngameCardSkillController : MonoBehaviour
{
    protected List<MyCardStorage.CardItem> leaderCards;
    protected Action<IngameCardSmallView.Params> onClickCard;
    
    //초기화에 필요한 인자 전달
    public class Params
    {
        public Action<IngameCardSmallView.Params> onClickCard;
    }

    //카드 사용에 대한 정보 [Callback용]
    public class CardUseParam
    {
        
    }

    //초기화
    public virtual void Init(Params p)
    {
        MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>();
        var leaderCards = myCardStorage.LeaderCards;
        
        this.leaderCards = leaderCards;
        this.onClickCard = p.onClickCard;
    }
}
