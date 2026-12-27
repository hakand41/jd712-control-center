using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using JD712Control.Models;
using Microsoft.Win32;

namespace JD712Control.Services;

public sealed class EqualizerApoService
{
    private const string EqualizerApoClsid = "{EC1CC9CE-FAED-4822-828A-82A81A6F018F}";
    private const string ManagedConfigFileName = "jd712_control.txt";
    private const string MarkerBegin = "# JD712-CONTROL-BEGIN";
    private const string MarkerEnd = "# JD712-CONTROL-END";

    private readonly ImpulseResponseGenerator _irGenerator;
    private string? _lastError;
    private string _lastSummary = string.Empty;

    public EqualizerApoService(ImpulseResponseGenerator irGenerator)
    {
        _irGenerator = irGenerator;
    }

    public ApoStatus InspectStatus(HardwareState hardware)
    {
        var status = new ApoStatus
        {
            LastError = _lastError,
            LastAppliedSummary = _lastSummary
        };

        var (installPath, configPath) = LocateEqualizerApoPaths();
        if (string.IsNullOrEmpty(installPath))
        {
            status.Installed = false;
            return status;
        }

        status.Installed = true;
        status.InstallPath = installPath;
        status.ConfigPath = configPath;
        status.ConfigWritable = CheckDirectoryWritable(configPath);

        if (!string.IsNullOrEmpty(hardware.RenderEndpointGuid))
        {
            status.RenderHooked = IsEndpointHookedByApo("Render", hardware.RenderEndpointGuid);
        }

        if (!string.IsNullOrEmpty(hardware.CaptureEndpointGuid))
        {
            status.CaptureHooked = IsEndpointHookedByApo("Capture", hardware.CaptureEndpointGuid);
        }

        return status;
    }

    public ApoStatus Apply(DspSettings settings, HardwareState hardware)
    {
        _lastError = null;
        var status = InspectStatus(hardware);

        if (!status.Installed || string.IsNullOrEmpty(status.ConfigPath))
        {
            _lastSummary = "Equalizer APO kurulu değil — donanım kontrolleri aktif";
            status.LastAppliedSummary = _lastSummary;
            return status;
        }

        try
        {
            var renderRate = hardware.RenderSampleRate > 0 ? hardware.RenderSampleRate : 48000;

            if (settings.DspEnabled && settings.SurroundEnabled)
            {
                _irGenerator.GenerateVirtual71Pair(settings, renderRate);
            }

            if (settings.DspEnabled && !string.Equals(settings.EnvironmentMode, "none", StringComparison.OrdinalIgnoreCase))
            {
                _irGenerator.GenerateEnvironmentIr(settings.EnvironmentMode, settings.EnvironmentMix, renderRate);
            }

            var configText = BuildApoConfig(settings, hardware);
            var managedPath = Path.Combine(status.ConfigPath, ManagedConfigFileName);
            File.WriteAllText(managedPath, configText, new UTF8Encoding(false));

            EnsureMainConfigInclude(status.ConfigPath);

            var parts = new List<string>();
            if (!settings.DspEnabled)
            {
                parts.Add("Bypass (Kapalı)");
            }
            else
            {
                if (settings.EqEnabled) parts.Add("10-Bant EQ");
                if (settings.BassBoostDb > 0.1) parts.Add($"Bass +{settings.BassBoostDb:0.0}dB");
                if (settings.SurroundEnabled) parts.Add("Sanal 7.1");
                if (!string.Equals(settings.EnvironmentMode, "none", StringComparison.OrdinalIgnoreCase))
                    parts.Add($"Ortam: {settings.EnvironmentMode}");
                if (settings.MicDspEnabled) parts.Add("Mikrofon DSP");
                if (parts.Count == 0) parts.Add("Düz (Flat)");
            }

            _lastSummary = $"Aktif ({DateTime.Now:HH:mm:ss}) — " + string.Join(" · ", parts);
            status.LastAppliedSummary = _lastSummary;
            status.ConfigWritable = true;
        }
        catch (UnauthorizedAccessException)
        {
            _lastError = "Equalizer APO config klasörüne yazma izni yok. Uygulamayı bir kez Yönetici olarak çalıştırın veya config klasörü izinlerini kontrol edin.";
            status.ConfigWritable = false;
            status.LastError = _lastError;
        }
        catch (Exception ex)
        {
            _lastError = $"DSP yapılandırması yazılamadı: {ex.Message}";
            status.LastError = _lastError;
        }

        return status;
    }

