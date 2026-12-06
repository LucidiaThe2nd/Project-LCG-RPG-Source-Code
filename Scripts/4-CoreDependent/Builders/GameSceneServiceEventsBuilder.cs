public class GameSceneServiceEventsBuilder
{   
    private SceneData sceneData;
    private LoadState loadState;
    private UIPageSO pageToFrontload;

    private GeoLoadState geoLoadState;

    public GameSceneServiceEventsBuilder ResetBuilder()
    {
        sceneData = null;
        loadState = LoadState.Done;
        geoLoadState = GeoLoadState.Done;
        pageToFrontload = null;

        return this;
    }

    public GameSceneServiceEventsBuilder SetSceneData(SceneData value)
    {
        sceneData = value;
        return this;
    }

    public GameSceneServiceEventsBuilder SetLoadState(LoadState value)
    {
        loadState = value;
        return this;
    }

    public GameSceneServiceEventsBuilder SetGeoLoadState(GeoLoadState value)
    {
        geoLoadState = value;
        return this;
    }

    public GameSceneServiceEventsBuilder SetPageToFrontload(UIPageSO value)
    {
        pageToFrontload = value;
        return this;
    }

    public SceneLoadingEventData CreateSceneLoadingEventData()
    {
        return new(sceneData, loadState, pageToFrontload);
    }

    public GeoLoadingEventData CreateGeoLoadingEventData()
    {
        return new(sceneData as WorldData, geoLoadState);
    }
}