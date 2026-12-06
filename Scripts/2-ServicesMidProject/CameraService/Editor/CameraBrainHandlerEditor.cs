using UnityEditor;

[CustomEditor(typeof(CameraBrainHandler))]
public class CameraBrainHandlerEditor : Editor
{
    private CameraBrainHandler cameraBrainHandler;

    private void OnEnable()
    {
        cameraBrainHandler = (CameraBrainHandler)target;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        cameraBrainHandler.AutoSetReferenceSettings();
    }
}