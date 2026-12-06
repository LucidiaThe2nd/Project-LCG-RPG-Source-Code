using UnityEngine;

[CreateAssetMenu(fileName = "CameraServiceSettings", menuName = "LCG-RPG/Service Settings/Camera Service Settings")]
public class CameraServiceSettingsSO : ScriptableObject
{
    [SerializeField] CameraIDSO defaultCameraSettingsSO;

    public CameraIDSO DefaultCameraSettingsSO => defaultCameraSettingsSO;
}