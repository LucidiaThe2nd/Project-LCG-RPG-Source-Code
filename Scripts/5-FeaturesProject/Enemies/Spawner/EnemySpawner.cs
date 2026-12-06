using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private IProjectGameService iGS;
    private IPoolService iPoS;

    [SerializeField] GeneralEnemyPool generalEnemyPool;
    public GeneralEnemyPool GeneralEnemyPool
    {
        get
        {
            if (generalEnemyPool == null)
            {
                generalEnemyPool = iPoS.GetPool<GeneralEnemyPool>();
            }

            return generalEnemyPool;
        }
    }

    [SerializeField] EnemyData[] spawnerEnemies;

    [SerializeField] List<EnemyMediator> enemiesBySpawner = new();

    #region Unity Methods
    private void Awake()
    {
        iGS = GameServices.Get<IProjectGameService>();
        iPoS = GameServices.Get<IPoolService>();

        SubEvents();
    }

    private void OnDestroy()
    {
        UnsubEvents();
    }
    #endregion

    #region Event subscriptions
    void SubEvents()
    {
        iGS.OnEnterCombatState += HandleCombatStateChange;
    }

    void UnsubEvents()
    {
        iGS.OnEnterCombatState -= HandleCombatStateChange;        
    }
    #endregion

    #region Event Callbacks
    void HandleCombatStateChange(EnumCombatState state)
    {
        if (state == EnumCombatState.Start)
        {
            int enemyIndex = UnityEngine.Random.Range(0, spawnerEnemies.Length);

            EnemyMediator mediator = GeneralEnemyPool.GetEnemy(spawnerEnemies[enemyIndex]);
            mediator.SetupSpawner(this);
            mediator.transform.position = transform.position;

            enemiesBySpawner.Add(mediator);
        }
    }
    #endregion

    #region Public Methods
    public void RemoveEnemy(EnemyMediator enemy)
    {
        if (enemy != null && enemiesBySpawner.Contains(enemy))
        {
            enemiesBySpawner.Remove(enemy);
        }
    }
    #endregion
}
