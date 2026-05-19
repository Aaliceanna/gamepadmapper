using WpfColor    = System.Windows.Media.Color;
using WpfBrush    = System.Windows.Media.SolidColorBrush;
using WpfAnim     = System.Windows.Media.Animation.ColorAnimation;
using WpfDuration = System.Windows.Duration;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace GamepadMapper.UI.Controls;

public partial class ButtonBadge : UserControl
{
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(ButtonBadge),
            new PropertyMetadata("", OnLabelChanged));

    public static readonly DependencyProperty IsActiveProperty =
        DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(ButtonBadge),
            new PropertyMetadata(false, OnActiveChanged));

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    private static readonly Color ActiveBg      = Color.FromRgb(0x6C, 0x63, 0xFF);
    private static readonly Color InactiveBg    = Color.FromRgb(0x1C, 0x1C, 0x2E);
    private static readonly Color ActiveBorder  = Color.FromRgb(0x6C, 0x63, 0xFF);
    private static readonly Color InactiveBorder= Color.FromRgb(0x2A, 0x2A, 0x45);

    public ButtonBadge()
    {
        InitializeComponent();
    }

    private static void OnLabelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ButtonBadge b)
            b.BadgeLabel.Text = e.NewValue?.ToString() ?? "";
    }

    private static void OnActiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ButtonBadge b) b.UpdateVisuals((bool)e.NewValue);
    }

    private void UpdateVisuals(bool active)
    {
        var duration = TimeSpan.FromMilliseconds(80);
        var bg       = active ? ActiveBg      : InactiveBg;
        var border   = active ? ActiveBorder  : InactiveBorder;
        var fg       = active ? Colors.White   : Color.FromRgb(0x88, 0x88, 0xA8);

        AnimateBorderBg(BadgeBorder, bg, duration);
        AnimateBorderBorder(BadgeBorder, border, duration);
        AnimateTextFg(BadgeLabel, fg, duration);
    }

    private static void AnimateBorderBg(Border b, Color to, TimeSpan dur)
    {
        var brush = (b.Background as SolidColorBrush)?.Clone() ?? new SolidColorBrush();
        brush.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(to, dur));
        b.Background = brush;
    }

    private static void AnimateBorderBorder(Border b, Color to, TimeSpan dur)
    {
        var brush = (b.BorderBrush as SolidColorBrush)?.Clone() ?? new SolidColorBrush();
        brush.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(to, dur));
        b.BorderBrush = brush;
    }

    private static void AnimateTextFg(TextBlock tb, Color to, TimeSpan dur)
    {
        var brush = (tb.Foreground as SolidColorBrush)?.Clone() ?? new SolidColorBrush();
        brush.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(to, dur));
        tb.Foreground = brush;
    }
}
