using UnityEngine;

[System.Serializable]
public class PlayerATKCardContainer : ICardContainer
{
    [SerializeField] PlayerAttackCardData cardData;
    [SerializeField] AttackCardSelectType selectType;

    BaseCardData ICardContainer.CardData => cardData;
    public PlayerAttackCardData CardData => cardData;
    public AttackCardSelectType SelectType { get => selectType; set => selectType = value; }

    public PlayerATKCardContainer(PlayerAttackCardData pCardData,
                                  AttackCardSelectType pSelectType)
    {
        cardData = pCardData;
        selectType = pSelectType;
    }

    public PlayerATKCardContainer(PlayerAttackCardData pCardData)
    {
        cardData = pCardData;
        selectType = AttackCardSelectType.OnHand;
    }
}
