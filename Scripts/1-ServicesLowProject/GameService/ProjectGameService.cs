using System;
using UnityEngine;

public class ProjectGameService : GameService, IProjectGameServiceFiniteManageable, IProjectGameServiceManageable
{
    [SerializeField] EnumCombatState combatState;
    [SerializeField] GeoLoadState geoLoadState;

    public event Action<EnumCombatState> OnEnterCombatState;
    public event Action<EnumCombatState> OnExitCombatState;
    public event Action<GeoLoadState> OnEnterGeoLoadState;
    public event Action<GeoLoadState> OnExitGeoLoadState;

    public EnumCombatState CombatState => combatState;

    public GeoLoadState GeoLoadState => geoLoadState;

    protected override void RegisterAdditionalServiceInterfaces()
    {
        GameServices.Register<IProjectGameService>(this);
        GameServices.Register<IProjectGameServiceFiniteManageable>(this);
        GameServices.Register<IProjectGameServiceManageable>(this);
    }

    protected override void UnregisterAdditionalServiceInterfaces()
    {
        GameServices.Unregister<IProjectGameService>();
        GameServices.Unregister<IProjectGameServiceFiniteManageable>();
        GameServices.Unregister<IProjectGameServiceManageable>();
    }

    public void EnterCombatStateEnum(EnumCombatState state)
    {
        if (state == combatState) return;

        combatState = state;
        OnEnterCombatState?.Invoke(combatState);
    }

    public void ExitCombatStateEnum() => OnExitCombatState?.Invoke(combatState);

    public void ChangeGeoLoadState(GeoLoadState state)
    {
        if (state == geoLoadState) return;

        OnExitGeoLoadState?.Invoke(geoLoadState);
        geoLoadState = state;
        OnEnterGeoLoadState?.Invoke(geoLoadState);
    }
}