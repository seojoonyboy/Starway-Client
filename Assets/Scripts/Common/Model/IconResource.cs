using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.type;
using UnityEngine;

public class IconResource : MonoBehaviour
{
    private static IconResource _instance;
    public static IconResource Instance => IconResource._instance;

    [SerializeField] private Texture2D Gold;
    [SerializeField] private Texture2D FreeDiamond;
    [SerializeField] private Texture2D Mileage;
    [SerializeField] private Texture2D Heart;
    [SerializeField] private Texture2D BrokenHeart;
    [SerializeField] private Texture2D UnlimitedHeart;
    
    [SerializeField] private Texture2D NormalTicket;
    [SerializeField] private Texture2D EventTicket;
    [SerializeField] private Texture2D DecoTicket;

    [SerializeField] private Texture2D Bomb;
    [SerializeField] private Texture2D MirrorBall;
    [SerializeField] private Texture2D Cross;
    void Awake()
    {
        IconResource._instance = this;
    }

    public Texture2D GetBrokenHeartIcon()
    {
        return this.BrokenHeart;
    }
    
    public Texture2D GetIcon(PaymentItem paymentItem)
    {
        switch (paymentItem)
        {
            case PaymentItem.Gold:
                return this.Gold;
            case PaymentItem.Heart:
                return this.Heart;
            case PaymentItem.FreeDiamond:
                return this.FreeDiamond;
            
            case PaymentItem.Mileage:
                return this.Mileage;
            
            case PaymentItem.NormalTicket:
                return this.NormalTicket;
            case PaymentItem.DecoTicket:
                return this.DecoTicket;
            case PaymentItem.EventTicket:
                return this.EventTicket;

            default:
                return null;
        }
    }

    public Texture2D GetIcon(int paymentItem)
    {
        PaymentItem item = (PaymentItem)paymentItem;
        return GetIcon(item);
    }
}
