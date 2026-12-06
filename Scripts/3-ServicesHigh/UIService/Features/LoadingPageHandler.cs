using UnityEngine;

public class LoadingPageHandler : MonoBehaviour
{
    private IUIServiceManageable iUISM;

    [SerializeField] UIPageSO loadingPageToOpen;

    private void Awake()
    {
        iUISM = GameServices.Get<IUIServiceManageable>();
    }

    public void B_OpenLoadingPage()
    {
        iUISM.OpenLoadingPage(loadingPageToOpen);
    }

    public void B_CloseLoadingPage()
    {
        iUISM.CloseLoadingPage();
    }
}