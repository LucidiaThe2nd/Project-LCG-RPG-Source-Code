using System;
using UnityEngine;

public interface ICameraService : IBaseService
{
    Camera CurrentMainCamera { get; }

    event Action<Camera> OnMainCameraChanged;

    float CameraAngleY(bool relativeToCamera);
}

public interface ICameraServiceManageable : ICameraService
{
    void RegisterGameCamera(IGameCamera handler);
    void UnregisterGameCamera(IGameCamera handler);

    void SetSceneCamera(CameraBrainHandler camera);
}