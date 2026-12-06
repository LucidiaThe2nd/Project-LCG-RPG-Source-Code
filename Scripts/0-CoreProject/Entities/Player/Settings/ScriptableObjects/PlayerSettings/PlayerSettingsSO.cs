using UnityEngine;

// Class Name: Player Settings
// Description: Provides categorized settings for player stats, attacks, and card layouts.
// Responsibilities:
// - Stores the serializable settings groups used by player systems.
// - Exposes each settings group to its consumers.
// Interfaces: None

[CreateAssetMenu(fileName = "PlayerSettingsSO", menuName = "LCG-RPG/Player/Player Settings")]
public class PlayerSettingsSO : ScriptableObject
{
    [Header("Player Stats Settings")]
    [SerializeField] PlayerStatsSettings playerStats = new();

    [Header("Player Attack Handler Settings")]
    [SerializeField] PlayerAttackHandlerSettings playerAttackHandler = new();

    [Header("Cards Holder Settings: Cards in Hand")]
    [SerializeField] CardsInHandSettings cardsInHand = new();

    [Header("Cards Holder Settings: Cards to Play")]
    [SerializeField] CardsToPlaySettings cardsToPlay = new();

    [Header("Cards Holder Settings: Card Highlight")]
    [SerializeField] CardHighlightSettings cardHighlight = new();

    [Header("Movement Speed Settings")]
    [SerializeField] PlayerMovementSettings playerMovementSettings = new();

    [Header("Interact Settings")]
    [SerializeField] PlayerInteractSettings playerInteractSettings = new();

    #region Settings Properties
    public PlayerStatsSettings Stats => playerStats;
    public PlayerAttackHandlerSettings Attack => playerAttackHandler;
    public CardsInHandSettings CardsInHand => cardsInHand;
    public CardsToPlaySettings CardsToPlay => cardsToPlay;
    public CardHighlightSettings CardHighlight => cardHighlight;
    public PlayerMovementSettings Movement => playerMovementSettings;
    public PlayerInteractSettings Interact => playerInteractSettings;
    #endregion
}
