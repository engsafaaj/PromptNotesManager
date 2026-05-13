using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace PromptNotesManager.Behaviors;

// Adds swipe-to-delete to any FrameworkElement (used on prompt cards).
// Attach Swipe.Command to a command; when the user drags more than the
// trigger distance on the X axis and releases, the command fires.
//
//   <Border behaviors:Swipe.Command="{Binding DeleteCommand}"
//           behaviors:Swipe.CommandParameter="{Binding}" />
//
// Visually, while dragging:
//   - Element translates with the pointer.
//   - Opacity fades toward 0 as it nears the trigger threshold.
// On release:
//   - Past threshold → animates off-screen, fires command.
//   - Below threshold → snaps back to centre.
public static class Swipe
{
    private const double TriggerDistance = 110.0;
    private const double MaxSwipeAlpha   = 220.0;

    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.RegisterAttached(
            "Command",
            typeof(System.Windows.Input.ICommand),
            typeof(Swipe),
            new PropertyMetadata(null, OnCommandChanged));

    public static readonly DependencyProperty CommandParameterProperty =
        DependencyProperty.RegisterAttached(
            "CommandParameter",
            typeof(object),
            typeof(Swipe));

    public static void SetCommand(DependencyObject o, System.Windows.Input.ICommand v) =>
        o.SetValue(CommandProperty, v);
    public static System.Windows.Input.ICommand GetCommand(DependencyObject o) =>
        (System.Windows.Input.ICommand)o.GetValue(CommandProperty);

    public static void SetCommandParameter(DependencyObject o, object v) =>
        o.SetValue(CommandParameterProperty, v);
    public static object GetCommandParameter(DependencyObject o) =>
        o.GetValue(CommandParameterProperty);

    private static readonly DependencyProperty StateProperty =
        DependencyProperty.RegisterAttached(
            "State", typeof(SwipeState), typeof(Swipe));

    private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not FrameworkElement fe) return;
        if (e.NewValue is null)
        {
            fe.PreviewMouseLeftButtonDown -= OnDown;
            fe.PreviewMouseMove           -= OnMove;
            fe.PreviewMouseLeftButtonUp   -= OnUp;
            return;
        }

        fe.PreviewMouseLeftButtonDown += OnDown;
        fe.PreviewMouseMove           += OnMove;
        fe.PreviewMouseLeftButtonUp   += OnUp;

        // Ensure the element has a TranslateTransform we can animate.
        if (fe.RenderTransform is not TranslateTransform)
        {
            fe.RenderTransform = new TranslateTransform();
            fe.RenderTransformOrigin = new Point(0.5, 0.5);
        }
    }

    private static void OnDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        var state = new SwipeState
        {
            Down = true,
            StartX = e.GetPosition(fe).X,
            StartY = e.GetPosition(fe).Y,
            Captured = false
        };
        fe.SetValue(StateProperty, state);
    }

    private static void OnMove(object sender, MouseEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        if (fe.GetValue(StateProperty) is not SwipeState s || !s.Down) return;
        if (fe.RenderTransform is not TranslateTransform tt) return;

        var p = e.GetPosition(fe);
        var dx = p.X - s.StartX;
        var dy = p.Y - s.StartY;

        // Wait until horizontal intent is clear before stealing capture from
        // child buttons (Copy / Star / Pin), so taps still work.
        if (!s.Captured)
        {
            if (Math.Abs(dx) < 12 || Math.Abs(dy) > Math.Abs(dx)) return;
            s.Captured = true;
            fe.CaptureMouse();
            e.Handled = true;
        }

        tt.X = dx;
        fe.Opacity = 1.0 - Math.Min(0.55, Math.Abs(dx) / MaxSwipeAlpha);
    }

    private static void OnUp(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        if (fe.GetValue(StateProperty) is not SwipeState s) return;
        if (!s.Down) return;
        s.Down = false;
        if (s.Captured) fe.ReleaseMouseCapture();
        if (fe.RenderTransform is not TranslateTransform tt) { Reset(fe); return; }

        var dx = tt.X;
        if (Math.Abs(dx) >= TriggerDistance && s.Captured)
        {
            var target = dx > 0 ? fe.ActualWidth + 40 : -(fe.ActualWidth + 40);
            var anim = new DoubleAnimation(dx, target, TimeSpan.FromMilliseconds(180))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };
            anim.Completed += (_, _) =>
            {
                var cmd = GetCommand(fe);
                var prm = GetCommandParameter(fe) ?? fe.DataContext;
                if (cmd is not null && cmd.CanExecute(prm)) cmd.Execute(prm);
                Reset(fe);
            };
            tt.BeginAnimation(TranslateTransform.XProperty, anim);
            fe.BeginAnimation(UIElement.OpacityProperty,
                new DoubleAnimation(fe.Opacity, 0, TimeSpan.FromMilliseconds(180)));
        }
        else
        {
            // Snap back.
            var anim = new DoubleAnimation(tt.X, 0, TimeSpan.FromMilliseconds(180))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            tt.BeginAnimation(TranslateTransform.XProperty, anim);
            fe.BeginAnimation(UIElement.OpacityProperty,
                new DoubleAnimation(fe.Opacity, 1, TimeSpan.FromMilliseconds(180)));
            // Block the click-through to the underlying Button if we
            // captured a horizontal drag.
            if (s.Captured) e.Handled = true;
        }
    }

    private static void Reset(FrameworkElement fe)
    {
        if (fe.RenderTransform is TranslateTransform tt)
        {
            tt.BeginAnimation(TranslateTransform.XProperty, null);
            tt.X = 0;
        }
        fe.BeginAnimation(UIElement.OpacityProperty, null);
        fe.Opacity = 1;
    }

    private sealed class SwipeState
    {
        public bool Down;
        public double StartX;
        public double StartY;
        public bool Captured;
    }
}
