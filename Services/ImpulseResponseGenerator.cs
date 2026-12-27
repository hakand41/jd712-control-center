using System.IO;
using JD712Control.Models;
using NAudio.Wave;

namespace JD712Control.Services;

public sealed class ImpulseResponseGenerator
{
    private readonly string _irDirectory;

    public string SurroundLeftPath => Path.Combine(_irDirectory, "jd712_71_L.wav");
    public string SurroundRightPath => Path.Combine(_irDirectory, "jd712_71_R.wav");
    public string EnvironmentPath => Path.Combine(_irDirectory, "jd712_env.wav");

    public ImpulseResponseGenerator(string irDirectory)
    {
        _irDirectory = irDirectory;
        Directory.CreateDirectory(_irDirectory);
    }

    /// <summary>
    /// Generates a true-stereo binaural 7.1 Virtual Surround HRIR pair (L->(L,R) and R->(L,R))
    /// driven by the user's 360° Speaker Shifter positions, rotation, and intensity.
    /// </summary>
    public void GenerateVirtual71Pair(DspSettings settings, int sampleRate)
    {
        sampleRate = sampleRate is 44100 or 48000 or 96000 ? sampleRate : 48000;
        // 48 ms binaural virtual-room kernel: crisp directional imaging without muddiness.
        var length = (int)(sampleRate * 0.048);

        var ll = new float[length]; // Left input -> Left ear
        var lr = new float[length]; // Left input -> Right ear
        var rl = new float[length]; // Right input -> Left ear
        var rr = new float[length]; // Right input -> Right ear

        var intensity = Math.Clamp(settings.SurroundIntensity, 0.0, 1.0);
        var rotDeg = settings.SurroundRotationDeg;

        // Dry direct core (preserves transient clarity at all intensity levels)
        var dry = (float)(1.0 - 0.55 * intensity);
        ll[0] = dry;
        rr[0] = dry;

        var speakers = settings.Speakers ?? DspSettings.CreateDefaultSpeakers();

        // Map stereo inputs across virtual 7.1 speaker positions so Speaker Shifter moves the real acoustic stage.
        foreach (var spk in speakers)
        {
            var angleDeg = spk.AngleDeg + rotDeg;
            var dist = Math.Clamp(spk.Distance, 0.35, 1.15);
            var spkGain = DbToLinear(Math.Clamp(spk.GainDb, -12.0, 12.0));

            // Determine how much of Left and Right stereo channels feed each virtual 7.1 speaker.
            var (feedL, feedR, weight) = spk.Id.ToUpperInvariant() switch
            {
                "FL" => (1.00, 0.00, 0.52),
                "FR" => (0.00, 1.00, 0.52),
                "C"  => (0.32, 0.32, 0.24),
                "SL" => (0.72, -0.14, 0.28),
                "SR" => (-0.14, 0.72, 0.28),
                "RL" => (0.55, -0.18, 0.22),
                "RR" => (-0.18, 0.55, 0.22),
                "LFE" => (0.20, 0.20, 0.14),
                _ => (0.0, 0.0, 0.0)
            };

            if (weight <= 0) continue;

            // Acoustic travel delay from virtual speaker distance (0.35 -> 0.5ms, 1.0 -> 3.5ms)
            var baseDelayMs = 0.4 + dist * 2.8;
            var distAtten = 1.0 / (0.65 + 0.48 * dist);
            var effGain = intensity * weight * distAtten * spkGain;

            AddBinauralTap(ll, lr, sampleRate, angleDeg, baseDelayMs, feedL * effGain, spk.Id == "LFE");
            AddBinauralTap(rl, rr, sampleRate, angleDeg, baseDelayMs, feedR * effGain, spk.Id == "LFE");
        }

        // Add subtle decorrelated early room reflections (virtual 7.1 listening room externalization)
        var earlyTaps = new (double ms, double angle, double gain)[]
        {
            (8.2,  -62.0 + rotDeg, 0.095),
            (9.7,   58.0 + rotDeg, 0.092),
            (14.3, -118.0 + rotDeg, 0.072),
            (16.1,  122.0 + rotDeg, 0.070),
            (22.5,  -45.0 + rotDeg, 0.048),
            (24.8,   48.0 + rotDeg, 0.046),
            (31.4, -145.0 + rotDeg, 0.032),
            (34.2,  148.0 + rotDeg, 0.030)
        };

        foreach (var tap in earlyTaps)
        {
            var g = tap.gain * intensity;
            AddBinauralTap(ll, lr, sampleRate, tap.angle, tap.ms, g, false);
            AddBinauralTap(rl, rr, sampleRate, -tap.angle, tap.ms + 0.6, g, false);
        }

        // Normalize total energy across both output ears so enabling 7.1 keeps consistent loudness and zero clipping.
        var energyL = SumSquares(ll) + SumSquares(rl);
        var energyR = SumSquares(lr) + SumSquares(rr);
        var maxRms = Math.Sqrt(Math.Max(energyL, energyR));
        if (maxRms > 1e-6)
        {
            var scale = (float)(0.94 / maxRms);
            ScaleArray(ll, scale);
            ScaleArray(lr, scale);
            ScaleArray(rl, scale);
            ScaleArray(rr, scale);
        }

        WriteStereoFloatWav(SurroundLeftPath, sampleRate, ll, lr);
        WriteStereoFloatWav(SurroundRightPath, sampleRate, rl, rr);
    }

