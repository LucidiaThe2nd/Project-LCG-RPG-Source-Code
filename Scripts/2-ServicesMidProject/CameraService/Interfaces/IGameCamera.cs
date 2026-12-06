using UnityEngine;

public interface IGameCamera
{
    Transform transform { get; }
    GameObject gameObject { get; }

    CameraID CameraID { get; }
}