using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Forms = System.Windows.Forms;

namespace ProjectorTarget;

public partial class TargetWindow : Window
{
    private int selected;
    private int displayIndex;
    private bool fullscreen;
    private readonly System.Collections.Generic.List<Point> markers = new();

    public TargetWindow()
    {
        InitializeComponent();
        // Normalized coordinates: four corners and four edge midpoints.
        markers.AddRange(new[] {
            new Point(.08,.08), new Point(.92,.08), new Point(.92,.92), new Point(.08,.92),
            new Point(.50,.08), new Point(.92,.50), new Point(.50,.92), new Point(.08,.50)
        });
    }

    private void OnLoaded(object sender, RoutedEventArgs e) => Draw();
    private void OnCanvasResized(object sender, SizeChangedEventArgs e) => Draw();

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F11) { SetFullscreen(!fullscreen); e.Handled = true; return; }
        if (e.Key == Key.Escape) { SetFullscreen(false); e.Handled = true; return; }
        if (e.Key == Key.S)
        {
            displayIndex = (displayIndex + 1) % Forms.Screen.AllScreens.Length;
            if (fullscreen) PlaceOnDisplay();
            e.Handled = true;
            return;
        }
        if (e.Key >= Key.D1 && e.Key <= Key.D8)
        {
            selected = e.Key - Key.D1;
            Draw(); e.Handled = true; return;
        }
        double dx = 0, dy = 0;
        double step = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? 10 : 1;
        if (e.Key == Key.Left) dx = -step;
        else if (e.Key == Key.Right) dx = step;
        else if (e.Key == Key.Up) dy = -step;
        else if (e.Key == Key.Down) dy = step;
        else return;
        double width = Math.Max(1, TargetCanvas.ActualWidth);
        double height = Math.Max(1, TargetCanvas.ActualHeight);
        var p = markers[selected];
        markers[selected] = new Point(Math.Clamp(p.X + dx/width, 0, 1), Math.Clamp(p.Y + dy/height, 0, 1));
        Draw(); e.Handled = true;
    }

    private void SetFullscreen(bool enable)
    {
        fullscreen = enable;
        if (enable)
        {
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            PlaceOnDisplay();
        }
        else
        {
            WindowState = WindowState.Normal;
            WindowStyle = WindowStyle.SingleBorderWindow;
            ResizeMode = ResizeMode.CanResize;
            Width = 1000; Height = 700;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }
        Draw();
    }

    private void PlaceOnDisplay()
    {
        // Explicit bounds, rather than maximizing, work with multiple monitors.
        var bounds = Forms.Screen.AllScreens[displayIndex].Bounds;
        WindowState = WindowState.Normal;
        Left = bounds.Left; Top = bounds.Top;
        Width = bounds.Width; Height = bounds.Height;
    }

    private void Draw()
    {
        if (TargetCanvas == null) return;
        TargetCanvas.Children.Clear();
        double w = TargetCanvas.ActualWidth, h = TargetCanvas.ActualHeight;
        if (w <= 0 || h <= 0) return;
        for (int i = 0; i < markers.Count; i++)
        {
            double x = markers[i].X*w, y = markers[i].Y*h;
            Brush brush = i == selected ? Brushes.Yellow : Brushes.Lime;
            AddLine(x-18,y,x+18,y,brush);
            AddLine(x,y-18,x,y+18,brush);
            var label = new TextBlock {
                Text = $"{i+1} ({x:0},{y:0})", Foreground = brush,
                Background = Brushes.Black, FontSize = 17
            };
            Canvas.SetLeft(label, Math.Clamp(x+12,0,Math.Max(0,w-130)));
            Canvas.SetTop(label, Math.Clamp(y+12,0,Math.Max(0,h-30)));
            TargetCanvas.Children.Add(label);
        }
    }

    private void AddLine(double x1,double y1,double x2,double y2,Brush color)
    {
        TargetCanvas.Children.Add(new Line {
            X1=x1,Y1=y1,X2=x2,Y2=y2,Stroke=color,StrokeThickness=2
        });
    }
}
