using JD712Control.Models;
using NAudio.CoreAudioApi;
using NAudio.Dsp;
using NAudio.Wave;

namespace JD712Control.Services;

public sealed class AudioVisualizerService : IDisposable
{
    private const int FftLength = 1024;
    private const int BandCount = 24;

    private readonly HeadsetHardwareService _hardware;
    private readonly object _sync = new();
    private readonly float[] _ringBuffer = new float[FftLength];
    private readonly float[] _smoothedBands = new float[BandCount];
    private readonly Complex[] _fftBuffer = new Complex[FftLength];

    private WasapiLoopbackCapture? _capture;
    private int _ringIndex;
    private int _sampleRate = 48000;
    private float _peakLeft;
    private float _peakRight;
    private bool _running;
    private bool _disposed;

    public AudioVisualizerService(HeadsetHardwareService hardware)
    {
        _hardware = hardware;
    }

    public void Restart()
    {
        lock (_sync)
        {
            StopLocked();
            if (_disposed) return;

            var device = _hardware.GetRenderDevice();
            if (device is null) return;

            try
            {
                _capture = new WasapiLoopbackCapture(device);
                _sampleRate = _capture.WaveFormat.SampleRate;
                _capture.DataAvailable += OnDataAvailable;
                _capture.RecordingStopped += (_, _) => { _running = false; };
                _capture.StartRecording();
                _running = true;
            }
            catch
            {
                StopLocked();
            }
        }
    }

    public MeterFrame SampleFrame()
    {
        var frame = new MeterFrame
        {
            MicPeak = Math.Clamp(_hardware.ReadMicPeak(), 0f, 1f)
        };

        lock (_sync)
        {
            frame.PeakLeft = _peakLeft;
            frame.PeakRight = _peakRight;
            _peakLeft *= 0.78f;
            _peakRight *= 0.78f;

            if (!_running)
            {
                for (var i = 0; i < BandCount; i++)
                {
                    _smoothedBands[i] *= 0.75f;
                    frame.Spectrum[i] = _smoothedBands[i];
                }
                return frame;
            }

            // Copy ring buffer with Hann window into FFT buffer.
            for (var i = 0; i < FftLength; i++)
            {
                var sample = _ringBuffer[(_ringIndex + i) % FftLength];
                var window = (float)(0.5 * (1.0 - Math.Cos(2.0 * Math.PI * i / (FftLength - 1))));
                _fftBuffer[i].X = sample * window;
                _fftBuffer[i].Y = 0f;
            }

            FastFourierTransform.FFT(true, (int)Math.Log2(FftLength), _fftBuffer);

            const double minFreq = 32.0;
            const double maxFreq = 16000.0;
            var binHz = (double)_sampleRate / FftLength;

            for (var b = 0; b < BandCount; b++)
            {
                var f0 = minFreq * Math.Pow(maxFreq / minFreq, (double)b / BandCount);
                var f1 = minFreq * Math.Pow(maxFreq / minFreq, (double)(b + 1) / BandCount);
                var idx0 = Math.Clamp((int)Math.Floor(f0 / binHz), 1, FftLength / 2 - 1);
                var idx1 = Math.Clamp((int)Math.Ceiling(f1 / binHz), idx0 + 1, FftLength / 2);

                double magSum = 0;
                for (var k = idx0; k < idx1; k++)
                {
                    var re = _fftBuffer[k].X;
                    var im = _fftBuffer[k].Y;
                    magSum += Math.Sqrt(re * re + im * im);
                }

                var avgMag = magSum / Math.Max(1, idx1 - idx0);
                var db = 20.0 * Math.Log10(avgMag + 1e-6);
                // Map [-68 dB .. -10 dB] to [0 .. 1]
                var normalized = (float)Math.Clamp((db + 68.0) / 58.0, 0.0, 1.0);

                // Smooth attack / gentle release
                _smoothedBands[b] = normalized > _smoothedBands[b]
                    ? _smoothedBands[b] * 0.35f + normalized * 0.65f
                    : _smoothedBands[b] * 0.80f + normalized * 0.20f;

                frame.Spectrum[b] = _smoothedBands[b];
            }
        }

        return frame;
    }

    private void OnDataAvailable(object? sender, WaveInEventArgs e)
    {
        if (e.BytesRecorded <= 0 || _capture is null) return;

        var wf = _capture.WaveFormat;
        var channels = Math.Max(1, wf.Channels);

        lock (_sync)
        {
            if (wf.Encoding == WaveFormatEncoding.IeeeFloat && wf.BitsPerSample == 32)
            {
                var bytesPerFrame = channels * 4;
                var frames = e.BytesRecorded / bytesPerFrame;
                float maxL = 0f, maxR = 0f;

                for (var f = 0; f < frames; f++)
                {
                    var offset = f * bytesPerFrame;
                    var l = BitConverter.ToSingle(e.Buffer, offset);
                    var r = channels > 1 ? BitConverter.ToSingle(e.Buffer, offset + 4) : l;

                    var al = MathF.Abs(l);
                    var ar = MathF.Abs(r);
                    if (al > maxL) maxL = al;
                    if (ar > maxR) maxR = ar;

                    _ringBuffer[_ringIndex] = (l + r) * 0.5f;
                    _ringIndex = (_ringIndex + 1) % FftLength;
                }

                _peakLeft = Math.Max(_peakLeft, Math.Clamp(maxL, 0f, 1f));
                _peakRight = Math.Max(_peakRight, Math.Clamp(maxR, 0f, 1f));
            }
        }
    }

    private void StopLocked()
    {
        _running = false;
        if (_capture is not null)
        {
            try { _capture.StopRecording(); } catch { }
            try { _capture.Dispose(); } catch { }
            _capture = null;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        lock (_sync)
        {
            StopLocked();
        }
    }
}
