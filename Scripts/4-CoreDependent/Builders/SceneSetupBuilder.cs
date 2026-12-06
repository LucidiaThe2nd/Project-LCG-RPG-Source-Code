using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SceneSetupBuilder
{   
    private readonly ISceneServiceManageable iSSM;
    private readonly IUIServiceManageable iUISM;

    private SceneData sceneData;
    private UIPageSO loadingPage;
    private LoadSceneMode loadSceneMode = LoadSceneMode.Additive;
    private GeoData geoData;
    private bool unloadPreviousScene;

    /// <summary>
    /// SceneSetupBuilder expects its dependencies to be initialized
    /// </summary>
    public SceneSetupBuilder()
    {
        iSSM = GameServices.Get<ISceneServiceManageable>();
        iUISM = GameServices.Get<IUIServiceManageable>();
    }

    public SceneSetupBuilder(ISceneServiceManageable iSSM, IUIServiceManageable iUISM)
    {
        this.iSSM = iSSM;
        this.iUISM = iUISM;
    }

    public SceneSetupBuilder SetSceneData(SceneData sceneData)
    {
        this.sceneData = sceneData;
        return this;
    }

    public SceneSetupBuilder SetLoadingPage(UIPageSO uIPageSO)
    {
        if (uIPageSO.UIPageType != UIPageType.Loading)
            throw new InvalidLoadingPageException(uIPageSO);

        loadingPage = uIPageSO;
        return this;
    }

    public SceneSetupBuilder SetLoadSceneMode(LoadSceneMode loadSceneMode)
    {
        this.loadSceneMode = loadSceneMode;
        return this;
    }

    public SceneSetupBuilder SetUnloadPreviousScene()
    {
        unloadPreviousScene = true;
        return this;
    }

    public void InitiateSceneLoad()
    {
        if (!IsBuilderValid())
        {
            LogUtilities.LogError(InvalidBuilderMessage(sceneData, loadingPage), GetType().Name);
            return;
        }

        iUISM.PrepareLoadingPage(loadingPage);

        switch (loadSceneMode)
        {
            case LoadSceneMode.Single:
                iSSM.LoadSceneSingleAsync(sceneData);
                break;
            case LoadSceneMode.Additive:
                iSSM.LoadSceneAdditiveAsync(sceneData, unloadPreviousScene);
                break;
        }
    }

    public void TransitionToInGame()
    {
        if (sceneData is not WorldData)
        {
            // Exception later
            LogUtilities.LogError($"{sceneData.SceneName} is not a World Data.", GetType().Name);
            return;
        }

        if (!IsBuilderValid())
        {
            LogUtilities.LogError(InvalidBuilderMessage(sceneData, loadingPage), GetType().Name);
            return;
        }

        iUISM.PrepareLoadingPage(loadingPage);

        iSSM.TransitionToInGame((WorldData)sceneData, geoData);
    }

    bool IsBuilderValid() => sceneData != null && loadingPage != null;

    string InvalidBuilderMessage(SceneData sceneData, UIPageSO loadingPage)
    {
        string sceneDataText = sceneData != null ? sceneData.SceneName : "null";
        string loadingPageText = loadingPage != null ? loadingPage.PageID : "null";
        return $"Builder is invalid. Scene Data is {sceneDataText} and Loading page is {loadingPageText}.";
    }
}