    /// <summary>
    /// Generates a smooth stereo acoustic environment impulse response (Oda / Stüdyo / Konser / Sinema / Arena).
    /// </summary>
    public void GenerateEnvironmentIr(string mode, double mix, int sampleRate)
    {
        sampleRate = sampleRate is 44100 or 48000 or 96000 ? sampleRate : 48000;
        mix = Math.Clamp(mix, 0.0, 1.0);

        var (rt60Sec, preDelayMs, dampCoeff, density) = mode.ToLowerInvariant() switch
        {
            "room"    => (0.34, 6.0,  0.42, 0.14),
            "studio"  => (0.22, 4.0,  0.30, 0.18),
            "cinema"  => (0.58, 12.0, 0.48, 0.12),
            "concert" => (1.05, 18.0, 0.56, 0.10),
            "arena"   => (1.45, 24.0, 0.62, 0.09),
            _         => (0.30, 6.0,  0.40, 0.14)
        };

        var length = Math.Min((int)(sampleRate * Math.Min(rt60Sec * 1.1, 1.4)), sampleRate * 2);
        var left = new float[length];
        var right = new float[length];

        // Dry path
        var dryGain = (float)Math.Cos(mix * Math.PI * 0.42);
        var wetGain = (float)(Math.Sin(mix * Math.PI * 0.45) * 0.52);

        left[0] = dryGain;
        right[0] = dryGain;

        var preDelaySamples = Math.Clamp((int)(preDelayMs * 0.001 * sampleRate), 8, length - 1);

        // Deterministic PRNG so the reverb texture stays consistent and click-free across regenerations.
        var rngL = new Random(71201);
        var rngR = new Random(71202);

        // Early reflections
        for (var r = 0; r < 14; r++)
        {
            var frac = (r + 1) / 15.0;
            var idxL = preDelaySamples + (int)(frac * 0.042 * sampleRate + rngL.Next(-20, 21));
            var idxR = preDelaySamples + (int)(frac * 0.045 * sampleRate + rngR.Next(-20, 21));
            var amp = (float)(Math.Pow(1.0 - frac * 0.65, 1.4) * 0.18 * wetGain);
            if (idxL > 0 && idxL < length) left[idxL] += (r % 2 == 0 ? amp : -amp);
            if (idxR > 0 && idxR < length) right[idxR] += (r % 2 == 1 ? amp : -amp);
        }

        // Smooth decaying velvet-noise tail with natural air absorption (1-pole low-pass)
        var decayRate = 6.907755 / (rt60Sec * sampleRate); // -60 dB at rt60
        var lpL = 0.0;
        var lpR = 0.0;

        for (var i = preDelaySamples; i < length; i++)
        {
            var env = Math.Exp(-decayRate * (i - preDelaySamples));
            var nL = rngL.NextDouble() < density ? (rngL.NextDouble() * 2.0 - 1.0) : 0.0;
            var nR = rngR.NextDouble() < density ? (rngR.NextDouble() * 2.0 - 1.0) : 0.0;

            lpL = lpL * dampCoeff + nL * (1.0 - dampCoeff);
            lpR = lpR * dampCoeff + nR * (1.0 - dampCoeff);

            left[i] += (float)(lpL * env * wetGain * 0.42);
            right[i] += (float)(lpR * env * wetGain * 0.42);
        }

        // Normalize RMS so total output stays clean and headroom-safe.
        var maxRms = Math.Sqrt(Math.Max(SumSquares(left), SumSquares(right)));
        if (maxRms > 1.0)
        {
            var scale = (float)(0.96 / maxRms);
            ScaleArray(left, scale);
            ScaleArray(right, scale);
        }

        WriteStereoFloatWav(EnvironmentPath, sampleRate, left, right);
    }

