using UnityEngine;

[CreateAssetMenu(fileName = "GameInputServiceSettings", menuName = "LCG-RPG/Service Settings/Game Input Service Settings")]
public class GameInputServiceSettingsSO : ScriptableObject
{
    [SerializeField] string inGameMapName;
    [SerializeField] string uIMapName;

    public string InGameMapName => inGameMapName;
    public string UIMapName => uIMapName;
}