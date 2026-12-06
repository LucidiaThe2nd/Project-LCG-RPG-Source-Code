using UnityEngine;

public class ProjectUIService : UIService, IProjectUIServiceManageable
{
    [SerializeField] SelectedCardHandlerUI selectedCardHandlerUI;

    public SelectedCardHandlerUI SelectedCardHandlerUI
    {
        get
        {
            if (selectedCardHandlerUI == null)
            {
                LogUtilities.LogError($"Cannot get SelectedCardHandlerUI. Reference is null", GetType().Name);
                return null;
            }

            return selectedCardHandlerUI;
        }
    }

    protected override void RegisterAdditionalServiceInterfaces()
    {
        GameServices.Register<IProjectUIService>(this);
        GameServices.Register<IProjectUIServiceManageable>(this);
    }

    protected override void UnregisterAdditionalServiceInterfaces()
    {
        GameServices.Unregister<IProjectUIService>();
        GameServices.Unregister<IProjectUIServiceManageable>();
    }

    public void SetSelectedCardHandler(SelectedCardHandlerUI reference) => selectedCardHandlerUI = reference;
}