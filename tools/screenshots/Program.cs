using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using VoiceWithoutBorders.Features.Main;
using VoiceWithoutBorders.Features.Overlay;
using VoiceWithoutBorders.Features.Settings;
using VoiceWithoutBorders.Features.Updates;
using VoiceWithoutBorders.Infrastructure.Updates;
using VoiceWithoutBorders.Localization;

// Renders the real tabs with fake services (no devices, no sockets, no settings file) and composes Store slides.
// Usage: Shots <lang> <outDir> <store|docs>; tools/screenshots/render.ps1 runs every language.
// store: 3840x2160 slides (text from text.json), Store build (no update button). docs: plain English tabs at 1x.
static class Program
{
    const string Font = "Segoe UI Variable Display, Segoe UI";
    const string Icons = "Segoe Fluent Icons, Segoe MDL2 Assets";
    static readonly Brush Accent = new SolidColorBrush(Color.FromRgb(0x26, 0xC6, 0xDA));
    static readonly Brush Soft = new SolidColorBrush(Color.FromRgb(0xD6, 0xE4, 0xF5));
    static readonly Brush Client = new SolidColorBrush(Color.FromRgb(0xF3, 0xF3, 0xF3));
    static string _lang = "en", _out = "", _appIcon = "";

    [STAThread]
    static int Main(string[] args)
    {
        _lang = args[0];
        _out = args[1];
        var store = args[2] == "store";
        _appIcon = System.IO.Path.Combine(AppContext.BaseDirectory, "app.png");
        Directory.CreateDirectory(_out);
        UiLanguage.Apply(_lang);
        var app = new Application { ThemeMode = ThemeMode.Light, ShutdownMode = ShutdownMode.OnExplicitShutdown };
        app.Startup += async (_, _) =>
        {
            try { await Run(store); }
            catch (Exception ex) { Console.Error.WriteLine(ex); Environment.ExitCode = 1; }
            finally { app.Shutdown(); }
        };
        app.Run();
        return Environment.ExitCode;
    }

    static async Task Run(bool store)
    {
        var settings = new AppSettings
        {
            PeerHost = "DESK-PC",
            SharedKey = SharedKeyGenerator.Generate(),
            SystemCaptureDeviceId = "out-speakers",
            MicPlaybackDeviceId = "out-cable",
            AutoConnect = true,
            Language = _lang,
            NoiseGateEnabled = true,
            NoiseGateDb = -50,
            PeerMicVolume = 120,
            PeerSoundVolume = 80,
            StartStopHotkey = new(System.Windows.Input.ModifierKeys.Control | System.Windows.Input.ModifierKeys.Alt, System.Windows.Input.Key.F12),
            PushToTalkHotkey = new(System.Windows.Input.ModifierKeys.Control | System.Windows.Input.ModifierKeys.Alt, System.Windows.Input.Key.Space),
        };
        var streaming = new FakeStreaming();
        var vm = new MainViewModel(streaming, new FakeStore(settings), new FakeDevices(), new FakeStartup(),
            new UpdateViewModel(new FakeChecker(), new FakeInstaller(), streaming, selfUpdates: !store), new FakeDiscovery());
        var window = new MainWindow(vm)
        {
            WindowStartupLocation = WindowStartupLocation.Manual, Left = -32000, Top = -32000,
            ShowActivated = false, ShowInTaskbar = false,
        };
        window.Show();
        var tabs = (TabControl)window.Content;
        var shots = new Dictionary<string, BitmapSource>();
        string[] names = ["stream", "connection", "devices", "audio", "hotkeys", "overlay", "general"];
        double scale = store ? 2 : 1;

        async Task CaptureAll(string state)
        {
            for (var i = 0; i < names.Length; i++)
            {
                tabs.SelectedIndex = i;
                await Settle();
                shots[$"{state}-{names[i]}"] = Framed(window, scale);
            }
        }

        await CaptureAll("idle");
        await vm.StartCommand.ExecuteAsync(null);
        vm.UpdateLinkStatus();
        vm.UpdateLinkStatus();
        await CaptureAll("run");

        var overlayWindow = new OverlayWindow(vm);
        var pill = (FrameworkElement)overlayWindow.Content;
        overlayWindow.Content = null;
        for (var i = 0; i < 40; i++)
            vm.TickOverlay(0.05);
        var pillHost = new Border { Child = pill, DataContext = vm.Overlay };
        var overlayShot = Snap(pillHost, store ? 4 : 1, null);
        window.Close();

        if (!store)
        {
            Save(shots["run-stream"], "stream-tab.png");
            Save(shots["idle-connection"], "connection-tab.png");
            Save(shots["idle-devices"], "devices-tab.png");
            Save(shots["run-audio"], "audio-tab.png");
            Save(shots["run-hotkeys"], "hotkeys-tab.png");
            Save(shots["idle-overlay"], "overlay-tab.png");
            Save(shots["idle-general"], "general-tab.png");
            Save(overlayShot, "overlay.png");
            return;
        }

        var text = JsonDocument.Parse(File.ReadAllText(System.IO.Path.Combine(AppContext.BaseDirectory, "text.json"))).RootElement.GetProperty(_lang);
        var slides = text.GetProperty("slides");
        var diagram = text.GetProperty("diagram").EnumerateArray().Select(e => e.GetString()!).ToArray();
        (string shot, string[] icons, bool pill)[] plan =
        [
            ("run-stream", [], true),
            ("idle-devices", ["", "", ""], false),
            ("idle-connection", ["", "", ""], false),
            ("run-audio", ["", "", ""], false),
            ("run-hotkeys", ["", "", ""], true),
            ("idle-general", ["", "", ""], false),
        ];
        for (var i = 0; i < plan.Length; i++)
        {
            var s = slides[i];
            var chips = s[2].EnumerateArray().Select(e => e.GetString()!).ToArray();
            var slide = Slide(s[0].GetString()!, s[1].GetString()!, chips, plan[i].icons, shots[plan[i].shot],
                plan[i].pill ? overlayShot : null, i == 0 ? diagram : null, i == 3 ? vm.LatencyText : null);
            Save(Snap(slide, 2, new Size(1920, 1080)), $"{i + 1}-{plan[i].shot.Split('-')[1]}.png");
        }
    }

