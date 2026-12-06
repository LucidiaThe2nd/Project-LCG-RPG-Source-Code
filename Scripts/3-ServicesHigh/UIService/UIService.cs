using UnityEngine;
using System;
using UnityEngine.EventSystems;

public class UIService : MonoService, IUIServiceManageable
{
    [SerializeField] UIServiceSettingsSO uIServiceSettingsSO;

    private IGameService iGS;
    private ISceneServiceManageable iSSM;

    [SerializeField] UIPageHandler uIPageHandler;
    [SerializeField] Canvas loadingUICanvas;
    [SerializeField] Canvas persistentCanvas;
    [SerializeField] EventSystem eventSystem;

    #region Interface Implementation Properties
    public Canvas LoadingUICanvas => loadingUICanvas;
    public Canvas PersistentCanvas => persistentCanvas;
    public UIPageHandler UIPageHandler => uIPageHandler;
    public UIServiceSettingsSO UIServiceSettingsSO => uIServiceSettingsSO;
    public event Action<AnimationDoneData> OnDonePlaying
    {
        add => uIPageHandler.OnDonePlaying += value;
        remove => uIPageHandler.OnDonePlaying -= value;
    }
    #endregion

    #region Unity Methods
    protected virtual void Awake()
    {
        if (!GameServices.IsServiceRegistered<IUIService>())
        {
            GameServices.Register<IUIService>(this);
            GameServices.Register<IUIServiceManageable>(this);
            RegisterAdditionalServiceInterfaces();
            serviceRegistered = true;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        iGS = GameServices.Get<IGameService>();
        iSSM = GameServices.Get<ISceneServiceManageable>();

        uIPageHandler = new(this, iSSM, iGS);

        SubEvents();

        InstantiateLoadingPages();
    }

    protected virtual void OnDestroy()
    {
        if (serviceRegistered)
        {
            UnsubEvents();

            UnregisterAdditionalServiceInterfaces();
            GameServices.Unregister<IUIService>();
            GameServices.Unregister<IUIServiceManageable>();
            serviceRegistered = false;

            uIPageHandler.DestroyClass();
        }
    }
    #endregion

    #region Event Subscription
    protected virtual void SubEvents()
    {
        iGS.OnEnterMainGameState += HandleEnterLoadState;
        iSSM.OnSceneLoading += HandleOnSceneLoading;
    }

    protected virtual void UnsubEvents()
    {
        iGS.OnEnterMainGameState -= HandleEnterLoadState;
        iSSM.OnSceneLoading -= HandleOnSceneLoading;
    }
    #endregion

    #region Event Callbacks
    protected void HandleOnSceneLoading(SceneLoadingEventData data)
    {
        if (data.LoadState == LoadState.PostLoading)
        {
            EventSystem[] eventSystems = FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (var eventSys in eventSystems)
            {
                if (eventSys == eventSystem) continue;

                Destroy(eventSys.gameObject);
            }
        }
    }

    protected void HandleEnterLoadState(EnumMainGameState state)
    {
        if (state == EnumMainGameState.InGame)
        {
            foreach (GameObject persistentPageObj in uIServiceSettingsSO.InGamePersistentPagePrefabs)
            {
                if (persistentPageObj == null) continue;

                Instantiate(persistentPageObj);
            }
        }
    }

    #endregion

    protected virtual void RegisterAdditionalServiceInterfaces() { }

    protected virtual void UnregisterAdditionalServiceInterfaces() { }

    void InstantiateLoadingPages()
    {
        foreach (GameObject obj in uIServiceSettingsSO.LoadingPagePrefabs)
        {
            if (obj == null) continue;

            Instantiate(obj);
        }
    }

    #region Interface Implementation Methods
    // UI Page Handler
    public void OpenPage(UIPageSO data) => uIPageHandler.OpenPage(data);
    public void CloseTopPage() => uIPageHandler.CloseTopPage();
    public void OpenLoadingPage(UIPageSO loadingPage) => uIPageHandler.OpenLoadingPage(loadingPage);
    public void CloseLoadingPage() => uIPageHandler.CloseLoadingPage();
    public void RegisterPage(UIPage page) => uIPageHandler.RegisterPage(page);
    public void UnregisterPage(UIPage page) => uIPageHandler.UnregisterPage(page);
    public void PrepareLoadingPage(UIPageSO loadingPage) => uIPageHandler.PrepareLoadingPage(loadingPage);
    public void SendDonePlayingEvent(AnimationDoneData animationDoneData) => uIPageHandler.SendDonePlayingEvent(animationDoneData);
    public void PingAnimationDone() => uIPageHandler.PingAnimationDone();
    #endregion
}