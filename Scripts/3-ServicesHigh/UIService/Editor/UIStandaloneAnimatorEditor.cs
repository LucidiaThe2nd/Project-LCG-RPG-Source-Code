using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(UIStandaloneAnimator))]
[CanEditMultipleObjects]
public class UIStandaloneAnimatorEditor : Editor
{
    private UIStandaloneAnimator uIStandaloneAnimator;

    private void OnEnable()
    {
        uIStandaloneAnimator = (UIStandaloneAnimator)target;
    }

    public override void OnInspectorGUI()
    {
        DrawUtilityButtonsInspector();
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        DrawDefaultInspector();

        uIStandaloneAnimator.AutoSetReferenceSettings();
    }

    void DrawUtilityButtonsInspector()
    {
        EditorGUILayout.LabelField("Utility Buttons", EditorStyles.boldLabel);

        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            if (GUILayout.Button("Refresh Animation Groups"))
            {
                uIStandaloneAnimator.ReinstantiateAnimationGroups();
            }
        }

        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox(
                "Refresh Animation Groups is available in Play Mode.",
                MessageType.Info);
        }
    }
}
