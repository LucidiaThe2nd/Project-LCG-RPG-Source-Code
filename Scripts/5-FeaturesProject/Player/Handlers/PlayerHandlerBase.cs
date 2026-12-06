using UnityEngine;

// Class Name: Player Handler Base
// Description: Provides shared player settings to specialized player handler components.
// Responsibilities:
// - Stores the shared PlayerSettingsSO reference.
// - Exposes the settings to derived handlers.
// Interfaces: None

public abstract class PlayerHandlerBase : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] protected PlayerSettingsSO playerSettings;

    #region Class Only Properties
    public PlayerSettingsSO PlayerSettings => playerSettings;
    #endregion
}