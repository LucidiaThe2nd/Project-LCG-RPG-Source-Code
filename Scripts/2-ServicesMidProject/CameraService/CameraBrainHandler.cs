using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[RequireComponent(typeof(CinemachineBrain))]
public class CameraBrainHandler : MonoBehaviour
{
    private ICameraServiceManageable iCSM;

    [SerializeField] Camera mainCamera;
    [SerializeField] CinemachineBrain cinemachineBrain;

    public Camera MainCamera => mainCamera;
    public CinemachineBrain CinemachineBrain => cinemachineBrain;

    private void Awake()
    {
        iCSM = GameServices.Get<ICameraServiceManageable>();

        iCSM.SetSceneCamera(this);
    }

#if UNITY_EDITOR
    public void AutoSetReferenceSettings()
    {
        if (mainCamera == null)
        {
            Camera incomingCamera = GetComponent<Camera>();
            mainCamera = incomingCamera;
        }

        if (cinemachineBrain == null)
        {
            CinemachineBrain incomingBrain = GetComponent<CinemachineBrain>();
            cinemachineBrain = incomingBrain;
        }
    }
#endif 
}