public interface IProjectUIService : IUIService
{
    SelectedCardHandlerUI SelectedCardHandlerUI { get; }
}

public interface IProjectUIServiceManageable : IUIServiceManageable, IProjectUIService
{
    void SetSelectedCardHandler(SelectedCardHandlerUI reference);
}