using System;
using System.Collections.Generic;
using UnityEngine;

// Class Name: Entities Service
// Description: Tracks active player and enemy entities through registration and
//              provides centralized access without scene-wide tag queries.
// Responsibilities:
// - Registers and unregisters active entities.
// - Exposes the active player and enemies.
// - Notifies listeners when the active player changes.
// Interfaces: IEntityService

public class EntitiesService : MonoService, IEntityService
{
    #region Interface Implementations (Events)
    public event Action<IPlayer> OnPlayerChanged;
    #endregion

    private IPlayer iPlayer;

    private readonly Dictionary<int, IEnemy> activeEnemies = new();

    #region Interface Implementations (Properties)
    public IPlayer IPlayer => iPlayer;
    public IReadOnlyDictionary<int, IEnemy> ActiveEnemies => activeEnemies;
    #endregion

    #region Unity Lifecycle Methods
    private void Awake()
    {
        if (!GameServices.IsServiceRegistered<IEntityService>())
        {
            GameServices.Register<IEntityService>(this);
            serviceRegistered = true;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnDestroy()
    {
        if (serviceRegistered)
        {
            GameServices.Unregister<IEntityService>();
            serviceRegistered = false;
        }
    }
    #endregion

    #region Interface Implementations (Methods)
    public void RegisterPlayer(IPlayer handler)
    {
        if (iPlayer == null)
        {
            iPlayer = handler;
            OnPlayerChanged?.Invoke(handler);    
        }
    }

    public void UnregisterPlayer(IPlayer handler)
    {
        if (iPlayer == handler)
        {
            iPlayer = null;
            OnPlayerChanged?.Invoke(null);
        }
    }

    public void RegisterEnemy(IEnemy enemy)
    {
        if (!activeEnemies.ContainsKey(enemy.EntityInstanceID))
        {
            activeEnemies.Add(enemy.EntityInstanceID, enemy);
        }
    }

    public void UnregisterEnemy(IEnemy enemy)
    {
        if (activeEnemies.ContainsKey(enemy.EntityInstanceID))
        {
            activeEnemies.Remove(enemy.EntityInstanceID);
        }
    }

    public IEnemy GetEnemyByID(int id)
    {
        if (activeEnemies.TryGetValue(id, out IEnemy value))
            return value;
        else
            return null;
    }

    public bool IsEnemyValid(int id) => activeEnemies.ContainsKey(id);
    #endregion
}