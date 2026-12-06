public readonly struct GeoLoadingEventData
{
    public WorldData WorldData { get;}
    public GeoLoadState GeoLoadState { get; }
    public GeoData GeoData { get; }

    public GeoLoadingEventData(WorldData worldData,
                               GeoLoadState geoLoadState,
                               GeoData geoData = null)
    {
        WorldData = worldData;
        GeoLoadState = geoLoadState;
        GeoData = geoData;
    }
}