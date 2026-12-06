using UnityEditor;

[CustomEditor(typeof(DebugHelperSO))]
public class DebugHelperSOEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
    }
}