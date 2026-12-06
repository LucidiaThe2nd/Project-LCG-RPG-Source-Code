using System;
using System.Collections.Generic;
using UnityEngine;

public class CameraService : MonoService, ICameraServiceManageable
{
    [Header("Settings")]
    [SerializeField] CameraServiceSettingsSO serviceSettings;

    [SerializeField] CameraBrainHandler currentMainCamera;

    private readonly Dictionary<CameraID, IGameCamera> registeredHandlers = new();

    #region Interface Implementation Events
    public event Action<Camera> OnMainCameraChanged;
    #endregion

    #region Interface Implmentation Properties
    public CameraServiceSettingsSO ServiceSettings => serviceSettings;

    public Camera CurrentMainCamera => currentMainCamera != null ? currentMainCamera.MainCamera : null;
    #endregion

    #region Unity Lifecycle Methods
    private void Awake()
    {
        if (!GameServices.IsServiceRegistered<ICameraService>())
        {
            GameServices.Register<ICameraService>(this);
            GameServices.Register<ICameraServiceManageable>(this);
            serviceRegistered = true;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnDestroy()
    {
        if (serviceRegistered)
        {
            GameServices.Unregister<ICameraService>();
            GameServices.Unregister<ICameraServiceManageable>();
            serviceRegistered = false;
        }
    }
    #endregion

    #region Interface Implementation Methods
    public void RegisterGameCamera(IGameCamera handler)
    {
        if (!registeredHandlers.ContainsKey(handler.CameraID))
        {
            registeredHandlers.Add(handler.CameraID, handler);
            LogUtilities.Log($"Camera registered with object Hash Code: {handler.CameraID.GetHashCode()} ({handler.gameObject.name})", GetType().Name);
        }
    }

    public void UnregisterGameCamera(IGameCamera handler)
    {
        CameraID id = handler.CameraID;

        if (registeredHandlers.TryGetValue(id, out IGameCamera outCam))
        {
            registeredHandlers.Remove(id);
            LogUtilities.Log($"Camera registered with object Hash Code: {id.GetHashCode()} ({outCam.gameObject.name})", GetType().Name);
        }
    }

    public void SetSceneCamera(CameraBrainHandler camera)
    {
        // TODO: <Priority = Medium> Validate camera-facing consumers when the active
        // scene camera changes, including scene transitions.
        if (currentMainCamera == camera) return;

        currentMainCamera = camera;
        OnMainCameraChanged?.Invoke(currentMainCamera.MainCamera);
    }

    public float CameraAngleY(bool relativeToCamera)
        => relativeToCamera && CurrentMainCamera != null
            ? CurrentMainCamera.transform.eulerAngles.y
            : 0f;
    #endregion
}
