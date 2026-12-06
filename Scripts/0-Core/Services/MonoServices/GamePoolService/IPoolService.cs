using System;
using System.Collections.Generic;

public interface IPoolService : IBaseService
{
    void RegisterPool<T>(T pool) where T : ObjectPool;
    void UnregisterPool<T>() where T : ObjectPool;
    T GetPool<T>() where T : ObjectPool;
    IReadOnlyDictionary<Type, ObjectPool> GetRegisteredPools();

    void AnchorDestroyed();
}
