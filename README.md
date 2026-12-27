# JD 712 Control Center (Unofficial)

[![License: MIT](https://img.shields.io/badge/License-MIT-amber.svg)](LICENSE)
[![Platform: Windows 10/11](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D6.svg)](#requirements)
[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4.svg)](#build-from-source)
[![Languages: TR / EN](https://img.shields.io/badge/Languages-TR%20%7C%20EN-22d3ee.svg)](#features)

> **⚠️ Legal Disclaimer / Yasal Uyarı:**
> This is an **independent, unofficial, open-source community project** created for USB audio headsets compatible with the James Donkey 712 (`VID_0600 & PID_2216`). It is **not affiliated with, endorsed by, or connected to James Donkey** or any trademark owner. Provided **"AS IS"** under the [MIT License](LICENSE) with **no warranty and no liability**. Please read [DISCLAIMER.md](DISCLAIMER.md) before use.
>
> *Bu yazılım bağımsız, resmi olmayan, açık kaynaklı bir topluluk projesidir; James Donkey veya ilgili marka sahipleriyle herhangi bir resmi bağlantısı yoktur. [MIT Lisansı](LICENSE) kapsamında **"OLDUĞU GİBİ"** ve hiçbir sorumluluk/garanti üstlenilmeksizin sunulmaktadır. Kullanmadan önce [DISCLAIMER.md](DISCLAIMER.md) dosyasını okuyunuz.*

---

## Overview / Genel Bakış

Many Windows 10/11 users experience broken or undetectable vendor software with the **James Donkey 712** USB headset (`VID_0600 & PID_2216`). **JD 712 Control Center** is a lightweight, modern `.NET 8 + WebView2` desktop alternative built directly on Windows Core Audio (`WASAPI` / `IDeviceTopology`) with optional zero-latency **Equalizer APO** integration and full **Turkish / English (`TR | EN`)** language support.

---

## Features / Özellikler

### Direct Hardware Controls (Works Immediately — No Extra Driver Required)
- **Speaker Volume, Mute & Independent L/R Balance** via Windows Core Audio (`WASAPI`)
- **Direct USB Chipset Mic Boost (`0 – +31 dB`)** & Hardware Mic Mute via `IDeviceTopology`
- **Zero-Latency Hardware Sidetone (Mic Monitoring)** — unlocks the headset chipset's built-in internal loopback mixer (`0 – +31 dB` + mute) with zero delay
- **Live 24-Band FFT Audio Spectrum** + L/R and Microphone peak meters
- **USB Hot-Plug & Inline Remote Sync** (reacts live to hardware volume/mute buttons)
- **TR / EN Language Switcher** (instant UI + System Tray menu translation, persisted)
- **System Tray Minimize & Optional Windows Auto-Start**

### System-Wide DSP Suite (~0 ms Latency via Optional Equalizer APO)
- **10-Band Parametric Equalizer** (`31 Hz – 16 kHz`, ±12 dB) with live frequency-response curve and **Auto-Preamp** clipping protection
- **8 Built-in Profiles** (*JD 712 Clean Balance*, *FPS Footsteps*, *RPG / Open World*, *Deep Bass*, *Music V-Shape*, *Cinema*, *Vocal & Chat*, *Flat*) + unlimited **custom user presets**
- **Bass Boost (80 Hz)**, **Footstep & Vocal Clarity (2.8 kHz)**, and **Stereo Stage Width**
- **Virtual 7.1 Surround & Interactive 360° Speaker Shifter:** Drag virtual speaker nodes (`FL, C, FR, SR, RR, RL, SL, LFE`), rotate the soundstage, generate true-stereo binaural HRIR `.wav` convolution kernels matched to the headset's active sample rate, and test each channel or run a 360° orbit sweep
- **Microphone DSP:** High-pass rumble/fan filter (`50–180 Hz`), software preamp, and voice clarity presets (*Discord / Game*, *Broadcast*, *Warm*, *Natural*)
- **Acoustic Environment Reverb FX:** Room, Studio, Cinema, Concert Hall, and Grand Arena stereo convolution presets

---

## Requirements / Gereksinimler

- Windows 10 / Windows 11 (x64)
- [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) (already included if you have .NET 8 SDK)
- Microsoft Edge WebView2 Runtime (pre-installed on Windows 11 and modern Windows 10)
- *(Optional, for system-wide EQ / 7.1 / Reverb / Mic DSP)* [Equalizer APO](https://sourceforge.net/projects/equalizerapo/) — free & open-source; guided 3-step setup built into the app's **System & APO Setup** tab

---

## Build from Source / Kaynak Koddan Derleme

```powershell
git clone https://github.com/hakand41/jd712-control-center.git
cd jd712-control-center

# Build Release
dotnet build -c Release

# Publish portable single-file executable to ./dist
dotnet publish -c Release -r win-x64 --self-contained false `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -o .\dist
```

Run diagnostics without launching the GUI:

```powershell
.\dist\JD712Control.exe --diagnose
```

---

## Equalizer APO Setup (Optional) / Equalizer APO Kurulumu

1. Download and install [Equalizer APO](https://sourceforge.net/projects/equalizerapo/) from its official SourceForge page.
2. In Equalizer APO's **Device Selector / Configurator**, check your `712` **Playback** and **Capture** endpoints and reboot Windows.
3. Launch **JD 712 Control Center** — it automatically writes and manages `jd712_control.txt` (scoped strictly to your 712 endpoint GUIDs) and includes it in Equalizer APO's `config.txt` without overwriting your other rules.

---

## License & Legal / Lisans ve Yasal Bilgiler

- Licensed under the [MIT License](LICENSE).
- See [DISCLAIMER.md](DISCLAIMER.md) for trademark, safety, and liability disclaimers.
- See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) for dependency attributions.
