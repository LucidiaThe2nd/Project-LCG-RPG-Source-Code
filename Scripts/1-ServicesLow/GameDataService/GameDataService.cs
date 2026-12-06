using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

// Class Name: Game Data Service
// Description: Loads and provides scene data assets through the IDataService contract.
// Responsibilities:
// - Registers and unregisters the IDataService.
// - Loads SceneData assets using the configured Addressables label.
// - Finds loaded scene data by scene name.
// Interfaces: IDataService

public class GameDataService : MonoService, IDataService
{
    [Header("Settings")]
    [SerializeField] DataServiceSettingsSO settings;

    [Header("Addressable Loaded Values")]
    [SerializeField] List<SceneData> sceneDatas = new();

    #region Unity Methods
    private void Awake()
    {
        if (!GameServices.IsServiceRegistered<IDataService>())
        {
            GameServices.Register<IDataService>(this);
            serviceRegistered = true;
        }

        LoadSceneData();
    }

    private void OnDestroy()
    {
        if (serviceRegistered)
        {
            GameServices.Unregister<IDataService>();
            serviceRegistered = false;
        }
    }
    #endregion

    #region Interface Implementation Methods
    public SceneData GetSceneDataByName(string sceneName)
    {
        SceneData data = sceneDatas.FirstOrDefault(sceneData => sceneData.SceneName == sceneName);

        if (data == null)
        {
            // TODO: <Priority = Medium> Replace the missing-asset null fallback and error log
            // with a dedicated scene-data lookup exception.

            LogUtilities.LogError($"Scene Data asset not found: {sceneName}", GetType().Name);
            return null;
        }

        return data;
    }
    #endregion

    #region Addressables Methods
    void LoadSceneData()
    {
        AsyncOperationHandle<IList<SceneData>> sceneLoadHandle = Addressables.LoadAssetsAsync<SceneData>(settings.SceneDataLabel, null);

        var loadedData = sceneLoadHandle.WaitForCompletion();

        if (sceneLoadHandle.Status == AsyncOperationStatus.Succeeded)
        {
            sceneDatas.Clear();

            foreach (SceneData data in loadedData)
            {
                if (data != null)
                    sceneDatas.Add(data);
            }
        }
    }
    #endregion
}