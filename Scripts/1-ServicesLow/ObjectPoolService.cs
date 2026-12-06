using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolService : MonoService, IPoolService
{
    [SerializeField] PoolServiceSettings poolServiceSettings;

    private readonly Dictionary<Type, ObjectPool> poolDictionary = new();

    [SerializeField] ScenePoolAnchor scenePoolAnchor;

    private void Awake()
    {
        if (!GameServices.IsServiceRegistered<IPoolService>())
        {
            GameServices.Register<IPoolService>(this);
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
            GameServices.Unregister<IPoolService>();
            serviceRegistered = false;
        }
    }

    public void RegisterPool<T>(T pool) where T : ObjectPool
    {
        Type type = typeof(T);

        if (!poolDictionary.ContainsKey(type))
        {
            poolDictionary.Add(type, pool);
            pool.Initialize(this, poolServiceSettings.InitialPoolSize);
        }
    }

    public void UnregisterPool<T>() where T : ObjectPool
    {
        Type type = typeof(T);

        if (poolDictionary.ContainsKey(type))
        {
            poolDictionary.Remove(type);
        }
    }

    public void AnchorDestroyed()
    {
        scenePoolAnchor = null;
    }

    public T GetPool<T>() where T : ObjectPool
    {
        Type type = typeof(T);
        
        if (!poolDictionary.ContainsKey(type))
        {
            foreach (ObjectPool prefab in poolServiceSettings.PoolPrefabs)
            {
                if (prefab.GetType() == type)
                {
                    GameObject obj = Instantiate(prefab.gameObject);
                    ObjectPool objectPool = obj.GetComponent<ObjectPool>();
                    obj.name = type.Name;

                    if (objectPool.IsPersistent)
                    {
                        DontDestroyOnLoad(obj);
                        obj.transform.SetParent(transform);
                    }
                    else
                    {
                        if (scenePoolAnchor == null)
                        {
                            GameObject scenePoolAnchorObj = new("ScenePoolAnchor");

                            scenePoolAnchor = scenePoolAnchorObj.AddComponent<ScenePoolAnchor>();
                            scenePoolAnchor.Initialize(this);
                        }

                        obj.transform.SetParent(scenePoolAnchor.transform);
                    };

                    RegisterPool(objectPool as T);

                    break;
                }
            }
        }

        if (poolDictionary.TryGetValue(type, out ObjectPool value))
        {
            return (T)value;
        }
        else
        {
            throw new LCGRPG.MissingPoolException(type, poolDictionary);
        }
    }

    public IReadOnlyDictionary<Type, ObjectPool> GetRegisteredPools() => poolDictionary;
}