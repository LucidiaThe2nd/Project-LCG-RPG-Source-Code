using System;
using System.Collections.Generic;

public interface IEntityService : IBaseService
{
    // Events
    event Action<IPlayer> OnPlayerChanged;

    // Methods and Properties

    /// <summary>
    /// Get the currently registered player.
    /// </summary>
    IPlayer IPlayer { get; }
    IReadOnlyDictionary<int, IEnemy> ActiveEnemies { get; }

    /// <summary>
    /// Register the player to the Entity service. 
    /// </summary>
    /// <param name="handler">
    /// The player handler to register to the service.
    /// </param>
    void RegisterPlayer(IPlayer handler);
    /// <summary>
    /// Unregister the player in the Entity service by making
    /// the reference null.
    /// </summary>
    /// <param name="handler">
    /// The player handler to Unregister.
    /// </param>
    void UnregisterPlayer(IPlayer handler);

    void RegisterEnemy(IEnemy enemy);
    void UnregisterEnemy(IEnemy enemy);
    IEnemy GetEnemyByID(int id);
    bool IsEnemyValid(int id);
}
