using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

[System.Serializable]
public class WorldScenesHandler
{
    private readonly ISceneServiceManageable iSSM;

    [Header("Current World Data")]
    [SerializeField] WorldData previousWorldData;
    [SerializeField] WorldData currentWorldData;

    public WorldData PreviousWorldData => previousWorldData;   
    public WorldData CurrentWorldData => currentWorldData;


    private readonly List<AsyncOperationHandle<GameObject>> geoHandles = new();

    [SerializeField] GameObject geoGameObject;

    public WorldScenesHandler(ISceneServiceManageable iSSM)
    {
        this.iSSM = iSSM;
    }

    public void SetWorldData(WorldData data)
    {
        if (currentWorldData != null)
        {
            previousWorldData = currentWorldData;
        }

        currentWorldData = data;
    }

    public AsyncOperationHandle<GameObject> LoadGeo(GeoData geo)
    {
        GameObject geoObj = GetGeo(geo);

        // if (geoHandle.IsValid())
        // {
        //     Addressables.ReleaseInstance(geoHandle);
        //     geoHandle = default;
        //     geoGameObject = null;
        // }

        AsyncOperationHandle<GameObject> geoHandle = Addressables.InstantiateAsync(geoObj);
        geoHandles.Add(geoHandle);

        return geoHandle;
    }

    // Temporarily commented out to prioritize the tracking of multiple Asynchronous Handles
    // public void TrackLoadedGeo(AsyncOperationHandle<GameObject> handle)
    // {
    //     if (geoHandle.IsValid() && geoHandle.Status == AsyncOperationStatus.Succeeded)
    //     {
    //         geoGameObject = geoHandle.Result;
    //     }
    // }

    GameObject GetGeo(GeoData data)
    {
        return null;
    }
}