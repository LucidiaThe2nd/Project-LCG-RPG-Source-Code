using UnityEngine;

// Class Name: Enemy Mediator
// Description: Coordinates the enemy's stats, attacks, deck, cards, renderer, and damage
//              handling. It provides the main entry point for enemy combat functionality.
// Responsibilities:
// - Registers and unregisters the enemy with entity services.
// - Coordinates combat state changes and enemy card moves.
// - Delegates damage and healing to specialized enemy handlers.
// - Provides enemy setup data and pool-spawner integration.
// Interfaces: IEnemy (includes IEntity, IDamageable, IHealable)

public class EnemyMediator : MonoBehaviour, IEnemy
{
    private IEntityService iES;
    private IProjectGameService iGS;
    private ICombatServiceManageable iCSM;
    private EnemySpawner currentSpawner;

    [Header("Dependencies")]
    [SerializeField] BoxCollider boxCollider;

    [Header("Main Subcomponents")]
    [SerializeField] EnemyStats enemyStats;
    [SerializeField] EnemyAttackHandler enemyAttackHandler;
    [SerializeField] EnemyDeckHandler enemyDeckHandler;
    [SerializeField] EnemyRendererHandler enemyRendererHandler;
    [SerializeField] EnemyCardsHolder enemyCardsHolder;
    [SerializeField] DamageHandler damageHandler;

    [Header("Injected Dependencies")]
    [SerializeField] SubEnemyPool subEnemyPool;

    [Header("Components")]
    [SerializeField] Transform enemyLookAtTransform;

    [Header("Identifiers")]
    [SerializeField] int entityInstanceID;
    [SerializeField] string entityID;

    #region Interface Implementation Properties
    public Transform LookAtTransform => enemyLookAtTransform != null ? enemyLookAtTransform : transform;

    public IReadOnlyStats Stats => enemyStats;
    public int EntityInstanceID => entityInstanceID;
    public string EntityID => entityID;
    #endregion

    #region Unity Methods
    private void Awake()
    {
        iES = GameServices.Get<IEntityService>();
        iGS = GameServices.Get<IProjectGameService>();
        iCSM = GameServices.Get<ICombatServiceManageable>();

    }

    private void OnEnable()
    {
        iES.RegisterEnemy(this);
        SubEvents();
        SetupFunc();
    }

    private void OnDisable()
    {
        iES.UnregisterEnemy(this);
        UnsubEvents();
    }
    #endregion

    #region Event/Func Setup
    void SetupFunc()
    {
        damageHandler.GetAttackCard = GetAttackCard;
    }

    void SubEvents()
    {
        iGS.OnEnterCombatState += HandleCombatStateChange;
        iGS.OnExitCombatState += HandleExitCombatState;
        // iCSM.OnPrepareCombat += HandlePrepareCombat;

        // enemyStats.OnHealthChanged += HandleHealthChanged;
        enemyStats.OnEnemyDeath += HandleEnemyDeath;

        enemyAttackHandler.OnDoneCombat += HandleDoneCombat;

        enemyDeckHandler.OnPrepareCard += HandlePrepareCard;
        enemyDeckHandler.OnDiscardCard += HandleDiscardCard;

        damageHandler.OnSendDamage += HandleDamage;
    }

    void UnsubEvents()
    {
        iGS.OnEnterCombatState -= HandleCombatStateChange;
        iGS.OnExitCombatState -= HandleExitCombatState;
        // iCSM.OnPrepareCombat -= HandlePrepareCombat;
        
        // enemyStats.OnHealthChanged -= HandleHealthChanged;
        enemyStats.OnEnemyDeath -= HandleEnemyDeath;

        enemyAttackHandler.OnDoneCombat -= HandleDoneCombat;

        enemyDeckHandler.OnPrepareCard -= HandlePrepareCard;
        enemyDeckHandler.OnDiscardCard -= HandleDiscardCard;

        damageHandler.OnSendDamage -= HandleDamage;
    }
    #endregion

    #region Event Callbacks
    void HandleCombatStateChange(EnumCombatState state)
    {
        switch (state)
        {
            case EnumCombatState.Upkeep:
                {
                    CombatPhase combatPhase = (CombatPhase)iCSM.GetFiniteState(EnumCombatState.Combat);
                    combatPhase.OnStartAttack -= HandleStartAttack;
                    // iCSM.GetState<CombatPhase>().OnStartAttack -= HandleStartAttack;

                    enemyDeckHandler.MassMoveToDiscardPile(enemyAttackHandler.RemoveCardsUpkeep());
                    break;
                }
            case EnumCombatState.Action:
                {
                    enemyDeckHandler.PrepareCards();
                    enemyCardsHolder.FlipAttackCardsDown();
                    break;
                }
            case EnumCombatState.Combat:
                {
                    enemyCardsHolder.FlipAttackCardsUp();
                    break;
                }
            default:
                break;
        }
    }

