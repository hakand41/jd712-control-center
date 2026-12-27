using System.IO;
using JD712Control.Models;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace JD712Control.Services;

public sealed class SoundTestService : IDisposable
{
    private readonly HeadsetHardwareService _hardware;
    private readonly object _sync = new();
    private WasapiOut? _activeOut;
    private CancellationTokenSource? _cts;

    public SoundTestService(HeadsetHardwareService hardware)
    {
        _hardware = hardware;
    }

    public bool PlaySpeakerTest(string targetId, IReadOnlyList<VirtualSpeakerPosition> speakers, double rotationDeg)
    {
        var device = _hardware.GetRenderDevice();
        if (device is null) return false;

        Stop();

        var sampleRate = 48000;
        try { sampleRate = device.AudioClient.MixFormat.SampleRate; } catch { }

        float[] samples;
        if (string.Equals(targetId, "360", StringComparison.OrdinalIgnoreCase))
        {
            samples = SynthesizeOrbit360(sampleRate);
        }
        else if (string.Equals(targetId, "LFE", StringComparison.OrdinalIgnoreCase))
        {
            samples = SynthesizeSubBassPulse(sampleRate);
        }
        else
        {
            var spk = speakers.FirstOrDefault(s => s.Id.Equals(targetId, StringComparison.OrdinalIgnoreCase));
            var angleDeg = spk is not null ? spk.AngleDeg + rotationDeg : 0.0;
            var dist = spk?.Distance ?? 0.75;
            samples = SynthesizeDirectionalChime(sampleRate, angleDeg, dist);
        }

        return PlayStereoBuffer(device, sampleRate, samples);
    }

