using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text.Json;
using System.Windows;
using JD712Control.Models;
using JD712Control.Services;
using Forms = System.Windows.Forms;

namespace JD712Control;

public partial class App : System.Windows.Application
{
    private Mutex? _singleInstanceMutex;
    private MainWindow? _mainWindow;
    private Forms.NotifyIcon? _trayIcon;
    private Icon? _generatedIcon;
    private bool _isExiting;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var diagIdx = Array.FindIndex(e.Args, a => a.Equals("--diagnose", StringComparison.OrdinalIgnoreCase));
        if (diagIdx >= 0)
        {
            var outPath = diagIdx + 1 < e.Args.Length ? e.Args[diagIdx + 1] : null;
            RunSelfDiagnostics(outPath);
            Shutdown(0);
            return;
        }

        _singleInstanceMutex = new Mutex(true, "Local\\JamesDonkey712ControlCenter_SingleInstance", out var isNew);
        if (!isNew)
        {
            System.Windows.MessageBox.Show(
                "James Donkey 712 Kontrol Merkezi zaten çalışıyor (sağ alttaki sistem tepsisini kontrol edin).",
                "James Donkey 712 Control Center",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            Shutdown();
            return;
        }

        var startMinimized = e.Args.Any(a => a.Equals("--minimized", StringComparison.OrdinalIgnoreCase));

        _mainWindow = new MainWindow();
        _mainWindow.RequestHideToTray += () => _mainWindow.Hide();
        _mainWindow.RequestExitApp += ExitApplication;
        _mainWindow.TrayStatusUpdated += UpdateTrayTooltip;
        _mainWindow.LanguageChanged += lang => Dispatcher.Invoke(() => RebuildTrayMenu(lang));

        SetupTrayIcon(_mainWindow.CurrentLanguage);

        if (!startMinimized)
        {
            _mainWindow.Show();
        }
    }

    private void SetupTrayIcon(string lang)
    {
        _generatedIcon = CreateBadgeIcon();
        _trayIcon = new Forms.NotifyIcon
        {
            Icon = _generatedIcon,
            Text = lang == "en" ? "JD 712 Control Center" : "JD 712 Kontrol Merkezi",
            Visible = true
        };

        _trayIcon.DoubleClick += (_, _) => ShowMainWindow();
        RebuildTrayMenu(lang);
    }

    private void RebuildTrayMenu(string lang)
    {
        if (_trayIcon is null) return;
        var en = string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase);

        var enPresetNames = new Dictionary<string, string>
        {
            ["flat"] = "Balanced (Flat)",
            ["jd712_clean"] = "JD 712 Clean Balance",
            ["fps_footsteps"] = "FPS Footsteps",
            ["rpg_immersion"] = "RPG / Open World",
            ["bass_boost"] = "Deep Bass",
            ["music_vshape"] = "Music (Vibrant V)",
            ["cinema"] = "Cinema & TV",
            ["vocal_podcast"] = "Vocal & Chat"
        };

        var oldMenu = _trayIcon.ContextMenuStrip;
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add(en ? "Open Control Center" : "Kontrol Merkezini Aç", null, (_, _) => ShowMainWindow());
        menu.Items.Add(new Forms.ToolStripSeparator());

        var presetMenu = new Forms.ToolStripMenuItem(en ? "Quick EQ Preset" : "Hızlı EQ Profili");
        foreach (var preset in Models.BuiltInPresetCatalog.All)
        {
            var pId = preset.Id;
            var label = en && enPresetNames.TryGetValue(pId, out var enName) ? enName : preset.Name;
            presetMenu.DropDownItems.Add(label, null, (_, _) => _mainWindow?.ApplyPresetFromTray(pId));
        }
        menu.Items.Add(presetMenu);

