using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackCardPool : ObjectPool
{
    private readonly Queue<EnemyAttackCardHandler> enemyAttackCardHandlers = new();

    [SerializeField] List<EnemyAttackCardHandler> activeHandlers = new();

    #region Unity Lifecycle Methods
    private void OnDestroy()
    {
        iPoS.UnregisterPool<EnemyAttackCardPool>();
    }
    #endregion

    #region Protected Methods
    protected override void PrePopulate(int count)
    {
        if (prePopulate)
        {
            for (int i = 0; i < count; i++)
            {
                EnemyAttackCardHandler handler = Populate();
                enemyAttackCardHandlers.Enqueue(handler);
                handler.transform.localPosition = Vector3.zero;

                handler.gameObject.SetActive(false);
            }
        }
    }
    #endregion

    #region Pool Core Methods
    public override void Initialize(IPoolService service, int count)
    {
        iPoS = service;

        if (prePopulate)
        {
            PrePopulate(count);
        }
    }

    public EnemyAttackCardHandler GetFromPool()
    {
        EnemyAttackCardHandler handler;

        if (enemyAttackCardHandlers.Count > 0)
        {
            handler = enemyAttackCardHandlers.Dequeue();
            handler.gameObject.SetActive(true);
        }
        else
        {
            handler = Populate();
        }

        handler.Initialize(this);

        activeHandlers.Add(handler);

        return handler;    }

    public EnemyAttackCardHandler GetCard(EnemyAttackCardData card)
    {
        EnemyAttackCardHandler handler = GetFromPool();

        handler.SetAttackCardData(card);

        return handler;
    }

    public void ReturnToPool(EnemyAttackCardHandler handler)
    {
        if (handler.transform.parent != transform)
        {
            handler.transform.SetParent(transform, false);
        }

        handler.transform.localPosition = Vector3.zero;

        activeHandlers.Remove(handler);
        enemyAttackCardHandlers.Enqueue(handler);

        handler.gameObject.SetActive(false);
    }

    EnemyAttackCardHandler Populate()
    {
        GameObject handlerObj = Instantiate(poolPrefab);

        if (isPersistent)
        {
            DontDestroyOnLoad(handlerObj);
        }

        currentCount++;
        lifetimeCount++;

        handlerObj.name = $"{poolPrefab.name}-Instance-{lifetimeCount}";

        EnemyAttackCardHandler handler = handlerObj.GetComponent<EnemyAttackCardHandler>();

        handler.transform.SetParent(transform, false);

        return handler;
    }
    #endregion
}
