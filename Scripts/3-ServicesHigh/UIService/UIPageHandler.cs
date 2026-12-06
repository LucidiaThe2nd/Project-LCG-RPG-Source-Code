using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Class Name: UI Page Handler
// Description: Coordinates registered UI pages with game and scene services.
// Responsibilities:
// - Tracks opened, persistent, and loading pages.
// - Handles page transitions and scene-loading callbacks.
// Interfaces: None

[Serializable]
public class UIPageHandler
{
    #region Fields
    private readonly IGameService iGS;
    private readonly IUIService iUIS;
    private readonly ISceneServiceManageable iSSM;
    private readonly UIServiceSettingsSO uIServiceSettingsSO;

    // String is the UIPageSO PageID and UIPage is the actual page instance in the scene.
    private readonly Dictionary<string, UIPage> registeredPages = new();
    private readonly Dictionary<string, UIPage> persistentInGamePages = new();
    private readonly Dictionary<string, UIPage> loadingPages = new();

    [Header("Page State")]
    [SerializeField] List<UIPage> openedPage = new();
    [SerializeField] UIPage currentLoadingUI;

    private UIPageSO preparedLoadingPage;
    #endregion

    #region Class Events
    // Identifies the animator group, animator, and animation that completed.
    public event Action<AnimationDoneData> OnDonePlaying;
    #endregion

    #region Class Only Properties
    public UIPage SceneDefaultPage => openedPage[0];
    public IReadOnlyDictionary<string, UIPage> RegisteredPages => registeredPages;
    public IReadOnlyDictionary<string, UIPage> LoadingPages => loadingPages;
    #endregion

    // TODO: <Priority = Low> Load loading UI pages into memory asynchronously through
    // Addressables instead of loading them in Awake().

    #region Constructor
    public UIPageHandler(
        IUIService iUIS,
        ISceneServiceManageable iSSM,
        IGameService iGS)
    {
        this.iGS = iGS;
        this.iUIS = iUIS;
        this.iSSM = iSSM;

        uIServiceSettingsSO = iUIS.UIServiceSettingsSO;

        SubEvents();
    }
    #endregion

    #region Event Subscriptions
    void SubEvents()
    {
        iGS.OnEnterMainGameState += HandleEnterMainGameState;

        iSSM.OnSceneLoading += HandleSceneLoading;
        iSSM.OnFrameTimeStabilized += HandleFrameTimeStabilized;
        iSSM.OnSceneCompleteLoad += HandleSceneCompleteLoad;
        iSSM.OnSceneCompleteLoadPageDone += HandleSceneCompleteLoadPageDone;
    }

    void UnsubEvents()
    {
        iGS.OnEnterMainGameState -= HandleEnterMainGameState;

        iSSM.OnSceneLoading -= HandleSceneLoading;
        iSSM.OnFrameTimeStabilized -= HandleFrameTimeStabilized;
        iSSM.OnSceneCompleteLoad -= HandleSceneCompleteLoad;
        iSSM.OnSceneCompleteLoadPageDone -= HandleSceneCompleteLoadPageDone;
    }
    #endregion

    #region Event Callbacks
    // TODO: <Priority = High> Set up the HUD for dungeon exploration, beginning with
    // the transition into combat. Verify persistent-page spawn, registration, and teardown.
    void HandleEnterMainGameState(EnumMainGameState state)
    {
        switch (state)
        {
            case EnumMainGameState.InGame:
                break;
            case EnumMainGameState.None:
            case EnumMainGameState.Bootstrap:
            case EnumMainGameState.Intro:
            case EnumMainGameState.Title:
            case EnumMainGameState.MainMenu:
                {
                    // Initiate a tear down of all persistent in-game pages when leaving the InGame state.

                    if (persistentInGamePages.Count <= 0) return;

                    KeyValuePair<string, UIPage>[] persistentPagesArray = persistentInGamePages.ToArray();

                    for (int i = persistentPagesArray.Length - 1; i >= 0; i--)
                    {
                        if (persistentPagesArray[i].Value == null) continue;

                        persistentPagesArray[i].Value.SetInteractable(false);
                        persistentPagesArray[i].Value.DisableContentPage();

                        UnityEngine.Object.Destroy(persistentPagesArray[i].Value.gameObject);
                    }
                    break;
                }
            default: break;
        }
    }

    void HandleSceneLoading(SceneLoadingEventData data)
    {
        if (data.LoadState == LoadState.PreLoading)
        {
            for (int i = openedPage.Count - 1; i >= 0; i--)
            {
                if (openedPage[i] == null) continue;

                openedPage[i].SetInteractable(false);
                openedPage[i].HidePage();
            }

            int openedCount = 0;

            foreach (UIPage page in openedPage)
            {
                if (page == null) continue;

                openedCount++;
            }

            if (openedCount <= 0 && preparedLoadingPage != null)
            {
                OpenLoadingPage(preparedLoadingPage);
                preparedLoadingPage = null;
                iSSM.SetAllPagesClosed();
            }
        }
    }

    void HandleFrameTimeStabilized(SceneLoadingEventData data)
    {
        CloseLoadingPage();
    }

