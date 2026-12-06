using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Class Name: Player Mediator
// Description: Coordinates the player's stats, attacks, equipment, cards, and visual
//              display. It provides the main entry point for player functionality.
// Responsibilities:
// - Registers and unregisters the player with entity services.
// - Coordinates card moves between logical and visual state.
// - Handles combat state changes and combat flow.
// - Delegates damage and healing to PlayerStats.
// - Configures the player's handlers and injects their dependencies.
// Interfaces: IPlayer (includes IDamageable, IHealable)

public class PlayerMediator : MonoBehaviour, IPlayer
{
    private IInputService iIS;
    private IEntityService iES;
    private IProjectGameService iGS;
    private ICombatServiceManageable iCSM;

    [Header("Main Subcomponents")]
    [SerializeField] PlayerStats playerStats;
    [SerializeField] PlayerMovementHandler playerMovementHandler;
    [SerializeField] PlayerInteractHandler playerInteractHandler;
    [SerializeField] PlayerAttackHandler playerAttackHandler;
    [SerializeField] PlayerEquipmentHandler playerEquipmentHandler;
    [SerializeField] DamageHandler damageHandler;

    [Header("Injected Dependencies")]
    [SerializeField] CardsHolder cardsHolder;

    [Header("Components")]
    [SerializeField] Transform playerModelTransform;
    [SerializeField] Transform playerGroundTransform;
    [SerializeField] Transform playerLookAtTransform;
    [SerializeField] Rigidbody rB;

    #region Interface Implementation Events
    public event Action<AttackCardMoveType> OnAttackCardMoved;
    #endregion

    #region Interface Implementation Properties
    public Transform HolderTransform => cardsHolder.transform;
    public Transform LookAtTransform => playerLookAtTransform != null ? playerLookAtTransform : transform;
    public IReadOnlyStats Stats => playerStats;
    public IReadOnlyList<PlayerAttackCardData> CurrentDeck => playerEquipmentHandler.AttackDeck;
    public IInteractable CurrentInteractable => playerInteractHandler.CurrentInteractable;
    public CardsHolder CardsHolder => cardsHolder;
    #endregion

    #region Unity Lifecycle Methods
    private void Awake()
    {
        iIS = GameServices.Get<IInputService>();
        iES = GameServices.Get<IEntityService>();
        iGS = GameServices.Get<IProjectGameService>();
        iCSM = GameServices.Get<ICombatServiceManageable>();

        LogUtilities.Assert(Stats != null, $"IReadOnlyStats is null.", GetType().Name, gameObject);

        SetupFunc();
    }

    private void OnEnable()
    {
        iES.RegisterPlayer(this);
        SubEvents();
    }

    private void OnDisable()
    {
        iES.UnregisterPlayer(this);
        UnsubEvents();
    }
    #endregion

    #region Event/Func Setup
    /// <summary>
    /// Sets up function delegates for subcomponents.
    /// </summary>
    void SetupFunc()
    {
        playerEquipmentHandler.HasEnoughHealth = QueryEnoughHealth;
        damageHandler.GetAttackCard = GetAttackCardFromEvade;
        playerInteractHandler.GetPlayerTransform = PlayerTransform;
        playerInteractHandler.GetPlayerContext = Player;
        playerMovementHandler.GetPlayerModelTransform = PlayerModelTransform;
    }

    /// <summary>
    /// Subscribes to combat state changes and card movement events.
    /// </summary>
    void SubEvents()
    {
        iIS.MainGameInput.InGame.Move.started += InputInGameMove;
        iIS.MainGameInput.InGame.Move.performed += InputInGameMove;
        iIS.MainGameInput.InGame.Move.canceled += InputInGameMove;
        iIS.MainGameInput.InGame.Interact.performed += InputInteract;

        iGS.OnEnterCombatState += HandleCombatStateChange;
        iGS.OnExitCombatState += HandleCombatStateExit;

        playerEquipmentHandler.OnAttackCardMoved += HandleAttackCardMoved;
        playerMovementHandler.OnSendMovement += HandleMovement;
        playerMovementHandler.OnSendRotate += HandleRotate;
        playerMovementHandler.OnSendRotateSmooth += HandleRotateSmooth;
        playerAttackHandler.OnDoneCombat += HandleDoneCombat;
        damageHandler.OnSendDamage += HandleDamage;
    }


