using System.Text.Json.Serialization;

namespace JD712Control.Models;

public sealed class VirtualSpeakerPosition
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public double AngleDeg { get; set; }
    public double Distance { get; set; } = 0.72;
    public double GainDb { get; set; }
}

public sealed class EqPreset
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "Genel";
    public string Description { get; set; } = string.Empty;
    public bool IsBuiltIn { get; set; }
    public double[] Bands { get; set; } = new double[10];
    public double PreampDb { get; set; }
    public double BassBoostDb { get; set; }
    public double ClarityDb { get; set; }
}

public sealed class DspSettings
{
    public bool DspEnabled { get; set; } = true;
    public bool EqEnabled { get; set; } = true;
    public bool AutoPreamp { get; set; } = true;
    public double PreampDb { get; set; }
    public double[] EqBands { get; set; } = new double[10];
    public string ActivePresetId { get; set; } = "flat";

    public double BassBoostDb { get; set; }
    public double ClarityDb { get; set; }
    public double StereoWidth { get; set; } = 1.0;

    public bool SurroundEnabled { get; set; }
    public double SurroundIntensity { get; set; } = 0.72;
    public double SurroundRotationDeg { get; set; }
    public List<VirtualSpeakerPosition> Speakers { get; set; } = CreateDefaultSpeakers();

    public string EnvironmentMode { get; set; } = "none";
    public double EnvironmentMix { get; set; } = 0.35;

    public bool MicDspEnabled { get; set; } = true;
    public bool MicHighPassEnabled { get; set; } = true;
    public int MicHighPassHz { get; set; } = 90;
    public double MicSoftwareBoostDb { get; set; }
    public string MicVoicePreset { get; set; } = "discord";

    public bool MinimizeToTray { get; set; } = true;
    public bool StartWithWindows { get; set; }
    public string Language { get; set; } = "tr";

    public List<EqPreset> CustomPresets { get; set; } = new();

    public static List<VirtualSpeakerPosition> CreateDefaultSpeakers() => new()
    {
        new() { Id = "FL",  Label = "Ön Sol",     AngleDeg = -30,  Distance = 0.75, GainDb = 0 },
        new() { Id = "C",   Label = "Merkez",     AngleDeg = 0,    Distance = 0.72, GainDb = 0 },
        new() { Id = "FR",  Label = "Ön Sağ",     AngleDeg = 30,   Distance = 0.75, GainDb = 0 },
        new() { Id = "SR",  Label = "Yan Sağ",    AngleDeg = 90,   Distance = 0.78, GainDb = 0 },
        new() { Id = "RR",  Label = "Arka Sağ",   AngleDeg = 135,  Distance = 0.80, GainDb = 0 },
        new() { Id = "RL",  Label = "Arka Sol",   AngleDeg = -135, Distance = 0.80, GainDb = 0 },
        new() { Id = "SL",  Label = "Yan Sol",    AngleDeg = -90,  Distance = 0.78, GainDb = 0 },
        new() { Id = "LFE", Label = "Subwoofer",  AngleDeg = 180,  Distance = 0.65, GainDb = 0 }
    };
}

public sealed class HardwareState
{
    public bool Connected { get; set; }
    public string DeviceName { get; set; } = "James Donkey 712";
    public string UsbId { get; set; } = "VID_0600 & PID_2216";
    public string RenderEndpointId { get; set; } = string.Empty;
    public string RenderEndpointGuid { get; set; } = string.Empty;
    public string RenderFriendlyName { get; set; } = string.Empty;
    public string CaptureEndpointId { get; set; } = string.Empty;
    public string CaptureEndpointGuid { get; set; } = string.Empty;
    public string CaptureFriendlyName { get; set; } = string.Empty;

    public bool IsDefaultRender { get; set; }
    public bool IsDefaultCapture { get; set; }

    public int RenderSampleRate { get; set; } = 48000;
    public int RenderChannels { get; set; } = 2;
    public int CaptureSampleRate { get; set; } = 48000;

    public int SpeakerVolumePercent { get; set; } = 100;
    public bool SpeakerMuted { get; set; }
    public int BalancePercent { get; set; } // -100 (left) .. 0 (center) .. +100 (right)

    public int MicVolumePercent { get; set; } = 100;
    public double MicGainDb { get; set; } = 31.0;
    public double MicGainMinDb { get; set; }
    public double MicGainMaxDb { get; set; } = 31.0;
    public bool MicMuted { get; set; }

    public bool HasHardwareSidetone { get; set; }
    public bool SidetoneEnabled { get; set; }
    public double SidetoneGainDb { get; set; }
    public double SidetoneMinDb { get; set; }
    public double SidetoneMaxDb { get; set; } = 31.0;
}

