using System;
using UnityEngine;

public class EnemyStats : MonoBehaviour, IReadOnlyStats
{
    public event Action<HealthChangeData> OnHealthChanged;
    public event Action OnEnemyDeath;

    [SerializeField] int currentHealth = 10;
    [SerializeField] int maxHealth = 10;

    #region Interface Implementations (Properties)
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    #endregion

    #region Unity Lifecycle Methods
    private void Awake()
    {
        currentHealth = maxHealth;
    }
    #endregion

    #region Public Handler Methods
    public void SetupEnemyStats(EnemyData data)
    {
        currentHealth = data.StartingHealth;
        maxHealth = currentHealth;
    }

    public void TakeDamage(float amount)
    {
        int damageInt = Mathf.RoundToInt(amount);
        currentHealth = Mathf.Max(0, currentHealth - damageInt);

        if (!CheckForDeath())
        {
            OnHealthChanged?.Invoke(new(currentHealth, HealthChangeType.Damage));
        }
    }

    public void HealEnemy(float amount)
    {
        int healInt = Mathf.RoundToInt(amount);
        currentHealth = Mathf.Min(currentHealth + healInt, maxHealth);

        OnHealthChanged?.Invoke(new(currentHealth, HealthChangeType.Heal));
    }
    #endregion

    #region Private Methods
    bool CheckForDeath()
    {
        if (currentHealth <= 0)
        {
            OnEnemyDeath?.Invoke();
            return true;
        }

        return false;
    }
    #endregion
}