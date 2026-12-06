using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CombatService))]
public class CombatServiceEditor : Editor
{
    [SerializeField] bool showCachedStates = false;
    [SerializeField] bool showEntitiesInCombat = false;

    private CombatService combatService;

    public override bool RequiresConstantRepaint() => true;

    private void OnEnable()
    {
        combatService = (CombatService)target;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawDefaultInspector();
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        DrawDebugStates();

        serializedObject.ApplyModifiedProperties();
    }

    void DrawDebugStates()
    {
        showCachedStates = EditorGUILayout.Foldout(showCachedStates, "Current Cached Combat States", true);

        if (showCachedStates)
        {
            int num = 0;
            foreach (var kvp in combatService.CombatStates)
            {
                if (combatService.CombatStates == null || combatService.CombatStates.Count == 0) break;
                EditorGUILayout.LabelField($"{num + 1}: {kvp.Key}");
                num++;
            }
        }

        if (combatService.CurrentState == null)
            EditorGUILayout.LabelField($"Current State: None");
        else
            EditorGUILayout.LabelField($"Current State: {combatService.CurrentState.GetType().Name}");

        EditorGUILayout.Space();

        showEntitiesInCombat = EditorGUILayout.Foldout(showEntitiesInCombat, "Entities in Combat", true);

        if (showEntitiesInCombat)
        {
            EditorGUILayout.LabelField("Attacking Players:", EditorStyles.boldLabel);
            for (int i = 0; i < combatService.AttackingPlayers.Count; i++)
            {
                if (combatService.AttackingPlayers == null || combatService.AttackingPlayers.Count == 0) break;
                EditorGUILayout.LabelField($"{i + 1}. {combatService.AttackingPlayers[i].gameObject.name}");
            }

            EditorGUILayout.Space();

            EditorGUILayout.LabelField("Attacking Enemies:", EditorStyles.boldLabel);
            for (int i = 0; i < combatService.AttackingPlayers.Count; i++)
            {
                if (combatService.AttackingEnemies == null || combatService.AttackingEnemies.Count == 0) break;
                EditorGUILayout.LabelField($"{i + 1}. {combatService.AttackingEnemies[i].gameObject.name}");
            }

            EditorGUILayout.Space();

            EditorGUILayout.LabelField("Players in Combat:", EditorStyles.boldLabel);
            for (int i = 0; i < combatService.PlayersInCombat.Count; i++)
            {
                if (combatService.PlayersInCombat == null || combatService.PlayersInCombat.Count == 0) break;
                EditorGUILayout.LabelField($"{i + 1}. {combatService.PlayersInCombat[i].gameObject.name}");
            }

            EditorGUILayout.Space();

            EditorGUILayout.LabelField("Enemies in Combat:", EditorStyles.boldLabel);
            for (int i = 0; i < combatService.EnemiesInCombat.Count; i++)
            {
                if (combatService.EnemiesInCombat == null || combatService.EnemiesInCombat.Count == 0) break;
                EditorGUILayout.LabelField($"{i + 1}. {combatService.EnemiesInCombat[i].gameObject.name}");
            }
        }
    }
}