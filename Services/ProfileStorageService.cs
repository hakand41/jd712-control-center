using System.IO;
using System.Text.Json;
using JD712Control.Models;
using Microsoft.Win32;

namespace JD712Control.Services;

public sealed class ProfileStorageService
{
    private const string StartupRunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string StartupValueName = "JD712ControlCenter";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public string DataDirectory { get; }
    public string SettingsPath { get; }
    public string ImpulseDirectory { get; }

    public ProfileStorageService()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        DataDirectory = Path.Combine(appData, "JD712Control");
        SettingsPath = Path.Combine(DataDirectory, "settings.json");
        ImpulseDirectory = Path.Combine(DataDirectory, "ir");
        Directory.CreateDirectory(DataDirectory);
        Directory.CreateDirectory(ImpulseDirectory);
    }

    public DspSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                var loaded = JsonSerializer.Deserialize<DspSettings>(json, JsonOptions);
                if (loaded is not null)
                {
                    Normalize(loaded);
                    loaded.StartWithWindows = IsStartupEnabled();
                    return loaded;
                }
            }
        }
        catch
        {
            // Fall back to defaults if the file is unreadable.
        }

        var defaults = new DspSettings { StartWithWindows = IsStartupEnabled() };
        Normalize(defaults);
        return defaults;
    }

    public void Save(DspSettings settings)
    {
        Normalize(settings);
        Directory.CreateDirectory(DataDirectory);
        var json = JsonSerializer.Serialize(settings, JsonOptions);
        File.WriteAllText(SettingsPath, json);
    }

    public bool IsStartupEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(StartupRunKey, false);
            return key?.GetValue(StartupValueName) is string value && !string.IsNullOrWhiteSpace(value);
        }
        catch
        {
            return false;
        }
    }

    public void SetStartupEnabled(bool enable)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(StartupRunKey, true);
            if (key is null) return;

            if (enable)
            {
                var exePath = Environment.ProcessPath;
                if (!string.IsNullOrWhiteSpace(exePath))
                {
                    key.SetValue(StartupValueName, $"\"{exePath}\" --minimized");
                }
            }
            else
            {
                key.DeleteValue(StartupValueName, false);
            }
        }
        catch
        {
            // Ignore registry permission errors cleanly.
        }
    }

    private static void Normalize(DspSettings settings)
    {
        if (settings.EqBands is null || settings.EqBands.Length != 10)
        {
            settings.EqBands = new double[10];
        }

        for (var i = 0; i < 10; i++)
        {
            settings.EqBands[i] = Math.Clamp(settings.EqBands[i], -12.0, 12.0);
        }

        if (settings.Speakers is null || settings.Speakers.Count != 8)
        {
            settings.Speakers = DspSettings.CreateDefaultSpeakers();
        }

        settings.CustomPresets ??= new List<EqPreset>();
        settings.PreampDb = Math.Clamp(settings.PreampDb, -15.0, 12.0);
        settings.BassBoostDb = Math.Clamp(settings.BassBoostDb, 0.0, 12.0);
        settings.ClarityDb = Math.Clamp(settings.ClarityDb, 0.0, 10.0);
        settings.StereoWidth = Math.Clamp(settings.StereoWidth, 0.5, 1.5);
        settings.SurroundIntensity = Math.Clamp(settings.SurroundIntensity, 0.0, 1.0);
        settings.EnvironmentMix = Math.Clamp(settings.EnvironmentMix, 0.0, 1.0);
        settings.MicHighPassHz = Math.Clamp(settings.MicHighPassHz, 40, 200);
        settings.MicSoftwareBoostDb = Math.Clamp(settings.MicSoftwareBoostDb, -12.0, 20.0);
        settings.Language = string.Equals(settings.Language, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr";
    }
}
