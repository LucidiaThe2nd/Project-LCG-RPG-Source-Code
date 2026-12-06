using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GameService))]
public class GameServiceEditor : Editor
{
    private GameService gameService;

    public override bool RequiresConstantRepaint() => true;

    private void OnEnable()
    {
        gameService = (GameService)target;
    }

    public override void OnInspectorGUI()
    {
        DrawButtonHelpers();
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        DrawDefaultInspector();
    }

    void DrawButtonHelpers()
    {
        if (GUILayout.Button("Set FPS"))
        {
            gameService.SetTargetFrameRate();
        }
    }
}