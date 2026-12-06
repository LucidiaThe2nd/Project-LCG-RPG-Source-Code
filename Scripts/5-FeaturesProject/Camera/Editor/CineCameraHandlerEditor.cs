using UnityEditor;

[CustomEditor(typeof(CineCameraHandler))]
public class CineCameraHandlerEditor : Editor
{
    private CineCameraHandler cineCameraHandler;

    private void OnEnable()
    {
        cineCameraHandler = (CineCameraHandler)target;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        cineCameraHandler.AutoSetReferenceSettings();
    }


}