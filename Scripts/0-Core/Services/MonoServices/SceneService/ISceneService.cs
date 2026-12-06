using System;
using UnityEngine.SceneManagement;

public interface ISceneService : IBaseService
{
    SceneServiceSettingsSO SceneServiceSettingsSO { get; }

    event Action<SceneLoadingEventData> OnSceneLoading;
    event Action<GeoLoadingEventData> OnGeoLoading; 
    event Action<SceneLoadingEventData> OnFrameTimeStabilized;
    event Action<SceneLoadingEventData> OnSceneCompleteLoad;
    event Action<SceneLoadingEventData> OnSceneCompleteLoadPageDone;

    event Action<UIPageSO> OnOpenLoadingPage;
    event Action<UIPageSO> OnCloseLoadingPage;

    event Action<float> OnUpdateLoadProgress;

    SceneData PreviousSceneData { get; }
    SceneData CurrentSceneData { get; }
    SceneData LoadingSceneData { get; }

    WorldData PreviousWorldData { get; }
    WorldData CurrentWorldData { get; }
}

public interface ISceneServiceManageable : ISceneService
{
    void LoadingPageDone(UIAnimType uIAnimType);
    void SetAllPagesClosed();
    void SetCloseAnimationDoneFlag(bool value);

    void LoadSceneSingleAsync(SceneData sceneToLoad);
    void LoadSceneAdditiveAsync(SceneData sceneToLoad, bool unloadPreviousScene);
    void TransitionToInGame(WorldData worldData, GeoData geoData, bool newGame = false);
}