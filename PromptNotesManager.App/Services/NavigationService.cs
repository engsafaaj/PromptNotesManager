using Microsoft.Extensions.DependencyInjection;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.ViewModels;

namespace PromptNotesManager.Services;

public sealed class NavigationService : INavigationService
{
    private readonly IServiceProvider _services;
    private readonly Stack<object> _history = new();

    public NavigationService(IServiceProvider services)
    {
        _services = services;
    }

    public object? CurrentView { get; private set; }
    public bool CanNavigateBack => _history.Count > 0;
    public event EventHandler? CurrentViewChanged;

    public void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : class
    {
        var vm = _services.GetRequiredService<TViewModel>();

        if (CurrentView is not null)
            _history.Push(CurrentView);

        CurrentView = vm;

        if (vm is ViewModelBase vmb)
            _ = vmb.InitializeAsync(parameter);

        CurrentViewChanged?.Invoke(this, EventArgs.Empty);
    }

    public void NavigateBack()
    {
        if (!CanNavigateBack) return;
        CurrentView = _history.Pop();
        CurrentViewChanged?.Invoke(this, EventArgs.Empty);
    }
}
