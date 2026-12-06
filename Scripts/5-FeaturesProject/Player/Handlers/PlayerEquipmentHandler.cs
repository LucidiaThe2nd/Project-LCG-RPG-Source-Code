using System;
using System.Collections.Generic;
using LCGRPG;
using UnityEngine;

// Class Name: Player Equipment Handler
// Description: Manages the player's base deck and session piles, including combat
//              preparation and cleanup.
// Responsibilities:
// - Maintains the draw, discard, and exhaust piles.
// - Draws and cleans up cards during combat.
// - Moves cards between piles.
// - Provides a debug deck override.
// - Queries health availability for health-based card effects.

public class PlayerEquipmentHandler : PlayerHandlerBase
{
    #region Fields
    [Header("Dependencies")]
    [SerializeField] PlayerDebugHelperSO playerDebugHelperSO;

    [Header("Attack Deck")]
    [SerializeField] List<PlayerAttackCardData> attackDeck;

    [Header("Dungeon Session Piles")]
    [SerializeField] List<PlayerAttackCardData> attackDrawPile;
    [SerializeField] List<PlayerAttackCardData> attackDiscardPile;
    [SerializeField] List<PlayerAttackCardData> attackExhaustPile;
    #endregion

    #region Class Only Properties
    public IReadOnlyList<PlayerAttackCardData> AttackDeck => attackDeck;
    public IReadOnlyList<PlayerAttackCardData> AttackDrawPile => attackDrawPile;
    public IReadOnlyList<PlayerAttackCardData> AttackDiscardPile => attackDiscardPile;
    public IReadOnlyList<PlayerAttackCardData> AttackExhaustPile => attackExhaustPile;
    #endregion

    #region Class Only Events
    public event Action<AttackCardMoveType> OnAttackCardMoved;
    public event Action OnReturnedAllToDeck;
    #endregion

    #region Func Delegates
    public Func<int, bool> HasEnoughHealth;
    #endregion

