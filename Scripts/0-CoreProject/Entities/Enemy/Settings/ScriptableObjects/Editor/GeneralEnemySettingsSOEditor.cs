using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(GeneralEnemySettingsSO))]
public class GeneralEnemySettingsSOEditor : Editor
{
    private GeneralEnemySettingsSO generalEnemySettingsSO;

    private void OnEnable()
    {
        generalEnemySettingsSO = (GeneralEnemySettingsSO)target;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        if (GUILayout.Button("Reflect Settings"))
        {
            generalEnemySettingsSO.ReflectSettings();
        }

        DrawDefaultInspector();

        serializedObject.ApplyModifiedProperties();
    }
}
