using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GeoData))]
public class GeoDataEditor : Editor
{
    private GeoData geoData;

    private void OnEnable()
    {
        geoData = (GeoData)target;
    }

    public override void OnInspectorGUI()
    {
        DrawUtilityButtons();
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        DrawDefaultInspector();

        geoData.AutoSetReferenceSettings();
    }

    void DrawUtilityButtons()
    {
        if (GUILayout.Button("Set Geo ID by Asset Name"))
        {
            geoData.ResetGeoID();
        }
    }
}