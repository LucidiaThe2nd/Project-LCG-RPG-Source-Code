using UnityEngine;

[CreateAssetMenu(fileName = "GeoData", menuName = "LCG-RPG/Scenes/Geo Data")]
public class GeoData : ScriptableObject
{
    [SerializeField] string geoID;

    public string GeoID => geoID;

#if UNITY_EDITOR
    private void OnValidate()
    {
        SetGeoID();
    }

    public void AutoSetReferenceSettings()
    {
        SetGeoID();
    }

    void SetGeoID()
    {
        if (string.IsNullOrEmpty(geoID))
        {
            geoID = name;
        }
    }

    public void ResetGeoID()
    {
        geoID = name;
    }
#endif
}