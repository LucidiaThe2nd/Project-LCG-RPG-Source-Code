using System;
using System.Collections.Generic;
using UnityEngine;

// Class Name: Player Attack Handler
// Description: Manages the logical state of cards in hand and in play, including
//              transfers, hand limits, and combat cleanup.
// Responsibilities:
// - Tracks cards in hand and play.
// - Transfers cards between hand and play states.
// - Adds and removes cards from hand.
// - Checks card ownership and empties the hand at combat end.

public class PlayerAttackHandler : PlayerHandlerBase
{
    public event Action OnDoneCombat;

    [Header("On Hand Cards")]
    // List for Cards in Action Phase
    [SerializeField] List<PlayerATKCardContainer> attackCardsInHand = new();
    [SerializeField] List<PlayerATKCardContainer> attackCardsToPlay = new();

    // List for cards in Combat Phase
    [SerializeField] List<PlayerATKCardContainer> attackCards = new();
    [SerializeField] List<PlayerATKCardContainer> evadeCards = new();

    [SerializeField] int maxHandSize = 5;

    public int MaxHandSize => maxHandSize;

    #region Public Handler Dedicated Methods
    public IReadOnlyList<PlayerAttackCardData> RemoveCardsUpkeep()
    {
        List<PlayerAttackCardData> cards = new();

        for (int i = attackCards.Count - 1; i >= 0; i--)
        {
            cards.Add(attackCards[i].CardData);
            attackCards.RemoveAt(i);
        }

        for (int i = evadeCards.Count - 1; i >= 0; i--)
        {
            cards.Add(evadeCards[i].CardData);
            evadeCards.RemoveAt(i);
        }

        return cards;
    }
    
    /// <summary>
    /// Empties all cards from hand and returns them as a list.
    /// Used during combat end cleanup.
    /// </summary>
    public IReadOnlyList<PlayerAttackCardData> EmptyCardsOnHand()
    {
        List<PlayerAttackCardData> cards = new();

        for (int i = attackCardsInHand.Count - 1; i >= 0; i--)
        {
            cards.Add(attackCardsInHand[i].CardData);
            attackCardsInHand.RemoveAt(i);
        }

        return cards;
    }

    public IAttackCard GetCardFromEvade()
    {
        if (evadeCards.Count <= 0) return null;

        PlayerATKCardContainer container = evadeCards[^1];
        evadeCards.RemoveAt(evadeCards.Count - 1);

        if (CheckIfNoAttackEvade())
        {
            OnDoneCombat?.Invoke();
        }

        return container.CardData;
    }

    /// <summary>
    /// Adds a card to hand if not already present.
    /// </summary>
    public void AddCardToHand(PlayerAttackCardData data)
    {
        if (!CardUtilities.ContainsContainer(attackCardsInHand, data))
        {
            attackCardsInHand.Add(new(data));
        }
    }

    /// <summary>
    /// Removes a card from either hand or play state.
    /// </summary>
    public void RemoveCard(PlayerAttackCardData data, EnumCombatState state)
    {
        if (CardUtilities.ContainsContainer(attackCardsInHand, data, out var container1))
            attackCardsInHand.Remove(container1);
        else if (CardUtilities.ContainsContainer(attackCardsToPlay, data, out var container2))
            attackCardsToPlay.Remove(container2);
        else if (CardUtilities.ContainsContainer(attackCards, data, out var container3))
            attackCards.Remove(container3);
        else if (CardUtilities.ContainsContainer(evadeCards, data, out var container4))
            evadeCards.Remove(container4);

        if (state == EnumCombatState.Combat)
        {
            if (CheckIfNoAttackEvade())
                OnDoneCombat?.Invoke();
        }
    }

    /// <summary>
    /// Checks if a card is contained in hand or play state.
    /// </summary>
    public bool ContainsCard(PlayerAttackCardData data, bool onPlayCards = false) => onPlayCards ?
        CardUtilities.ContainsContainer(attackCardsToPlay, data): 
        CardUtilities.ContainsContainer(attackCardsInHand, data);

    public void PrepareCombat()
    {
        foreach (var card in attackCardsToPlay)
        {
            AttackCardSelectType type = card.SelectType;

            switch (type)
            {
                case AttackCardSelectType.Attack:
                    attackCards.Add(card);
                    break;
                case AttackCardSelectType.Evade:
                    evadeCards.Add(card);
                    break;
                default:
                    break;
            }
        }

        attackCardsToPlay.Clear();
    }

    public IReadOnlyList<PlayerAttackCardData> StartAttack()
    {
        List<PlayerAttackCardData> cards = new();

        foreach (var card in attackCards)
        {
            cards.Add(card.CardData);
        }

        return cards;
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Transfers a card from hand to play state with the specified selection type.
    /// </summary>
    public void TransferCardToPlay(PlayerAttackCardData card, AttackCardSelectType selectType)
    {
        if (CardUtilities.ContainsContainer(attackCardsInHand, card, out PlayerATKCardContainer container))
        {
            container.SelectType = selectType;

            attackCardsInHand.Remove(container);
            attackCardsToPlay.Add(container);            
        }
    }

    /// <summary>
    /// Transfers a card from play state back to hand.
    /// Resets the selection type to OnHand.
    /// </summary>
    public void TransferCardToHand(PlayerAttackCardData card)
    {
        if (CardUtilities.ContainsContainer(attackCardsToPlay, card, out PlayerATKCardContainer container))
        {
            container.SelectType = AttackCardSelectType.OnHand;

            attackCardsToPlay.Remove(container);
            attackCardsInHand.Add(container);
        }
    }
    #endregion

    #region Private Utility Methods
    bool CheckIfNoAttackEvade() => attackCards.Count == 0 && evadeCards.Count == 0;
    #endregion
}
