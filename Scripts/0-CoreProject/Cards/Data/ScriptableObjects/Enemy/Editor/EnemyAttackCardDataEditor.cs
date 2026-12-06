using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EnemyAttackCardData))]
[CanEditMultipleObjects]
public class EnemyAttackCardDataEditor : Editor
{
    private EnemyAttackCardData enemyAttackCardData;
    private MonoScript monoScript;

    private SerializedProperty attackOption;

    private void OnEnable()
    {
        enemyAttackCardData = (EnemyAttackCardData)target;
        monoScript = MonoScript.FromScriptableObject(enemyAttackCardData);

        attackOption = serializedObject.FindProperty("attackOption");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        if (GUILayout.Button("Generate Random Card Data", GUILayout.Height(30)))
        {
            GenerateRandomData();
        }

        if (GUILayout.Button("Set Random Attack Option", GUILayout.Height(30)))
        {
            SetRandomAttackOption();
        }


        EditorGUILayout.Space();

        serializedObject.ApplyModifiedProperties();

        DrawDefaultInspector();
    }

    void GenerateRandomData()
    {
        enemyAttackCardData.GenerateData();
        EditorUtility.SetDirty(enemyAttackCardData);
    }

    void SetRandomAttackOption()
    {
        enemyAttackCardData.RandomizeATKOption();
        EditorUtility.SetDirty(enemyAttackCardData);
    }
}
