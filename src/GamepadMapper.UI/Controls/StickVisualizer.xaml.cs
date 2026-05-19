using System.Windows;
using System.Windows.Media.Animation;

namespace GamepadMapper.UI.Controls;

public partial class StickVisualizer : System.Windows.Controls.UserControl
{
    public static readonly DependencyProperty XProperty =
        DependencyProperty.Register(nameof(X), typeof(double), typeof(StickVisualizer),
            new PropertyMetadata(0.0, OnPositionChanged));

    public static readonly DependencyProperty YProperty =
        DependencyProperty.Register(nameof(Y), typeof(double), typeof(StickVisualizer),
            new PropertyMetadata(0.0, OnPositionChanged));

    public double X { get => (double)GetValue(XProperty); set => SetValue(XProperty, value); }
    public double Y { get => (double)GetValue(YProperty); set => SetValue(YProperty, value); }

    private const double Radius = 28.0;
    private const double Center = 28.0;

    public StickVisualizer() => InitializeComponent();

    private static void OnPositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is StickVisualizer vis) vis.UpdateDot();
    }

    private void UpdateDot()
    {
        double px = Center + X * Radius;
        double py = Center - Y * Radius;

        var dur = new Duration(TimeSpan.FromMilliseconds(16));
        StickDot.BeginAnimation(System.Windows.Controls.Canvas.LeftProperty, new DoubleAnimation(px, dur));
        StickDot.BeginAnimation(System.Windows.Controls.Canvas.TopProperty,  new DoubleAnimation(py, dur));
    }
}
