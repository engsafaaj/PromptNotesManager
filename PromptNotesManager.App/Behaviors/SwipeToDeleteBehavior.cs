using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace PromptNotesManager.Behaviors;

// Swipe-to-delete + tap-to-open behaviour for prompt cards.
//
// Why this owns the tap too: when the card was wrapped in a Button, the
// Button captured the mouse on press and re-routed all mouse events to
// itself, so the swipe handlers on the inner Border never saw the move
// events that should trigger the swipe. We replace that wrapper by
// reading taps and drags from the same Border.
//
// Usage:
//   <Border behaviors:Swipe.Command="{Binding DeleteCommand}"
//           behaviors:Swipe.ClickCommand="{Binding OpenCommand}"
//           behaviors:Swipe.CommandParameter="{Binding}" />
//
// Visuals while dragging: the Border translates with the pointer and
// fades toward 0. On release, past the trigger distance it animates
// off-screen and the delete command fires; otherwise it snaps back. A
// release with no significant drag invokes the click command instead
// (cards still navigate to details when clicked, the way they did
// before).
//
// Child controls inside the card (Star / Pin / Copy buttons) are
// detected by walking the visual tree from the original event source,
// and bypass the swipe entirely so their own clicks behave normally.
public static class Swipe
{
    private const double TriggerDistance = 90.0;
    private const double SwipeStartSlop  = 8.0;
    private const double MaxSwipeAlpha   = 220.0;

    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.RegisterAttached(
            "Command",
            typeof(System.Windows.Input.ICommand),
            typeof(Swipe),
            new PropertyMetadata(null, OnCommandChanged));

    public static readonly DependencyProperty ClickCommandProperty =
        DependencyProperty.RegisterAttached(
            "ClickCommand",
            typeof(System.Windows.Input.ICommand),
            typeof(Swipe));

    public static readonly DependencyProperty CommandParameterProperty =
        DependencyProperty.RegisterAttached(
            "CommandParameter",
            typeof(object),
            typeof(Swipe));

    public static void SetCommand(DependencyObject o, System.Windows.Input.ICommand v) =>
        o.SetValue(CommandProperty, v);
    public static System.Windows.Input.ICommand GetCommand(DependencyObject o) =>
        (System.Windows.Input.ICommand)o.GetValue(CommandProperty);

    public static void SetClickCommand(DependencyObject o, System.Windows.Input.ICommand v) =>
        o.SetValue(ClickCommandProperty, v);
    public static System.Windows.Input.ICommand GetClickCommand(DependencyObject o) =>
        (System.Windows.Input.ICommand)o.GetValue(ClickCommandProperty);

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
        // Always detach first so re-binding doesn't double-subscribe.
        fe.PreviewMouseLeftButtonDown -= OnDown;
        fe.PreviewMouseMove           -= OnMove;
        fe.PreviewMouseLeftButtonUp   -= OnUp;
        fe.LostMouseCapture           -= OnLostCapture;

        if (e.NewValue is null) return;

        fe.PreviewMouseLeftButtonDown += OnDown;
        fe.PreviewMouseMove           += OnMove;
        fe.PreviewMouseLeftButtonUp   += OnUp;
        fe.LostMouseCapture           += OnLostCapture;

