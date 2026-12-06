using System;

public interface IProjectGameService : IGameService
{
    event Action<EnumCombatState> OnEnterCombatState;
    event Action<EnumCombatState> OnExitCombatState;
    event Action<GeoLoadState> OnEnterGeoLoadState;
    event Action<GeoLoadState> OnExitGeoLoadState;

    EnumCombatState CombatState { get; }
    GeoLoadState GeoLoadState { get; }
}

public interface IProjectGameServiceManageable : IGameServiceManageable, IProjectGameService
{
    void ChangeGeoLoadState(GeoLoadState state);
}

public interface IProjectGameServiceFiniteManageable : IGameServiceFiniteManageable, IProjectGameService
{
    void EnterCombatStateEnum(EnumCombatState state);
    void ExitCombatStateEnum();
}