    void HandleExitCombatState(EnumCombatState state)
    {
        switch (state)
        {
            case EnumCombatState.Action:
                {
                    CombatPhase combatPhase = (CombatPhase)iCSM.GetFiniteState(EnumCombatState.Combat);
                    combatPhase.OnStartAttack += HandleStartAttack;

                    iCSM.AddToAttackingEnemies(this);
                    enemyAttackHandler.PrepareCombat();
                    break;
                }
            default:
                break;
        }
    }

    void HandleEnemyDeath()
    {
        iCSM.RemoveEnemyInCombat(this);

        subEnemyPool.ReturnEnemy(this);
        currentSpawner.RemoveEnemy(this);
    }

    // void HandleHealthChanged(HealthChangeData data)
    // {
    //     // All necessary logics here
    // }
    
    void HandlePrepareCard(EnemyAttackCardData data, AttackCardSelectType type)
    {
        enemyAttackHandler.AddCardToPlay(data, type);
        enemyCardsHolder.AddCard(data, this);
    }

    void HandleDiscardCard(EnemyAttackCardData data)
    {
        enemyCardsHolder.RemoveCard(data);
        enemyAttackHandler.RemoveCard(data, iGS.CombatState);
    }

    void HandleDamage(AttackHitType type, int damage)
    {
        LogUtilities.Log($"Receive Hit Type: {type} with damage of {damage}", GetType().Name, gameObject);

        enemyStats.TakeDamage(damage);
    }

    void HandlePrepareCombat()
    {
        // iCSM.GetState<CombatPhase>().OnStartAttack += HandleStartAttack
    }

    void HandleStartAttack()
    {
        enemyCardsHolder.DistributeAttackCards(enemyAttackHandler.StartAttack());
    }

    void HandleDoneCombat()
    {
        iCSM.RemoveFromAttackingEnemies(this);
    }
    #endregion

    #region Interface Implementation Methods
    public void Initialize()
    {
        // Future Unity versions deprecated instance ID in favor of EntityId.
        // Consider migrating when Unity 6.4 or later support requires it.
        entityInstanceID = GetInstanceID();
        
        enemyCardsHolder.SetupCardsHolder(this);
    }

    public void SetupSpawner(EnemySpawner spawner) => currentSpawner = spawner;

    public void TakeDamage(IAttackCard attackCard, DamageData damageData) => damageHandler.HandleDamage(attackCard, damageData);
    public void Heal(float amount) => enemyStats.HealEnemy(amount);

    public void MoveCardToDiscardPile(EnemyAttackCardData data) => enemyDeckHandler.MoveToDiscardPile(data);

    public void SetupEnemy(EnemyData data, object pool)
    {
        entityID = data.EnemyID;
        subEnemyPool = (SubEnemyPool)pool;

        iCSM.AddEnemyInCombat(this);

        enemyCardsHolder.SetupCardsHolder(this);
        enemyStats.SetupEnemyStats(data);
        enemyAttackHandler.SetupAttackHandler(new(data.AttackA, data.AttackB, data.AttackS));
        enemyDeckHandler.Initialize(data);
        enemyRendererHandler.SetupTexture(data);
    }

    public EnemyAttackData FetchAttackDataFromHandler(EnemyAttackOptions option) => enemyAttackHandler.GetAttackData(option);

    public Vector3 GetColliderTopRightCorner(bool getLocal = false)
    {
        if (boxCollider == null) return getLocal ? Vector3.zero : transform.position;

        Vector3 center = boxCollider.center;
        Vector3 size = boxCollider.size;

        Vector3 localTopRight = center + new Vector3(size.x / 2, size.y / 2, 0);

        return getLocal ? localTopRight : transform.TransformPoint(localTopRight);
    }
    #endregion

    #region Func Methods
    IAttackCard GetAttackCard()
    {
        IAttackCard cardData = enemyAttackHandler.GetCardFromEvade();

        enemyDeckHandler.MoveToDiscardPile((EnemyAttackCardData)cardData);

        return cardData;
    }
    #endregion
}