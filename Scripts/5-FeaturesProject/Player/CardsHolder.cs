using System.Collections.Generic;
using UnityEngine;

// Class Name: Cards Holder
// Description: Displays and positions player cards in world space and keeps visual
//              state synchronized with the player's card state.
// Responsibilities:
// - Spawns and returns cards from the pool.
// - Positions cards in hand and play areas.
// - Handles hover highlighting and selection visuals.
// - Moves cards between hand and play visual states.
// - Injects the holder into player systems and distributes attack cards.

public class CardsHolder : MonoBehaviour
{
    private IEntityService iES;
    private IPoolService iPoS;
    private ICombatService iCS;
    private IProjectGameService iGS;

    [SerializeField] Transform playTransformPosition;

    // Player
    private IPlayer player;

    [Header("Settings")]
    [SerializeField] PlayerSettingsSO playerSettings;

    [Header("References")]
    [SerializeField] PlayerAttackCardPool playerAttackCardPool;
    public PlayerAttackCardPool PlayerAttackCardPool
    {
        get
        {
            if (playerAttackCardPool == null)
            {
                playerAttackCardPool = iPoS.GetPool<PlayerAttackCardPool>();
            }

            return playerAttackCardPool;
        }
    }

    [Header("Debug (Displayed Cards)")]
    [SerializeField] List<AttackCardHandler> displayedCards = new();
    [SerializeField] List<AttackCardHandler> displayedCardsToPlay = new();
    
    #region Unity Methods
    private void Awake()
    {
        iES = GameServices.Get<IEntityService>();
        iPoS = GameServices.Get<IPoolService>();
        iCS = GameServices.Get<ICombatService>();
        iGS = GameServices.Get<IProjectGameService>();

        SubEvents();
    }

    private void OnEnable()
    {
        HandlePlayerChanged(iES.IPlayer); // Ensure that the Card Holder References the player upon enabling
    }

    private void Start()
    {
        LogUtilities.Assert(player != null, "Player reference is Missing.", GetType().Name);

        if (player != null)
        {
            LogUtilities.Log("Player is present.", GetType().Name);
        }
    }

    private void OnDestroy()
    {
        UnsubEvents();
    }
    #endregion

    #region Event Subscriptions
    /// <summary>
    /// Subscribes to player change events.
    /// </summary>
    void SubEvents()
    {
        iES.OnPlayerChanged += HandlePlayerChanged;
    }

    /// <summary>
    /// Unsubscribes from player change events and clears CardsHolder reference.
    /// </summary>
    void UnsubEvents()
    {
        iES.OnPlayerChanged -= HandlePlayerChanged;

        player?.InjectCardsHolder(null);
    }
    #endregion

    #region Event Callbacks
    /// <summary>
    /// Handles player change events and injects this CardsHolder into the new player.
    /// </summary>
    void HandlePlayerChanged(IPlayer newPlayer)
    {
        player = newPlayer;

        player?.InjectCardsHolder(this);
    }
    #endregion

    #region Public Handler Methods
    /// <summary>
    /// Adds a card to the visual display by spawning it from the pool.
    /// Sets up the card's player reference, parent, and arranges positions.
    /// </summary>
    public void AddCard(PlayerAttackCardData data)
    {
        // Get card handler (Card object itself from the pool)
        AttackCardHandler cardHandler = PlayerAttackCardPool.GetCard(data);

        cardHandler.InjectPlayer(player);
        cardHandler.CurrentSelectType = AttackCardSelectType.OnHand;
        cardHandler.GetEnumCombatState = GetCombatState;
        cardHandler.ToggleCollider(false);

        cardHandler.transform.SetParent(transform, false);
        displayedCards.Add(cardHandler);
        cardHandler.transform.localScale = Vector3.zero;
        

        ArrangeCardPositions();
    }

    /// <summary>
    /// Removes a card from the visual display and returns it to the pool.
    /// </summary>
    public void RemoveCard(PlayerAttackCardData data)
    {
        AttackCardHandler cardHandler = null;

        foreach (AttackCardHandler handler in displayedCards)
        {
            if (handler.AttackCardData == data)
            {
                cardHandler = handler;
                displayedCards.Remove(cardHandler);
                break;
            }
        }

        foreach (AttackCardHandler handler in displayedCardsToPlay)
        {
            if (handler.AttackCardData == data)
            {
                cardHandler = handler;
                displayedCardsToPlay.Remove(cardHandler);
                break;
            }
        }

        if (cardHandler == null) return;
        
        cardHandler.GetEnumCombatState = null;
        cardHandler.ResetPlayer();
        cardHandler.ReturnCardToPool();

        ArrangeCardPositions();
    }

    public void DisableCardInteraction()
    {
        foreach (AttackCardHandler handler in displayedCards)
            handler.ToggleCollider(false);
        
        foreach (AttackCardHandler handler in displayedCardsToPlay)
            handler.ToggleCollider(false);
    }

    public void EnableCardInteraction()
    {
        foreach (AttackCardHandler handler in displayedCards)
            handler.ToggleCollider(true);
        
        foreach (AttackCardHandler handler in displayedCardsToPlay)
            handler.ToggleCollider(true);
    }

