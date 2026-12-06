using System;
using System.Collections.Generic;

public interface ICombatService : IBaseService
{
    CombatServiceSettingsSO CombatServiceSettingsSO { get; }

    /// <summary>
    /// The current combat state of the game.
    /// </summary>
    FiniteCombatState CurrentState { get; }
    IReadOnlyList<IPlayer> AttackingPlayers { get; }
    IReadOnlyList<IEnemy> AttackingEnemies { get; }

    IReadOnlyList<IPlayer> PlayersInCombat { get; }
    IReadOnlyList<IEnemy> EnemiesInCombat { get; }

    FiniteCombatState GetFiniteState(EnumCombatState state);
}

public interface ICombatServiceManageable : ICombatService
{
    void ChangeCombatState(EnumCombatState state);
    void AddToAttackingPlayers(IPlayer player);
    void AddToAttackingEnemies(IEnemy enemy);
    void RemoveFromAttackingPlayers(IPlayer player);
    void RemoveFromAttackingEnemies(IEnemy enemy);

    void AddPlayerInCombat(IPlayer player);
    void RemovePlayerInCombat(IPlayer player);
    void AddEnemyInCombat(IEnemy enemy);
    void RemoveEnemyInCombat(IEnemy enemy);

    void EndActionState();
}