public sealed class ApoStatus
{
    public bool Installed { get; set; }
    public bool RenderHooked { get; set; }
    public bool CaptureHooked { get; set; }
    public bool ConfigWritable { get; set; }
    public string InstallPath { get; set; } = string.Empty;
    public string ConfigPath { get; set; } = string.Empty;
    public string LastAppliedSummary { get; set; } = string.Empty;
    public string? LastError { get; set; }
    public string DownloadUrl { get; set; } = "https://sourceforge.net/projects/equalizerapo/files/latest/download";
    public string ProjectUrl { get; set; } = "https://sourceforge.net/projects/equalizerapo/";
}

public sealed class MeterFrame
{
    public float PeakLeft { get; set; }
    public float PeakRight { get; set; }
    public float MicPeak { get; set; }
    public float[] Spectrum { get; set; } = new float[24];
}

public sealed class AppSnapshot
{
    public HardwareState Hardware { get; set; } = new();
    public DspSettings Dsp { get; set; } = new();
    public ApoStatus Apo { get; set; } = new();
    public List<EqPreset> BuiltInPresets { get; set; } = BuiltInPresetCatalog.All;
    public string? LastRemoteButton { get; set; }
}

public static class BuiltInPresetCatalog
{
    public static readonly int[] Frequencies = { 31, 62, 125, 250, 500, 1000, 2000, 4000, 8000, 16000 };

    public static List<EqPreset> All => new()
    {
        new()
        {
            Id = "flat",
            Name = "Dengeli (Flat)",
            Category = "Genel",
            Description = "Müdahalesiz nötr stüdyo frekans eğrisi",
            IsBuiltIn = true,
            Bands = new double[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            BassBoostDb = 0,
            ClarityDb = 0
        },
        new()
        {
            Id = "jd712_clean",
            Name = "JD 712 Temiz Denge",
            Category = "Özel",
            Description = "712 sürücülerindeki boğuk alt-orta frekansı temizler, tizleri dengeler",
            IsBuiltIn = true,
            Bands = new double[] { 1.5, 1.0, -1.5, -3.0, -1.0, 1.5, 2.5, 2.0, 1.0, 1.5 },
            BassBoostDb = 0,
            ClarityDb = 1.5
        },
        new()
        {
            Id = "fps_footsteps",
            Name = "FPS Ayak Sesi",
            Category = "Oyun",
            Description = "Valorant, CS2 ve PUBG için patlamaları bastırır, ayak seslerini öne çıkarır",
            IsBuiltIn = true,
            Bands = new double[] { -4.0, -3.5, -2.5, -1.5, 0.5, 2.5, 5.0, 6.0, 4.0, 1.5 },
            BassBoostDb = 0,
            ClarityDb = 3.0
        },
        new()
        {
            Id = "rpg_immersion",
            Name = "Hikaye / Açık Dünya",
            Category = "Oyun",
            Description = "Zengin sinematik bas, derin sahne ve net diyaloglar",
            IsBuiltIn = true,
            Bands = new double[] { 3.5, 4.0, 2.5, -1.0, 0.0, 1.0, 2.0, 2.5, 3.0, 2.0 },
            BassBoostDb = 2.0,
            ClarityDb = 1.0
        },
        new()
        {
            Id = "bass_boost",
            Name = "Derin Bass",
            Category = "Müzik",
            Description = "Güçlü alt bas vurgusu ve kontrollü tiz parıltısı",
            IsBuiltIn = true,
            Bands = new double[] { 6.0, 5.5, 3.5, 0.5, -1.5, -0.5, 1.0, 2.0, 2.5, 2.0 },
            BassBoostDb = 3.5,
            ClarityDb = 0
        },
        new()
        {
            Id = "music_vshape",
            Name = "Müzik (Canlı V)",
            Category = "Müzik",
            Description = "Pop, elektronik ve rock parçalar için enerjik ses profili",
            IsBuiltIn = true,
            Bands = new double[] { 3.0, 3.5, 1.5, -1.5, -1.0, 0.5, 2.0, 3.5, 3.5, 2.5 },
            BassBoostDb = 1.0,
            ClarityDb = 1.0
        },
        new()
        {
            Id = "cinema",
            Name = "Sinema & Dizi",
            Category = "Medya",
            Description = "Konuşma netliği yüksek, derin efektli sinema dengesi",
            IsBuiltIn = true,
            Bands = new double[] { 4.0, 3.0, 1.0, -1.0, 1.5, 3.0, 3.5, 2.0, 1.5, 1.0 },
            BassBoostDb = 1.5,
            ClarityDb = 2.0
        },
        new()
        {
            Id = "vocal_podcast",
            Name = "Vokal & Sohbet",
            Category = "Medya",
            Description = "Discord, yayın ve podcast için kristal netliğinde insan sesi",
            IsBuiltIn = true,
            Bands = new double[] { -3.0, -2.5, -2.0, -1.0, 2.0, 3.5, 4.0, 2.5, 0.5, -1.0 },
            BassBoostDb = 0,
            ClarityDb = 2.5
        }
    };
}