    private static void AddBinauralTap(
        float[] earL,
        float[] earR,
        int sampleRate,
        double angleDeg,
        double baseDelayMs,
        double gain,
        bool lowPassOnly)
    {
        if (Math.Abs(gain) < 1e-5) return;

        var rad = NormalizeAngleRad(angleDeg);
        var absRad = Math.Abs(rad);
        var sinA = Math.Sin(rad);
        var cosA = Math.Cos(rad);

        // Woodworth spherical head ITD model (head radius ~8.75 cm)
        var effectiveAngle = absRad > Math.PI * 0.5 ? (Math.PI - absRad) : absRad;
        var itdSec = (0.0875 / 343.0) * (effectiveAngle + Math.Sin(effectiveAngle));
        var baseSamples = baseDelayMs * 0.001 * sampleRate;
        var itdSamples = itdSec * sampleRate;

        var delayL = baseSamples + (sinA > 0 ? itdSamples : 0.0);
        var delayR = baseSamples + (sinA < 0 ? itdSamples : 0.0);

        // ILD: ipsilateral ear gets slightly more direct energy, contralateral ear gets head-shadow attenuation
        var lateral = Math.Abs(sinA);
        var ipsiGain = gain * (1.0 + 0.18 * lateral);
        var contraGain = gain * (1.0 - 0.58 * lateral);

        var gL = sinA <= 0 ? ipsiGain : contraGain;
        var gR = sinA >= 0 ? ipsiGain : contraGain;

        // Rear hemisphere cue: gentle softening kernel; contralateral ear also gets head-shadow smoothing
        var rearBlur = cosA < 0 ? 0.38 : 0.10;
        var blurL = lowPassOnly ? 0.72 : (sinA > 0 ? Math.Max(rearBlur, 0.52 * lateral) : rearBlur);
        var blurR = lowPassOnly ? 0.72 : (sinA < 0 ? Math.Max(rearBlur, 0.52 * lateral) : rearBlur);

        StampSmoothedTap(earL, delayL, gL, blurL);
        StampSmoothedTap(earR, delayR, gR, blurR);
    }

    private static void StampSmoothedTap(float[] buf, double exactSampleIndex, double gain, double blur)
    {
        var idx = (int)Math.Floor(exactSampleIndex);
        var frac = exactSampleIndex - idx;
        if (idx < 0 || idx + 4 >= buf.Length) return;

        // Fractional-delay linear interpolation + optional 3-tap head-shadow / LPF smoothing
        var c0 = (1.0 - blur) * (1.0 - frac);
        var c1 = (1.0 - blur) * frac + blur * 0.55;
        var c2 = blur * 0.30;
        var c3 = blur * 0.15;

        buf[idx] += (float)(gain * c0);
        buf[idx + 1] += (float)(gain * c1);
        buf[idx + 2] += (float)(gain * c2);
        buf[idx + 3] += (float)(gain * c3);
    }

    private static void WriteStereoFloatWav(string path, int sampleRate, float[] left, float[] right)
    {
        var tempPath = path + ".tmp";
        var format = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, 2);
        using (var writer = new WaveFileWriter(tempPath, format))
        {
            var interleaved = new float[left.Length * 2];
            for (var i = 0; i < left.Length; i++)
            {
                interleaved[i * 2] = left[i];
                interleaved[i * 2 + 1] = right[i];
            }
            writer.WriteSamples(interleaved, 0, interleaved.Length);
        }

        File.Move(tempPath, path, overwrite: true);
    }

    private static double DbToLinear(double db) => Math.Pow(10.0, db / 20.0);

    private static double SumSquares(float[] arr)
    {
        double sum = 0;
        for (var i = 0; i < arr.Length; i++) sum += (double)arr[i] * arr[i];
        return sum;
    }

    private static void ScaleArray(float[] arr, float scale)
    {
        for (var i = 0; i < arr.Length; i++) arr[i] *= scale;
    }

    private static double NormalizeAngleRad(double deg)
    {
        var a = deg % 360.0;
        if (a > 180.0) a -= 360.0;
        if (a < -180.0) a += 360.0;
        return a * Math.PI / 180.0;
    }
}
