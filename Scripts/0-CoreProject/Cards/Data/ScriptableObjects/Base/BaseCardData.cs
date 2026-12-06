using UnityEngine;

public abstract class BaseCardData : ScriptableObject
{
    [Header("Attack Card Data: Hit")]
    [SerializeField] protected bool hitCondi1;
    [SerializeField] protected bool hitCondi2;
    [SerializeField] protected bool hitCondi3;
    [SerializeField] protected bool hitCondi4;
    [SerializeField] protected bool hitCondi5;

    [Header("Attack Card Data: Evasion")]
    [SerializeField] protected bool evadeCondi1;
    [SerializeField] protected bool evadeCondi2;
    [SerializeField] protected bool evadeCondi3;
    [SerializeField] protected bool evadeCondi4;
    [SerializeField] protected bool evadeCondi5;
    
    [Header("Base Card Data value")]
    [SerializeField] protected string cardID;
    [SerializeField] protected string cardName;

    [SerializeField] protected Sprite frontFaceSprite;
    [SerializeField] protected Sprite backFaceSprite;

    public bool HitCondi1 => hitCondi1;
    public bool HitCondi2 => hitCondi2;
    public bool HitCondi3 => hitCondi3;
    public bool HitCondi4 => hitCondi4;
    public bool HitCondi5 => hitCondi5;

    public bool EvadeCondi1 => evadeCondi1;
    public bool EvadeCondi2 => evadeCondi2;
    public bool EvadeCondi3 => evadeCondi3;
    public bool EvadeCondi4 => evadeCondi4;
    public bool EvadeCondi5 => evadeCondi5;

    public string CardID => cardID;
    public string CardName => cardName;
    public Sprite FrontFaceSprite => frontFaceSprite;
    public Sprite BackFaceSprite => backFaceSprite;
}