    public bool LaunchConfigurator(HardwareState hardware)
    {
        var status = InspectStatus(hardware);
        if (!status.Installed || string.IsNullOrEmpty(status.InstallPath)) return false;

        var candidates = new[]
        {
            Path.Combine(status.InstallPath, "DeviceSelector.exe"),
            Path.Combine(status.InstallPath, "Configurator.exe")
        };

        var exe = candidates.FirstOrDefault(File.Exists);
        if (exe is null) return false;

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = exe,
                UseShellExecute = true,
                Verb = "runas"
            });
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void OpenDownloadPage()
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://sourceforge.net/projects/equalizerapo/",
                UseShellExecute = true
            });
        }
        catch { }
    }

    private string BuildApoConfig(DspSettings settings, HardwareState hardware)
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine("# Auto-generated by James Donkey 712 Control Center");
        sb.AppendLine($"# Updated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine();

        if (!settings.DspEnabled)
        {
            sb.AppendLine("# Master DSP bypassed");
            return sb.ToString();
        }

        // --- RENDER (SPEAKER) PIPELINE ---
        var renderTarget = !string.IsNullOrEmpty(hardware.RenderEndpointGuid)
            ? hardware.RenderEndpointGuid
            : "712";

        sb.AppendLine($"Device: {renderTarget}");
        sb.AppendLine("Stage: post-mix");
        sb.AppendLine("Channel: L R");

        // Compute safe preamp headroom if AutoPreamp is enabled
        var maxPositiveBoost = 0.0;
        if (settings.EqEnabled)
        {
            foreach (var b in settings.EqBands)
            {
                if (b > maxPositiveBoost) maxPositiveBoost = b;
            }
        }
        maxPositiveBoost += Math.Max(0.0, settings.BassBoostDb) * 0.75;
        maxPositiveBoost += Math.Max(0.0, settings.ClarityDb) * 0.45;

        var totalPreamp = settings.PreampDb;
        if (settings.AutoPreamp && maxPositiveBoost > 0.2)
        {
            totalPreamp -= maxPositiveBoost;
        }
        totalPreamp = Math.Clamp(totalPreamp, -18.0, 12.0);
        sb.AppendLine(string.Format(inv, "Preamp: {0:0.00} dB", totalPreamp));

        // 10-Band Peaking Equalizer
        if (settings.EqEnabled)
        {
            for (var i = 0; i < BuiltInPresetCatalog.Frequencies.Length; i++)
            {
                var gain = Math.Clamp(settings.EqBands[i], -12.0, 12.0);
                if (Math.Abs(gain) >= 0.05)
                {
                    sb.AppendLine(string.Format(
                        inv,
                        "Filter {0}: ON PK Fc {1} Hz Gain {2:0.00} dB Q 1.41",
                        i + 1,
                        BuiltInPresetCatalog.Frequencies[i],
                        gain));
                }
            }
        }

        // Dedicated Low-Shelf Bass Boost
        if (settings.BassBoostDb >= 0.1)
        {
            sb.AppendLine(string.Format(
                inv,
                "Filter 11: ON LSC Fc 80 Hz Gain {0:0.00} dB Q 0.71",
                settings.BassBoostDb));
        }

        // Dedicated Footstep / Vocal Clarity Boost
        if (settings.ClarityDb >= 0.1)
        {
            sb.AppendLine(string.Format(
                inv,
                "Filter 12: ON PK Fc 2800 Hz Gain {0:0.00} dB Q 1.15",
                settings.ClarityDb));
        }

        // Stereo Width (Mid-Side matrix)
        if (Math.Abs(settings.StereoWidth - 1.0) >= 0.02)
        {
            var w = Math.Clamp(settings.StereoWidth, 0.5, 1.5);
            var same = (1.0 + w) * 0.5;
            var cross = (1.0 - w) * 0.5;
            var norm = Math.Max(1.0, Math.Abs(same) + Math.Abs(cross));
            same /= norm;
            cross /= norm;
            sb.AppendLine(string.Format(
                inv,
                "Copy: JD_W_L={0:0.0000}*L+{1:0.0000}*R JD_W_R={1:0.0000}*L+{0:0.0000}*R",
                same, cross));
            sb.AppendLine("Copy: L=JD_W_L R=JD_W_R");
            sb.AppendLine("Channel: L R");
        }

        // Virtual 7.1 Surround + 360° Speaker Shifter (True-Stereo Binaural Convolution)
        if (settings.SurroundEnabled && File.Exists(_irGenerator.SurroundLeftPath) && File.Exists(_irGenerator.SurroundRightPath))
        {
            sb.AppendLine("# Virtual 7.1 Binaural Surround & 360° Speaker Shifter");
            sb.AppendLine("Copy: JD_LL=L JD_LR=L JD_RL=R JD_RR=R");
            sb.AppendLine("Channel: JD_LL JD_LR");
            sb.AppendLine($"Convolution: {_irGenerator.SurroundLeftPath}");
            sb.AppendLine("Channel: JD_RL JD_RR");
            sb.AppendLine($"Convolution: {_irGenerator.SurroundRightPath}");
            sb.AppendLine("Copy: L=JD_LL+JD_RL R=JD_LR+JD_RR");
            sb.AppendLine("Channel: L R");
        }

        // Environment Reverb Convolution
        if (!string.Equals(settings.EnvironmentMode, "none", StringComparison.OrdinalIgnoreCase) &&
            settings.EnvironmentMix > 0.01 &&
            File.Exists(_irGenerator.EnvironmentPath))
        {
            sb.AppendLine($"# Environment Acoustic FX: {settings.EnvironmentMode}");
            sb.AppendLine("Channel: L R");
            sb.AppendLine($"Convolution: {_irGenerator.EnvironmentPath}");
        }

        sb.AppendLine();

        // --- CAPTURE (MICROPHONE) PIPELINE ---
        if (settings.MicDspEnabled && !string.IsNullOrEmpty(hardware.CaptureEndpointGuid))
        {
            sb.AppendLine($"Device: {hardware.CaptureEndpointGuid}");
            sb.AppendLine("Stage: capture");
            sb.AppendLine("Channel: all");

            if (Math.Abs(settings.MicSoftwareBoostDb) >= 0.1)
            {
                sb.AppendLine(string.Format(inv, "Preamp: {0:0.00} dB", settings.MicSoftwareBoostDb));
            }

            if (settings.MicHighPassEnabled)
            {
                sb.AppendLine(string.Format(inv, "Filter 1: ON HPQ Fc {0} Hz Q 0.707", settings.MicHighPassHz));
            }

            switch (settings.MicVoicePreset?.ToLowerInvariant())
            {
                case "discord":
                    // Remove boxiness/mud, lift crisp speech consonants
                    sb.AppendLine("Filter 2: ON PK Fc 280 Hz Gain -2.50 dB Q 1.2");
                    sb.AppendLine("Filter 3: ON PK Fc 3200 Hz Gain 3.00 dB Q 1.1");
                    sb.AppendLine("Filter 4: ON HSC Fc 8000 Hz Gain 1.50 dB Q 0.71");
                    break;
                case "broadcast":
                    // Warm radio chest presence + crisp top end
                    sb.AppendLine("Filter 2: ON PK Fc 145 Hz Gain 3.00 dB Q 1.0");
                    sb.AppendLine("Filter 3: ON PK Fc 350 Hz Gain -3.50 dB Q 1.3");
                    sb.AppendLine("Filter 4: ON PK Fc 4200 Hz Gain 3.50 dB Q 1.1");
                    sb.AppendLine("Filter 5: ON HSC Fc 10000 Hz Gain 2.00 dB Q 0.71");
                    break;
                case "warm":
                    sb.AppendLine("Filter 2: ON PK Fc 180 Hz Gain 2.50 dB Q 0.9");
                    sb.AppendLine("Filter 3: ON PK Fc 5500 Hz Gain -2.00 dB Q 1.2");
                    break;
            }

            sb.AppendLine();
        }

        sb.AppendLine("Device: all");
        return sb.ToString();
    }

    private static void EnsureMainConfigInclude(string configPath)
    {
        var mainPath = Path.Combine(configPath, "config.txt");
        var includeBlock = $"{MarkerBegin}{Environment.NewLine}Include: {ManagedConfigFileName}{Environment.NewLine}{MarkerEnd}";

        if (!File.Exists(mainPath))
        {
            File.WriteAllText(mainPath, includeBlock + Environment.NewLine, new UTF8Encoding(false));
            return;
        }

        var existing = File.ReadAllText(mainPath);
        if (existing.Contains($"Include: {ManagedConfigFileName}", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var updated = existing.TrimEnd() + Environment.NewLine + Environment.NewLine + includeBlock + Environment.NewLine;
        File.WriteAllText(mainPath, updated, new UTF8Encoding(false));
    }

    private static (string InstallPath, string ConfigPath) LocateEqualizerApoPaths()
    {
        try
        {
            using var hklm64 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            using var key = hklm64.OpenSubKey(@"SOFTWARE\EqualizerAPO");
            if (key is not null)
            {
                var install = key.GetValue("InstallPath") as string ?? string.Empty;
                var config = key.GetValue("ConfigPath") as string ?? string.Empty;
                if (!string.IsNullOrEmpty(install) && Directory.Exists(install))
                {
                    if (string.IsNullOrEmpty(config)) config = Path.Combine(install, "config");
                    return (install, config);
                }
            }
        }
        catch { }

        var fallbackInstall = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "EqualizerAPO");
        if (Directory.Exists(fallbackInstall))
        {
            return (fallbackInstall, Path.Combine(fallbackInstall, "config"));
        }

        return (string.Empty, string.Empty);
    }

    private static bool IsEndpointHookedByApo(string flowFolder, string endpointGuid)
    {
        try
        {
            using var hklm64 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);

            // Check Equalizer APO's own Child APOs registry branch first
            using (var childKey = hklm64.OpenSubKey($@"SOFTWARE\EqualizerAPO\Child APOs\{endpointGuid}"))
            {
                if (childKey is not null) return true;
            }

            // Also inspect the endpoint's FxProperties for Equalizer APO CLSID
            var fxPath = $@"SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio\{flowFolder}\{endpointGuid}\FxProperties";
            using var fxKey = hklm64.OpenSubKey(fxPath);
            if (fxKey is null) return false;

            foreach (var name in fxKey.GetValueNames())
            {
                var val = fxKey.GetValue(name);
                if (val is string str && str.Contains(EqualizerApoClsid, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                if (val is string[] arr && arr.Any(s => s.Contains(EqualizerApoClsid, StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }
            }
        }
        catch { }

        return false;
    }

    private static bool CheckDirectoryWritable(string dir)
    {
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return false;
        try
        {
            var probe = Path.Combine(dir, $".jd712_write_test_{Guid.NewGuid():N}.tmp");
            File.WriteAllText(probe, "ok");
            File.Delete(probe);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
