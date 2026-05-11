namespace PromptNotesManager.Core.Interfaces;

public interface INavigationService
{
    object? CurrentView { get; }
    event EventHandler? CurrentViewChanged;

    void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : class;
    void NavigateBack();
    bool CanNavigateBack { get; }
}
