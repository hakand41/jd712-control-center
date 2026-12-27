using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using JD712Control.Models;
using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;
using NAudio.Wasapi.CoreAudioApi;

namespace JD712Control.Services;

[ComImport, Guid("DF45AEEA-B74A-4B6B-AFAD-2366B6AA012E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IWinAudioMute
{
    [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMuted, ref Guid pguidEventContext);
    [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool pbMuted);
}

internal sealed class HardwareMuteControl
{
    private readonly IWinAudioMute _mute;

    public HardwareMuteControl(IWinAudioMute mute)
    {
        _mute = mute;
    }

    public bool IsMuted
    {
        get
        {
            _mute.GetMute(out var muted);
            return muted;
        }
        set
        {
            var ctx = Guid.Empty;
            _mute.SetMute(value, ref ctx);
        }
    }
}

public sealed class HeadsetHardwareService : IMMNotificationClient, IDisposable
{
    private static readonly Guid KsnodetypeAdc = new("4d837fe0-c555-11d0-8a2b-00a0c9255ac1");
    private static readonly Guid KsnodetypeDac = new("507ae360-c554-11d0-8a2b-00a0c9255ac1");
    private static readonly Guid KsnodetypeSum = new("da441a60-c556-11d0-8a2b-00a0c9255ac1");
    private static readonly Guid KsnodetypeSupermix = new("e573adc0-c555-11d0-8a2b-00a0c9255ac1");
    private static readonly Guid KsnodetypeMux = new("2ceaf780-c556-11d0-8a2b-00a0c9255ac1");
    private static readonly Regex EndpointGuidRegex = new(@"(\{[0-9a-fA-F\-]+\})$", RegexOptions.Compiled);

    private readonly object _sync = new();
    private readonly MMDeviceEnumerator _enumerator = new();

    private MMDevice? _renderDevice;
    private MMDevice? _captureDevice;
    private MMDevice? _hwAdapterDevice;

    private HardwareMuteControl? _sidetoneMute;
    private AudioVolumeLevel? _sidetoneVolume;
    private AudioVolumeLevel? _hwMicVolume;
    private HardwareMuteControl? _hwMicMute;

    private int _balancePercent;
    private bool _disposed;

    public event Action? StateChanged;
    public event Action<string>? RemoteActionDetected;

    private float _lastSpeakerVol = -1f;
    private bool? _lastSpeakerMuted;
    private bool? _lastMicMuted;

    public HeadsetHardwareService()
    {
        _enumerator.RegisterEndpointNotificationCallback(this);
        RefreshDevices();
    }

    public MMDevice? GetRenderDevice()
    {
        lock (_sync)
        {
            return _renderDevice;
        }
    }

    public MMDevice? GetCaptureDevice()
    {
        lock (_sync)
        {
            return _captureDevice;
        }
    }

    public void RefreshDevices()
    {
        lock (_sync)
        {
            DetachDevicesLocked();

            _renderDevice = FindJd712Endpoint(DataFlow.Render);
            _captureDevice = FindJd712Endpoint(DataFlow.Capture);

            if (_renderDevice is not null)
            {
                try
                {
                    var vol = _renderDevice.AudioEndpointVolume;
                    _lastSpeakerVol = vol.MasterVolumeLevelScalar;
                    _lastSpeakerMuted = vol.Mute;
                    vol.OnVolumeNotification += OnRenderVolumeNotification;
                    ReadBalanceFromChannelsLocked();
                }
                catch { }

                DiscoverHardwareTopologyLocked(_renderDevice);
            }

            if (_captureDevice is not null)
            {
                try
                {
                    var micVol = _captureDevice.AudioEndpointVolume;
                    _lastMicMuted = micVol.Mute;
                    micVol.OnVolumeNotification += OnCaptureVolumeNotification;
                }
                catch { }
            }
        }

        StateChanged?.Invoke();
    }

    public HardwareState GetState()
    {
        lock (_sync)
        {
            var state = new HardwareState();

            if (_renderDevice is null && _captureDevice is null)
            {
                state.Connected = false;
                return state;
            }

            state.Connected = true;

            if (_renderDevice is not null)
            {
                state.RenderEndpointId = _renderDevice.ID;
                state.RenderEndpointGuid = ExtractGuid(_renderDevice.ID);
                state.RenderFriendlyName = _renderDevice.FriendlyName;
                var rawModel = Regex.Replace(_renderDevice.DeviceFriendlyName ?? "712", @"^\d+-\s*", "").Trim();
                state.DeviceName = rawModel.Contains("James Donkey", StringComparison.OrdinalIgnoreCase)
                    ? rawModel
                    : $"James Donkey {rawModel}";

                try
                {
                    using var defRender = _enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                    state.IsDefaultRender = string.Equals(defRender.ID, _renderDevice.ID, StringComparison.OrdinalIgnoreCase);
                }
                catch { }

                try
                {
                    var fmt = _renderDevice.AudioClient.MixFormat;
                    state.RenderSampleRate = fmt.SampleRate;
                    state.RenderChannels = fmt.Channels;
                }
                catch { }

                try
                {
                    var vol = _renderDevice.AudioEndpointVolume;
                    state.SpeakerVolumePercent = (int)Math.Round(vol.MasterVolumeLevelScalar * 100f);
                    state.SpeakerMuted = vol.Mute;
                    state.BalancePercent = _balancePercent;
                }
                catch { }
            }

            if (_captureDevice is not null)
            {
                state.CaptureEndpointId = _captureDevice.ID;
                state.CaptureEndpointGuid = ExtractGuid(_captureDevice.ID);
                state.CaptureFriendlyName = _captureDevice.FriendlyName;

                try
                {
                    using var defCapture = _enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);
                    state.IsDefaultCapture = string.Equals(defCapture.ID, _captureDevice.ID, StringComparison.OrdinalIgnoreCase);
                }
                catch { }

                try
                {
                    state.CaptureSampleRate = _captureDevice.AudioClient.MixFormat.SampleRate;
                }
                catch { }

                try
                {
                    var micVol = _captureDevice.AudioEndpointVolume;
                    state.MicVolumePercent = (int)Math.Round(micVol.MasterVolumeLevelScalar * 100f);
                    state.MicMuted = micVol.Mute;
                }
                catch { }
            }

            if (_hwMicVolume is not null)
            {
                try
                {
                    _hwMicVolume.GetLevelRange(0, out var minDb, out var maxDb, out _);
                    state.MicGainMinDb = Math.Round(minDb, 1);
                    state.MicGainMaxDb = Math.Round(maxDb, 1);
                    state.MicGainDb = Math.Round(_hwMicVolume.GetLevel(0), 1);
                }
                catch { }
            }
            else if (_captureDevice is not null)
            {
                try
                {
                    var range = _captureDevice.AudioEndpointVolume.VolumeRange;
                    state.MicGainMinDb = Math.Round(range.MinDecibels, 1);
                    state.MicGainMaxDb = Math.Round(range.MaxDecibels, 1);
                    state.MicGainDb = Math.Round(_captureDevice.AudioEndpointVolume.MasterVolumeLevel, 1);
                }
                catch { }
            }

            if (_sidetoneMute is not null && _sidetoneVolume is not null)
            {
                try
                {
                    state.HasHardwareSidetone = true;
                    state.SidetoneEnabled = !_sidetoneMute.IsMuted;
                    _sidetoneVolume.GetLevelRange(0, out var minDb, out var maxDb, out _);
                    state.SidetoneMinDb = Math.Round(minDb, 1);
                    state.SidetoneMaxDb = Math.Round(maxDb, 1);
                    state.SidetoneGainDb = Math.Round(_sidetoneVolume.GetLevel(0), 1);
                }
                catch
                {
                    state.HasHardwareSidetone = false;
                }
            }

            return state;
        }
    }

    public void SetSpeakerVolume(int percent)
    {
        var clamped = Math.Clamp(percent, 0, 100) / 100f;
        lock (_sync)
        {
            if (_renderDevice is null) return;
            try
            {
                var vol = _renderDevice.AudioEndpointVolume;
                _lastSpeakerVol = clamped;
                ApplyBalancedVolumeLocked(vol, clamped, _balancePercent);
            }
            catch { }
        }
        StateChanged?.Invoke();
    }

    public void SetSpeakerMute(bool muted)
    {
        lock (_sync)
        {
            if (_renderDevice is null) return;
            try
            {
                _lastSpeakerMuted = muted;
                _renderDevice.AudioEndpointVolume.Mute = muted;
            }
            catch { }
        }
        StateChanged?.Invoke();
    }

    public void SetBalance(int balancePercent)
    {
        var clamped = Math.Clamp(balancePercent, -100, 100);
        lock (_sync)
        {
            _balancePercent = clamped;
            if (_renderDevice is null) return;
            try
            {
                var vol = _renderDevice.AudioEndpointVolume;
                var master = vol.MasterVolumeLevelScalar;
                ApplyBalancedVolumeLocked(vol, master, _balancePercent);
            }
            catch { }
        }
        StateChanged?.Invoke();
    }

    public void SetMicVolume(int percent)
    {
        var clamped = Math.Clamp(percent, 0, 100) / 100f;
        lock (_sync)
        {
            if (_captureDevice is null) return;
            try
            {
                _captureDevice.AudioEndpointVolume.MasterVolumeLevelScalar = clamped;
            }
            catch { }
        }
        StateChanged?.Invoke();
    }

    public void SetMicGainDb(double gainDb)
    {
        lock (_sync)
        {
            if (_hwMicVolume is not null)
            {
                try
                {
                    _hwMicVolume.GetLevelRange(0, out var minDb, out var maxDb, out _);
                    var clamped = (float)Math.Clamp(gainDb, minDb, maxDb);
                    _hwMicVolume.SetLevelUniform(clamped);
                }
                catch { }
            }
            else if (_captureDevice is not null)
            {
                try
                {
                    var range = _captureDevice.AudioEndpointVolume.VolumeRange;
                    var clamped = (float)Math.Clamp(gainDb, range.MinDecibels, range.MaxDecibels);
                    _captureDevice.AudioEndpointVolume.MasterVolumeLevel = clamped;
                }
                catch { }
            }
        }
        StateChanged?.Invoke();
    }

    public void SetMicMute(bool muted)
    {
        lock (_sync)
        {
            if (_captureDevice is not null)
            {
                try
                {
                    _lastMicMuted = muted;
                    _captureDevice.AudioEndpointVolume.Mute = muted;
                }
                catch { }
            }

            if (_hwMicMute is not null)
            {
                try { _hwMicMute.IsMuted = muted; } catch { }
            }
        }
        StateChanged?.Invoke();
    }

    public void SetSidetoneEnabled(bool enabled)
    {
        lock (_sync)
        {
            if (_sidetoneMute is null) return;
            try
            {
                _sidetoneMute.IsMuted = !enabled;
            }
            catch { }
        }
        StateChanged?.Invoke();
    }

    public void SetSidetoneGainDb(double gainDb)
    {
        lock (_sync)
        {
            if (_sidetoneVolume is null) return;
            try
            {
                _sidetoneVolume.GetLevelRange(0, out var minDb, out var maxDb, out _);
                var clamped = (float)Math.Clamp(gainDb, minDb, maxDb);
                _sidetoneVolume.SetLevelUniform(clamped);
            }
            catch { }
        }
        StateChanged?.Invoke();
    }

    public float ReadMicPeak()
    {
        lock (_sync)
        {
            if (_captureDevice is null) return 0f;
            try
            {
                return _captureDevice.AudioMeterInformation.MasterPeakValue;
            }
            catch
            {
                return 0f;
            }
        }
    }

    private static void ApplyBalancedVolumeLocked(AudioEndpointVolume vol, float masterScalar, int balancePercent)
    {
        if (vol.Channels.Count >= 2)
        {
            var leftScale = balancePercent > 0 ? 1f - (balancePercent / 100f) : 1f;
            var rightScale = balancePercent < 0 ? 1f + (balancePercent / 100f) : 1f;
            vol.Channels[0].VolumeLevelScalar = Math.Clamp(masterScalar * leftScale, 0f, 1f);
            vol.Channels[1].VolumeLevelScalar = Math.Clamp(masterScalar * rightScale, 0f, 1f);
        }
        else
        {
            vol.MasterVolumeLevelScalar = masterScalar;
        }
    }

    private void ReadBalanceFromChannelsLocked()
    {
        if (_renderDevice is null) return;
        try
        {
            var vol = _renderDevice.AudioEndpointVolume;
            if (vol.Channels.Count >= 2)
            {
                var l = vol.Channels[0].VolumeLevelScalar;
                var r = vol.Channels[1].VolumeLevelScalar;
                var max = Math.Max(l, r);
                if (max > 0.001f)
                {
                    _balancePercent = (int)Math.Round(((r - l) / max) * 100f);
                }
            }
        }
        catch { }
    }

    private MMDevice? FindJd712Endpoint(DataFlow flow)
    {
        MMDevice? fallback = null;
        try
        {
            foreach (var dev in _enumerator.EnumerateAudioEndPoints(flow, DeviceState.Active))
            {
                var isExactUsb = IsJd712UsbHardware(dev);
                if (isExactUsb)
                {
                    fallback?.Dispose();
                    return dev;
                }

                var friendly = dev.DeviceFriendlyName ?? string.Empty;
                if (fallback is null &&
                    (friendly.Equals("712", StringComparison.OrdinalIgnoreCase) ||
                     friendly.Contains("James Donkey", StringComparison.OrdinalIgnoreCase) ||
                     friendly.Contains("712", StringComparison.OrdinalIgnoreCase)))
                {
                    fallback = dev;
                }
                else
                {
                    dev.Dispose();
                }
            }
        }
        catch { }

        return fallback;
    }

    private bool IsJd712UsbHardware(MMDevice dev)
    {
        try
        {
            var topo = dev.DeviceTopology;
            if (topo.ConnectorCount > 0)
            {
                var targetId = topo.GetConnector(0).ConnectedToDeviceId;
                if (!string.IsNullOrEmpty(targetId) &&
                    targetId.Contains("vid_0600", StringComparison.OrdinalIgnoreCase) &&
                    targetId.Contains("pid_2216", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }
        catch { }

        return false;
    }

    private void DiscoverHardwareTopologyLocked(MMDevice renderDevice)
    {
        try
        {
            var topo = renderDevice.DeviceTopology;
            if (topo.ConnectorCount == 0) return;

            var adapterId = topo.GetConnector(0).ConnectedToDeviceId;
            if (string.IsNullOrEmpty(adapterId)) return;

            _hwAdapterDevice = _enumerator.GetDevice(adapterId);
            var hwTopo = _hwAdapterDevice.DeviceTopology;

            var allParts = new Dictionary<uint, Part>();
            var queue = new Queue<Part>();

            for (uint i = 0; i < hwTopo.ConnectorCount; i++)
            {
                var part = hwTopo.GetConnector(i).Part;
                if (allParts.TryAdd(part.LocalId, part))
                {
                    queue.Enqueue(part);
                }
            }

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var next in EnumerateNeighbors(current))
                {
                    if (allParts.TryAdd(next.LocalId, next))
                    {
                        queue.Enqueue(next);
                    }
                }
            }

            var adcPart = allParts.Values.FirstOrDefault(p => p.GetSubType == KsnodetypeAdc);
            if (adcPart is null) return;

            // Each outgoing branch from the ADC goes either to Capture (Mux) or to Sidetone (SuperMix/Sum/DAC).
            var outgoing = adcPart.PartsOutgoing;
            for (uint i = 0; i < outgoing.Count; i++)
            {
                var branchStart = outgoing[i];
                var chain = TraceForwardChain(branchStart, 6);

                var goesToSidetone = chain.Any(p =>
                    p.GetSubType == KsnodetypeSum ||
                    p.GetSubType == KsnodetypeSupermix ||
                    p.GetSubType == KsnodetypeDac);

                var goesToCapture = chain.Any(p => p.GetSubType == KsnodetypeMux);

                HardwareMuteControl? branchMute = null;
                AudioVolumeLevel? branchVol = null;

                foreach (var node in chain)
                {
                    branchMute ??= SafeGetMute(node);
                    branchVol ??= SafeGetVolume(node);
                    if (node.GetSubType == KsnodetypeSum || node.GetSubType == KsnodetypeMux)
                    {
                        break;
                    }
                }

                if (goesToSidetone && !goesToCapture)
                {
                    _sidetoneMute = branchMute;
                    _sidetoneVolume = branchVol;
                }
                else if (goesToCapture)
                {
                    _hwMicMute = branchMute;
                    _hwMicVolume = branchVol;
                }
            }
        }
        catch
        {
            _sidetoneMute = null;
            _sidetoneVolume = null;
            _hwMicMute = null;
            _hwMicVolume = null;
        }
    }

    private static IEnumerable<Part> EnumerateNeighbors(Part part)
    {
        PartsList? incoming = null;
        PartsList? outgoing = null;
        try { incoming = part.PartsIncoming; } catch { }
        try { outgoing = part.PartsOutgoing; } catch { }

        if (incoming is not null)
        {
            for (uint i = 0; i < incoming.Count; i++)
            {
                yield return incoming[i];
            }
        }

        if (outgoing is not null)
        {
            for (uint i = 0; i < outgoing.Count; i++)
            {
                yield return outgoing[i];
            }
        }
    }

    private static List<Part> TraceForwardChain(Part start, int maxDepth)
    {
        var result = new List<Part>();
        var seen = new HashSet<uint>();
        var queue = new Queue<(Part Part, int Depth)>();
        queue.Enqueue((start, 0));
        seen.Add(start.LocalId);

        while (queue.Count > 0)
        {
            var (cur, depth) = queue.Dequeue();
            result.Add(cur);
            if (depth >= maxDepth) continue;

            try
            {
                var outs = cur.PartsOutgoing;
                for (uint i = 0; i < outs.Count; i++)
                {
                    var next = outs[i];
                    if (seen.Add(next.LocalId))
                    {
                        queue.Enqueue((next, depth + 1));
                    }
                }
            }
            catch { }
        }

        return result;
    }

    private static HardwareMuteControl? SafeGetMute(Part part)
    {
        try
        {
            var naudioMute = part.AudioMute;
            if (naudioMute is null) return null;
            var field = typeof(AudioMute).GetField("audioMuteInterface", BindingFlags.NonPublic | BindingFlags.Instance);
            var comObj = field?.GetValue(naudioMute);
            if (comObj is IWinAudioMute winMute)
            {
                return new HardwareMuteControl(winMute);
            }
            return null;
        }
        catch
        {
            return null;
        }
    }

    private static AudioVolumeLevel? SafeGetVolume(Part part)
    {
        try { return part.AudioVolumeLevel; } catch { return null; }
    }

    private void OnRenderVolumeNotification(AudioVolumeNotificationData data)
    {
        string? remoteMsg = null;
        lock (_sync)
        {
            if (_lastSpeakerMuted.HasValue && _lastSpeakerMuted.Value != data.Muted)
            {
                remoteMsg = data.Muted ? "Hoparlör Sessize Alındı" : "Hoparlör Sesi Açıldı";
            }
            else if (_lastSpeakerVol >= 0f && Math.Abs(data.MasterVolume - _lastSpeakerVol) > 0.005f)
            {
                remoteMsg = data.MasterVolume > _lastSpeakerVol
                    ? $"Ses Artırıldı ({Math.Round(data.MasterVolume * 100)}%)"
                    : $"Ses Azaltıldı ({Math.Round(data.MasterVolume * 100)}%)";
            }

            _lastSpeakerMuted = data.Muted;
            _lastSpeakerVol = data.MasterVolume;
            ReadBalanceFromChannelsLocked();
        }

        if (remoteMsg is not null) RemoteActionDetected?.Invoke(remoteMsg);
        StateChanged?.Invoke();
    }

    private void OnCaptureVolumeNotification(AudioVolumeNotificationData data)
    {
        string? remoteMsg = null;
        lock (_sync)
        {
            if (_lastMicMuted.HasValue && _lastMicMuted.Value != data.Muted)
            {
                remoteMsg = data.Muted ? "Mikrofon Kapatıldı" : "Mikrofon Açıldı";
            }

            _lastMicMuted = data.Muted;
        }

        if (remoteMsg is not null) RemoteActionDetected?.Invoke(remoteMsg);
        StateChanged?.Invoke();
    }

    private void DetachDevicesLocked()
    {
        if (_renderDevice is not null)
        {
            try { _renderDevice.AudioEndpointVolume.OnVolumeNotification -= OnRenderVolumeNotification; } catch { }
            _renderDevice.Dispose();
            _renderDevice = null;
        }

        if (_captureDevice is not null)
        {
            try { _captureDevice.AudioEndpointVolume.OnVolumeNotification -= OnCaptureVolumeNotification; } catch { }
            _captureDevice.Dispose();
            _captureDevice = null;
        }

        _hwAdapterDevice?.Dispose();
        _hwAdapterDevice = null;
        _sidetoneMute = null;
        _sidetoneVolume = null;
        _hwMicMute = null;
        _hwMicVolume = null;
    }

    private static string ExtractGuid(string endpointId)
    {
        var match = EndpointGuidRegex.Match(endpointId ?? string.Empty);
        return match.Success ? match.Groups[1].Value : string.Empty;
    }

    // IMMNotificationClient callbacks for live hot-plug detection
    public void OnDeviceStateChanged(string deviceId, DeviceState newState) => RefreshDevices();
    public void OnDeviceAdded(string pwstrDeviceId) => RefreshDevices();
    public void OnDeviceRemoved(string deviceId) => RefreshDevices();
    public void OnDefaultDeviceChanged(DataFlow flow, Role role, string defaultDeviceId) => StateChanged?.Invoke();
    public void OnPropertyValueChanged(string pwstrDeviceId, PropertyKey key) { }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        try { _enumerator.UnregisterEndpointNotificationCallback(this); } catch { }
        lock (_sync)
        {
            DetachDevicesLocked();
        }
        _enumerator.Dispose();
    }
}
