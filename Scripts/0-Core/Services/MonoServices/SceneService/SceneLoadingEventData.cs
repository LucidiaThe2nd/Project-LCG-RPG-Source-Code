public readonly struct SceneLoadingEventData
{
    public SceneData SceneData { get; }
    public LoadState LoadState { get; }
    public UIPageSO PageToFrontload { get; }

    public bool OverrideDefaultUIPage => PageToFrontload != null;

    public SceneLoadingEventData(SceneData sceneData,
                                 LoadState loadState,
                                 UIPageSO pageToFrontload)
    {
        SceneData = sceneData;
        LoadState = loadState;

        PageToFrontload = pageToFrontload;
    }
}