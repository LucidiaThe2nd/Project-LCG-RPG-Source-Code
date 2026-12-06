using UnityEngine;

[CreateAssetMenu(fileName = "CameraIDSO", menuName = "LCG-RPG/Camera/Camera ID")]
public class CameraIDSO : ScriptableObject
{
    [SerializeField] string cameraID;

    public string CameraID => cameraID;
}