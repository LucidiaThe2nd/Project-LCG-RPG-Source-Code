using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// General Enemy Pool - A centralized pool manager that registers/unregisters sub enemy pools.
/// Uses a dictionary <string, SubEnemyPool> to manage type-specific enemy pooling.
/// </summary>
public class GeneralEnemyPool : ObjectPool
{
    private int prepopulateCount;

    [SerializeField] GeneralEnemyPoolSettingsSO generalEnemyPoolSettings;

    private GameObject SubEnemyPoolPrefab => generalEnemyPoolSettings.SubPoolPrefab;
    private GameObject SharedEnemyPrefab => generalEnemyPoolSettings.EnemyCardPrefab;

    private readonly Dictionary<string, SubEnemyPool> enemyPools = new();

    #region Unity Lifecycle Methods
    private void OnDestroy()
    {
        iPoS.UnregisterPool<GeneralEnemyPool>();
    }
    #endregion

    #region Protected Methods
    protected override void PrePopulate(int count)
    {
        // General Enemy Pool is a Sub pool manager. It doesn't use prepopulate,
        // but SubEnemyPool will use the PrePopulate count used by
        // ObjectPoolService/IPoolService.
        prepopulateCount = count;
    }
    #endregion

    #region Pool Core Methods
    public override void Initialize(IPoolService service, int count)
    {
        iPoS = service;
    }

    public void RegisterSubPool(EnemyData enemyData, SubEnemyPool subPool)
    {
        string id = enemyData.EnemyID;

        if (!enemyPools.ContainsKey(id))
        {
            enemyPools.Add(id, subPool);
        }
    }

    public void UnregisterSubPool(EnemyData enemyData)
    {
        string id = enemyData.EnemyID;

        if (enemyPools.ContainsKey(id))
        {
            enemyPools.Remove(id, out SubEnemyPool subEnemyPool);
            subEnemyPool.DestroyPool();
        }
    }

    public SubEnemyPool GetSubPool(EnemyData enemyData)
    {
        string id = enemyData.EnemyID;

        if (enemyPools.TryGetValue(id, out SubEnemyPool pool))
        {
            return pool;
        }
        else
        {
            GameObject subPoolObj = Instantiate(SubEnemyPoolPrefab, transform);
            subPoolObj.name = $"SubEnemyPool-{id}";

            SubEnemyPool subPool = subPoolObj.GetComponent<SubEnemyPool>();
            subPool.SetupSubPool(this,
                                 enemyData,
                                 SharedEnemyPrefab,
                                 prepopulateCount);

            enemyPools.Add(id, subPool);

            return subPool;
        }
    }

    // GetEnemy method - delegates to the appropriate SubEnemyPool
    public EnemyMediator GetEnemy(EnemyData enemyData)
    {
        SubEnemyPool subPool = GetSubPool(enemyData);
        EnemyMediator mediator = subPool.GetEnemy();

        mediator.SetupEnemy(enemyData, subPool);
        return mediator;
    }

    // ReturnEnemy method - delegates to the appropriate SubEnemyPool
    public void ReturnEnemy(EnemyData enemyData, EnemyMediator mediator)
    {
        string id = enemyData.EnemyID;

        if (enemyPools.TryGetValue(id, out SubEnemyPool subPool))
        {
            subPool.ReturnEnemy(mediator);
        }
    }
    #endregion
}
