using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PoolServiceSettings", menuName = "LCG-RPG/Service Settings/Pool Service Settings")]
public class PoolServiceSettings : ScriptableObject
{
    [SerializeField] List<ObjectPool> poolPrefabs = new(); 
    [SerializeField] int initialPoolSize = 5;

    public IReadOnlyList<ObjectPool> PoolPrefabs => poolPrefabs;
    public int InitialPoolSize => initialPoolSize;
}
