using UnityEngine;

[System.Serializable]
public class EnemyATKCardContainer : ICardContainer
{
    [SerializeField] EnemyAttackCardData cardData;
    [SerializeField] AttackCardSelectType selectType;

    BaseCardData ICardContainer.CardData => cardData;
    public EnemyAttackCardData CardData => cardData;
    public AttackCardSelectType SelectType { get => selectType; set => selectType = value; }

    public EnemyATKCardContainer(EnemyAttackCardData pCardData,
                                 AttackCardSelectType pSelectType)
    {
        cardData = pCardData;
        selectType = pSelectType;
    }
}