    #region Unity Lifecycle Methods
    private void Start()
    {
        if (playerDebugHelperSO != null &&
            playerDebugHelperSO.IsDebugActive &&
            playerDebugHelperSO.OverrideAttackDeck)
        {
            attackDeck = new List<PlayerAttackCardData>(playerDebugHelperSO.AttackDeckOverride);

            attackDrawPile = new();
            attackDiscardPile.Clear();
            attackExhaustPile.Clear();

            foreach (PlayerAttackCardData card in attackDeck)
            {
                MoveCardToPile(card, attackDrawPile);
            }

            attackDrawPile.ShufflePile();
        }
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Handles combat start by drawing the specified number of cards.
    /// Stops drawing if the draw pile becomes empty.
    /// </summary>
    public void HandleCombatStart(int initialDrawCount)
    {
        for (int i = 0; i < initialDrawCount; i++)
        {
            if (attackDrawPile.Count > 0)
            {
                DrawFromDrawPile();
            }
            else
            {
                break;
            }
        }
    }

    /// <summary>
    /// Handles combat end by returning all cards in hand to the draw pile and shuffling.
    /// </summary>
    public void HandleCombatEnd(IReadOnlyList<PlayerAttackCardData> cardDatas)
    {
        foreach (PlayerAttackCardData card in cardDatas)
        {
            MoveCardToPile(card, attackDrawPile);
        }

        attackDrawPile.ShufflePile();
    }

    /// <summary>
    /// Draws a single card from the draw pile to hand.
    /// Returns early if the draw pile is empty.
    /// </summary>
    public void DrawFromDrawPile()
    {
        if (attackDrawPile.Count <= 0) return; // Deck is empty

        // Get in the end of the list. (This simulates drawing at the top of the deck)
        PlayerAttackCardData card = attackDrawPile[^1];
        RemoveCardFromPiles(card);

        OnAttackCardMoved?.Invoke(new(CardMoveMethod.FromDrawPileToHand, card));
    }

    /// <summary>
    /// Returns cards from discard/exhaust piles back to the draw pile based on return method.
    /// Optionally sorts by damage before shuffling.
    /// </summary>
    public void ReturnCardsToDeck(CardReturnMethod returnMethod, bool sortAndShuffle = false)
    {
        List<PlayerAttackCardData> cardsToReturn = new();

        switch (returnMethod)
        {
            case CardReturnMethod.Discard:
                cardsToReturn.AddRange(attackDiscardPile);
                break;
            case CardReturnMethod.Exhaust:
                cardsToReturn.AddRange(attackExhaustPile);
                break;
            case CardReturnMethod.DiscardAndExhaust:
                cardsToReturn.AddRange(attackDiscardPile);
                cardsToReturn.AddRange(attackExhaustPile);
                break;
        }

        foreach (PlayerAttackCardData card in cardsToReturn)
        {
            MoveCardToPile(card, attackDrawPile);
        }

        if (sortAndShuffle)
        {
            List<PlayerAttackCardData> attackCardDatas = attackDrawPile;

            attackCardDatas.Sort((x, y) => x.Damage.CompareTo(y.Damage));

            attackDrawPile = attackCardDatas;
        }

        attackDrawPile.ShufflePile();
    }

    /// <summary>
    /// Adds a card to the base attack deck and draw pile if not already present.
    /// </summary>
    public void AddToAttackDeck(PlayerAttackCardData card)
    {
        if (!attackDeck.Contains(card))
            attackDeck.Add(card);

        MoveCardToPile(card, attackDrawPile);
    }

    /// <summary>
    /// Moves a card between piles based on the specified move method.
    /// Routes to appropriate private helper method based on move method.
    /// </summary>
    public void MoveAttackCard(CardMoveMethod moveMethod, PlayerAttackCardData card)
    {
        switch (moveMethod)
        {
            case CardMoveMethod.FromDrawPileToDiscard:
            case CardMoveMethod.FromDrawPileToExhaust:
                MoveFromDrawPileToDiscardExhaust(moveMethod, card);
                break;
            case CardMoveMethod.FromDrawPileToHand:
                MoveFromDrawPileToHand(card);
                break;
            case CardMoveMethod.FromDiscardToDrawPile:
            case CardMoveMethod.FromDiscardToExhaust:
                MoveFromDiscardToDrawPileExhaust(moveMethod, card);
                break;
            case CardMoveMethod.FromDiscardToHand:
                MoveFromDiscardToHand(card);
                break;
            case CardMoveMethod.FromExhaustToDrawPile:
            case CardMoveMethod.FromExhaustToDiscard:
                MoveFromExhaustToDeckDiscard(moveMethod, card);
                break;
            case CardMoveMethod.FromExhaustToHand:
                MoveFromExhaustToHand(card);
                break;
            case CardMoveMethod.FromHandToDrawPile:
            case CardMoveMethod.FromHandToDiscard:
            case CardMoveMethod.FromHandToExhaust:
                MoveFromHand(moveMethod, card);
                break;
        }
    }

    public void MassMoveAttackCards(CardMoveMethod method, IReadOnlyList<PlayerAttackCardData> cards)
    {
        foreach (var card in cards)
        {
            MoveAttackCard(method, card);
        }
    }

    /// <summary>
    /// Returns all cards from discard and exhaust piles to the draw pile and shuffles.
    /// </summary>
    public void ReturnAllCardsToDrawPile()
    {
        List<PlayerAttackCardData> cardsToReturn = new(attackDiscardPile);
        cardsToReturn.AddRange(attackExhaustPile);

        foreach (PlayerAttackCardData card in cardsToReturn)
        {
            MoveCardToPile(card, attackDrawPile);
        }

        attackDrawPile.ShufflePile();

        OnReturnedAllToDeck?.Invoke();
    }

    /// <summary>
    /// Removes a card from the deck system.
    /// </summary>
    public void RemoveCard(PlayerAttackCardData data)
    {
        // TODO: <Priority = Medium> Implement removal for the player's equipment deck.
    }
    #endregion

    #region Private Methods
    void MoveFromDrawPileToDiscardExhaust(CardMoveMethod moveMethod, PlayerAttackCardData card)
    {
        if (attackDrawPile.Contains(card)) // Safety check if the card is in the draw pile
        {
            switch (moveMethod)
            {
                case CardMoveMethod.FromDrawPileToDiscard:
                    MoveCardToPile(card, attackDiscardPile);
                    OnAttackCardMoved?.Invoke(new(moveMethod, card));
                    break;
                case CardMoveMethod.FromDrawPileToExhaust:
                    MoveCardToPile(card, attackExhaustPile);
                    OnAttackCardMoved?.Invoke(new(moveMethod, card));
                    break;
            }
        }

    }

    void MoveFromDrawPileToHand(PlayerAttackCardData card)
    {
        if (attackDrawPile.Contains(card))
        {
            RemoveCardFromPiles(card);
            OnAttackCardMoved?.Invoke(new(CardMoveMethod.FromDrawPileToHand, card));
        }
    }

    void MoveFromDiscardToDrawPileExhaust(CardMoveMethod moveMethod, PlayerAttackCardData card)
    {
        if (attackDiscardPile.Contains(card)) // Safety check if the card is in the discard pile
        {
            switch (moveMethod)
            {
                case CardMoveMethod.FromDiscardToDrawPile:
                    MoveCardToPile(card, attackDrawPile);
                    OnAttackCardMoved?.Invoke(new(moveMethod, card));
                    break;
                case CardMoveMethod.FromDiscardToExhaust:
                    MoveCardToPile(card, attackExhaustPile);
                    OnAttackCardMoved?.Invoke(new(moveMethod, card));
                    break;
            }
        }

    }

    void MoveFromDiscardToHand(PlayerAttackCardData card)
    {
        if (attackDiscardPile.Contains(card)) // Safety check if the card is in the discard pile
        {
            RemoveCardFromPiles(card);
            OnAttackCardMoved?.Invoke(new(CardMoveMethod.FromDiscardToHand, card));
        }
    }

    void MoveFromExhaustToDeckDiscard(CardMoveMethod moveMethod, PlayerAttackCardData card)
    {
        if (attackExhaustPile.Contains(card)) // Safety check if the card is in the exhaust pile
        {
            switch (moveMethod)
            {
                case CardMoveMethod.FromExhaustToDrawPile:
                    MoveCardToPile(card, attackDrawPile);
                    OnAttackCardMoved?.Invoke(new(moveMethod, card));
                    break;
                case CardMoveMethod.FromExhaustToDiscard:
                    MoveCardToPile(card, attackDiscardPile);
                    OnAttackCardMoved?.Invoke(new(moveMethod, card));
                    break;
            }
        }

    }

    void MoveFromExhaustToHand(PlayerAttackCardData card)
    {
        if (attackExhaustPile.Contains(card)) // Safety check if the card is in the exhaust pile
        {
            RemoveCardFromPiles(card);

            OnAttackCardMoved?.Invoke(new(CardMoveMethod.FromExhaustToHand, card));
        }
    }

    void MoveFromHand(CardMoveMethod moveMethod, PlayerAttackCardData card)
    {
        switch (moveMethod)
        {
            case CardMoveMethod.FromHandToDrawPile:
                {
                    if (MoveCardToPile(card, attackDrawPile))
                    {
                        OnAttackCardMoved?.Invoke(new(moveMethod, card));
                    }
                    break;  
                }
            case CardMoveMethod.FromHandToDiscard:
                {
                    if (MoveCardToPile(card, attackDiscardPile))
                    {                        
                        OnAttackCardMoved?.Invoke(new(moveMethod, card));
                    }
                    break;
                }
            case CardMoveMethod.FromHandToExhaust:
                {
                    if (MoveCardToPile(card, attackExhaustPile))
                    {
                        OnAttackCardMoved?.Invoke(new(moveMethod, card));                        
                    }
                    break;
                }
        }
    }

    bool MoveCardToPile(PlayerAttackCardData card, List<PlayerAttackCardData> destinationPile)
    {
        if (IsCardOnlyInPile(card, destinationPile))
            return false;

        RemoveCardFromPiles(card);
        destinationPile.Add(card);
        return true;
    }

    bool IsCardOnlyInPile(PlayerAttackCardData card, List<PlayerAttackCardData> destinationPile)
    {
        if (CountCardOccurrences(destinationPile, card) != 1)
            return false;
        if (!ReferenceEquals(destinationPile, attackDrawPile) && attackDrawPile.Contains(card))
            return false;
        if (!ReferenceEquals(destinationPile, attackDiscardPile) && attackDiscardPile.Contains(card))
            return false;
        if (!ReferenceEquals(destinationPile, attackExhaustPile) && attackExhaustPile.Contains(card))
            return false;

        return true;
    }

    int CountCardOccurrences(List<PlayerAttackCardData> pile, PlayerAttackCardData card)
    {
        int count = 0;

        foreach (PlayerAttackCardData pileCard in pile)
        {
            if (pileCard == card)
                count++;
        }

        return count;
    }

    void RemoveCardFromPiles(PlayerAttackCardData card)
    {
        attackDrawPile.RemoveAll(pileCard => pileCard == card);
        attackDiscardPile.RemoveAll(pileCard => pileCard == card);
        attackExhaustPile.RemoveAll(pileCard => pileCard == card);
    }
    #endregion

#if UNITY_EDITOR
    #region Editor Only Methods
    public void E_MoveFromDiscardToHand()
    {
        if (!Application.isPlaying || attackDiscardPile.Count <= 0) return;

        PlayerAttackCardData topOfDiscardPile = attackDiscardPile[^1];
        MoveAttackCard(CardMoveMethod.FromDiscardToHand, topOfDiscardPile);
    }

    public void E_MoveFromExhaustToHand()
    {
        if (!Application.isPlaying || attackExhaustPile.Count <= 0) return;

        PlayerAttackCardData topOfExhaustPile = attackExhaustPile[^1];
        MoveAttackCard(CardMoveMethod.FromExhaustToHand, topOfExhaustPile);
    }
    #endregion
#endif
}
