using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;
using JD712Control.Models;
using JD712Control.Services;
using Microsoft.Web.WebView2.Core;

namespace JD712Control;

public partial class MainWindow : Window
{
    private const string VirtualHost = "jd712.app";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly ProfileStorageService _storage;
    private readonly HeadsetHardwareService _hardware;
    private readonly AudioVisualizerService _visualizer;
    private readonly ImpulseResponseGenerator _irGenerator;
    private readonly EqualizerApoService _apo;
    private readonly SoundTestService _soundTest;

    private DspSettings _dspSettings;
    private ApoStatus _apoStatus;
    private string? _lastRemoteAction;

    private readonly DispatcherTimer _meterTimer;
    private readonly DispatcherTimer _dspDebounceTimer;

    private bool _webReady;
    private bool _allowClose;

    public event Action? RequestHideToTray;
    public event Action? RequestExitApp;
    public event Action<string>? TrayStatusUpdated;
    public event Action<string>? LanguageChanged;

    public string CurrentLanguage => _dspSettings.Language;

    public MainWindow()
    {
        InitializeComponent();

        _storage = new ProfileStorageService();
        _dspSettings = _storage.Load();
        _hardware = new HeadsetHardwareService();
        _visualizer = new AudioVisualizerService(_hardware);
        _irGenerator = new ImpulseResponseGenerator(_storage.ImpulseDirectory);
        _apo = new EqualizerApoService(_irGenerator);
        _soundTest = new SoundTestService(_hardware);

        var hw = _hardware.GetState();
        _apoStatus = _apo.Apply(_dspSettings, hw);

        _hardware.StateChanged += OnHardwareStateChanged;
        _hardware.RemoteActionDetected += OnRemoteActionDetected;

        _meterTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        _meterTimer.Tick += OnMeterTick;

        _dspDebounceTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(55) };
        _dspDebounceTimer.Tick += (_, _) =>
        {
            _dspDebounceTimer.Stop();
            CommitDspSettings();
        };

        Loaded += OnLoaded;
        IsVisibleChanged += (_, _) => UpdateMeterTimerState();
        StateChanged += (_, _) =>
        {
            UpdateMeterTimerState();
            PostMessage("windowState", new { maximized = WindowState == WindowState.Maximized });
        };

