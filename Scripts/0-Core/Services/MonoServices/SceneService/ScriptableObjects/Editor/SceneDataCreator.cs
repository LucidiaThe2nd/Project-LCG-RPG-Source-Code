using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneDataCreator
{
    private const string SceneDataMenuPath = "Assets/Create/LCG-RPG/Scene Data From Active Scene";
    private const string WorldDataMenuPath = "Assets/Create/LCG-RPG/World Data From Active Scene";

    [MenuItem(SceneDataMenuPath)]
    private static void CreateSceneDataFromActiveScene()
    {
        CreateDataFromActiveScene<SceneData>();
    }

    [MenuItem(WorldDataMenuPath)]
    private static void CreateWorldDataFromActiveScene()
    {
        CreateDataFromActiveScene<WorldData>();
    }

    private static void CreateDataFromActiveScene<T>() where T : SceneData
    {
        Scene activeScene = SceneManager.GetActiveScene();

        // SceneData is looked up at runtime by scene name, so reuse an existing match instead of creating duplicates.
        string[] sceneDataGuids = AssetDatabase.FindAssets("t:SceneData");
        foreach (string guid in sceneDataGuids)
        {
            string existingPath = AssetDatabase.GUIDToAssetPath(guid);
            SceneData existingData = AssetDatabase.LoadAssetAtPath<SceneData>(existingPath);
            if (existingData == null || existingData.SceneName != activeScene.name)
                continue;

            Selection.activeObject = existingData;
            EditorGUIUtility.PingObject(existingData);
            EditorUtility.DisplayDialog(
                "Scene Data Already Exists",
                $"A SceneData asset already exists for scene '{activeScene.name}'.",
                "OK");
            return;
        }

        string targetFolder = GetCurrentProjectFolder();
        string assetPath = AssetDatabase.GenerateUniqueAssetPath(
            $"{targetFolder}/{activeScene.name}.asset");
        T sceneData = ScriptableObject.CreateInstance<T>();

        // Only the scene name is inferred here; the remaining SceneData settings can be configured in the Inspector.
        SerializedObject serializedSceneData = new(sceneData);
        serializedSceneData.FindProperty("sceneName").stringValue = activeScene.name;
        serializedSceneData.ApplyModifiedPropertiesWithoutUndo();

        AssetDatabase.CreateAsset(sceneData, assetPath);
        AssetDatabase.SaveAssets();
        Selection.activeObject = sceneData;
        EditorGUIUtility.PingObject(sceneData);
    }

    private static string GetCurrentProjectFolder()
    {
        // Unity does not expose the active Project folder publicly, so read it from the last-interacted ProjectBrowser.
        System.Type projectBrowserType = typeof(EditorWindow).Assembly.GetType("UnityEditor.ProjectBrowser");
        FieldInfo lastBrowserField = projectBrowserType?.GetField(
            "s_LastInteractedProjectBrowser",
            BindingFlags.Public | BindingFlags.Static);
        object projectBrowser = lastBrowserField?.GetValue(null);
        MethodInfo getActiveFolderPath = projectBrowserType?.GetMethod(
            "GetActiveFolderPath",
            BindingFlags.Instance | BindingFlags.NonPublic);
        string folderPath = projectBrowser != null
            ? getActiveFolderPath?.Invoke(projectBrowser, null) as string
            : null;

        // Use the project root if the Project window is unavailable or its active path is invalid.
        return AssetDatabase.IsValidFolder(folderPath) ? folderPath : "Assets";
    }

    [MenuItem(SceneDataMenuPath, true)]
    [MenuItem(WorldDataMenuPath, true)]
    private static bool CanCreateSceneDataFromActiveScene()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode && SceneManager.GetActiveScene().IsValid();
    }
}