    /// <summary>
    /// Unsubscribes from combat state changes and card movement events.
    /// </summary>
    void UnsubEvents()
    {
        if (iIS.MainGameInput != null)
        {
            iIS.MainGameInput.InGame.Move.started -= InputInGameMove;
            iIS.MainGameInput.InGame.Move.performed -= InputInGameMove;
            iIS.MainGameInput.InGame.Move.canceled -= InputInGameMove;
            iIS.MainGameInput.InGame.Interact.performed -= InputInteract;
        }

        iGS.OnEnterCombatState -= HandleCombatStateChange;
        iGS.OnExitCombatState -= HandleCombatStateExit;

        playerEquipmentHandler.OnAttackCardMoved -= HandleAttackCardMoved;
        playerMovementHandler.OnSendMovement -= HandleMovement;
        playerMovementHandler.OnSendRotate -= HandleRotate;
        playerMovementHandler.OnSendRotateSmooth -= HandleRotateSmooth;
        playerAttackHandler.OnDoneCombat -= HandleDoneCombat;
        damageHandler.OnSendDamage -= HandleDamage;
    }
    #endregion

    #region Func Methods
    /// <summary>
    /// Queries whether the player has enough health to consume a specified amount.
    /// Used by PlayerEquipmentHandler for health-based card effects.
    /// </summary>
    bool QueryEnoughHealth(int healthToConsume) => playerStats.CurrentHealth >= healthToConsume;

    IAttackCard GetAttackCardFromEvade()
    {
        IAttackCard cardData = playerAttackHandler.GetCardFromEvade();

        playerEquipmentHandler.MoveAttackCard(CardMoveMethod.FromHandToDiscard, (PlayerAttackCardData)cardData);

        return cardData;
    }

    Transform PlayerModelTransform() => playerModelTransform;
    Transform PlayerTransform() => LookAtTransform;
    IPlayer Player() => this;
    #endregion

    #region Event Callbacks
    // GAME INPUTS
    void InputInGameMove(InputAction.CallbackContext context)
    {
        playerMovementHandler.ReceiveMoveInput(context);
    }

    void InputInteract(InputAction.CallbackContext context)
    {
        playerInteractHandler.Interact();
    }

    // COMBAT EVENTS
    void HandleDamage(AttackHitType type, int damage)
    {
        playerStats.TakeDamage(damage);
    }

    /// <summary>
    /// Handles card movement events from PlayerEquipmentHandler.
    /// Coordinates between logical card state (PlayerAttackHandler) and visual display (CardsHolder).
    /// </summary>
    void HandleAttackCardMoved(AttackCardMoveType data)
    {
        PlayerAttackCardData card = data.Card;

        switch (data.MoveMethod)
        {
            case CardMoveMethod.FromDrawPileToHand:
            case CardMoveMethod.FromDiscardToHand:
            case CardMoveMethod.FromExhaustToHand:
                {
                    playerAttackHandler.AddCardToHand(card);
                    cardsHolder.AddCard(card);
                    break;
                }
            case CardMoveMethod.FromHandToDiscard:
            case CardMoveMethod.FromHandToExhaust:
                {
                    playerAttackHandler.RemoveCard(card, iGS.CombatState);
                    cardsHolder.RemoveCard(card);
                    break;
                }
        }

        OnAttackCardMoved?.Invoke(data);
    }

    /// <summary>
    /// Handles combat state changes from the combat service.
    /// Coordinates combat flow: initial card draw at combat start, and cleanup at combat end.
    /// </summary>
    void HandleCombatStateChange(EnumCombatState state)
    {
        switch (state)
        {
            case EnumCombatState.PreStart:
                {
                    iCSM.AddPlayerInCombat(this);
                    cardsHolder.DisableCardInteraction();
                    break;
                }
            case EnumCombatState.Start:
                {
                    playerEquipmentHandler.HandleCombatStart(playerAttackHandler.MaxHandSize);
                    cardsHolder.DisableCardInteraction();
                    break;
                }
            case EnumCombatState.Upkeep:
                {
                    CombatPhase combatPhase = iCSM.GetFiniteState(EnumCombatState.Combat) as CombatPhase;
                    combatPhase.OnStartAttack -= HandleStartAttack;
                    
                    playerEquipmentHandler.MassMoveAttackCards(CardMoveMethod.FromHandToDiscard, playerAttackHandler.RemoveCardsUpkeep());
                    playerEquipmentHandler.DrawFromDrawPile();
                    break;
                }
            case EnumCombatState.Action:
                {
                    cardsHolder.EnableCardInteraction();
                    break;
                }
            case EnumCombatState.Combat:
                {
                    cardsHolder.DisableCardInteraction();
                    cardsHolder.ArrangeCardPositions();
                    break;
                }
            case EnumCombatState.CombatEnd:
                {
                    iCSM.RemovePlayerInCombat(this);
                    playerEquipmentHandler.HandleCombatEnd(playerAttackHandler.EmptyCardsOnHand());
                    break;
                }
            default: break;
        }
    }