    public void DistributeAttackCards(IReadOnlyList<PlayerAttackCardData> attackCards)
    {
        foreach (var card in attackCards)
        {
            foreach (var handler in displayedCardsToPlay)
            {
                if (handler.AttackCardData == card)
                {
                    if (iCS.EnemiesInCombat.Count == 1)
                    {
                        handler.StartAttackEnemy(iCS.EnemiesInCombat[0]);
                    }
                }
            }
        } 
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Highlights the specified card by adjusting positions of surrounding cards.
    /// Cards to the left shift left, cards to the right shift right, highlighted card raises up.
    /// </summary>
    public void HighlightCard(AttackCardHandler cardHandler)
    {
        int handlerIndex = 0;

        for (int i = 0; i < displayedCards.Count; i++)
        {
            if (cardHandler == displayedCards[i])
            {
                break;
            }
            else
            {
                handlerIndex++;
            }
        }

        for (int i = 0; i < displayedCards.Count; i++)
        {
            if (i < handlerIndex)
            {
                displayedCards[i].SetHoverPosition(new Vector3(playerSettings.CardHighlight.LeftHoverOffset, 0, 0));
            }
            else if (i == handlerIndex)
            {
                displayedCards[i].SetHoverPosition(new Vector3(0, playerSettings.CardHighlight.SelectedYOffset, playerSettings.CardHighlight.SelectedZOffset));
            }
            else if (i > handlerIndex)
            {
                displayedCards[i].SetHoverPosition(new Vector3(playerSettings.CardHighlight.RightHoverOffset, 0, 0));
            }

            displayedCards[i].SetCardScale(playerSettings.CardsInHand.CardScaleOnHand, true);
            displayedCards[i].SetCardRotation(transform.rotation.eulerAngles, true);
        }

    }

    /// <summary>
    /// Moves a card from the hand display to the play area display.
    /// </summary>
    public void MoveCardSelected(AttackCardHandler cardHandler)
    {
        if (displayedCards.Contains(cardHandler))
        {
            displayedCards.Remove(cardHandler);
            displayedCardsToPlay.Add(cardHandler);
        }

        ArrangePlayedCardsPositions();
        ArrangeCardPositions();
    }

    /// <summary>
    /// Returns a card from the play area display back to the hand display.
    /// </summary>
    public void ReturnCardToHand(AttackCardHandler cardHandler)
    {
        if (displayedCardsToPlay.Contains(cardHandler))
        {
            displayedCardsToPlay.Remove(cardHandler);
            displayedCards.Add(cardHandler);
        }

        ArrangeCardPositions();
        ArrangePlayedCardsPositions();
    }

    /// <summary>
    /// Arranges cards in hand with centered layout.
    /// Applies squeeze logic when card count exceeds threshold to prevent overlap.
    /// </summary>
    public void ArrangeCardPositions()
    {
        float zPosOffset = -0.001f;
        int cardCount = displayedCards.Count;
        float currentSpacing = playerSettings.CardsInHand.SpaceBetweenCards;

        float currentZOffset = 0f;

        if (cardCount <= 0) return;

        if (cardCount > playerSettings.CardsInHand.MaxCardsBeforeSqueeze)
        {
            currentSpacing = Mathf.Max(
                playerSettings.CardsInHand.MinSpaceInSqueeze,
                playerSettings.CardsInHand.SpaceBetweenCards - cardCount * playerSettings.CardsInHand.SqueezeFactor);
        }

        for (int i = 0; i < cardCount; i++)
        {
            // TODO: <Priority = Low> Add tweened hand-card rearrangement animations.

            float x = (i - (cardCount - 1) * 0.5f) * currentSpacing;
            float y = 0;
            float z = 0 + currentZOffset;

            displayedCards[i].SetTargetLocalPosition(new(x, y, z));
            displayedCards[i].MoveToTargetLocalPosition();
            displayedCards[i].SetCardScale(playerSettings.CardsInHand.CardScaleOnHand);
            displayedCards[i].SetCardRotation(transform.rotation.eulerAngles);

            currentZOffset += zPosOffset;
        }
    }

    /// <summary>
    /// Arranges cards in the play area with horizontal spacing.
    /// Applies different rotations based on card selection type (Attack vs Evade).
    /// </summary>
    public void ArrangePlayedCardsPositions()
    {
        int cardCount = displayedCardsToPlay.Count;
        float currentSpacing = playerSettings.CardsToPlay.SpaceBetweenCardsPlay;
        
        float currentXPos = playerSettings.CardsToPlay.SelectedCardsStartPos.x;

        if (cardCount <= 0) return;

        for (int i = 0; i < cardCount; i++)
        {
            float x = currentXPos;
            float y = playerSettings.CardsToPlay.SelectedCardsStartPos.y;
            float z = playerSettings.CardsToPlay.SelectedCardsStartPos.z;

            displayedCardsToPlay[i].SetTargetLocalPosition(new(x, y, z));
            displayedCardsToPlay[i].MoveToTargetLocalPosition();
            displayedCardsToPlay[i].SetCardScale(playerSettings.CardsToPlay.SelectedCardsScale);

            switch (displayedCardsToPlay[i].CurrentSelectType)
            {
                case AttackCardSelectType.Attack:
                    displayedCardsToPlay[i].SetCardRotation(transform.rotation.eulerAngles);
                    break;
                case AttackCardSelectType.Evade:
                    {

                        float eveX = transform.rotation.eulerAngles.x;
                        float eveY = transform.rotation.eulerAngles.y;
                        float eveZ = -90;

                        displayedCardsToPlay[i].SetCardRotation(new(eveX, eveY, eveZ));
                        break;
                    }
            }

            currentXPos += currentSpacing;
        }
    }
    #endregion

    #region Func Methods
    EnumCombatState GetCombatState() => iGS.CombatState;
    #endregion
}
