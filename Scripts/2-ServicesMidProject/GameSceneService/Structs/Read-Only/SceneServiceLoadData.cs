using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public readonly struct SceneServiceLoadData
{
    public SceneData SceneData { get; }
    public LoadSceneMode LoadSceneMode { get; }
    public bool UnloadPreviousScene { get; }

    public bool LoadStartingGeo => QueuedGeoData != null;

    public GeoData QueuedGeoData { get; }

    public WorldData WorldData
    {
        get
        {
            if (SceneData is WorldData worldData)
                return worldData;
            else
                throw new InvalidCastException("SceneData is not a WorldData.");
        }
    }

    public SceneServiceLoadData(SceneData sceneData,
                                LoadSceneMode loadSceneMode,
                                bool unloadPreviousScene = false)
    {
        SceneData = sceneData;
        LoadSceneMode = loadSceneMode;
        UnloadPreviousScene = unloadPreviousScene;
        QueuedGeoData = null;
    }

    public SceneServiceLoadData(SceneData sceneData,
                                LoadSceneMode loadSceneMode,
                                bool unloadPreviousScene,
                                GeoData geoData)
    {
        SceneData = sceneData;
        LoadSceneMode = loadSceneMode;
        UnloadPreviousScene = unloadPreviousScene;
        QueuedGeoData = geoData;
    }
}