    void HandleCombatStateExit(EnumCombatState state)
    {
        switch (state)
        {
            case EnumCombatState.Action:
                {
                    CombatPhase combatPhase = iCSM.GetFiniteState(EnumCombatState.Combat) as CombatPhase;
                    combatPhase.OnStartAttack += HandleStartAttack;

                    iCSM.AddToAttackingPlayers(this);
                    playerAttackHandler.PrepareCombat();

                    break;
                }
            default: break;
        }
    }

    void HandleStartAttack()
    {
        cardsHolder.DistributeAttackCards(playerAttackHandler.StartAttack());
    }

    void HandleDoneCombat()
    {
        iCSM.RemoveFromAttackingPlayers(this);
    }

    // MOVEMENT EVENTS
    void HandleMovement(Vector3 vector)
    {
        rB.linearVelocity = vector;
        // TODO: <Priority = Low> Add collision-aware player movement handling.
    }

    void HandleRotateSmooth(Quaternion quaternion)
    {
        playerModelTransform.rotation = quaternion;
    }

    void HandleRotate(Quaternion quaternion)
    {
        // Programmer/Team: Omitted TODO as there are currently no intended use for raw Rotations.
    }
    #endregion

    #region Interface Implementation Methods
    /// <summary>
    /// Sends a card from hand to the play area.
    /// Updates the card's selection type, disables its collider, transfers it logically,
    /// and moves it visually to the play area.
    /// </summary>
    public void SendCardToPlay(AttackCardHandler handler, AttackCardSelectType selectType)
    {
        handler.CurrentSelectType = selectType;
        handler.ToggleCollider(false);
        playerAttackHandler.TransferCardToPlay(handler.AttackCardData, selectType);
        cardsHolder.MoveCardSelected(handler);
    }

    /// <summary>
    /// Overload that allows additional actions to be executed after sending card to play.
    /// </summary>
    public void SendCardToPlay(AttackCardHandler handler, AttackCardSelectType selectType, Action otherActions)
    {
        SendCardToPlay(handler, selectType);
        otherActions?.Invoke();
    }

    /// <summary>
    /// Returns a played card from the play area back to hand.
    /// Resets the card's selection type, disables its collider, transfers it logically,
    /// and moves it visually back to hand.
    /// </summary>
    public void SendPlayedCardToHand(AttackCardHandler handler)
    {
        handler.CurrentSelectType = AttackCardSelectType.OnHand;
        handler.ToggleCollider(false);
        playerAttackHandler.TransferCardToHand(handler.AttackCardData);
        cardsHolder.ReturnCardToHand(handler);
    }

    /// <summary>
    /// Overload that allows additional actions to be executed after returning card to hand.
    /// </summary>
    public void SendPlayedCardToHand(AttackCardHandler handler, Action otherActions)
    {
        SendPlayedCardToHand(handler);
        otherActions?.Invoke();
    }

    /// <summary>
    /// Moves a card between piles (draw, discard, exhaust, hand) via the equipment handler.
    /// </summary>
    public void MoveCard(PlayerAttackCardData data, CardMoveMethod cardMoveMethod)
        => playerEquipmentHandler.MoveAttackCard(cardMoveMethod, data);

    /// <summary>
    /// Removes a card from both logical hand state and visual display.
    /// </summary>
    public void RemoveCard(PlayerAttackCardData data)
    {
        playerAttackHandler.RemoveCard(data, iGS.CombatState);
        cardsHolder.RemoveCard(data);
    }

    /// <summary>
    /// Dependency injection for CardsHolder reference.
    /// </summary>
    public void InjectCardsHolder(CardsHolder holder) => cardsHolder = holder;

    /// <summary>
    /// Delegates damage handling to PlayerStats.
    /// </summary>
    public void TakeDamage(IAttackCard card, DamageData damageData) => damageHandler.HandleDamage(card, damageData);

    /// <summary>
    /// Delegates healing handling to PlayerStats.
    /// </summary>
    public void Heal(float amount) => playerStats.HealPlayer(amount);

    /// <summary>
    /// Reserved for future initialization logic.
    /// </summary>
    public void Initialize()
    {
        // For future crucial initialization logic
    }
    #endregion
}
