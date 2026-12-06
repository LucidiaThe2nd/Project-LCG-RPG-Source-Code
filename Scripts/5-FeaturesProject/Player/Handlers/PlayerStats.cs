using System;
using UnityEngine;

// Class Name: Player Stats
// Description: Manages health and vital statistics, including damage, healing, death,
//              and health-change events.
// Responsibilities:
// - Initializes health values from PlayerSettingsSO.
// - Processes damage and clamps health at zero.
// - Processes healing and clamps health at its maximum.
// - Detects death and broadcasts health-change events.
// Interfaces: IReadOnlyStats

public class PlayerStats : PlayerHandlerBase, IReadOnlyStats
{
    public event Action<HealthChangeData> OnHealthChanged;
    public event Action OnPlayerDeath;

    [SerializeField] int currentHealth = 10;
    [SerializeField] int maxHealth = 10;

    #region Interface Implementations (Properties)
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    #endregion

    #region Unity Methods
    private void Awake()
    {
        maxHealth = playerSettings.Stats.StartingHealth;
        currentHealth = maxHealth;
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Applies damage to the player, clamping health to zero minimum.
    /// Triggers death event if health reaches zero, otherwise broadcasts health change.
    /// </summary>
    public void TakeDamage(float amount)
    {
        int damageInt = Mathf.RoundToInt(amount);
        currentHealth = Mathf.Max(0, currentHealth - damageInt);

        if (!CheckForDeath())
        {
            OnHealthChanged?.Invoke(new(currentHealth, HealthChangeType.Damage));
        }
    }

    /// <summary>
    /// Heals the player, clamping health to max health.
    /// Broadcasts health change event after healing is applied.
    /// </summary>
    public void HealPlayer(float amount)
    {
        int healInt = Mathf.RoundToInt(amount);
        currentHealth = Mathf.Min(currentHealth + healInt, maxHealth);

        OnHealthChanged?.Invoke(new(currentHealth, HealthChangeType.Heal));
    }
    #endregion

    #region Private Methods
    /// <summary>
    /// Checks if the player has died (health <= 0).
    /// Triggers death event if true.
    /// </summary>
    bool CheckForDeath()
    {
        if (currentHealth <= 0)
        {
            OnPlayerDeath?.Invoke();
            return true;
        }

        return false;
    }
    #endregion
}