using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackCardPool : ObjectPool
{
    private readonly Queue<AttackCardHandler> attackCardHandlers = new();
    
    [SerializeField] List<AttackCardHandler> activeHandlers = new();

    #region Unity Lifecycle Methods
    private void OnDestroy()
    {
        iPoS.UnregisterPool<PlayerAttackCardPool>();
    }
    #endregion

    #region Protected Methods
    protected override void PrePopulate(int count)
    {
        for (int i = 0; i < count; i++)
        {
            AttackCardHandler handler = Populate();
            attackCardHandlers.Enqueue(handler);
            handler.transform.localPosition = Vector3.zero;

            handler.gameObject.SetActive(false);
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

    public AttackCardHandler GetFromPool()
    {
        AttackCardHandler handler;

        if (attackCardHandlers.Count > 0)
        {
            handler = attackCardHandlers.Dequeue();
            handler.gameObject.SetActive(true);
        }
        else
        {
            handler = Populate();
        }

        handler.Initialize(this);

        activeHandlers.Add(handler);

        return handler;
    }

    public AttackCardHandler GetCard(PlayerAttackCardData card)
    {
        AttackCardHandler handler = GetFromPool();

        handler.SetAttackCardData(card);

        return handler;
    }

    public void ReturnToPool(AttackCardHandler handler)
    {
        if (handler.transform.parent != transform)
        {
            handler.transform.SetParent(transform, false);
        }

        handler.transform.localPosition = Vector3.zero;

        activeHandlers.Remove(handler);
        attackCardHandlers.Enqueue(handler);

        handler.gameObject.SetActive(false);
    }

    AttackCardHandler Populate()
    {
        GameObject handlerObj = Instantiate(poolPrefab);

        if (isPersistent)
        {
            DontDestroyOnLoad(handlerObj);
        }

        currentCount++;
        lifetimeCount++;

        handlerObj.name = $"{poolPrefab.name}-Instance-{lifetimeCount}";

        AttackCardHandler handler = handlerObj.GetComponent<AttackCardHandler>();

        handler.transform.SetParent(transform, false);

        return handler;
    }
    #endregion
}
