using System;
using System.Collections;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

public class GameSceneService : MonoService, ISceneServiceManageable
{
    private IDataService iDS;
    private IProjectGameServiceManageable iGSM;

    [Header("Scene Settings")]
    [SerializeField] SceneServiceSettingsSO sceneServiceSettingsSO;

    [Header("Current Scene Data")]
    [SerializeField] SceneData previousSceneData;
    [SerializeField] SceneData currentSceneData;
    [SerializeField] SceneData loadingSceneData;

    #region Interface Implementation Events
    public event Action<SceneLoadingEventData> OnSceneLoading;
    public event Action<GeoLoadingEventData> OnGeoLoading;
    public event Action<SceneLoadingEventData> OnFrameTimeStabilized;
    public event Action<SceneLoadingEventData> OnSceneCompleteLoad;
    public event Action<SceneLoadingEventData> OnSceneCompleteLoadPageDone;

    public event Action<float> OnUpdateLoadProgress;
    
    public event Action<UIPageSO> OnOpenLoadingPage;
    public event Action<UIPageSO> OnCloseLoadingPage;
    #endregion

    #region Interface Implementation Properties
    public SceneServiceSettingsSO SceneServiceSettingsSO => sceneServiceSettingsSO;

    public SceneData PreviousSceneData => previousSceneData;
    public SceneData CurrentSceneData => currentSceneData;
    public SceneData LoadingSceneData => loadingSceneData;

    public WorldData PreviousWorldData => worldScenesHandler.PreviousWorldData;
    public WorldData CurrentWorldData => worldScenesHandler.CurrentWorldData;
    #endregion

    [SerializeField] WorldScenesHandler worldScenesHandler;

    private WaitUntilFrameTimeStabilize waitUntilFrameTimeStabilize;
    private WaitUntilLoadingPageDone waitUntilLoadingPageDone;

    private Coroutine loadCoroutine;

    private bool allPagesClosed;
    private bool closeAnimationDoneFlag;

    #region Unity Methods
    private void Awake()
    {
        if (!GameServices.IsServiceRegistered<ISceneService>())
        {
            GameServices.Register<ISceneService>(this);
            GameServices.Register<ISceneServiceManageable>(this);
            serviceRegistered = true;
        }

        iDS = GameServices.Get<IDataService>();
        iGSM = GameServices.Get<IProjectGameServiceManageable>();

        worldScenesHandler = new(this);

        waitUntilFrameTimeStabilize = new(iGSM, this);
        waitUntilLoadingPageDone = new();

        SubEvents();
    }

    private void Update()
    {
        FetchAVGFrameTime();
    }

    private void OnDestroy()
    {
        if (serviceRegistered)
        {
            GameServices.Unregister<ISceneService>();
            GameServices.Unregister<ISceneServiceManageable>();
            serviceRegistered = false;

            UnsubEvents();
        }
    }
    #endregion

