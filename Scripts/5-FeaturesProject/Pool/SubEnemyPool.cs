using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Sub Enemy Pool - A specialized pool for a specific enemy type.
/// Registered with and managed by GeneralEnemyPool.
/// </summary>
public class SubEnemyPool : MonoBehaviour
{    
    private GeneralEnemyPool generalEnemyPool;
    
    [SerializeField] EnemyData enemyData;
    [SerializeField] GameObject sharedEnemyPrefab;

    public string EnemyID => enemyData.EnemyID;

    private readonly Queue<EnemyMediator> queuedEnemies = new();

    [SerializeField] List<EnemyMediator> activeEnemies = new();

    [SerializeField] private int currentCount;
    [SerializeField] private int lifetimeCount;

    #region Pool Core Methods
    public void SetupSubPool(GeneralEnemyPool generalPool,
                             EnemyData data,
                             GameObject sharedPrefab,
                             int prepopulateCount)
    {
        generalEnemyPool = generalPool;
        enemyData = data;
        sharedEnemyPrefab = sharedPrefab;

        if (prepopulateCount > 0)
        {
            PrePopulate(prepopulateCount);
        }
    }

    public EnemyMediator GetEnemy()
    {
        EnemyMediator mediator;

        if (queuedEnemies.Count > 0)
        {
            mediator = queuedEnemies.Dequeue();
            mediator.gameObject.SetActive(true);
        }
        else
            mediator = Populate();

        mediator.Initialize();

        activeEnemies.Add(mediator);

        return mediator;
    }

    public void ReturnEnemy(EnemyMediator handler)
    {
        if (handler.transform.parent != transform)
        {
            handler.transform.SetParent(transform, false);
        }

        handler.transform.localPosition = Vector3.zero;

        activeEnemies.Remove(handler);
        queuedEnemies.Enqueue(handler);

        handler.gameObject.SetActive(false);
    }

    public void DestroyPool()
    {
        Destroy(this);
    }

    void PrePopulate(int count)
    {
        for (int i = 0; i < count; i++)
        {
            EnemyMediator handler = Populate();
            queuedEnemies.Enqueue(handler);
            handler.transform.localPosition = Vector3.zero;

            handler.gameObject.SetActive(false);
        }
    }

    EnemyMediator Populate()
    {
        GameObject handlerObj = Instantiate(sharedEnemyPrefab);

        currentCount++;
        lifetimeCount++;

        handlerObj.name = $"{sharedEnemyPrefab.name}-Instance-{lifetimeCount}";

        EnemyMediator handler = handlerObj.GetComponent<EnemyMediator>();

        handler.transform.SetParent(transform, false);

        return handler;
    }
    #endregion
}