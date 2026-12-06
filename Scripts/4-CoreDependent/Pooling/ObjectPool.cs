using System.Collections.Generic;
using UnityEngine;

public abstract class ObjectPool : MonoBehaviour
{
    protected IPoolService iPoS;

    [SerializeField] protected GameObject poolPrefab;

    [SerializeField] protected int currentCount;
    [SerializeField] protected int lifetimeCount; // Refers to the total times a pool instance instantiated the assigned object

    [SerializeField] protected string poolID;

    [SerializeField] protected bool isPersistent;
    [SerializeField] protected bool prePopulate = false;

    public bool IsPersistent => isPersistent;
    public int CurrentCount => currentCount;
    public string PoolID { get => poolID; }

    public abstract void Initialize(IPoolService service, int count);

    protected abstract void PrePopulate(int count);
}
