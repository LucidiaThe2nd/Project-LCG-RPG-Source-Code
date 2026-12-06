using System;
using System.Collections.Generic;
using UnityEngine;

// Class Name: Game Service
// Description: Tracks the game's main, pause, and combat states and exposes them
//              to other systems through service interfaces.
// Responsibilities:
// - Stores and updates finite game states.
// - Publishes game-state changes to registered systems.
// - Provides access to state-specific services.
// Interfaces: IGameServiceManageable, IGameServiceFiniteManageable

public class GameService : 
    MonoService, 
    IGameServiceManageable, 
    IGameServiceFiniteManageable
{
    private readonly Dictionary<EnumMainGameState, FiniteMainGameState> mainGameStates = new();
    private FiniteMainGameState currentMainGameState;

    [SerializeField] EnumMainGameState mainGameState;
    [SerializeField] LoadState loadState;

    [SerializeField] GamePerformanceTracker performanceTracker;
    [SerializeField] int targetFrameRate = 60;

    #region Interface Implementation Events
    public event Action<EnumMainGameState> OnEnterMainGameState;
    public event Action<EnumMainGameState> OnExitMainGameState;
    public event Action<LoadState> OnEnterLoadState;
    public event Action<LoadState> OnExitLoadState;
    #endregion

    #region Interface Implementation Properties
    public EnumMainGameState MainGameState => mainGameState;
    public LoadState LoadState => loadState;

    public FiniteMainGameState CurrentFiniteMainGameState => currentMainGameState;

    public GamePerformanceTracker PerformanceTracker => performanceTracker;
    #endregion

    #region Unity Lifecycle Methods
    protected virtual void Awake()
    {
        if (!GameServices.IsServiceRegistered<IGameService>())
        {
            GameServices.Register<IGameService>(this);
            GameServices.Register<IGameServiceManageable>(this);
            GameServices.Register<IGameServiceFiniteManageable>(this);
            RegisterAdditionalServiceInterfaces();
            serviceRegistered = true;
        }
        else
        {
            Destroy(this);
            return;
        }

        performanceTracker = new(this);

        RegisterState(EnumMainGameState.Bootstrap, new BootstrapMainGameState(this));
        RegisterState(EnumMainGameState.Intro, new IntroMainGameState(this));
        RegisterState(EnumMainGameState.Title, new TitleMainGameState(this));
        RegisterState(EnumMainGameState.MainMenu, new MainMenuMainGameState(this));
        RegisterState(EnumMainGameState.InGame, new InGameMainGameState(this));
    }

    private void Update()
    {
        performanceTracker?.Update(Time.unscaledDeltaTime);
        currentMainGameState?.Update();
    }

    protected virtual void OnDestroy()
    {
        if (serviceRegistered)
        {
            UnregisterAdditionalServiceInterfaces();
            GameServices.Unregister<IGameService>();
            GameServices.Unregister<IGameServiceManageable>();
            GameServices.Unregister<IGameServiceFiniteManageable>();
            serviceRegistered = false;

            ClearStates();
        }
    }
    #endregion

    #region Interface Implementation Methods
    public void ChangeMainGameState(EnumMainGameState enumState)
    {
        if (mainGameStates.TryGetValue(enumState, out var state))
        {            
            currentMainGameState?.Exit();
            currentMainGameState = state;
            currentMainGameState.Enter();
        }
    }
    
    public void EnterMainGameStateEnum(EnumMainGameState state)
    {
        if (state == mainGameState) return;

        mainGameState = state;
        OnEnterMainGameState?.Invoke(mainGameState);
    }

    public void ExitMainGameStateEnum() => OnExitMainGameState?.Invoke(mainGameState);

    public void ChangeLoadState(LoadState state)
    {
        if (state == loadState) return;

        OnExitLoadState?.Invoke(loadState);
        loadState = state;
        OnEnterLoadState?.Invoke(loadState);
    }
    #endregion

    #region Protected Methods
    protected virtual void RegisterAdditionalServiceInterfaces() { }

    protected virtual void UnregisterAdditionalServiceInterfaces() { }

    protected void RegisterState(EnumMainGameState state, FiniteMainGameState finiteState)
    {
        if (!mainGameStates.ContainsKey(state))
        {
            mainGameStates.Add(state, finiteState);
        }
    }
    #endregion 

    #region Private Methods
    void ClearStates() => mainGameStates.Clear();
    #endregion

#if UNITY_EDITOR
    public void SetTargetFrameRate()
    {
        Application.targetFrameRate = targetFrameRate;
    }
#endif
}