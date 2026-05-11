namespace PromptNotesManager.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    private bool _isBusy;
    private string? _title;

    public bool IsBusy
    {
        get => _isBusy;
        protected set => SetProperty(ref _isBusy, value);
    }

    public string? Title
    {
        get => _title;
        protected set => SetProperty(ref _title, value);
    }

    public virtual Task InitializeAsync(object? parameter = null) => Task.CompletedTask;
}
