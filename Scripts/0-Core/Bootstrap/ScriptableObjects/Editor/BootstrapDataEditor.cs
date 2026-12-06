using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BootstrapData))]
public class BootstrapDataEditor : Editor
{
    private BootstrapData bootstrapData;

    private void OnEnable()
    {
        bootstrapData = (BootstrapData)target;
    }

    public override void OnInspectorGUI()
    {
        DrawButtonHelpers();
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        DrawDefaultInspector();
    }

    void DrawButtonHelpers()
    {
        if (GUILayout.Button("Clean Null References in List"))
        {
            bootstrapData.CleanNullReferences();
        }
    }
}