    static async Task Settle()
    {
        for (var i = 0; i < 3; i++)
            await Dispatcher.CurrentDispatcher.InvokeAsync(() => { }, DispatcherPriority.ContextIdle);
        await Task.Delay(150);
    }

    /// <summary>The window's client area under a drawn title bar, as Windows 11 shows it.</summary>
    static BitmapSource Framed(Window window, double scale)
    {
        var root = (FrameworkElement)VisualTreeHelper.GetChild(window, 0);
        var client = Snap(root, scale, null, Client);
        var bar = new DockPanel { Height = 32, Background = Client, LastChildFill = true };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal };
        foreach (var (glyph, dim) in new[] { ("", false), ("", true), ("", false) })
            buttons.Children.Add(new TextBlock
            {
                Text = glyph, FontFamily = new FontFamily(Icons), FontSize = 10, Width = 46, TextAlignment = TextAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center, Foreground = new SolidColorBrush(dim ? Color.FromRgb(0xBB, 0xBB, 0xBB) : Color.FromRgb(0x1A, 0x1A, 0x1A)),
            });
        DockPanel.SetDock(buttons, Dock.Right);
        bar.Children.Add(buttons);
        var title = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(12, 0, 0, 0) };
        title.Children.Add(new Image { Source = new BitmapImage(new Uri(_appIcon)), Width = 16, Height = 16, VerticalAlignment = VerticalAlignment.Center });
        title.Children.Add(new TextBlock { Text = window.Title, FontFamily = new FontFamily("Segoe UI"), FontSize = 12, Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center, FlowDirection = FlowDirection.LeftToRight });
        bar.Children.Add(title);
        var w = root.ActualWidth;
        var stack = new StackPanel { Width = w, FlowDirection = UiLanguage.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight };
        stack.Children.Add(bar);
        stack.Children.Add(new Image { Source = client, Width = w, Height = root.ActualHeight, FlowDirection = FlowDirection.LeftToRight });
        return Snap(stack, scale, new Size(w, 32 + root.ActualHeight));
    }

    static FrameworkElement Slide(string headline, string sub, string[] chips, string[] icons, BitmapSource shot, BitmapSource? pill, string[]? diagram, string? latency = null)
    {
        var rtl = UiLanguage.IsRightToLeft;
        var root = new Grid
        {
            Width = 1920, Height = 1080, ClipToBounds = true,
            FlowDirection = rtl ? FlowDirection.RightToLeft : FlowDirection.LeftToRight,
            Background = new LinearGradientBrush(Color.FromRgb(0x3B, 0x3F, 0xB0), Color.FromRgb(0x00, 0xA8, 0xC4), new Point(0, 0), new Point(1, 1)),
        };
        // Soft glow behind the window.
        root.Children.Add(new Ellipse
        {
            Width = 1100, Height = 1100, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, -60, -180, 0),
            VerticalAlignment = VerticalAlignment.Top, Fill = new RadialGradientBrush(Color.FromArgb(0x55, 0xFF, 0xFF, 0xFF), Color.FromArgb(0, 0xFF, 0xFF, 0xFF)),
        });
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(940) });
        root.ColumnDefinitions.Add(new ColumnDefinition());

        var left = new StackPanel { Margin = new Thickness(120, 0, 40, 0), VerticalAlignment = VerticalAlignment.Center };
        var brand = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 36) };
        brand.Children.Add(new Image { Source = new BitmapImage(new Uri(_appIcon)), Width = 52, Height = 52 });
        brand.Children.Add(new TextBlock { Text = "Voice Without Borders", FontFamily = new FontFamily(Font), FontSize = 30, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White, Opacity = 0.9, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 0, 0) });
        left.Children.Add(brand);
        left.Children.Add(new TextBlock { Text = headline, FontFamily = new FontFamily(Font), FontSize = 76, FontWeight = FontWeights.Bold, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, LineHeight = 88, Effect = Shadow(12, 0.35) });
        left.Children.Add(new TextBlock { Text = sub, FontFamily = new FontFamily(Font), FontSize = 32, Foreground = Soft, TextWrapping = TextWrapping.Wrap, LineHeight = 44, Margin = new Thickness(0, 28, 0, 0) });
        for (var i = 0; i < chips.Length; i++)
            left.Children.Add(Chip(icons[i], chips[i]));
        if (diagram is not null)
            left.Children.Add(Diagram(diagram));
        root.Children.Add(left);

        var display = 860.0 / shot.PixelHeight * (shot.PixelWidth);
        var frame = new Border
        {
            Width = display, Height = 860, CornerRadius = new CornerRadius(10), ClipToBounds = true,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            Effect = Shadow(40, 0.45), Background = Client,
            Child = new Image { Source = shot, Stretch = Stretch.Uniform, FlowDirection = FlowDirection.LeftToRight },
        };
        // Rounded clip for the screenshot itself (Border's corner radius does not clip children).
        frame.Child.Clip = new RectangleGeometry(new Rect(0, 0, display, 860), 10, 10);
        var right = new Grid();
        right.Children.Add(frame);
        if (pill is not null)
        {
            var w = pill.PixelWidth / 4.0 * 2.6;
            right.Children.Add(new Image
            {
                Source = pill, Width = w, FlowDirection = FlowDirection.LeftToRight, Effect = Shadow(24, 0.5),
                HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(-10, 0, 0, 70),
            });
        }
        if (latency is not null)
            right.Children.Add(LatencyCard(latency));
        Grid.SetColumn(right, 1);
        root.Children.Add(right);
        return root;
    }

    /// <summary>Floating stat card: the big number is the last figure of the app's own (localized) latency line.</summary>
    static FrameworkElement LatencyCard(string latency)
    {
        var last = latency.Split(" · ")[^1];
        var number = System.Text.RegularExpressions.Regex.Match(last, @"[≈~]?\s*\d+[^\d]*$").Value.Trim();
        var card = new Border
        {
            CornerRadius = new CornerRadius(18), Background = Brushes.White, Padding = new Thickness(28, 20, 32, 22), Effect = Shadow(36, 0.4),
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(-60, 0, 0, 80),
        };
        var stack = new StackPanel();
        var top = new StackPanel { Orientation = Orientation.Horizontal };
        top.Children.Add(new TextBlock { Text = "", FontFamily = new FontFamily(Icons), FontSize = 40, Foreground = new SolidColorBrush(Color.FromRgb(0x00, 0x8F, 0xA8)), VerticalAlignment = VerticalAlignment.Center });
        top.Children.Add(new TextBlock { Text = number, FontFamily = new FontFamily(Font), FontSize = 60, FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush(Color.FromRgb(0x1A, 0x1F, 0x36)), Margin = new Thickness(16, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        stack.Children.Add(top);
        stack.Children.Add(new TextBlock { Text = latency, FontFamily = new FontFamily(Font), FontSize = 20, Foreground = new SolidColorBrush(Color.FromRgb(0x50, 0x5A, 0x70)), Margin = new Thickness(0, 6, 0, 0) });
        card.Child = stack;
        return card;
    }

    static FrameworkElement Chip(string icon, string text)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 26, 0, 0) };
        row.Children.Add(new Border
        {
            Width = 56, Height = 56, CornerRadius = new CornerRadius(28), Background = new SolidColorBrush(Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(0x66, 0xFF, 0xFF, 0xFF)), BorderThickness = new Thickness(1.5),
            Child = new TextBlock { Text = icon, FontFamily = new FontFamily(Icons), FontSize = 26, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center },
        });
        row.Children.Add(new TextBlock { Text = text, FontFamily = new FontFamily(Font), FontSize = 30, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(22, 0, 0, 0), TextWrapping = TextWrapping.Wrap, MaxWidth = 680 });
        return row;
    }

    /// <summary>Desk PC ⇄ laptop: the microphone goes one way, system sound the other.</summary>
    static FrameworkElement Diagram(string[] t)
    {
        var grid = new Grid { Margin = new Thickness(0, 60, 0, 0), Width = 720, HorizontalAlignment = HorizontalAlignment.Left };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(190) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(190) });
        grid.RowDefinitions.Add(new RowDefinition());
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        FrameworkElement Device(string glyph, string extra, string label)
        {
            var p = new StackPanel();
            var icons = new Grid { Width = 150, Height = 150, HorizontalAlignment = HorizontalAlignment.Center };
            icons.Children.Add(new Border { CornerRadius = new CornerRadius(75), Background = new SolidColorBrush(Color.FromArgb(0x30, 0xFF, 0xFF, 0xFF)), BorderBrush = new SolidColorBrush(Color.FromArgb(0x70, 0xFF, 0xFF, 0xFF)), BorderThickness = new Thickness(2) });
            icons.Children.Add(new TextBlock { Text = glyph, FontFamily = new FontFamily(Icons), FontSize = 68, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
            if (extra.Length > 0)
                icons.Children.Add(new Border
                {
                    Width = 58, Height = 58, CornerRadius = new CornerRadius(29), Background = Accent, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom,
                    Child = new TextBlock { Text = extra, FontFamily = new FontFamily(Icons), FontSize = 28, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center },
                });
            p.Children.Add(icons);
            p.Children.Add(new TextBlock { Text = label, FontFamily = new FontFamily(Font), FontSize = 26, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 0) });
            return p;
        }

        var desk = Device("", "", t[0]);
        var laptop = Device("", "", t[1]);
        Grid.SetColumn(laptop, 2);
        grid.Children.Add(desk);
        grid.Children.Add(laptop);

        var arrows = new StackPanel { VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(10, 30, 10, 0) };
        arrows.Children.Add(Arrow(t[2], "", toRight: true));
        arrows.Children.Add(Arrow(t[3], "", toRight: false));
        Grid.SetColumn(arrows, 1);
        grid.Children.Add(arrows);

        var badge = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 26, 0, 0) };
        badge.Children.Add(new TextBlock { Text = "", FontFamily = new FontFamily(Icons), FontSize = 22, Foreground = Soft, VerticalAlignment = VerticalAlignment.Center });
        badge.Children.Add(new TextBlock { Text = t[4], FontFamily = new FontFamily(Font), FontSize = 24, Foreground = Soft, Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        Grid.SetRow(badge, 1);
        Grid.SetColumnSpan(badge, 3);
        grid.Children.Add(badge);
        return grid;
    }

    static FrameworkElement Arrow(string label, string glyph, bool toRight)
    {
        var p = new StackPanel { Margin = new Thickness(0, 4, 0, 14) };
        var head = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        head.Children.Add(new TextBlock { Text = glyph, FontFamily = new FontFamily(Icons), FontSize = 22, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center });
        head.Children.Add(new TextBlock { Text = label, FontFamily = new FontFamily(Font), FontSize = 24, Foreground = Brushes.White, Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        p.Children.Add(head);
        var line = new Grid { Height = 22, Margin = new Thickness(0, 6, 0, 0) };
        line.Children.Add(new Rectangle { Height = 5, RadiusX = 2.5, RadiusY = 2.5, Fill = Accent, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 6, 0) });
        line.Children.Add(new TextBlock
        {
            Text = toRight ? "" : "", FontFamily = new FontFamily(Icons), FontSize = 22, FontWeight = FontWeights.Bold, Foreground = Accent,
            HorizontalAlignment = toRight ? HorizontalAlignment.Right : HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center,
        });
        p.Children.Add(line);
        return p;
    }

    static DropShadowEffect Shadow(double blur, double opacity) => new() { BlurRadius = blur, ShadowDepth = blur / 4, Direction = 270, Opacity = opacity, Color = Colors.Black };

    static BitmapSource Snap(FrameworkElement el, double scale, Size? size, Brush? background = null)
    {
        if (size is { } s)
        {
            el.Measure(s);
            el.Arrange(new Rect(s));
        }
        else if (el.Parent is null && VisualTreeHelper.GetParent(el) is null)
        {
            el.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            el.Arrange(new Rect(el.DesiredSize));
        }
        el.UpdateLayout();
        var w = size?.Width ?? el.ActualWidth;
        var h = size?.Height ?? el.ActualHeight;
        var rtb = new RenderTargetBitmap((int)Math.Ceiling(w * scale), (int)Math.Ceiling(h * scale), 96 * scale, 96 * scale, PixelFormats.Pbgra32);
        if (background is not null)
        {
            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
                dc.DrawRectangle(background, null, new Rect(0, 0, w, h));
            rtb.Render(dv);
        }
        rtb.Render(el);
        rtb.Freeze();
        return rtb;
    }

    static void Save(BitmapSource image, string name)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using var file = File.Create(System.IO.Path.Combine(_out, name));
        encoder.Save(file);
        Console.WriteLine($"{name} {image.PixelWidth}x{image.PixelHeight}");
    }
}
