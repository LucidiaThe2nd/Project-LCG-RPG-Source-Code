using UnityEngine;

[CreateAssetMenu(fileName = "SceneServiceSettings", menuName = "LCG-RPG/Service Settings/Scene Service Settings")]
public class SceneServiceSettingsSO : ScriptableObject
{
    [SerializeField] float frameTimeStableCheckTimeout;

    public float FrameTimeStableCheckTimeout => frameTimeStableCheckTimeout;
}