        UpdateTrayTooltipText(hw);
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        await InitializeWebViewAsync();
        _visualizer.Restart();
        UpdateMeterTimerState();
    }

    private async Task InitializeWebViewAsync()
    {
        try
        {
            var userDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "JD712Control",
                "WebView2");
            Directory.CreateDirectory(userDataFolder);

            var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
            await WebView.EnsureCoreWebView2Async(env);

            var core = WebView.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.IsZoomControlEnabled = false;

            core.AddWebResourceRequestedFilter($"https://{VirtualHost}/*", CoreWebView2WebResourceContext.All);
            core.WebResourceRequested += OnWebResourceRequested;
            core.WebMessageReceived += OnWebMessageReceived;
            core.NavigationCompleted += (_, _) =>
            {
                _webReady = true;
                LoadingOverlay.Visibility = Visibility.Collapsed;
                PushFullSnapshot();
            };

            core.Navigate($"https://{VirtualHost}/index.html");
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(
                $"WebView2 başlatılamadı: {ex.Message}",
                "James Donkey 712 Control Center",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void OnWebResourceRequested(object? sender, CoreWebView2WebResourceRequestedEventArgs e)
    {
        if (!Uri.TryCreate(e.Request.Uri, UriKind.Absolute, out var uri)) return;
        if (!uri.Host.Equals(VirtualHost, StringComparison.OrdinalIgnoreCase)) return;

        var relPath = uri.AbsolutePath.TrimStart('/');
        if (string.IsNullOrEmpty(relPath)) relPath = "index.html";

        var stream = TryOpenAssetStream(relPath);
        if (stream is null)
        {
            e.Response = WebView.CoreWebView2.Environment.CreateWebResourceResponse(
                null, 404, "Not Found", "Content-Type: text/plain");
            return;
        }

        var mime = Path.GetExtension(relPath).ToLowerInvariant() switch
        {
            ".html" => "text/html; charset=utf-8",
            ".css" => "text/css; charset=utf-8",
            ".js" => "application/javascript; charset=utf-8",
            ".svg" => "image/svg+xml",
            ".png" => "image/png",
            ".json" => "application/json",
            _ => "application/octet-stream"
        };

        e.Response = WebView.CoreWebView2.Environment.CreateWebResourceResponse(
            stream, 200, "OK", $"Content-Type: {mime}\r\nCache-Control: no-cache");
    }

    private static Stream? TryOpenAssetStream(string relPath)
    {
        // Prefer local wwwroot next to exe if present, otherwise load from embedded resources.
        var localFile = Path.Combine(AppContext.BaseDirectory, "wwwroot", relPath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(localFile))
        {
            return File.OpenRead(localFile);
        }

        var asm = Assembly.GetExecutingAssembly();
        var resourceSuffix = "wwwroot." + relPath.Replace('/', '.').Replace('\\', '.');
        var resourceName = asm.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith(resourceSuffix, StringComparison.OrdinalIgnoreCase));

        return resourceName is not null ? asm.GetManifestResourceStream(resourceName) : null;
    }

    private void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        try
        {
            using var doc = JsonDocument.Parse(e.WebMessageAsJson);
            var root = doc.RootElement;
            if (!root.TryGetProperty("cmd", out var cmdProp)) return;
            var cmd = cmdProp.GetString() ?? string.Empty;
            var payload = root.TryGetProperty("payload", out var p) ? p : default;

            HandleCommand(cmd, payload);
        }
        catch { }
    }

    private void HandleCommand(string cmd, JsonElement payload)
    {
        switch (cmd)
        {
            case "getState":
                PushFullSnapshot();
                break;

            case "windowMinimize":
                WindowState = WindowState.Minimized;
                break;

            case "windowToggleMaximize":
                WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
                break;

            case "windowClose":
                if (_dspSettings.MinimizeToTray)
                    RequestHideToTray?.Invoke();
                else
                    RequestExitApp?.Invoke();
                break;

            case "windowDragStart":
                try { DragMove(); } catch { }
                break;

            case "setSpeakerVolume":
                if (payload.TryGetProperty("value", out var sv)) _hardware.SetSpeakerVolume(sv.GetInt32());
                break;

            case "setSpeakerMute":
                if (payload.TryGetProperty("value", out var sm)) _hardware.SetSpeakerMute(sm.GetBoolean());
                break;

            case "setBalance":
                if (payload.TryGetProperty("value", out var bal)) _hardware.SetBalance(bal.GetInt32());
                break;

            case "setMicVolume":
                if (payload.TryGetProperty("value", out var mv)) _hardware.SetMicVolume(mv.GetInt32());
                break;

            case "setMicGainDb":
                if (payload.TryGetProperty("value", out var mg)) _hardware.SetMicGainDb(mg.GetDouble());
                break;

            case "setMicMute":
                if (payload.TryGetProperty("value", out var mm)) _hardware.SetMicMute(mm.GetBoolean());
                break;

            case "setSidetoneEnabled":
                if (payload.TryGetProperty("value", out var se)) _hardware.SetSidetoneEnabled(se.GetBoolean());
                break;

            case "setSidetoneGainDb":
                if (payload.TryGetProperty("value", out var sg)) _hardware.SetSidetoneGainDb(sg.GetDouble());
                break;

            case "updateDsp":
                var incoming = JsonSerializer.Deserialize<DspSettings>(payload.GetRawText(), JsonOptions);
                if (incoming is not null)
                {
                    incoming.CustomPresets = _dspSettings.CustomPresets;
                    _dspSettings = incoming;
                    ScheduleDspCommit();
                }
                break;

            case "applyPreset":
                if (payload.TryGetProperty("id", out var pid))
                {
                    ApplyPresetById(pid.GetString() ?? "flat");
                }
                break;

            case "saveCustomPreset":
                if (payload.TryGetProperty("name", out var pname))
                {
                    var name = (pname.GetString() ?? string.Empty).Trim();
                    if (!string.IsNullOrEmpty(name))
                    {
                        SaveCustomPreset(name);
                    }
                }
                break;

            case "deleteCustomPreset":
                if (payload.TryGetProperty("id", out var delId))
                {
                    var id = delId.GetString() ?? string.Empty;
                    _dspSettings.CustomPresets.RemoveAll(x => x.Id == id);
                    if (_dspSettings.ActivePresetId == id) _dspSettings.ActivePresetId = "custom";
                    _storage.Save(_dspSettings);
                    PushFullSnapshot();
                }
                break;

            case "resetSpeakers":
                _dspSettings.Speakers = DspSettings.CreateDefaultSpeakers();
                _dspSettings.SurroundRotationDeg = 0;
                CommitDspSettings();
                PushFullSnapshot();
                break;

            case "playSoundTest":
                var target = payload.TryGetProperty("target", out var t) ? (t.GetString() ?? "360") : "360";
                _soundTest.PlaySpeakerTest(target, _dspSettings.Speakers, _dspSettings.SurroundRotationDeg);
                break;

            case "stopSoundTest":
                _soundTest.Stop();
                break;

            case "refreshDevices":
                _hardware.RefreshDevices();
                _visualizer.Restart();
                CommitDspSettings();
                PushFullSnapshot();
                break;

            case "refreshApoStatus":
                _apoStatus = _apo.Apply(_dspSettings, _hardware.GetState());
                PushFullSnapshot();
                break;

            case "openApoDownload":
                _apo.OpenDownloadPage();
                break;

            case "launchApoConfigurator":
                var ok = _apo.LaunchConfigurator(_hardware.GetState());
                if (!ok) _apo.OpenDownloadPage();
                break;

            case "openWindowsSoundSettings":
                LaunchShell("ms-settings:sound");
                break;

            case "openClassicSoundPanel":
                LaunchShell("mmsys.cpl");
                break;

            case "setMinimizeToTray":
                if (payload.TryGetProperty("value", out var mt))
                {
                    _dspSettings.MinimizeToTray = mt.GetBoolean();
                    _storage.Save(_dspSettings);
                    PushFullSnapshot();
                }
                break;

            case "setStartWithWindows":
                if (payload.TryGetProperty("value", out var sw))
                {
                    var enable = sw.GetBoolean();
                    _storage.SetStartupEnabled(enable);
                    _dspSettings.StartWithWindows = _storage.IsStartupEnabled();
                    _storage.Save(_dspSettings);
                    PushFullSnapshot();
                }
                break;

            case "setLanguage":
                if (payload.TryGetProperty("value", out var langEl))
                {
                    var lang = string.Equals(langEl.GetString(), "en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr";
                    _dspSettings.Language = lang;
                    _storage.Save(_dspSettings);
                    LanguageChanged?.Invoke(lang);
                    UpdateTrayTooltipText(_hardware.GetState());
                    PushFullSnapshot();
                }
                break;
        }
    }

    private void ScheduleDspCommit()
    {
        _dspDebounceTimer.Stop();
        _dspDebounceTimer.Start();
    }

    private void CommitDspSettings()
    {
        _storage.Save(_dspSettings);
        var hw = _hardware.GetState();
        _apoStatus = _apo.Apply(_dspSettings, hw);
        UpdateTrayTooltipText(hw);
        PostMessage("apoStatus", _apoStatus);
    }

    private void ApplyPresetById(string presetId)
    {
        var preset = BuiltInPresetCatalog.All.FirstOrDefault(p => p.Id == presetId)
                     ?? _dspSettings.CustomPresets.FirstOrDefault(p => p.Id == presetId);
        if (preset is null) return;

        _dspSettings.ActivePresetId = preset.Id;
        _dspSettings.EqEnabled = true;
        _dspSettings.EqBands = (double[])preset.Bands.Clone();
        _dspSettings.PreampDb = preset.PreampDb;
        _dspSettings.BassBoostDb = preset.BassBoostDb;
        _dspSettings.ClarityDb = preset.ClarityDb;

        CommitDspSettings();
        PushFullSnapshot();
    }

    private void SaveCustomPreset(string name)
    {
        var id = "custom_" + Guid.NewGuid().ToString("N")[..8];
        _dspSettings.CustomPresets.Add(new EqPreset
        {
            Id = id,
            Name = name,
            Category = "Kullanıcı",
            Description = "Özel kaydedilmiş kullanıcı profili",
            IsBuiltIn = false,
            Bands = (double[])_dspSettings.EqBands.Clone(),
            PreampDb = _dspSettings.PreampDb,
            BassBoostDb = _dspSettings.BassBoostDb,
            ClarityDb = _dspSettings.ClarityDb
        });
        _dspSettings.ActivePresetId = id;
        _storage.Save(_dspSettings);
        PushFullSnapshot();
    }

    // Tray Quick-Action Helpers
    public void ApplyPresetFromTray(string presetId) => Dispatcher.Invoke(() => ApplyPresetById(presetId));

    public void ToggleSurroundFromTray() => Dispatcher.Invoke(() =>
    {
        _dspSettings.SurroundEnabled = !_dspSettings.SurroundEnabled;
        CommitDspSettings();
        PushFullSnapshot();
    });

    public void ToggleSpeakerMuteFromTray() => Dispatcher.Invoke(() =>
    {
        var hw = _hardware.GetState();
        _hardware.SetSpeakerMute(!hw.SpeakerMuted);
    });

    public void ToggleMicMuteFromTray() => Dispatcher.Invoke(() =>
    {
        var hw = _hardware.GetState();
        _hardware.SetMicMute(!hw.MicMuted);
    });

    public void ToggleSidetoneFromTray() => Dispatcher.Invoke(() =>
    {
        var hw = _hardware.GetState();
        if (hw.HasHardwareSidetone) _hardware.SetSidetoneEnabled(!hw.SidetoneEnabled);
    });

    private void OnHardwareStateChanged()
    {
        Dispatcher.BeginInvoke(() =>
        {
            var hw = _hardware.GetState();
            _apoStatus = _apo.InspectStatus(hw);
            UpdateTrayTooltipText(hw);
            PushFullSnapshot();
        });
    }

    private void OnRemoteActionDetected(string action)
    {
        Dispatcher.BeginInvoke(() =>
        {
            _lastRemoteAction = $"{action} ({DateTime.Now:HH:mm:ss})";
            PostMessage("remoteEvent", new { text = _lastRemoteAction });
        });
    }

    private void OnMeterTick(object? sender, EventArgs e)
    {
        if (!_webReady || !IsVisible || WindowState == WindowState.Minimized) return;
        var frame = _visualizer.SampleFrame();
        PostMessage("meter", frame);
    }

    private void UpdateMeterTimerState()
    {
        var shouldRun = IsVisible && WindowState != WindowState.Minimized;
        if (shouldRun && !_meterTimer.IsEnabled) _meterTimer.Start();
        else if (!shouldRun && _meterTimer.IsEnabled) _meterTimer.Stop();
    }

    private void PushFullSnapshot()
    {
        if (!_webReady) return;
        var hw = _hardware.GetState();
        var snap = new AppSnapshot
        {
            Hardware = hw,
            Dsp = _dspSettings,
            Apo = _apoStatus,
            BuiltInPresets = BuiltInPresetCatalog.All,
            LastRemoteButton = _lastRemoteAction
        };
        PostMessage("snapshot", snap);
    }

    private void UpdateTrayTooltipText(HardwareState hw)
    {
        var en = string.Equals(_dspSettings.Language, "en", StringComparison.OrdinalIgnoreCase);
        var status = hw.Connected
            ? (en
                ? $"Connected · Vol {hw.SpeakerVolumePercent}% · 7.1 {(_dspSettings.SurroundEnabled ? "On" : "Off")}"
                : $"Bağlı · Ses {hw.SpeakerVolumePercent}% · 7.1 {(_dspSettings.SurroundEnabled ? "Açık" : "Kapalı")}")
            : (en ? "Headset disconnected" : "Kulaklık bağlı değil");
        TrayStatusUpdated?.Invoke(status);
    }

    private void PostMessage(string type, object data)
    {
        if (!_webReady || WebView.CoreWebView2 is null) return;
        try
        {
            var json = JsonSerializer.Serialize(new { type, data }, JsonOptions);
            WebView.CoreWebView2.PostWebMessageAsJson(json);
        }
        catch { }
    }

    private static void LaunchShell(string target)
    {
        try
        {
            Process.Start(new ProcessStartInfo { FileName = target, UseShellExecute = true });
        }
        catch { }
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (!_allowClose && _dspSettings.MinimizeToTray)
        {
            e.Cancel = true;
            RequestHideToTray?.Invoke();
            return;
        }

        base.OnClosing(e);
    }

    public void ForceClose()
    {
        _allowClose = true;
        _meterTimer.Stop();
        _dspDebounceTimer.Stop();
        _soundTest.Dispose();
        _visualizer.Dispose();
        _hardware.Dispose();
        Close();
    }
}
