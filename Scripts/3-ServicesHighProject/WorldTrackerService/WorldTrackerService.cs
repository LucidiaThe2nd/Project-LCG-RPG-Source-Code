using System;
using UnityEngine;

public class WorldTrackerService : MonoService, IWorldTrackerServiceManageable
{
    private ISceneServiceManageable iSSM;

    [SerializeField] WorldData cachedWorldData;

    [SerializeField] GameObject[] cachedEnvironmentObjects;

    #region Unity Methods
    private void Awake()
    {
        if (!GameServices.IsServiceRegistered<IWorldTrackerService>())
        {
            GameServices.Register<IWorldTrackerService>(this);
            GameServices.Register<IWorldTrackerServiceManageable>(this);
            serviceRegistered = true;
        }

        iSSM = GameServices.Get<ISceneServiceManageable>();

        SubEvents();
    }

    private void OnDestroy()
    {
        if (serviceRegistered)
        {
            UnsubEvents();

            GameServices.Unregister<IWorldTrackerService>();
            GameServices.Unregister<IWorldTrackerServiceManageable>();
            serviceRegistered = false;
        }
    }
    #endregion

    #region Event Subscriptions
    void SubEvents()
    {
        iSSM.OnGeoLoading += HandleGeoLoading;
    }

    void UnsubEvents()
    {
        iSSM.OnGeoLoading -= HandleGeoLoading;
    }

    #endregion

    #region Event Callbacks
    void HandleGeoLoading(GeoLoadingEventData data)
    {
        switch (data.GeoLoadState)
        {
            case GeoLoadState.GeoPostLoading:
                {
                    if (cachedWorldData == data.WorldData) return;
                    

                    cachedWorldData = data.WorldData;

                    cachedEnvironmentObjects = cachedWorldData.RootEnvironmentPrefabs;

                    break;
                }
        }

        // throw new NotImplementedException();
    }
    #endregion
}