        // Each card needs its own TranslateTransform; reusing the style
        // setter would mean every card shares one instance.
        if (fe.RenderTransform is not TranslateTransform)
            fe.RenderTransform = new TranslateTransform();
    }

    private static void OnDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;

        // A click that originated on a nested Button (Star / Pin / Copy)
        // belongs to that button — don't intercept it for swipe.
        if (e.OriginalSource is DependencyObject src && IsDescendantOfButton(src, fe))
            return;

        var pos = e.GetPosition(fe);
        fe.SetValue(StateProperty, new SwipeState
        {
            Down    = true,
            StartX  = pos.X,
            StartY  = pos.Y,
            Captured = false
        });
    }

    private static void OnMove(object sender, MouseEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        if (fe.GetValue(StateProperty) is not SwipeState s || !s.Down) return;
        if (fe.RenderTransform is not TranslateTransform tt) return;

        var p  = e.GetPosition(fe);
        var dx = p.X - s.StartX;
        var dy = p.Y - s.StartY;

        // Only commit to a swipe once horizontal intent dominates vertical
        // motion — otherwise vertical scrolls would feel like aborted swipes.
        if (!s.Captured)
        {
            if (Math.Abs(dx) < SwipeStartSlop || Math.Abs(dy) > Math.Abs(dx)) return;
            s.Captured = true;
            Mouse.Capture(fe, CaptureMode.Element);
        }

        // Stop the animation engine from fighting us if a snap-back is still
        // running from the previous gesture.
        tt.BeginAnimation(TranslateTransform.XProperty, null);
        tt.X = dx;
        fe.Opacity = 1.0 - Math.Min(0.55, Math.Abs(dx) / MaxSwipeAlpha);
        e.Handled = true;
    }

    private static void OnUp(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        if (fe.GetValue(StateProperty) is not SwipeState s || !s.Down) return;

        s.Down = false;
        var wasCaptured = s.Captured;
        if (wasCaptured) fe.ReleaseMouseCapture();
        if (fe.RenderTransform is not TranslateTransform tt) { Reset(fe); return; }

        var dx = tt.X;

        if (wasCaptured && Math.Abs(dx) >= TriggerDistance)
        {
            // Swipe past threshold → animate off + fire delete.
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
            e.Handled = true;
            return;
        }

        if (wasCaptured)
        {
            // Drag was started but didn't reach threshold → snap back, suppress click.
            var anim = new DoubleAnimation(tt.X, 0, TimeSpan.FromMilliseconds(180))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            tt.BeginAnimation(TranslateTransform.XProperty, anim);
            fe.BeginAnimation(UIElement.OpacityProperty,
                new DoubleAnimation(fe.Opacity, 1, TimeSpan.FromMilliseconds(180)));
            e.Handled = true;
            return;
        }

        // Plain tap — fire click command if the release is still over the card.
        var clickCmd = GetClickCommand(fe);
        if (clickCmd is null) return;
        var pos = e.GetPosition(fe);
        var inside = pos.X >= 0 && pos.Y >= 0 && pos.X <= fe.ActualWidth && pos.Y <= fe.ActualHeight;
        if (!inside) return;
        var prm2 = GetCommandParameter(fe) ?? fe.DataContext;
        if (clickCmd.CanExecute(prm2)) clickCmd.Execute(prm2);
        e.Handled = true;
    }

    private static void OnLostCapture(object sender, MouseEventArgs e)
    {
        // If capture is yanked away (e.g. user Alt-Tabs mid-drag), snap back so
        // the card isn't left half-swiped.
        if (sender is not FrameworkElement fe) return;
        if (fe.GetValue(StateProperty) is not SwipeState s) return;
        if (!s.Captured) return;
        s.Down = false;
        s.Captured = false;
        if (fe.RenderTransform is TranslateTransform tt && Math.Abs(tt.X) > 0.01)
        {
            var anim = new DoubleAnimation(tt.X, 0, TimeSpan.FromMilliseconds(160))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            tt.BeginAnimation(TranslateTransform.XProperty, anim);
        }
        fe.BeginAnimation(UIElement.OpacityProperty,
            new DoubleAnimation(fe.Opacity, 1, TimeSpan.FromMilliseconds(160)));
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

    private static bool IsDescendantOfButton(DependencyObject child, FrameworkElement root)
    {
        var current = child;
        while (current is not null && current != root)
        {
            if (current is ButtonBase) return true;
            current = VisualTreeHelper.GetParent(current)
                      ?? LogicalTreeHelper.GetParent(current);
        }
        return false;
    }

    private sealed class SwipeState
    {
        public bool Down;
        public double StartX;
        public double StartY;
        public bool Captured;
    }
}
