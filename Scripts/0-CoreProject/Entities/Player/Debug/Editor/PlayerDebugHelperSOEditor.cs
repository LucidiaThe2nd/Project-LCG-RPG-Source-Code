using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PlayerDebugHelperSO))]
public class PlayerDebugHelperSOEditor : Editor
{
    private PlayerDebugHelperSO playerDebugHelperSO;
    private MonoScript monoScript;

    private SerializedProperty debugHelperSO;

    // Attack Deck
    private SerializedProperty overrideAttackDeck;
    private SerializedProperty attackDeckOverride;
    private SerializedProperty addToAttackDeckOverride;

    // Card Removal
    private SerializedProperty allowMoveCardOptions;

    private void OnEnable()
    {
        playerDebugHelperSO = (PlayerDebugHelperSO)target;
        
        monoScript = MonoScript.FromScriptableObject((PlayerDebugHelperSO)target);

        debugHelperSO = serializedObject.FindProperty("debugHelperSO");

        // Attack Deck
        overrideAttackDeck = serializedObject.FindProperty("overrideAttackDeck");
        attackDeckOverride = serializedObject.FindProperty("attackDeckOverride");
        addToAttackDeckOverride = serializedObject.FindProperty("AddToAttackDeckOverride");

        allowMoveCardOptions = serializedObject.FindProperty("allowMoveCardOptions");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUI.BeginDisabledGroup(true);
        EditorGUILayout.ObjectField("Script", monoScript, typeof(MonoScript), true);
        EditorGUI.EndDisabledGroup();

        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        
        EditorGUILayout.PropertyField(debugHelperSO);

        if (!playerDebugHelperSO.IsDebugActive)
        {
            EditorGUILayout.HelpBox
            (
                "Debug mode is currently disabled. Enable 'Debug Mode' in DebugHelperSO.",
                MessageType.Warning
            );
        }
        EditorGUI.BeginDisabledGroup(!playerDebugHelperSO.IsDebugActive);

        EditorGUILayout.Space();        
        DrawAttackDeckDebugs();
        EditorGUILayout.Space();
        DrawCardRemovalDebugs();


        EditorGUI.EndDisabledGroup();

        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

        serializedObject.ApplyModifiedProperties();

        // DrawDefaultInspector();
    }

    void DrawAttackDeckDebugs()
    {
        EditorGUILayout.LabelField("Player Equipment Handler: Attack Deck", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(overrideAttackDeck);

        if (playerDebugHelperSO.OverrideAttackDeck)
        {            
            EditorGUILayout.PropertyField(attackDeckOverride);
            EditorGUILayout.PropertyField(addToAttackDeckOverride);
        }
    }

    void DrawCardRemovalDebugs()
    {
        EditorGUILayout.LabelField("Card Removal", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(allowMoveCardOptions);
    }
}