using System;

[Serializable]
public readonly struct CameraID : IEquatable<CameraID>
{
    private readonly int unityInstanceID;
    private readonly CameraIDSO cameraIDSO;

    public CameraIDSO CameraIDSO => cameraIDSO;

    public CameraID(int unityInstanceID, CameraIDSO cameraIDSO)
    {
        this.unityInstanceID = unityInstanceID;
        this.cameraIDSO = cameraIDSO;
    }

    public bool Equals(CameraID other)
    {
        return
            cameraIDSO == other.cameraIDSO && 
            unityInstanceID == other.unityInstanceID;
    }

    public override int GetHashCode() => HashCode.Combine(unityInstanceID, cameraIDSO);

    public override bool Equals(object obj) => obj is CameraID other && Equals(other);

    public static bool operator ==(CameraID left, CameraID right) => left.Equals(right);
    public static bool operator !=(CameraID left, CameraID right) => !left.Equals(right);
}