    void HandleSceneCompleteLoad(SceneLoadingEventData data)
    {
        SceneData sceneData = data.SceneData;
        if (sceneData.SceneDefaultPage == null) return;

        if (registeredPages.TryGetValue(sceneData.SceneDefaultPage.PageID, out UIPage page))
        {
            if (openedPage.Count == 0)
            {
                openedPage.Add(page);
            }
            else
            {
                for (int i = openedPage.Count - 1; i >= 0; i--)
                {
                    if (i == 0)
                        openedPage[i] = page;
                    else
                        openedPage.RemoveAt(i);
                }
            }
        }
    }

    void HandleSceneCompleteLoadPageDone(SceneLoadingEventData data)
    {
        SceneData sceneData = data.SceneData;
        if (sceneData.SceneDefaultPage == null) return;

        if (registeredPages.TryGetValue(sceneData.SceneDefaultPage.PageID, out UIPage page))
        {
            page.DisplayPage();
        }
    }
    #endregion

    #region Public Methods
    public void DestroyClass()
    {
        UnsubEvents();
    }

    public void OpenPage(UIPageSO data)
    {
        if (openedPage.Count == 0) return;

        if (registeredPages.TryGetValue(data.PageID, out var page))
        {
            UIPage previousPage = openedPage[^1];

            previousPage.SetInteractable(false);
            if (page.OpenPageType == OpenPageType.ClosePreviousPage)
                previousPage.HidePage();

            page.DisplayPage();
            page.SetInteractable(true);
            openedPage.Add(page);
        }
        else
        {
            LogUtilities.LogError($"UIPage ID '{data.PageID}' is not registered in the handler.", GetType().Name);
        }
    }

    public void CloseTopPage()
    {
        if (openedPage.Count < 1)
        {
            LogUtilities.LogError("Cannot close the last entry in the list.", GetType().Name);
            return;
        }
            
        UIPage currentPage = openedPage[^1];
        UIPage previousPage = openedPage[^2];

        currentPage.SetInteractable(false);
        currentPage.HidePage();

        if (currentPage.OpenPageType == OpenPageType.ClosePreviousPage)
            previousPage.DisplayPage();
        previousPage.SetInteractable(true);

        openedPage.RemoveAt(openedPage.Count - 1);
    }

    public void OpenLoadingPage(UIPageSO loadingPage)
    {
        if (loadingPages.TryGetValue(loadingPage.PageID, out var uIPage))
        {
            currentLoadingUI = uIPage;
        }

        currentLoadingUI.DisplayPage();
    }

    public void CloseLoadingPage()
    {
        currentLoadingUI.HidePage();

        currentLoadingUI = null;
    }

    public void RegisterPage(UIPage page)
    {
        if (page.UIPageSO == null)
        {
            LogUtilities.LogError($"UI Page ScriptableObject is missing. It must not be null.", GetType().Name);
            return;
        }

        if (!registeredPages.ContainsKey(page.PageID))
        {
            registeredPages.Add(page.PageID, page);
            LogUtilities.Log($"Registered UIPage: {page.PageID} | Number of registered Pages: {registeredPages.Count}", GetType().Name);

            page.PageRegistered = true;

            page.EnableContentPage();
            page.DisableContentPage();

            switch (page.UIPageType)
            {
                case UIPageType.Loading:
                    loadingPages.Add(page.PageID, page);
                    page.transform.SetParent(iUIS.LoadingUICanvas.transform, false);
                    break;
                case UIPageType.InGameHUD:
                    persistentInGamePages.Add(page.PageID, page);
                    page.transform.SetParent(iUIS.PersistentCanvas.transform, false);
                    break;
            }
        }
        else
        {
            UnityEngine.Object.Destroy(page.gameObject);
            LogUtilities.LogWarning($"Duplicate UIPage Instance: {page.PageID}. Destroying Duplicate.", GetType().Name);
        }
    }

    public void UnregisterPage(UIPage page)
    {
        if (registeredPages.TryGetValue(page.PageID, out var outPage))
        {
            if (!page.PageRegistered) return;

            outPage.PageRegistered = false;

            if (loadingPages.ContainsKey(page.PageID))
                loadingPages.Remove(page.PageID);
            else if (persistentInGamePages.ContainsKey(page.PageID))
                persistentInGamePages.Remove(page.PageID);

            registeredPages.Remove(page.PageID);
            LogUtilities.Log($"Unregistered UIPage: {page.PageID} | Number of registered Pages: {registeredPages.Count}", GetType().Name);
        }
    }

    public void PrepareLoadingPage(UIPageSO loadingPage) => preparedLoadingPage = loadingPage;

    public void PingAnimationDone()
    {
        int totalPages = 0;
        int closedPages = 0;

        foreach (UIPage page in openedPage)
        {
            if (page == null)
            {
                continue;
            }

            totalPages++;
            if (!page.IsOpen)
                closedPages++;
        }

        if (totalPages == closedPages || totalPages == 0 && preparedLoadingPage != null)
        {

            iSSM.SetAllPagesClosed();

            if (preparedLoadingPage != null)
            {
                OpenLoadingPage(preparedLoadingPage);
                preparedLoadingPage = null;
            }
        }
    }

    public void SendDonePlayingEvent(AnimationDoneData animationData)
    {
        OnDonePlaying?.Invoke(animationData);

        if (animationData.SignalsSceneTransitionCloseAnimationDone &&
            animationData.UIAnimType == UIAnimType.Close &&
            !uIServiceSettingsSO.DontSendLoadingPageDoneEvent)
        {
            iSSM.SetCloseAnimationDoneFlag(true);
        }
    }
    #endregion
}
