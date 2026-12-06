using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneServiceHelper : MonoBehaviour
{
    private ISceneServiceManageable iSSM;
    private IUIServiceManageable iUISM;

    [SerializeField] SceneData sceneDataToLoad;
    [SerializeField] UIPageSO loadingPageToUse;

    private void Awake()
    {
        iSSM = GameServices.Get<ISceneServiceManageable>();
        iUISM = GameServices.Get<IUIServiceManageable>();
    }

    public void B_LoadSceneAsyncSingle()
    {
        new SceneSetupBuilder(iSSM, iUISM)
            .SetLoadSceneMode(LoadSceneMode.Additive)
            .SetSceneData(sceneDataToLoad)
            .SetLoadingPage(loadingPageToUse)
            .SetUnloadPreviousScene()
            .InitiateSceneLoad();
    }
}