    #region Event Subscription
    void SubEvents()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    void UnsubEvents()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }
    #endregion

    #region Event Callbacks
    void HandleSceneLoaded(Scene loadedScene, LoadSceneMode loadMode)
    {
        if (!serviceInitialized)
        {
            currentSceneData = iDS.GetSceneDataByName(loadedScene.name);

            if (currentSceneData != null)
            {
                GameSceneServiceEventsBuilder eventBuilder = new();
                eventBuilder.SetSceneData(currentSceneData)
                       .SetLoadState(LoadState.PostLoading)
                       .SetPageToFrontload(null);

                SceneLoadingEventData data = eventBuilder.CreateSceneLoadingEventData();

                iGSM.ChangeMainGameState(currentSceneData.DefaultMainGameState);
                OnSceneLoading?.Invoke(data);
                OnSceneCompleteLoad?.Invoke(data);
                OnSceneCompleteLoadPageDone?.Invoke(data);

                if (currentSceneData is WorldData worldData)
                {
                    worldScenesHandler.SetWorldData(worldData);
                    eventBuilder.SetGeoLoadState(GeoLoadState.GeoPostLoading);
                    OnGeoLoading?.Invoke(eventBuilder.CreateGeoLoadingEventData());
                }
                serviceInitialized = true;
            } 
        }
    }
    #endregion

    #region Interface Implementation Methods
    // Soon to be used only for testing purposes as the scene service will now use context based methods
    public void LoadSceneSingleAsync(SceneData sceneData)
    {
        if (loadCoroutine != null)
            StopCoroutine(loadCoroutine);

        SceneServiceLoadData data = new(
            sceneData,
            LoadSceneMode.Single,
            false
        );

        loadCoroutine = StartCoroutine(LoadSceneAsyncCoroutine(data));
    }

    // Soon to be used only for testing purposes as the scene service will now use context based methods
    public void LoadSceneAdditiveAsync(SceneData sceneData, bool unloadPreviousScene)
    {
        if (loadCoroutine != null)
            StopCoroutine(loadCoroutine);

        SceneServiceLoadData data = new(
            sceneData,
            LoadSceneMode.Additive,
            unloadPreviousScene
        );

        loadCoroutine = StartCoroutine(LoadSceneAsyncCoroutine(data));
    }

    public void TransitionToInGame(WorldData worldData, GeoData geoData, bool newGame = false)
    {
        SceneServiceLoadData data;

        if (newGame)
        {
            // For later implementation
            throw new NotImplementedException("New Game logic soon to be implemented.");
        }
        else
        {
            // Currently work in progress
            data = new(
                worldData,
                LoadSceneMode.Additive,
                true
            );

            loadCoroutine = StartCoroutine(LoadSceneAsyncCoroutine(data));
        }
    }

    public void MoveDungeonRoom(GameObject geoGameObject)
    {
        throw new NotImplementedException("Method called is soon to be implemented.");
    }

    public void LoadingPageDone(UIAnimType uIAnimType) => waitUntilLoadingPageDone.CurrentType = uIAnimType;

    public void SetAllPagesClosed() => allPagesClosed = true;
    public void SetCloseAnimationDoneFlag(bool value) => closeAnimationDoneFlag = value;
    #endregion

    #region Private Update Methods
    void FetchAVGFrameTime()
    {
        waitUntilFrameTimeStabilize.UpdateFrameTime(iGSM.PerformanceTracker.AverageFrameTime);
        waitUntilFrameTimeStabilize.UpdateTimeoutTimer(Time.unscaledDeltaTime);
    } 
    #endregion

    #region Coroutines
    IEnumerator LoadSceneAsyncCoroutine(SceneServiceLoadData loadData)
    {
        if (loadData.SceneData.IsSceneLoaded)
        {
            LogUtilities.LogWarning($"Cannot load {loadData.SceneData.SceneName}. Scene is already loaded.", GetType().Name);
            loadCoroutine = null;
            yield break;
        }

        GameSceneServiceEventsBuilder eventBuilder = new();

        // ===== PRE-LOADING PHASE =====

        closeAnimationDoneFlag = false;
        allPagesClosed = false;

        waitUntilFrameTimeStabilize.PrepareYieldInstruction(iGSM.PerformanceTracker.AverageFrameTime);

        loadingSceneData = loadData.SceneData;

        eventBuilder.SetSceneData(loadingSceneData)
               .SetLoadState(LoadState.PreLoading)
               .SetPageToFrontload(null);
        
        iGSM.ChangeLoadState(LoadState.PreLoading);
        OnSceneLoading?.Invoke(eventBuilder.CreateSceneLoadingEventData());
        waitUntilLoadingPageDone.PrepareConditions(UIAnimType.Open);
        
        bool waitingAllPagesLogged = false;
        while (!allPagesClosed)
        {
            if (!waitingAllPagesLogged)
            {
                LogUtilities.Log("Waiting for all pages to close.", GetType().Name);
                waitingAllPagesLogged = true;
            }
            yield return null;
        }
            
        yield return waitUntilLoadingPageDone;

        // ===== LOADING PHASE =====
        
        AsyncOperation sceneToLoad = null;

        switch (loadData.LoadSceneMode)
        {
            case LoadSceneMode.Single:
                sceneToLoad = SceneManager.LoadSceneAsync(loadingSceneData.SceneName);
                break;
            case LoadSceneMode.Additive:
                sceneToLoad = SceneManager.LoadSceneAsync(loadingSceneData.SceneName, LoadSceneMode.Additive);
                break;
        }

        iGSM.ChangeLoadState(LoadState.Loading);
        eventBuilder.SetLoadState(LoadState.Loading);
        OnSceneLoading?.Invoke(eventBuilder.CreateSceneLoadingEventData());
        
        sceneToLoad.allowSceneActivation = false;

        bool startLoadingLogged = false;
        while (sceneToLoad.progress < 0.9f)
        {
            if (!startLoadingLogged)
            {
                LogUtilities.Log($"Now Loading Scene: {loadingSceneData.SceneName}", GetType().Name);
                startLoadingLogged = true;
            }

            OnUpdateLoadProgress?.Invoke(sceneToLoad.progress);
            yield return null;
        }

        if (currentSceneData != null)
            previousSceneData = currentSceneData;

        AsyncOperation sceneToUnload = null;

        sceneToLoad.allowSceneActivation = true;

        while (!sceneToLoad.isDone) yield return null;

        if (loadData.UnloadPreviousScene)
        {
            sceneToUnload = SceneManager.UnloadSceneAsync(previousSceneData.SceneName);
        }

        if (sceneToUnload != null)
        {
            LogUtilities.Log($"Unloading Scene: {previousSceneData.SceneName}", GetType().Name);
            
            while (!sceneToUnload.isDone)
                yield return null;
        }

        if (loadData.LoadStartingGeo && loadData.SceneData is WorldData)
            yield return LoadGeoCoroutine(loadData.QueuedGeoData);

        // ===== POST-LOADING PHASE =====

        iGSM.ChangeMainGameState(loadData.SceneData.DefaultMainGameState);
        iGSM.ChangeLoadState(LoadState.PostLoading);
        eventBuilder.SetLoadState(LoadState.PostLoading);
        OnSceneLoading?.Invoke(eventBuilder.CreateSceneLoadingEventData());
        waitUntilFrameTimeStabilize.ResetTimeoutTimer();
        
        yield return waitUntilFrameTimeStabilize;

        waitUntilLoadingPageDone.PrepareConditions(UIAnimType.Close);
        OnFrameTimeStabilized?.Invoke(eventBuilder.CreateSceneLoadingEventData());

        while (!closeAnimationDoneFlag) yield return null;

        currentSceneData = loadingSceneData;
        eventBuilder.SetSceneData(currentSceneData);

        if (currentSceneData is WorldData worldData)
        {
            worldScenesHandler.SetWorldData(worldData);
        }

        loadingSceneData = null;

        iGSM.ChangeLoadState(LoadState.Done);
        eventBuilder.SetLoadState(LoadState.Done);
        OnSceneCompleteLoad?.Invoke(eventBuilder.CreateSceneLoadingEventData());
        
        yield return waitUntilLoadingPageDone;

        OnSceneCompleteLoadPageDone?.Invoke(eventBuilder.CreateSceneLoadingEventData());

        loadCoroutine = null;
    }

    IEnumerator LoadGeoCoroutine(GeoData geo,
                                 bool displayLoadingPage = false)
    {
        GameSceneServiceEventsBuilder geoEventBuilder = new();

        if (geo == null)
        {
            LogUtilities.LogWarning("The geo GameObject being loaded is null. Stopping geo loading.", GetType().Name);
            yield break;
        }

        waitUntilFrameTimeStabilize.PrepareYieldInstruction(iGSM.PerformanceTracker.AverageFrameTime);
        waitUntilFrameTimeStabilize.ResetTimeoutTimer();

        if (displayLoadingPage)
        {
            closeAnimationDoneFlag = false;
            waitUntilLoadingPageDone.PrepareConditions(UIAnimType.Open);
        }

        iGSM.ChangeGeoLoadState(GeoLoadState.GeoPreLoading);
        geoEventBuilder.SetSceneData(worldScenesHandler.CurrentWorldData)
                  .SetGeoLoadState(GeoLoadState.GeoPreLoading);

        OnGeoLoading?.Invoke(geoEventBuilder.CreateGeoLoadingEventData());


        if (displayLoadingPage)
            yield return waitUntilLoadingPageDone;

        AsyncOperationHandle<GameObject> geoHandle = worldScenesHandler.LoadGeo(geo);

        iGSM.ChangeGeoLoadState(GeoLoadState.GeoLoading);
        geoEventBuilder.SetGeoLoadState(GeoLoadState.GeoLoading);
        OnGeoLoading?.Invoke(geoEventBuilder.CreateGeoLoadingEventData());

        while (!geoHandle.IsDone) yield return null;

        if (geoHandle.Status == AsyncOperationStatus.Succeeded)
        {
            // worldScenesHandler.TrackLoadedGeo();
        }
 
        iGSM.ChangeGeoLoadState(GeoLoadState.GeoPostLoading);
        geoEventBuilder.SetGeoLoadState(GeoLoadState.GeoPostLoading);
        OnGeoLoading?.Invoke(geoEventBuilder.CreateGeoLoadingEventData());


        if (displayLoadingPage)
        {
            yield return waitUntilFrameTimeStabilize;

            waitUntilLoadingPageDone.PrepareConditions(UIAnimType.Close);

            geoEventBuilder.SetSceneData(loadingSceneData != null ? loadingSceneData : currentSceneData)
                      .SetLoadState(LoadState.PostLoading)
                      .SetPageToFrontload(null);

            OnFrameTimeStabilized?.Invoke(geoEventBuilder.CreateSceneLoadingEventData());

            while (!closeAnimationDoneFlag) yield return null;

            yield return waitUntilLoadingPageDone;
        }

        iGSM.ChangeGeoLoadState(GeoLoadState.Done);
        geoEventBuilder.SetGeoLoadState(GeoLoadState.Done);
        OnGeoLoading?.Invoke(geoEventBuilder.CreateGeoLoadingEventData());
    }
    #endregion
}