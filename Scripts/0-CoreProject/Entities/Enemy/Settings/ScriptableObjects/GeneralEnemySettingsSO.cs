using System;
using UnityEngine;

[CreateAssetMenu(fileName = "GeneralEnemySettingsSO", menuName = "LCG-RPG/Enemy/General Enemy Settings")]
public class GeneralEnemySettingsSO : ScriptableObject
{
    public event Action OnReflectSettings;

    [Header("Settings: Attack Cards to Display")]
    [SerializeField] float spacesBetweenCards = 1.5f;
    [SerializeField] Vector3 cardScale;

    [Header("Settings: Enemy Cards Holder Settings")]
    [SerializeField] bool setToLocal;

    public float SpacesBetweenCards => spacesBetweenCards;
    public Vector3 CardScale => cardScale;
    public bool SetToLocal => setToLocal;

    public void ReflectSettings()
    {
        if (Application.isPlaying)
        {
            OnReflectSettings?.Invoke();
        }
        else
        {
            LogUtilities.LogWarning("Game is not in Play Mode.", GetType().Name);
        }
    }
}