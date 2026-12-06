using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BootstrapData", menuName = "LCG-RPG/Bootstrap/Bootstrap Data")]
public class BootstrapData : ScriptableObject
{
    [SerializeField] List<GameObject> monoBehaviourServicesPrefabs = new();

    public IReadOnlyList<GameObject> MonoBehaviourServicesPrefabs => monoBehaviourServicesPrefabs;

#if UNITY_EDITOR
    public void CleanNullReferences()
    {
        for (int i = monoBehaviourServicesPrefabs.Count - 1; i >= 0; i--)
        {
            if (monoBehaviourServicesPrefabs[i] == null)
                monoBehaviourServicesPrefabs.RemoveAt(i);
        }
    }
#endif
}
