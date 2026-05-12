using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using Microsoft.Extensions.DependencyInjection;
using PromptNotesManager.Core.Interfaces;

namespace PromptNotesManager.Controls;

public partial class ToastHost : UserControl
{
    private IToastService? _service;
    private Storyboard? _activeStoryboard;

    public ToastHost()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (App.Services is null) return;
        _service = App.Services.GetRequiredService<IToastService>();
        _service.ToastRequested += OnToastRequested;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        if (_service is not null)
            _service.ToastRequested -= OnToastRequested;
    }

    private void OnToastRequested(object? sender, ToastMessage e)
    {
        Dispatcher.Invoke(() => ShowToast(e.Message, e.Duration));
    }

    private void ShowToast(string text, TimeSpan duration)
    {
        _activeStoryboard?.Stop(ToastBorder);
        ToastText.Text = text;

        var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(160))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        var slideIn = new DoubleAnimation(20, 0, TimeSpan.FromMilliseconds(220))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(220))
        {
            BeginTime = duration,
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };
        var slideOut = new DoubleAnimation(0, 20, TimeSpan.FromMilliseconds(220))
        {
            BeginTime = duration,
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };

        Storyboard.SetTarget(fadeIn,  ToastBorder);
        Storyboard.SetTarget(fadeOut, ToastBorder);
        Storyboard.SetTargetProperty(fadeIn,  new PropertyPath(OpacityProperty));
        Storyboard.SetTargetProperty(fadeOut, new PropertyPath(OpacityProperty));

        Storyboard.SetTarget(slideIn,  ToastBorder);
        Storyboard.SetTarget(slideOut, ToastBorder);
        Storyboard.SetTargetProperty(slideIn,  new PropertyPath("RenderTransform.Y"));
        Storyboard.SetTargetProperty(slideOut, new PropertyPath("RenderTransform.Y"));

        var sb = new Storyboard();
        sb.Children.Add(fadeIn);
        sb.Children.Add(slideIn);
        sb.Children.Add(fadeOut);
        sb.Children.Add(slideOut);

        _activeStoryboard = sb;
        sb.Begin(ToastBorder, true);
    }
}
