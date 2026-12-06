using System.Collections;
using System.Collections.Generic;
using LCGRPG;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CombatService : MonoService, ICombatServiceManageable, ICoroutineRunner
{
    private IProjectGameServiceFiniteManageable iGSFM;
    private ISceneServiceManageable iSSM;
    private IUIServiceManageable iUISM;

    private readonly Dictionary<EnumCombatState, FiniteCombatState> combatStates = new();
    private readonly List<IPlayer> attackingPlayers = new();
    private readonly List<IEnemy> attackingEnemies = new();

    private readonly List<IPlayer> playersInCombat = new();
    private readonly List<IEnemy> enemiesInCombat = new();

    private FiniteCombatState currentState;

    [SerializeField] CombatServiceSettingsSO combatServiceSettingsSO;

    #region Interface Implementation Properties
    public CombatServiceSettingsSO CombatServiceSettingsSO => combatServiceSettingsSO;

    public FiniteCombatState CurrentState => currentState;

    public IReadOnlyList<IPlayer> AttackingPlayers => attackingPlayers;
    public IReadOnlyList<IEnemy> AttackingEnemies => attackingEnemies;

    public IReadOnlyList<IPlayer> PlayersInCombat => playersInCombat;
    public IReadOnlyList<IEnemy> EnemiesInCombat => enemiesInCombat;
    #endregion

    #region Class Only Properties
    public IReadOnlyDictionary<EnumCombatState, FiniteCombatState> CombatStates => combatStates;
    #endregion

    #region Unity Lifecycle Methods
    private void Awake()
    {
        if (!GameServices.IsServiceRegistered<ICombatService>())
        {
            GameServices.Register<ICombatService>(this);
            GameServices.Register<ICombatServiceManageable>(this);
            serviceRegistered = true;
        }
        else
        {
            Destroy(this);
            return;
        }

        iGSFM = GameServices.Get<IProjectGameServiceFiniteManageable>();
        iSSM = GameServices.Get<ISceneServiceManageable>();
        iUISM = GameServices.Get<IUIServiceManageable>();
        
        // Cache all Combat phases
        RegisterState(EnumCombatState.PreStart, new PreStartPhase(iGSFM, this, iSSM, 1f));
        RegisterState(EnumCombatState.Upkeep, new UpkeepPhase(iGSFM, this, 1.7f));
        RegisterState(EnumCombatState.Start, new StartPhase(iGSFM, this, 1f));
        RegisterState(EnumCombatState.Action, new ActionPhase(iGSFM, this));
        RegisterState(EnumCombatState.Combat, new CombatPhase(iGSFM, this, this, 1f));
        RegisterState(EnumCombatState.CombatEnd, new CombatEndPhase(iGSFM, this, iSSM, iUISM, 2f));
    }

    private void Start()
    {

    }

    private void Update()
    {
        currentState?.Update();
    }

    private void OnDestroy()
    {
        if (serviceRegistered)
        {
            GameServices.Unregister<ICombatService>();
            GameServices.Unregister<ICombatServiceManageable>();
            serviceRegistered = false;

            ClearStates();
        }
    }
    #endregion

    #region Interface Implemention Methods
    public void StartCombat()
    {
        ChangeCombatState(EnumCombatState.PreStart);
    }

    public void ChangeCombatState(EnumCombatState enumState)
    {
        if (combatStates.TryGetValue(enumState, out var state))
        {            
            currentState?.Exit();
            currentState = state;
            currentState.Enter();
        }
        else if (enumState == EnumCombatState.None)
        {
            currentState?.Exit();
            currentState = null;
            iGSFM.EnterCombatStateEnum(EnumCombatState.None);

            // new SceneSetupBuilder()
            //     .SetLoadSceneMode(LoadSceneMode.Single)
            //     .SetSceneData(combatServiceSettingsSO.)
            //     .InitiateSceneSetup();
            
        }
    }

    public FiniteCombatState GetFiniteState(EnumCombatState state)
    {
        if (combatStates.TryGetValue(state, out FiniteCombatState value))
        {
            return value;
        }

        throw new MissingCombatStateException(state, combatStates);
    }

    public void AddToAttackingPlayers(IPlayer player)
    {
        if (!attackingPlayers.Contains(player))
            attackingPlayers.Add(player);
    }

    public void AddToAttackingEnemies(IEnemy enemy)
    {
        if (!attackingEnemies.Contains(enemy))
            attackingEnemies.Add(enemy);
    }

    public void RemoveFromAttackingPlayers(IPlayer player)
    {
        if (attackingPlayers.Contains(player))
            attackingPlayers.Remove(player);
    }

    public void RemoveFromAttackingEnemies(IEnemy enemy)
    {
        if (attackingEnemies.Contains(enemy))
            attackingEnemies.Remove(enemy);
    }

    public void AddPlayerInCombat(IPlayer player)
    {
        if (!playersInCombat.Contains(player))
            playersInCombat.Add(player);
    }

    public void RemovePlayerInCombat(IPlayer player)
    {
        if (playersInCombat.Contains(player))
            playersInCombat.Remove(player);
    }

    public void AddEnemyInCombat(IEnemy enemy)
    {
        if (!enemiesInCombat.Contains(enemy))
            enemiesInCombat.Add(enemy);
    }

    public void RemoveEnemyInCombat(IEnemy enemy)
    {
        if (enemiesInCombat.Contains(enemy))
            enemiesInCombat.Remove(enemy);
    }

    public void EndActionState() => ChangeCombatState(EnumCombatState.Combat);
    #endregion

    #region Private Methods
    void RegisterState(EnumCombatState state, FiniteCombatState finiteState) // Registration is managed by this service itself
    {
        if (!combatStates.ContainsKey(state))
        {
            combatStates.Add(state, finiteState);
        }
    }

    void ClearStates() => combatStates.Clear();
    #endregion
}