        menu.Items.Add(en ? "Toggle Virtual 7.1" : "Sanal 7.1 Aç / Kapat", null, (_, _) => _mainWindow?.ToggleSurroundFromTray());
        menu.Items.Add(en ? "Mute Speaker" : "Hoparlör Sessiz", null, (_, _) => _mainWindow?.ToggleSpeakerMuteFromTray());
        menu.Items.Add(en ? "Mute Microphone" : "Mikrofon Sessiz", null, (_, _) => _mainWindow?.ToggleMicMuteFromTray());
        menu.Items.Add(en ? "Toggle Sidetone (Mic Monitor)" : "Sidetone (Mikrofonu Dinle)", null, (_, _) => _mainWindow?.ToggleSidetoneFromTray());
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(en ? "Exit" : "Çıkış", null, (_, _) => ExitApplication());

        _trayIcon.ContextMenuStrip = menu;
        oldMenu?.Dispose();
    }

    private void UpdateTrayTooltip(string statusLine)
    {
        if (_trayIcon is null) return;
        var text = $"JD 712 — {statusLine}";
        _trayIcon.Text = text.Length > 63 ? text[..63] : text;
    }

    private void ShowMainWindow()
    {
        if (_mainWindow is null) return;
        if (!_mainWindow.IsVisible)
        {
            _mainWindow.Show();
        }
        if (_mainWindow.WindowState == WindowState.Minimized)
        {
            _mainWindow.WindowState = WindowState.Normal;
        }
        _mainWindow.Activate();
    }

    public void ExitApplication()
    {
        if (_isExiting) return;
        _isExiting = true;

        if (_trayIcon is not null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _trayIcon = null;
        }

        _generatedIcon?.Dispose();
        _generatedIcon = null;

        _mainWindow?.ForceClose();
        _singleInstanceMutex?.ReleaseMutex();
        _singleInstanceMutex?.Dispose();
        Shutdown();
    }

    private static Icon CreateBadgeIcon()
    {
        using var bmp = new Bitmap(32, 32);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        using var bgBrush = new LinearGradientBrush(
            new Rectangle(1, 1, 30, 30),
            Color.FromArgb(255, 24, 30, 42),
            Color.FromArgb(255, 10, 13, 18),
            45f);
        g.FillEllipse(bgBrush, 1, 1, 30, 30);

        using var ringPen = new Pen(Color.FromArgb(255, 245, 158, 11), 2.2f);
        g.DrawEllipse(ringPen, 2, 2, 28, 28);

        using var font = new Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold, GraphicsUnit.Point);
        using var textBrush = new SolidBrush(Color.FromArgb(255, 251, 191, 36));
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString("712", font, textBrush, new RectangleF(0, 1, 32, 31), sf);

        var hIcon = bmp.GetHicon();
        return Icon.FromHandle(hIcon);
    }

    private static void RunSelfDiagnostics(string? outPath)
    {
        var storage = new ProfileStorageService();
        using var hw = new HeadsetHardwareService();
        var hwState = hw.GetState();

        var irGen = new ImpulseResponseGenerator(storage.ImpulseDirectory);
        var dsp = storage.Load();
        var rate = hwState.RenderSampleRate > 0 ? hwState.RenderSampleRate : 48000;
        irGen.GenerateVirtual71Pair(dsp, rate);
        irGen.GenerateEnvironmentIr("concert", 0.35, rate);

        var apo = new EqualizerApoService(irGen);
        var apoStatus = apo.InspectStatus(hwState);

        var report = new
        {
            timestamp = DateTime.Now.ToString("O"),
            hardware = hwState,
            apo = apoStatus,
            irFiles = new
            {
                surroundLBytes = File.Exists(irGen.SurroundLeftPath) ? new FileInfo(irGen.SurroundLeftPath).Length : 0,
                surroundRBytes = File.Exists(irGen.SurroundRightPath) ? new FileInfo(irGen.SurroundRightPath).Length : 0,
                environmentBytes = File.Exists(irGen.EnvironmentPath) ? new FileInfo(irGen.EnvironmentPath).Length : 0
            },
            dataDirectory = storage.DataDirectory
        };

        var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        if (!string.IsNullOrWhiteSpace(outPath))
        {
            File.WriteAllText(outPath, json);
        }
        else
        {
            Console.WriteLine(json);
        }
    }
}
