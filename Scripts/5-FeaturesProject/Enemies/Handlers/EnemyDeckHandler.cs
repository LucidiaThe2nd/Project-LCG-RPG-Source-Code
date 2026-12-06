using System;
using System.Collections.Generic;
using LCGRPG;
using UnityEngine;

public class EnemyDeckHandler : MonoBehaviour
{
    public event Action<EnemyAttackCardData, AttackCardSelectType> OnPrepareCard;
    public event Action<EnemyAttackCardData> OnDiscardCard;

    [SerializeField] List<EnemyAttackCardData> enemyDeck = new();

    [SerializeField] List<EnemyAttackCardData> enemyAtkDrawPile = new();
    [SerializeField] List<EnemyAttackCardData> enemyAtkDiscardPile = new();

    public IReadOnlyList<EnemyAttackCardData> EnemyDeck => enemyDeck;
    public IReadOnlyList<EnemyAttackCardData> EnemyATKDrawPile => enemyAtkDrawPile;

    [Header("Settings")]
    [SerializeField] bool returnCardsOnEmptyPile = true;

    // ================================================================================== //

    #region Public Handler Methods
    public void Initialize(EnemyData data)
    {
        enemyDeck = new(data.EnemyDeck);

        enemyAtkDrawPile = new(enemyDeck);
        enemyAtkDrawPile.ShufflePile();
    }

    public void Reset()
    {
        enemyDeck.Clear();
        enemyAtkDrawPile.Clear();
        enemyAtkDiscardPile.Clear();
    }

    public EnemyAttackCardData DrawAttackCard()
    {
        if (enemyAtkDrawPile.Count <= 0)
        {
            if (returnCardsOnEmptyPile)
            {
                enemyAtkDrawPile.AddRange(enemyAtkDiscardPile);
                enemyAtkDiscardPile.Clear();
                enemyAtkDrawPile.ShufflePile();
            }
            else
            {
                return null;
            }
        }

        EnemyAttackCardData card = enemyAtkDrawPile[^1];
        enemyAtkDrawPile.RemoveAt(enemyAtkDrawPile.Count - 1);

        return card;
    }

    public void PrepareCards()
    {
        EnemyAttackCardData attackCard = DrawAttackCard();
        if (attackCard != null)
            OnPrepareCard?.Invoke(attackCard, AttackCardSelectType.Attack);

        EnemyAttackCardData evadeCard = DrawAttackCard();
        if (evadeCard != null)
            OnPrepareCard?.Invoke(evadeCard, AttackCardSelectType.Evade);
    }

    public void MoveToDiscardPile(EnemyAttackCardData cardData)
    {
        if (!enemyAtkDiscardPile.Contains(cardData))
        {
            enemyAtkDiscardPile.Add(cardData);
            OnDiscardCard?.Invoke(cardData);
        }
    }

    public void MassMoveToDiscardPile(IReadOnlyList<EnemyAttackCardData> cards)
    {
        foreach (var card in cards)
        {
            MoveToDiscardPile(card);
        }
    }
    #endregion
}
