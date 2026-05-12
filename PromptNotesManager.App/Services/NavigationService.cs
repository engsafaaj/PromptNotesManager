using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using PromptNotesManager.Core.Interfaces;
using PromptNotesManager.ViewModels;

namespace PromptNotesManager.Services;

public sealed class NavigationService : INavigationService, INotifyPropertyChanged
{
    private readonly IServiceProvider _services;
    private readonly Stack<object> _history = new();
    private object? _currentView;

    public NavigationService(IServiceProvider services)
    {
        _services = services;
    }

    public object? CurrentView
    {
        get => _currentView;
        private set
        {
            if (ReferenceEquals(_currentView, value)) return;
            _currentView = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanNavigateBack));
            CurrentViewChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool CanNavigateBack => _history.Count > 0;
    public event EventHandler? CurrentViewChanged;
    public event PropertyChangedEventHandler? PropertyChanged;

    public void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : class
    {
        var vm = _services.GetRequiredService<TViewModel>();

        if (CurrentView is not null)
            _history.Push(CurrentView);

        CurrentView = vm;

        if (vm is ViewModelBase vmb)
            _ = vmb.InitializeAsync(parameter);
    }

    public void NavigateBack()
    {
        if (!CanNavigateBack) return;
        CurrentView = _history.Pop();
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