    public void Stop()
    {
        lock (_sync)
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;

            if (_activeOut is not null)
            {
                try { _activeOut.Stop(); } catch { }
                try { _activeOut.Dispose(); } catch { }
                _activeOut = null;
            }
        }
    }

    private bool PlayStereoBuffer(MMDevice device, int sampleRate, float[] interleavedStereo)
    {
        try
        {
            var bytes = new byte[interleavedStereo.Length * 4];
            Buffer.BlockCopy(interleavedStereo, 0, bytes, 0, bytes.Length);
            var format = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, 2);
            var provider = new RawSourceWaveStream(new MemoryStream(bytes), format);

            var cts = new CancellationTokenSource();
            var output = new WasapiOut(device, AudioClientShareMode.Shared, false, 60);
            output.Init(provider);
            output.PlaybackStopped += (_, _) =>
            {
                lock (_sync)
                {
                    if (_activeOut == output)
                    {
                        try { output.Dispose(); } catch { }
                        _activeOut = null;
                    }
                }
                provider.Dispose();
            };

            lock (_sync)
            {
                _cts = cts;
                _activeOut = output;
            }

            output.Play();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static float[] SynthesizeDirectionalChime(int sampleRate, double angleDeg, double distance)
    {
        var durationSec = 0.72;
        var frames = (int)(sampleRate * durationSec);
        var buf = new float[frames * 2];

        var rad = NormalizeAngleRad(angleDeg);
        var sinA = Math.Sin(rad); // -1 = left, +1 = right
        var cosA = Math.Cos(rad); // +1 = front, -1 = rear

        // Interaural time delay (Woodworth approximation, max ~0.68ms)
        var itdSec = (0.0875 / 343.0) * (Math.Abs(rad) > Math.PI / 2 ? (Math.PI - Math.Abs(rad) + Math.Abs(sinA)) : (Math.Abs(rad) + Math.Abs(sinA)));
        var itdSamples = (int)Math.Round(itdSec * sampleRate);
        var delayL = sinA > 0 ? itdSamples : 0;
        var delayR = sinA < 0 ? itdSamples : 0;

        // Equal-power pan + distance attenuation
        var pan = Math.Clamp((sinA + 1.0) * 0.5, 0.0, 1.0);
        var distGain = 1.0 / (0.65 + 0.55 * Math.Clamp(distance, 0.3, 1.0));
        var gainL = Math.Cos(pan * Math.PI * 0.5) * distGain * 0.42;
        var gainR = Math.Sin(pan * Math.PI * 0.5) * distGain * 0.42;

        // Rear sounds slightly warmer (pinna shadow)
        var brightness = cosA >= 0 ? 1.0 : 0.55;

        for (var i = 0; i < frames; i++)
        {
            var t = (double)i / sampleRate;
            // Two-note pleasant spatial ping
            var env1 = Math.Exp(-t * 9.5) * Math.Min(1.0, t / 0.008);
            var env2 = t > 0.14 ? Math.Exp(-(t - 0.14) * 8.5) * Math.Min(1.0, (t - 0.14) / 0.008) : 0.0;

            var tone1 = Math.Sin(2 * Math.PI * 523.25 * t)
                        + 0.35 * brightness * Math.Sin(2 * Math.PI * 1046.5 * t)
                        + 0.15 * brightness * Math.Sin(2 * Math.PI * 1568.0 * t);

            var tone2 = Math.Sin(2 * Math.PI * 783.99 * t)
                        + 0.30 * brightness * Math.Sin(2 * Math.PI * 1568.0 * t);

            var mono = (float)(tone1 * env1 * 0.65 + tone2 * env2 * 0.55);

            var idxL = i + delayL;
            var idxR = i + delayR;
            if (idxL < frames) buf[idxL * 2] += (float)(mono * gainL);
            if (idxR < frames) buf[idxR * 2 + 1] += (float)(mono * gainR);
        }

        return buf;
    }

    private static float[] SynthesizeSubBassPulse(int sampleRate)
    {
        var durationSec = 0.9;
        var frames = (int)(sampleRate * durationSec);
        var buf = new float[frames * 2];

        for (var i = 0; i < frames; i++)
        {
            var t = (double)i / sampleRate;
            var env = Math.Sin(Math.PI * Math.Min(1.0, t / durationSec)) * Math.Exp(-t * 2.1);
            var freq = 75.0 - 25.0 * (t / durationSec); // 75 Hz -> 50 Hz punchy sub drop
            var val = (float)((Math.Sin(2 * Math.PI * freq * t) * 0.8 + Math.Sin(2 * Math.PI * freq * 2.0 * t) * 0.2) * env * 0.45);
            buf[i * 2] = val;
            buf[i * 2 + 1] = val;
        }

        return buf;
    }

    private static float[] SynthesizeOrbit360(int sampleRate)
    {
        var durationSec = 3.2;
        var frames = (int)(sampleRate * durationSec);
        var buf = new float[frames * 2];

        double phase = 0;
        for (var i = 0; i < frames; i++)
        {
            var t = (double)i / sampleRate;
            var progress = t / durationSec;
            var angleRad = progress * 2.0 * Math.PI; // 0 (front) -> 90 (right) -> 180 (back) -> 270 (left) -> 360 (front)

            var sinA = Math.Sin(angleRad);
            var cosA = Math.Cos(angleRad);
            var pan = (sinA + 1.0) * 0.5;
            var gainL = Math.Cos(pan * Math.PI * 0.5);
            var gainR = Math.Sin(pan * Math.PI * 0.5);

            // Subtle pulsing chime while orbiting
            var pulse = 0.55 + 0.45 * Math.Sin(2 * Math.PI * 4.0 * t);
            var fade = Math.Min(1.0, t / 0.12) * Math.Min(1.0, (durationSec - t) / 0.18);
            var baseFreq = 440.0 + 40.0 * cosA;
            phase += 2.0 * Math.PI * baseFreq / sampleRate;

            var rearTone = cosA >= 0 ? 1.0 : 0.48;
            var sig = (Math.Sin(phase) + 0.35 * rearTone * Math.Sin(phase * 2.0) + 0.14 * rearTone * Math.Sin(phase * 3.0))
                      * pulse * fade * 0.28;

            buf[i * 2] = (float)(sig * gainL);
            buf[i * 2 + 1] = (float)(sig * gainR);
        }

        return buf;
    }

    private static double NormalizeAngleRad(double deg)
    {
        var a = deg % 360.0;
        if (a > 180.0) a -= 360.0;
        if (a < -180.0) a += 360.0;
        return a * Math.PI / 180.0;
    }

    public void Dispose()
    {
        Stop();
    }
}
