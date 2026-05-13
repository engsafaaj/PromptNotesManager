using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Microsoft.Extensions.DependencyInjection;
using PromptNotesManager.Core.Interfaces;

namespace PromptNotesManager.Controls;

public partial class DialogHost : UserControl
{
    private IDialogService? _service;
    private TaskCompletionSource<bool>? _pending;
    private bool _allowBackdropCancel;

    // Path data for the four kinds of icons (stroked).
    private const string IconInfo    = "M12,2 A10,10 0 1,0 12,22 A10,10 0 1,0 12,2 Z M12,8 L12,13 M12,16 L12,16.5";
    private const string IconWarning = "M12,3 L22,20 L2,20 Z M12,10 L12,15 M12,17.5 L12,18";
    private const string IconError   = "M12,2 A10,10 0 1,0 12,22 A10,10 0 1,0 12,2 Z M8,8 L16,16 M16,8 L8,16";
    private const string IconConfirm = "M21,12 A9,9 0 1,1 12,3 M9,12 L11.5,14.5 L16,9.5";

    public DialogHost()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        KeyDown += OnKeyDown;
        Focusable = true;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (App.Services is null) return;
        _service = App.Services.GetRequiredService<IDialogService>();
        _service.DialogRequested += OnDialogRequested;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        if (_service is not null)
            _service.DialogRequested -= OnDialogRequested;
    }

    private void OnDialogRequested(object? sender, DialogShowEventArgs e)
    {
        Dispatcher.Invoke(() => Show(e.Request, e.Completion));
    }

    private void Show(DialogRequest request, TaskCompletionSource<bool> completion)
    {
        // If a dialog is already up, dismiss the previous one as cancelled.
        _pending?.TrySetResult(false);
        _pending = completion;

        TitleText.Text       = request.Title;
        MessageText.Text     = request.Message;
        PrimaryButton.Content = request.PrimaryButton;
        if (!string.IsNullOrEmpty(request.SecondaryButton))
        {
            SecondaryButton.Content = request.SecondaryButton;
            SecondaryButton.Visibility = Visibility.Visible;
            _allowBackdropCancel = true;
        }
        else
        {
            SecondaryButton.Visibility = Visibility.Collapsed;
            _allowBackdropCancel = false;
        }

        ApplyKindStyling(request);

        IsHitTestVisible = true;
        Visibility = Visibility.Visible;

        // Animations: backdrop fade + card scale-in.
        Backdrop.BeginAnimation(OpacityProperty,
            new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(160))
            { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });

        DialogCard.BeginAnimation(OpacityProperty,
            new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180))
            { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });

        var scaleAnim = new DoubleAnimation(0.9, 1.0, TimeSpan.FromMilliseconds(220))
        {
            EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.4 }
        };
        DialogScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
        DialogScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);

        Focus();
        Keyboard.Focus(PrimaryButton);
    }

    private void ApplyKindStyling(DialogRequest r)
    {
        // Pick icon + accent based on kind / destructive flag.
        Brush accent = r.IsDestructive
            ? (Brush)Application.Current.Resources["ErrorBrush"]
            : (Brush)Application.Current.Resources["PrimaryBrush"];

        string geometry = r.Kind switch
        {
            DialogKind.Warning => IconWarning,
            DialogKind.Error   => IconError,
            DialogKind.Confirm => IconConfirm,
            _                  => IconInfo
        };

        IconPath.Data = (Geometry)new GeometryConverter().ConvertFromInvariantString(geometry)!;
        IconPath.Stroke = accent;

        // Recolour primary button if destructive.
        if (r.IsDestructive)
        {
            PrimaryButton.Background = (Brush)Application.Current.Resources["ErrorBrush"];
        }
        else
        {
            // Reset to style-driven brush.
            PrimaryButton.ClearValue(BackgroundProperty);
        }
    }

    private void OnPrimaryClick(object sender, RoutedEventArgs e)  => Complete(true);
    private void OnSecondaryClick(object sender, RoutedEventArgs e) => Complete(false);

    private void OnBackdropClick(object sender, MouseButtonEventArgs e)
    {
        if (_allowBackdropCancel) Complete(false);
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (Visibility != Visibility.Visible) return;
        if (e.Key == Key.Escape && _allowBackdropCancel) { Complete(false); e.Handled = true; }
        else if (e.Key == Key.Enter) { Complete(true); e.Handled = true; }
    }

    private void Complete(bool result)
    {
        var pending = _pending;
        _pending = null;

        var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(140))
        { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn } };
        fadeOut.Completed += (_, _) =>
        {
            Visibility = Visibility.Collapsed;
            IsHitTestVisible = false;
            pending?.TrySetResult(result);
        };
        Backdrop.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(140)));
        DialogCard.BeginAnimation(OpacityProperty, fadeOut);

        var scaleOut = new DoubleAnimation(1.0, 0.92, TimeSpan.FromMilliseconds(140))
        { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn } };
        DialogScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleOut);
        DialogScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleOut);
    }
}
