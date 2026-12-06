using UnityEngine;
using UnityEngine.AddressableAssets;

// Class Name: Data Service Settings
// Description: Stores the Addressables configuration used to load scene data.
// Responsibilities:
// - Provides the label used to locate SceneData assets.
// Interfaces: None

[CreateAssetMenu(fileName = "DataServiceSettingsSO", menuName = "LCG-RPG/Service Settings/Data Service Settings")]
public class DataServiceSettingsSO : ScriptableObject
{
    [Header("Addressables Settings")]
    [SerializeField] AssetLabelReference sceneDataLabel;

    public AssetLabelReference SceneDataLabel => sceneDataLabel;
}
