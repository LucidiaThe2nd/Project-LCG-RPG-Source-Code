using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PlayerEquipmentHandler))]
public class PlayerEquipmentHandlerEditor : Editor
{
    private PlayerEquipmentHandler playerEquipmentHandler;

    private void OnEnable()
    {
        playerEquipmentHandler = (PlayerEquipmentHandler)target;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.LabelField("Debug Buttons", EditorStyles.boldLabel);

        if (GUILayout.Button("Move Top Discard Card to Hand"))
            playerEquipmentHandler.E_MoveFromDiscardToHand();

        if (GUILayout.Button("Move Top Exhaust Card to Hand"))
            playerEquipmentHandler.E_MoveFromExhaustToHand();

        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

        DrawDefaultInspector();
        serializedObject.ApplyModifiedProperties();
    }
}