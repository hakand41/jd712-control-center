(() => {
  const FREQS = [31, 62, 125, 250, 500, 1000, 2000, 4000, 8000, 16000];
  const FREQ_LABELS = ["31", "62", "125", "250", "500", "1k", "2k", "4k", "8k", "16k"];

  const I18N = {
    tr: {
      brandSub: "RESMİ OLMAYAN AÇIK KAYNAK · MIT",
      tipRefreshHw: "Donanımı yenile",
      tipApoStatus: "Equalizer APO motor durumunu görüntüle",
      tipMasterDsp: "Sistem geneli DSP ses işlemeyi aç / kapat",
      tipSpkMute: "Hoparlör Sessiz",
      tipAutoPreamp: "Yüksek EQ değerlerinde dijital cızırtıyı (clipping) önler",
      winMin: "Küçült",
      winMax: "Büyüt / Geri Yükle",
      winClose: "Kapat / Tepsiye Küçült",
      navEq: "Ekolayzer & Ses",
      navSurround: "Sanal 7.1 Surround",
      navMic: "Mikrofon & Sidetone",
      navEnv: "Ortam Efektleri",
      navSystem: "Sistem & APO Kurulum",
      quickControl: "HIZLI KONTROL",
      remoteIdle: "Kablo kumandası izleniyor",
      btnGoSetup: "Kurulum Rehberine Git",
      spectrumTitle: "Canlı Ses Spektrumu",
      btnSoundTest: "Ses Testi",
      balanceLabel: "Sol / Sağ Denge",
      btnReset: "Sıfırla",
      toneTitle: "Ses Güçlendiriciler",
      toneSub: "Anlık DSP tonlama & kırpma koruması",
      autoPreamp: "Oto-Preamp",
      bassBoostLabel: "Bass Boost (80 Hz Alt-Bas)",
      clarityLabel: "Ayak Sesi & Netlik (2.8 kHz)",
      stereoWidthLabel: "Stereo Sahne Genişliği",
      preampLabel: "Manuel Preamp Kazancı",
      presetsTitle: "Hazır & Özel Profiller",
      presetsSub: "Tek tıkla oyun, müzik veya sinema moduna geçin",
      presetPlaceholder: "Yeni profil adı...",
      btnSave: "Kaydet",
      eqTitle: "10-Bant Parametrik Ekolayzer",
      eqSub: "31 Hz – 16 kHz · ±12 dB ince frekans ayarı",
      eqActive: "EQ Aktif",
      btnFlatten: "Düzleştir (Flat)",
      radarTitle: "360° Sanal 7.1 Hoparlör Konumlandırma",
      radarSub: "Hoparlör simgelerini sürükleyin veya tıklayarak yön testi yapın",
      btnTest360: "▶ 360° Tur Testi Çal",
      btnStop: "■ Durdur",
      btnResetPos: "Konumları Sıfırla",
      surroundEngineTitle: "Binaural 7.1 Motor Ayarları",
      surroundEngineSub: "ITD / ILD kafa modeli + gerçek zamanlı HRIR konvolüsyon",
      surroundIntensityLabel: "7.1 Çevresel Etki Yoğunluğu",
      surroundRotLabel: "Sahne Döndürme Açısı (Speaker Shifter)",
      btnRotLeft: "↺ -15° Sola Çevir",
      btnRotZero: "0° Merkez",
      btnRotRight: "↻ +15° Sağa Çevir",
      channelTestTitle: "Kanal Bazlı Ses Testi",
      channelTestSub: "Her kanalı ayrı ayrı dinleyerek konum farkını doğrulayın",
      micHwTitle: "Donanımsal Mikrofon Kontrolü",
      micHwSub: "Doğrudan 712 USB ses çipi üzerinden kontrol",
      tagHardware: "DONANIM",
      micMeterLabel: "Canlı Mikrofon Giriş Seviyesi",
      micWinVolLabel: "Windows Mikrofon Düzeyi",
      micGainLabel: "USB Çip Donanım Kazancı (Mic Boost)",
      micGainHint: "Dip gürültü (tıslama) duyuyorsanız donanım kazancını +18 ile +24 dB arasına çekmeniz önerilir.",
      sidetoneTitle: "Sıfır Gecikmeli Sidetone (Mikrofonu Dinle)",
      sidetoneSub: "Kendi sesinizi gecikmesiz doğrudan kulaklıktan duyun",
      sidetoneGainLabel: "Sidetone Duyma Seviyesi",
      micDspTitle: "Mikrofon Ses İşleme (APO DSP)",
      micDspSub: "Discord, oyun içi sohbet ve yayınlar için net ses filtresi",
      lblActive: "Aktif",
      lblOn: "Açık",
      lblOff: "Kapalı",
      micHpTitle: "Dip Gürültü & Fan Kesici (High-Pass Filtre)",
      micHpDesc: "Bilgisayar fanı, masa titreşimi ve uğultu frekanslarını otomatik süzer.",
      micHpHzLabel: "Kesim Frekansı (High-Pass)",
      micSwBoostLabel: "Yazılımsal Mikrofon Preamp",
      voicePresetTitle: "Ses Tonu Profili",
      voiceNaturalTitle: "Doğal",
      voiceNaturalDesc: "Müdahalesiz ham mikrofon tonu",
      voiceDiscordTitle: "Discord / Oyun Netliği",
      voiceDiscordDesc: "Boğukluğu azaltır, konuşmayı belirginleştirir",
      voiceBroadcastTitle: "Yayın / Radyo",
      voiceBroadcastDesc: "Tok göğüs tonu + keskin yayıncı parlaklığı",
      voiceWarmTitle: "Sıcak / Yumuşak",
      voiceWarmDesc: "Sert \"S\" seslerini yumuşatır",
      envTitle: "Akustik Ortam Simülasyonu (Reverb FX)",
      envSub: "Gerçek zamanlı stereo konvolüsyon yankı motoru ile mekân hissi",
      btnEnvTest: "▶ Ortam Etkisini Test Et",
      envNoneTitle: "Kapalı (Kuru)",
      envNoneDesc: "Saf ve yankısız doğrudan ses",
      envRoomTitle: "Akustik Oda",
      envRoomDesc: "Doğal küçük oda yansımaları (0.34s)",
      envStudioTitle: "Kayıt Stüdyosu",
      envStudioDesc: "Sıkı, temiz ve kontrollü erken yansıma (0.22s)",
      envCinemaTitle: "Sinema Salonu",
      envCinemaDesc: "Geniş, sıcak film atmosferi (0.58s)",
      envConcertTitle: "Konser Salonu",
      envConcertDesc: "Zengin ve derin canlı sahne akustiği (1.05s)",
      envArenaTitle: "Büyük Arena",
      envArenaDesc: "Devasa stadyum ve salon genişliği (1.45s)",
      envMixLabel: "Ortam Efekti Yoğunluğu (Wet / Dry Karışım)",
      apoStatusTitle: "Equalizer APO Motor Durumu",
      apoStatusSub: "Tüm Windows seslerine ~0 ms gecikmeyle EQ, 7.1 ve Ortam uygular",
      btnRefresh: "Durumu Yenile",
      diagApoInstallLabel: "Equalizer APO Kurulumu",
      diagApoRenderLabel: "Hoparlör (712) Bağlantısı",
      diagApoCaptureLabel: "Mikrofon (712) Bağlantısı",
      diagApoWriteLabel: "Yapılandırma Yazma İzni",
      wizardHeading: "3 Adımda Etkinleştirme",
      wizardStep1: "Equalizer APO İndir ve Kur: Ücretsiz açık kaynak ses motorunu kurun.",
      wizardStep2: "712 Aygıtlarını İşaretle: Device Selector / Configurator penceresinde Playback → 712 Hoparlör ve Capture → 712 Mikrofon kutucuklarını işaretleyip yeniden başlatın.",
      wizardStep3: "Hazır: Bu uygulama tüm EQ, 7.1 ve Mikrofon ayarlarını otomatik yönetir — Equalizer APO arayüzünü bir daha açmanıza gerek kalmaz!",
      btnDownloadApo: "Equalizer APO İndir (Resmi Site)",
      btnOpenSelector: "Cihaz Seçiciyi Aç",
      hwDiagTitle: "Donanım Tanılama & Uygulama Ayarları",
      hwDiagSub: "Algılanan USB ses kartı bilgileri",
      btnScanDevices: "Aygıtları Tara",
      diagModelLabel: "Kulaklık Modeli",
      diagUsbLabel: "USB Donanım Kimliği",
      diagRenderLabel: "Hoparlör Uç Noktası",
      diagCaptureLabel: "Mikrofon Uç Noktası",
      diagSidetoneLabel: "Donanımsal Sidetone",
      prefLangTitle: "Uygulama Dili / Language",
      prefLangDesc: "Arayüz ve sistem tepsisi menü dilini değiştirin.",
      prefTrayTitle: "Kapatınca Sistem Tepsisine Küçült",
      prefTrayDesc: "Pencere kapatıldığında uygulama arka planda sağ altta çalışmaya devam eder.",
      prefStartTitle: "Windows ile Otomatik Başlat",
      prefStartDesc: "Bilgisayar açıldığında tepsiye küçültülmüş olarak otomatik başlar.",
      btnWinSound: "Windows Ses Ayarları",
      btnClassicSound: "Klasik Ses Paneli (mmsys.cpl)",
      legalTitle: "Yasal Uyarı & Sorumluluk Reddi (MIT Lisansı)",
      legalBody: "Bu yazılım bağımsız, resmi olmayan ve açık kaynaklı bir topluluk projesidir; James Donkey veya ilgili marka sahipleriyle herhangi bir resmi bağlantısı, ortaklığı ya da onayı yoktur. Yazılım \"OLDUĞU GİBİ\" (AS IS) ve hiçbir garanti verilmeksizin sunulmaktadır. Ses düzeyleri, işitme güvenliği, sistem yapılandırması ve isteğe bağlı üçüncü taraf Equalizer APO kurulumundan doğabilecek tüm sorumluluk kullanıcıya aittir.",
      // Dynamic strings
      dspOn: "DSP AÇIK",
      dspOff: "DSP KAPALI",
      hwConnected: (khz) => `712 Bağlı · ${khz} kHz`,
      hwDisconnected: "712 Bağlı Değil",
      hwUnpluggedDesc: "Kulaklık takılı değil — USB bağlantısını kontrol edin",
      mutedUpper: "SESSİZ",
      micQuickOn: "Mikrofon: Açık",
      micQuickOff: "Mikrofon: Sessiz",
      micBtnMute: "Mikrofonu Kapat",
      micBtnUnmute: "Mikrofonu Aç",
      sidetoneQuickOn: "Sidetone: Açık",
      sidetoneQuickOff: "Sidetone: Kapalı",
      notFound: "Bulunamadı",
      notDetected: "Algılanmadı",
      sidetoneSupported: "Destekleniyor (Sıfır Gecikme)",
      none: "Yok",
      balCenter: "Merkez (0)",
      balLeft: (v) => `Sol ${v}%`,
      balRight: (v) => `Sağ ${v}%`,
      s71On: "7.1 Açık",
      s71Off: "7.1 Kapalı",
      badgeOn: "AÇIK",
      badgeOff: "KAPALI",
      apoActivePill: "APO DSP Aktif",
      apoNeedDevicePill: "APO Aygıt Seçimi Gerekli",
      apoMissingPill: "APO Kurulu Değil",
      apoBannerMissingTitle: "Sistem geneli EQ ve Sanal 7.1 için Equalizer APO kurulumu gerekli",
      apoBannerMissingDesc: "Donanım kontrolleri (Ses, Denge, 0-31 dB Mic Boost, Sidetone) şu an hazır. Tüm oyun ve uygulamalarda ~0 ms EQ / 7.1 için ücretsiz Equalizer APO motorunu kurun.",
      apoBannerHookTitle: "Equalizer APO kurulu ancak Hoparlör (712) henüz seçilmemiş",
      apoBannerHookDesc: "Sistem & APO Kurulum sekmesinden Cihaz Seçiciyi açıp 'Hoparlör (2- 712)' ve 'Mikrofon (2- 712)' kutucuklarını işaretleyip yeniden başlatın.",
      apoBannerPermTitle: "Equalizer APO config klasörüne yazma izni gerekiyor",
      apoBannerPermDesc: "Uygulamayı bir kez yönetici olarak çalıştırarak yazma iznini kontrol edin.",
      installed: "Kurulu",
      notInstalled: "Kurulu Değil",
      hooked: "Bağlı (Aktif)",
      notHooked: "Seçilmemiş",
      writable: "Yazılabilir",
      permNeeded: "İzin Gerekli",
      ready: "Hazır",
      delPresetTip: "Profili sil",
      cardFront: "ÖN",
      cardRear: "ARKA",
      cardLeft: "SOL",
      cardRight: "SAĞ",
      speakers: { FL: "Ön Sol", C: "Merkez", FR: "Ön Sağ", SR: "Yan Sağ", RR: "Arka Sağ", RL: "Arka Sol", SL: "Yan Sol", LFE: "Subwoofer" },
      presets: {
        flat: { name: "Dengeli (Flat)", cat: "Genel", desc: "Müdahalesiz nötr stüdyo frekans eğrisi" },
        jd712_clean: { name: "JD 712 Temiz Denge", cat: "Özel", desc: "712 sürücülerindeki boğuk alt-orta frekansı temizler, tizleri dengeler" },
        fps_footsteps: { name: "FPS Ayak Sesi", cat: "Oyun", desc: "Valorant, CS2 ve PUBG için patlamaları bastırır, ayak seslerini öne çıkarır" },
        rpg_immersion: { name: "Hikaye / Açık Dünya", cat: "Oyun", desc: "Zengin sinematik bas, derin sahne ve net diyaloglar" },
        bass_boost: { name: "Derin Bass", cat: "Müzik", desc: "Güçlü alt bas vurgusu ve kontrollü tiz parıltısı" },
        music_vshape: { name: "Müzik (Canlı V)", cat: "Müzik", desc: "Pop, elektronik ve rock parçalar için enerjik ses profili" },
        cinema: { name: "Sinema & Dizi", cat: "Medya", desc: "Konuşma netliği yüksek, derin efektli sinema dengesi" },
        vocal_podcast: { name: "Vokal & Sohbet", cat: "Medya", desc: "Discord, yayın ve podcast için kristal netliğinde insan sesi" }
      }
    },
    en: {
      brandSub: "UNOFFICIAL OPEN-SOURCE · MIT",
      tipRefreshHw: "Refresh hardware",
      tipApoStatus: "View Equalizer APO engine status",
      tipMasterDsp: "Toggle system-wide DSP audio processing",
      tipSpkMute: "Mute Speaker",
      tipAutoPreamp: "Prevents digital clipping when boosting EQ bands",
      winMin: "Minimize",
      winMax: "Maximize / Restore",
      winClose: "Close / Minimize to Tray",
      navEq: "Equalizer & Audio",
      navSurround: "Virtual 7.1 Surround",
      navMic: "Microphone & Sidetone",
      navEnv: "Environment FX",
      navSystem: "System & APO Setup",
      quickControl: "QUICK CONTROL",
      remoteIdle: "Monitoring inline remote",
      btnGoSetup: "Open Setup Guide",
      spectrumTitle: "Live Audio Spectrum",
      btnSoundTest: "Sound Test",
      balanceLabel: "Left / Right Balance",
      btnReset: "Reset",
      toneTitle: "Tone Enhancers",
      toneSub: "Real-time DSP tuning & clipping protection",
      autoPreamp: "Auto-Preamp",
      bassBoostLabel: "Bass Boost (80 Hz Sub-Bass)",
      clarityLabel: "Footstep & Vocal Clarity (2.8 kHz)",
      stereoWidthLabel: "Stereo Stage Width",
      preampLabel: "Manual Preamp Gain",
      presetsTitle: "Built-in & Custom Profiles",
      presetsSub: "One-click presets for gaming, music, or movies",
      presetPlaceholder: "New profile name...",
      btnSave: "Save",
      eqTitle: "10-Band Parametric Equalizer",
      eqSub: "31 Hz – 16 kHz · ±12 dB precision frequency shaping",
      eqActive: "EQ Active",
      btnFlatten: "Reset Flat",
      radarTitle: "360° Virtual 7.1 Speaker Shifter",
      radarSub: "Drag speaker nodes or click any speaker to run a directional test",
      btnTest360: "▶ Play 360° Orbit Test",
      btnStop: "■ Stop",
      btnResetPos: "Reset Positions",
      surroundEngineTitle: "Binaural 7.1 Engine Settings",
      surroundEngineSub: "ITD / ILD spherical head model + live HRIR convolution",
      surroundIntensityLabel: "7.1 Surround Intensity",
      surroundRotLabel: "Stage Rotation Angle (Speaker Shifter)",
      btnRotLeft: "↺ -15° Rotate Left",
      btnRotZero: "0° Center",
      btnRotRight: "↻ +15° Rotate Right",
      channelTestTitle: "Per-Channel Sound Test",
      channelTestSub: "Listen to each virtual channel to verify positional imaging",
      micHwTitle: "Hardware Microphone Control",
      micHwSub: "Controlled directly on the 712 USB audio chipset",
      tagHardware: "HARDWARE",
      micMeterLabel: "Live Microphone Input Level",
      micWinVolLabel: "Windows Microphone Level",
      micGainLabel: "USB Chip Hardware Gain (Mic Boost)",
      micGainHint: "If you hear background hiss, lowering hardware gain to +18 to +24 dB is recommended.",
      sidetoneTitle: "Zero-Latency Sidetone (Mic Monitoring)",
      sidetoneSub: "Hear your own voice directly in the headset with zero delay",
      sidetoneGainLabel: "Sidetone Monitor Level",
      micDspTitle: "Microphone DSP Processing (APO)",
      micDspSub: "Clean voice filtering for Discord, in-game chat, and streaming",
      lblActive: "Active",
      lblOn: "On",
      lblOff: "Off",
      micHpTitle: "Rumble & Fan Filter (High-Pass)",
      micHpDesc: "Cuts PC fan hum, desk bumps, and low-frequency rumble automatically.",
      micHpHzLabel: "Cutoff Frequency (High-Pass)",
      micSwBoostLabel: "Software Mic Preamp",
      voicePresetTitle: "Voice Tone Profile",
      voiceNaturalTitle: "Natural",
      voiceNaturalDesc: "Uncolored raw microphone tone",
      voiceDiscordTitle: "Discord / Game Clarity",
      voiceDiscordDesc: "Reduces muddiness and lifts vocal intelligibility",
      voiceBroadcastTitle: "Broadcast / Radio",
      voiceBroadcastDesc: "Warm chest presence with crisp announcer sheen",
      voiceWarmTitle: "Warm / Smooth",
      voiceWarmDesc: "Softens harsh sibilance (\"S\" sounds)",
      envTitle: "Acoustic Environment Simulation (Reverb FX)",
      envSub: "Real-time stereo convolution room acoustics engine",
      btnEnvTest: "▶ Test Environment FX",
      envNoneTitle: "Off (Dry)",
      envNoneDesc: "Pure, dry direct audio",
      envRoomTitle: "Acoustic Room",
      envRoomDesc: "Natural small room reflections (0.34s)",
      envStudioTitle: "Recording Studio",
      envStudioDesc: "Tight, clean early studio reflections (0.22s)",
      envCinemaTitle: "Cinema Hall",
      envCinemaDesc: "Wide, warm movie theater atmosphere (0.58s)",
      envConcertTitle: "Concert Hall",
      envConcertDesc: "Rich, deep live stage acoustics (1.05s)",
      envArenaTitle: "Grand Arena",
      envArenaDesc: "Expansive stadium hall ambience (1.45s)",
      envMixLabel: "Environment Intensity (Wet / Dry Mix)",
      apoStatusTitle: "Equalizer APO Engine Status",
      apoStatusSub: "Applies ~0 ms system-wide EQ, 7.1, and Reverb to all Windows audio",
      btnRefresh: "Refresh Status",
      diagApoInstallLabel: "Equalizer APO Installation",
      diagApoRenderLabel: "Speaker (712) Hook",
      diagApoCaptureLabel: "Microphone (712) Hook",
      diagApoWriteLabel: "Config Write Permission",
      wizardHeading: "3-Step Activation",
      wizardStep1: "Download & Install Equalizer APO: Install the free, open-source audio engine.",
      wizardStep2: "Select 712 Devices: In Device Selector / Configurator, check Playback → 712 Speakers and Capture → 712 Microphone, then reboot Windows.",
      wizardStep3: "Done: This app automatically manages all EQ, 7.1, and Mic DSP configs — no need to open Equalizer APO again!",
      btnDownloadApo: "Download Equalizer APO (Official)",
      btnOpenSelector: "Open Device Selector",
      hwDiagTitle: "Hardware Diagnostics & App Settings",
      hwDiagSub: "Detected USB audio controller details",
      btnScanDevices: "Scan Devices",
      diagModelLabel: "Headset Model",
      diagUsbLabel: "USB Hardware ID",
      diagRenderLabel: "Playback Endpoint",
      diagCaptureLabel: "Capture Endpoint",
      diagSidetoneLabel: "Hardware Sidetone",
      prefLangTitle: "Application Language / Dil",
      prefLangDesc: "Switch UI and system tray menu language.",
      prefTrayTitle: "Minimize to System Tray on Close",
      prefTrayDesc: "Keep running quietly in the bottom-right system tray when closed.",
      prefStartTitle: "Launch on Windows Startup",
      prefStartDesc: "Automatically starts minimized to the system tray at login.",
      btnWinSound: "Windows Sound Settings",
      btnClassicSound: "Classic Sound Panel (mmsys.cpl)",
      legalTitle: "Legal Disclaimer & Limitation of Liability (MIT License)",
      legalBody: "This software is an independent, unofficial, open-source community project and is NOT affiliated with, endorsed by, or connected to James Donkey or any trademark holder. Provided \"AS IS\" without warranty of any kind. Users assume full responsibility for volume levels, hearing safety, system audio changes, and optional third-party Equalizer APO installation.",
      // Dynamic strings
      dspOn: "DSP ON",
      dspOff: "DSP OFF",
      hwConnected: (khz) => `712 Connected · ${khz} kHz`,
      hwDisconnected: "712 Disconnected",
      hwUnpluggedDesc: "Headset not detected — check USB connection",
      mutedUpper: "MUTED",
      micQuickOn: "Mic: Active",
      micQuickOff: "Mic: Muted",
      micBtnMute: "Mute Mic",
      micBtnUnmute: "Unmute Mic",
      sidetoneQuickOn: "Sidetone: On",
      sidetoneQuickOff: "Sidetone: Off",
      notFound: "Not Found",
      notDetected: "Not Detected",
      sidetoneSupported: "Supported (Zero-Latency)",
      none: "None",
      balCenter: "Center (0)",
      balLeft: (v) => `Left ${v}%`,
      balRight: (v) => `Right ${v}%`,
      s71On: "7.1 On",
      s71Off: "7.1 Off",
      badgeOn: "ON",
      badgeOff: "OFF",
      apoActivePill: "APO DSP Active",
      apoNeedDevicePill: "APO Device Setup Needed",
      apoMissingPill: "APO Not Installed",
      apoBannerMissingTitle: "Equalizer APO is required for system-wide EQ & Virtual 7.1",
      apoBannerMissingDesc: "Direct hardware controls (Volume, Balance, 0-31 dB Mic Boost, Sidetone) work right now. Install free open-source Equalizer APO for ~0 ms system-wide EQ & 7.1.",
      apoBannerHookTitle: "Equalizer APO is installed, but 712 Speakers are not selected yet",
      apoBannerHookDesc: "Open Device Selector from the System & APO Setup tab, check 712 Speakers & 712 Microphone, and reboot.",
      apoBannerPermTitle: "Write permission required for Equalizer APO config folder",
      apoBannerPermDesc: "Check config folder permissions or run the app once as Administrator.",
      installed: "Installed",
      notInstalled: "Not Installed",
      hooked: "Hooked (Active)",
      notHooked: "Not Selected",
      writable: "Writable",
      permNeeded: "Permission Needed",
      ready: "Ready",
      delPresetTip: "Delete profile",
      cardFront: "FRONT",
      cardRear: "REAR",
      cardLeft: "LEFT",
      cardRight: "RIGHT",
      speakers: { FL: "Front Left", C: "Center", FR: "Front Right", SR: "Side Right", RR: "Rear Right", RL: "Rear Left", SL: "Side Left", LFE: "Subwoofer" },
      presets: {
        flat: { name: "Balanced (Flat)", cat: "General", desc: "Uncolored neutral studio frequency response" },
        jd712_clean: { name: "JD 712 Clean Balance", cat: "Custom", desc: "Cleans upper-bass muddiness and balances highs on 712 drivers" },
        fps_footsteps: { name: "FPS Footsteps", cat: "Gaming", desc: "Tames explosions and highlights footsteps for Valorant, CS2, PUBG" },
        rpg_immersion: { name: "RPG / Open World", cat: "Gaming", desc: "Rich cinematic sub-bass, wide stage, and clear dialogue" },
        bass_boost: { name: "Deep Bass", cat: "Music", desc: "Punchy sub-bass emphasis with controlled treble sparkle" },
        music_vshape: { name: "Music (Vibrant V)", cat: "Music", desc: "Energetic V-shape tuning for pop, electronic, and rock" },
        cinema: { name: "Cinema & TV", cat: "Media", desc: "Clear speech intelligibility with deep theatrical impact" },
        vocal_podcast: { name: "Vocal & Chat", cat: "Media", desc: "Crystal-clear voice focus for Discord, streams, and podcasts" }
      }
    }
  };

  let lang = "tr";
  let state = {
    hardware: null,
    dsp: null,
    apo: null,
    builtInPresets: []
  };

  let draggingSpeakerId = null;
  let activeTestTarget = null;
  let lastSpectrum = new Array(24).fill(0);

  const $ = (id) => document.getElementById(id);
  const T = () => I18N[lang] || I18N.tr;

  function send(cmd, payload = {}) {
    if (window.chrome && window.chrome.webview) {
      window.chrome.webview.postMessage({ cmd, payload });
    }
  }

  function formatDb(v) {
    const num = Number(v || 0);
    return `${num >= 0 ? "+" : ""}${num.toFixed(1)} dB`;
  }

  // --- Language Application ---
  function applyLanguage(newLang) {
    lang = newLang === "en" ? "en" : "tr";
    document.documentElement.lang = lang;
    const dict = T();

    document.querySelectorAll("[data-i18n]").forEach((el) => {
      const key = el.dataset.i18n;
      if (typeof dict[key] === "string") el.textContent = dict[key];
    });
    document.querySelectorAll("[data-i18n-placeholder]").forEach((el) => {
      const key = el.dataset.i18nPlaceholder;
      if (typeof dict[key] === "string") el.placeholder = dict[key];
    });
    document.querySelectorAll("[data-i18n-title]").forEach((el) => {
      const key = el.dataset.i18nTitle;
      if (typeof dict[key] === "string") el.title = dict[key];
    });

    document.querySelectorAll(".lang-btn").forEach((btn) => {
      btn.classList.toggle("active", btn.dataset.lang === lang);
    });

    if (state.hardware) renderHardware(state.hardware);
    if (state.dsp) renderDsp(state.dsp);
    if (state.apo) renderApo(state.apo);
    renderPresets();
    renderSpeakerTestButtons();
    drawRadar();
  }

  document.querySelectorAll(".lang-btn").forEach((btn) => {
    btn.addEventListener("click", () => {
      const target = btn.dataset.lang;
      if (target === lang) return;
      applyLanguage(target);
      if (state.dsp) state.dsp.language = target;
      send("setLanguage", { value: target });
    });
  });

  // --- Navigation ---
  function switchTab(tabName) {
    document.querySelectorAll(".nav-item").forEach((b) => {
      b.classList.toggle("active", b.dataset.tab === tabName);
    });
    document.querySelectorAll(".tab-panel").forEach((p) => {
      p.classList.toggle("active", p.id === `tab-${tabName}`);
    });
    if (tabName === "eq") {
      requestAnimationFrame(() => {
        drawEqCurve();
        drawSpectrum(lastSpectrum);
      });
    } else if (tabName === "surround") {
      requestAnimationFrame(drawRadar);
    }
  }

  document.querySelectorAll(".nav-item").forEach((btn) => {
    btn.addEventListener("click", () => switchTab(btn.dataset.tab));
  });

  // --- Window Chrome Controls ---
  $("dragZone").addEventListener("mousedown", (e) => {
    if (e.button === 0) send("windowDragStart");
  });
  $("dragZone").addEventListener("dblclick", () => send("windowToggleMaximize"));
  $("btnWinMin").addEventListener("click", () => send("windowMinimize"));
  $("btnWinMax").addEventListener("click", () => send("windowToggleMaximize"));
  $("btnWinClose").addEventListener("click", () => send("windowClose"));

  $("pillHw").addEventListener("click", () => send("refreshDevices"));
  $("pillApo").addEventListener("click", () => switchTab("system"));
  $("btnBannerSetup").addEventListener("click", () => switchTab("system"));

  // --- Build 10-Band EQ Sliders ---
  const eqContainer = $("eqSliders");
  const eqInputs = [];
  const eqLabels = [];

  FREQS.forEach((hz, idx) => {
    const col = document.createElement("div");
    col.className = "eq-band";

    const valEl = document.createElement("span");
    valEl.className = "eq-val mono";
    valEl.textContent = "0.0";

    const box = document.createElement("div");
    box.className = "eq-slider-box";

    const input = document.createElement("input");
    input.type = "range";
    input.min = "-12";
    input.max = "12";
    input.step = "0.5";
    input.value = "0";
    input.className = "eq-vertical";

    input.addEventListener("input", () => {
      if (!state.dsp) return;
      const v = parseFloat(input.value);
      state.dsp.eqBands[idx] = v;
      state.dsp.activePresetId = "custom";
      valEl.textContent = `${v >= 0 ? "+" : ""}${v.toFixed(1)}`;
      drawEqCurve();
      highlightActivePreset();
      pushDspUpdate();
    });

    input.addEventListener("dblclick", () => {
      if (!state.dsp) return;
      input.value = "0";
      state.dsp.eqBands[idx] = 0;
      state.dsp.activePresetId = "custom";
      valEl.textContent = "0.0";
      drawEqCurve();
      highlightActivePreset();
      pushDspUpdate();
    });

    const freqEl = document.createElement("span");
    freqEl.className = "eq-freq mono";
    freqEl.textContent = FREQ_LABELS[idx];

    box.appendChild(input);
    col.appendChild(valEl);
    col.appendChild(box);
    col.appendChild(freqEl);
    eqContainer.appendChild(col);

    eqInputs.push(input);
    eqLabels.push(valEl);
  });

  // --- Master & Hardware Controls ---
  $("chkMasterDsp").addEventListener("change", (e) => {
    if (!state.dsp) return;
    state.dsp.dspEnabled = e.target.checked;
    $("lblMasterDsp").textContent = e.target.checked ? T().dspOn : T().dspOff;
    pushDspUpdate();
  });

  $("rngSpeakerVol").addEventListener("input", (e) => {
    const v = parseInt(e.target.value, 10);
    $("lblQuickVol").textContent = `${v}%`;
    send("setSpeakerVolume", { value: v });
  });

  $("btnQuickSpkMute").addEventListener("click", () => {
    if (!state.hardware) return;
    send("setSpeakerMute", { value: !state.hardware.speakerMuted });
  });

  $("btnQuickMicMute").addEventListener("click", () => {
    if (!state.hardware) return;
    send("setMicMute", { value: !state.hardware.micMuted });
  });

  $("btnMicMuteMain").addEventListener("click", () => {
    if (!state.hardware) return;
    send("setMicMute", { value: !state.hardware.micMuted });
  });

  $("btnQuickSidetone").addEventListener("click", () => {
    if (!state.hardware || !state.hardware.hasHardwareSidetone) return;
    send("setSidetoneEnabled", { value: !state.hardware.sidetoneEnabled });
  });

  $("rngBalance").addEventListener("input", (e) => {
    const v = parseInt(e.target.value, 10);
    updateBalanceLabel(v);
    send("setBalance", { value: v });
  });

  $("btnBalanceReset").addEventListener("click", () => {
    $("rngBalance").value = "0";
    updateBalanceLabel(0);
    send("setBalance", { value: 0 });
  });

  // --- Tone Enhancers ---
  $("chkAutoPreamp").addEventListener("change", (e) => {
    if (!state.dsp) return;
    state.dsp.autoPreamp = e.target.checked;
    pushDspUpdate();
  });

  $("rngBassBoost").addEventListener("input", (e) => {
    if (!state.dsp) return;
    const v = parseFloat(e.target.value);
    state.dsp.bassBoostDb = v;
    $("lblBassBoost").textContent = formatDb(v);
    drawEqCurve();
    pushDspUpdate();
  });

  $("rngClarity").addEventListener("input", (e) => {
    if (!state.dsp) return;
    const v = parseFloat(e.target.value);
    state.dsp.clarityDb = v;
    $("lblClarity").textContent = formatDb(v);
    drawEqCurve();
    pushDspUpdate();
  });

  $("rngStereoWidth").addEventListener("input", (e) => {
    if (!state.dsp) return;
    const pct = parseInt(e.target.value, 10);
    state.dsp.stereoWidth = pct / 100.0;
    $("lblStereoWidth").textContent = `${pct}%`;
    pushDspUpdate();
  });

  $("rngPreamp").addEventListener("input", (e) => {
    if (!state.dsp) return;
    const v = parseFloat(e.target.value);
    state.dsp.preampDb = v;
    $("lblPreamp").textContent = formatDb(v);
    pushDspUpdate();
  });

  $("chkEqEnabled").addEventListener("change", (e) => {
    if (!state.dsp) return;
    state.dsp.eqEnabled = e.target.checked;
    drawEqCurve();
    pushDspUpdate();
  });

  $("btnEqReset").addEventListener("click", () => send("applyPreset", { id: "flat" }));

  $("btnSavePreset").addEventListener("click", () => {
    const name = $("txtNewPreset").value.trim();
    if (!name) return;
    $("txtNewPreset").value = "";
    send("saveCustomPreset", { name });
  });

  $("txtNewPreset").addEventListener("keydown", (e) => {
    if (e.key === "Enter") $("btnSavePreset").click();
  });

  // --- Virtual 7.1 Surround Controls ---
  $("chkSurroundEnabled").addEventListener("change", (e) => {
    if (!state.dsp) return;
    state.dsp.surroundEnabled = e.target.checked;
    updateSurroundBadges();
    drawRadar();
    pushDspUpdate();
  });

  $("rngSurroundIntensity").addEventListener("input", (e) => {
    if (!state.dsp) return;
    const pct = parseInt(e.target.value, 10);
    state.dsp.surroundIntensity = pct / 100.0;
    $("lblSurroundIntensity").textContent = `${pct}%`;
    drawRadar();
    pushDspUpdate();
  });

  $("rngSurroundRot").addEventListener("input", (e) => {
    if (!state.dsp) return;
    const deg = parseInt(e.target.value, 10);
    state.dsp.surroundRotationDeg = deg;
    $("lblSurroundRot").textContent = `${deg}°`;
    drawRadar();
    pushDspUpdate();
  });

  $("btnRotLeft").addEventListener("click", () => stepRotation(-15));
  $("btnRotRight").addEventListener("click", () => stepRotation(15));
  $("btnRotZero").addEventListener("click", () => setRotation(0));

  function stepRotation(delta) {
    if (!state.dsp) return;
    let next = (state.dsp.surroundRotationDeg || 0) + delta;
    if (next > 180) next -= 360;
    if (next < -180) next += 360;
    setRotation(next);
  }

  function setRotation(deg) {
    if (!state.dsp) return;
    state.dsp.surroundRotationDeg = deg;
    $("rngSurroundRot").value = String(deg);
    $("lblSurroundRot").textContent = `${deg}°`;
    drawRadar();
    pushDspUpdate();
  }

  $("btnTest360").addEventListener("click", () => send("playSoundTest", { target: "360" }));
  $("btnQuickTestSweep").addEventListener("click", () => send("playSoundTest", { target: "360" }));
  $("btnEnvTest").addEventListener("click", () => send("playSoundTest", { target: "360" }));
  $("btnStopTest").addEventListener("click", () => send("stopSoundTest"));
  $("btnResetSpeakers").addEventListener("click", () => send("resetSpeakers"));

  // --- Microphone & Sidetone Controls ---
  $("rngMicVol").addEventListener("input", (e) => {
    const v = parseInt(e.target.value, 10);
    $("lblMicVol").textContent = `${v}%`;
    send("setMicVolume", { value: v });
  });

  $("rngMicGain").addEventListener("input", (e) => {
    const v = parseFloat(e.target.value);
    $("lblMicGain").textContent = formatDb(v);
    send("setMicGainDb", { value: v });
  });

  $("chkSidetone").addEventListener("change", (e) => {
    $("lblSidetoneState").textContent = e.target.checked ? T().lblOn : T().lblOff;
    send("setSidetoneEnabled", { value: e.target.checked });
  });

  $("rngSidetoneGain").addEventListener("input", (e) => {
    const v = parseFloat(e.target.value);
    $("lblSidetoneGain").textContent = formatDb(v);
    send("setSidetoneGainDb", { value: v });
  });

  $("chkMicDsp").addEventListener("change", (e) => {
    if (!state.dsp) return;
    state.dsp.micDspEnabled = e.target.checked;
    pushDspUpdate();
  });

  $("chkMicHp").addEventListener("change", (e) => {
    if (!state.dsp) return;
    state.dsp.micHighPassEnabled = e.target.checked;
    pushDspUpdate();
  });

  $("rngMicHpHz").addEventListener("input", (e) => {
    if (!state.dsp) return;
    const hz = parseInt(e.target.value, 10);
    state.dsp.micHighPassHz = hz;
    $("lblMicHpHz").textContent = `${hz} Hz`;
    pushDspUpdate();
  });

  $("rngMicSwBoost").addEventListener("input", (e) => {
    if (!state.dsp) return;
    const v = parseFloat(e.target.value);
    state.dsp.micSoftwareBoostDb = v;
    $("lblMicSwBoost").textContent = formatDb(v);
    pushDspUpdate();
  });

  document.querySelectorAll(".voice-card").forEach((btn) => {
    btn.addEventListener("click", () => {
      if (!state.dsp) return;
      state.dsp.micVoicePreset = btn.dataset.voice;
      document.querySelectorAll(".voice-card").forEach((c) => c.classList.toggle("active", c === btn));
      pushDspUpdate();
    });
  });

  // --- Environment Controls ---
  document.querySelectorAll(".env-card").forEach((btn) => {
    btn.addEventListener("click", () => {
      if (!state.dsp) return;
      state.dsp.environmentMode = btn.dataset.env;
      document.querySelectorAll(".env-card").forEach((c) => c.classList.toggle("active", c === btn));
      pushDspUpdate();
    });
  });

  $("rngEnvMix").addEventListener("input", (e) => {
    if (!state.dsp) return;
    const pct = parseInt(e.target.value, 10);
    state.dsp.environmentMix = pct / 100.0;
    $("lblEnvMix").textContent = `${pct}%`;
    pushDspUpdate();
  });

  // --- System & APO Wizard Controls ---
  $("btnRefreshApo").addEventListener("click", () => send("refreshApoStatus"));
  $("btnDownloadApo").addEventListener("click", () => send("openApoDownload"));
  $("btnLaunchConfigurator").addEventListener("click", () => send("launchApoConfigurator"));
  $("btnRefreshHw").addEventListener("click", () => send("refreshDevices"));
  $("btnWinSound").addEventListener("click", () => send("openWindowsSoundSettings"));
  $("btnClassicSound").addEventListener("click", () => send("openClassicSoundPanel"));

  $("chkMinToTray").addEventListener("change", (e) => {
    send("setMinimizeToTray", { value: e.target.checked });
  });
  $("chkStartWithWin").addEventListener("change", (e) => {
    send("setStartWithWindows", { value: e.target.checked });
  });

  function pushDspUpdate() {
    if (!state.dsp) return;
    send("updateDsp", state.dsp);
  }

  // --- Render Full State Snapshot ---
  function applySnapshot(snap) {
    state = snap;
    const incomingLang = snap.dsp?.language === "en" ? "en" : "tr";
    if (incomingLang !== lang) {
      applyLanguage(incomingLang);
    } else {
      renderHardware(snap.hardware);
      renderDsp(snap.dsp);
      renderApo(snap.apo);
      renderPresets();
      renderSpeakerTestButtons();
    }
    if (snap.lastRemoteButton) {
      $("remoteToast").textContent = snap.lastRemoteButton;
    }
    drawEqCurve();
    drawRadar();
  }

  function renderHardware(hw) {
    if (!hw) return;
    const d = T();

    const dotHw = $("dotHw");
    dotHw.className = "dot " + (hw.connected ? "ok" : "err");
    $("labelHw").textContent = hw.connected
      ? d.hwConnected(Math.round(hw.renderSampleRate / 1000))
      : d.hwDisconnected;

    $("lblRenderFormat").textContent = hw.connected
      ? `${hw.renderFriendlyName || "712"} · ${hw.renderSampleRate} Hz ${hw.renderChannels}ch`
      : d.hwUnpluggedDesc;

    $("rngSpeakerVol").value = String(hw.speakerVolumePercent);
    $("lblQuickVol").textContent = hw.speakerMuted ? d.mutedUpper : `${hw.speakerVolumePercent}%`;
    $("btnQuickSpkMute").classList.toggle("muted", !!hw.speakerMuted);

    $("rngBalance").value = String(hw.balancePercent || 0);
    updateBalanceLabel(hw.balancePercent || 0);

    // Mic
    $("rngMicVol").value = String(hw.micVolumePercent);
    $("lblMicVol").textContent = `${hw.micVolumePercent}%`;

    $("rngMicGain").min = String(hw.micGainMinDb ?? 0);
    $("rngMicGain").max = String(hw.micGainMaxDb ?? 31);
    $("rngMicGain").value = String(hw.micGainDb ?? 31);
    $("lblMicGain").textContent = formatDb(hw.micGainDb ?? 31);

    const micMuted = !!hw.micMuted;
    $("btnQuickMicMute").textContent = micMuted ? d.micQuickOff : d.micQuickOn;
    $("btnQuickMicMute").classList.toggle("danger", micMuted);
    $("btnMicMuteMain").textContent = micMuted ? d.micBtnUnmute : d.micBtnMute;
    $("btnMicMuteMain").classList.toggle("active", micMuted);

    // Hardware Sidetone
    $("chkSidetone").disabled = !hw.hasHardwareSidetone;
    $("rngSidetoneGain").disabled = !hw.hasHardwareSidetone;
    $("chkSidetone").checked = !!hw.sidetoneEnabled;
    $("lblSidetoneState").textContent = hw.hasHardwareSidetone
      ? (hw.sidetoneEnabled ? d.lblOn : d.lblOff)
      : d.notFound;

    $("rngSidetoneGain").min = String(hw.sidetoneMinDb ?? 0);
    $("rngSidetoneGain").max = String(hw.sidetoneMaxDb ?? 31);
    $("rngSidetoneGain").value = String(hw.sidetoneGainDb ?? 0);
    $("lblSidetoneGain").textContent = formatDb(hw.sidetoneGainDb ?? 0);

    $("btnQuickSidetone").textContent = hw.sidetoneEnabled ? d.sidetoneQuickOn : d.sidetoneQuickOff;
    $("btnQuickSidetone").classList.toggle("active", !!hw.sidetoneEnabled);

    // Diagnostics
    $("diagModel").textContent = hw.connected ? hw.deviceName : d.notDetected;
    $("diagUsbId").textContent = hw.usbId || "VID_0600 & PID_2216";
    $("diagRender").textContent = hw.renderFriendlyName || "-";
    $("diagCapture").textContent = hw.captureFriendlyName || "-";
    $("diagSidetone").textContent = hw.hasHardwareSidetone ? d.sidetoneSupported : d.none;
  }

  function renderDsp(dsp) {
    if (!dsp) return;
    const d = T();

    $("chkMasterDsp").checked = !!dsp.dspEnabled;
    $("lblMasterDsp").textContent = dsp.dspEnabled ? d.dspOn : d.dspOff;

    $("chkEqEnabled").checked = !!dsp.eqEnabled;
    $("chkAutoPreamp").checked = !!dsp.autoPreamp;

    $("rngBassBoost").value = String(dsp.bassBoostDb || 0);
    $("lblBassBoost").textContent = formatDb(dsp.bassBoostDb || 0);

    $("rngClarity").value = String(dsp.clarityDb || 0);
    $("lblClarity").textContent = formatDb(dsp.clarityDb || 0);

    const wPct = Math.round((dsp.stereoWidth || 1.0) * 100);
    $("rngStereoWidth").value = String(wPct);
    $("lblStereoWidth").textContent = `${wPct}%`;

    $("rngPreamp").value = String(dsp.preampDb || 0);
    $("lblPreamp").textContent = formatDb(dsp.preampDb || 0);

    for (let i = 0; i < 10; i++) {
      const v = dsp.eqBands?.[i] ?? 0;
      eqInputs[i].value = String(v);
      eqLabels[i].textContent = `${v >= 0 ? "+" : ""}${Number(v).toFixed(1)}`;
    }

    $("chkSurroundEnabled").checked = !!dsp.surroundEnabled;
    const sPct = Math.round((dsp.surroundIntensity ?? 0.72) * 100);
    $("rngSurroundIntensity").value = String(sPct);
    $("lblSurroundIntensity").textContent = `${sPct}%`;

    const rot = Math.round(dsp.surroundRotationDeg || 0);
    $("rngSurroundRot").value = String(rot);
    $("lblSurroundRot").textContent = `${rot}°`;
    updateSurroundBadges();

    // Mic DSP
    $("chkMicDsp").checked = !!dsp.micDspEnabled;
    $("chkMicHp").checked = !!dsp.micHighPassEnabled;
    $("rngMicHpHz").value = String(dsp.micHighPassHz || 90);
    $("lblMicHpHz").textContent = `${dsp.micHighPassHz || 90} Hz`;
    $("rngMicSwBoost").value = String(dsp.micSoftwareBoostDb || 0);
    $("lblMicSwBoost").textContent = formatDb(dsp.micSoftwareBoostDb || 0);

    document.querySelectorAll(".voice-card").forEach((c) => {
      c.classList.toggle("active", c.dataset.voice === dsp.micVoicePreset);
    });

    // Environment
    document.querySelectorAll(".env-card").forEach((c) => {
      c.classList.toggle("active", c.dataset.env === (dsp.environmentMode || "none"));
    });
    const envPct = Math.round((dsp.environmentMix ?? 0.35) * 100);
    $("rngEnvMix").value = String(envPct);
    $("lblEnvMix").textContent = `${envPct}%`;

    // App prefs
    $("chkMinToTray").checked = !!dsp.minimizeToTray;
    $("lblMinToTray").textContent = dsp.minimizeToTray ? d.lblOn : d.lblOff;
    $("chkStartWithWin").checked = !!dsp.startWithWindows;
    $("lblStartWithWin").textContent = dsp.startWithWindows ? d.lblOn : d.lblOff;
  }

  function renderApo(apo) {
    if (!apo) return;
    const d = T();

    const ready = apo.installed && apo.renderHooked && apo.configWritable;
    const dotApo = $("dotApo");
    dotApo.className = "dot " + (ready ? "ok" : apo.installed ? "warn" : "err");
    $("labelApo").textContent = ready
      ? d.apoActivePill
      : apo.installed
        ? d.apoNeedDevicePill
        : d.apoMissingPill;

    const banner = $("apoBanner");
    if (ready) {
      banner.classList.add("hidden");
    } else {
      banner.classList.remove("hidden");
      if (!apo.installed) {
        $("apoBannerTitle").textContent = d.apoBannerMissingTitle;
        $("apoBannerDesc").textContent = d.apoBannerMissingDesc;
      } else if (!apo.renderHooked) {
        $("apoBannerTitle").textContent = d.apoBannerHookTitle;
        $("apoBannerDesc").textContent = d.apoBannerHookDesc;
      } else {
        $("apoBannerTitle").textContent = d.apoBannerPermTitle;
        $("apoBannerDesc").textContent = apo.lastError || d.apoBannerPermDesc;
      }
    }

    setBadge("diagApoInstalled", apo.installed ? d.installed : d.notInstalled, apo.installed ? "ok" : "err");
    setBadge("diagApoRender", apo.renderHooked ? d.hooked : d.notHooked, apo.renderHooked ? "ok" : "warn");
    setBadge("diagApoCapture", apo.captureHooked ? d.hooked : d.notHooked, apo.captureHooked ? "ok" : "warn");
    setBadge("diagApoWritable", apo.configWritable ? d.writable : d.permNeeded, apo.configWritable ? "ok" : "warn");

    const errBox = $("apoErrorBox");
    if (apo.lastError) {
      errBox.textContent = apo.lastError;
      errBox.classList.remove("hidden");
    } else {
      errBox.classList.add("hidden");
    }

    $("statusSummary").textContent = apo.lastAppliedSummary || d.ready;
  }

  function setBadge(id, text, cls) {
    const el = $(id);
    el.textContent = text;
    el.className = `badge ${cls}`;
  }

  function updateBalanceLabel(v) {
    const d = T();
    if (v === 0) $("lblBalance").textContent = d.balCenter;
    else if (v < 0) $("lblBalance").textContent = d.balLeft(Math.abs(v));
    else $("lblBalance").textContent = d.balRight(v);
  }

  function updateSurroundBadges() {
    const d = T();
    const on = !!state.dsp?.surroundEnabled;
    $("lblSurroundToggle").textContent = on ? d.s71On : d.s71Off;
    const navBadge = $("badgeSurround");
    navBadge.textContent = on ? d.badgeOn : d.badgeOff;
    navBadge.classList.toggle("on", on);
  }

  // --- Preset Cards ---
  function renderPresets() {
    const grid = $("presetGrid");
    grid.innerHTML = "";
    const d = T();
    const all = [...(state.builtInPresets || []), ...(state.dsp?.customPresets || [])];

    all.forEach((preset) => {
      const card = document.createElement("div");
      card.className = "preset-card";
      card.dataset.presetId = preset.id;
      if (state.dsp?.activePresetId === preset.id) card.classList.add("active");

      const loc = preset.isBuiltIn ? d.presets[preset.id] : null;
      const cat = loc ? loc.cat : (lang === "en" ? "Custom" : preset.category);
      const name = loc ? loc.name : preset.name;
      const desc = loc ? loc.desc : (lang === "en" ? "Saved custom user profile" : preset.description);

      card.innerHTML = `
        <div class="preset-cat">${cat}</div>
        <div class="preset-name">${name}</div>
        <div class="preset-desc">${desc}</div>
      `;

      card.addEventListener("click", () => send("applyPreset", { id: preset.id }));

      if (!preset.isBuiltIn) {
        const del = document.createElement("button");
        del.className = "preset-del";
        del.title = d.delPresetTip;
        del.textContent = "×";
        del.addEventListener("click", (e) => {
          e.stopPropagation();
          send("deleteCustomPreset", { id: preset.id });
        });
        card.appendChild(del);
      }

      grid.appendChild(card);
    });
  }

  function highlightActivePreset() {
    document.querySelectorAll(".preset-card").forEach((c) => {
      c.classList.toggle("active", c.dataset.presetId === state.dsp?.activePresetId);
    });
  }

  // --- Speaker Test Buttons ---
  function renderSpeakerTestButtons() {
    const grid = $("speakerTestGrid");
    const speakers = state.dsp?.speakers || [];
    const spkNames = T().speakers;
    grid.innerHTML = "";

    speakers.forEach((s) => {
      const btn = document.createElement("button");
      btn.className = "spk-test-btn";
      const totalAngle = Math.round(normalizeDeg(s.angleDeg + (state.dsp?.surroundRotationDeg || 0)));
      const label = spkNames[s.id] || s.label;
      btn.innerHTML = `
        <div><strong>${s.id}</strong> · ${label}</div>
        <small class="mono">${totalAngle}°</small>
      `;
      btn.addEventListener("click", () => {
        activeTestTarget = s.id;
        drawRadar();
        send("playSoundTest", { target: s.id });
        setTimeout(() => {
          if (activeTestTarget === s.id) {
            activeTestTarget = null;
            drawRadar();
          }
        }, 780);
      });
      grid.appendChild(btn);
    });
  }

  // --- EQ Frequency Response Curve Canvas ---
  function drawEqCurve() {
    const canvas = $("eqCurveCanvas");
    if (!canvas || !state.dsp) return;

    const dpr = window.devicePixelRatio || 1;
    const w = canvas.clientWidth || 720;
    const h = canvas.clientHeight || 120;
    if (canvas.width !== w * dpr || canvas.height !== h * dpr) {
      canvas.width = w * dpr;
      canvas.height = h * dpr;
    }

    const ctx = canvas.getContext("2d");
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    ctx.clearRect(0, 0, w, h);

    const padX = 16;
    const padY = 14;
    const innerW = w - padX * 2;
    const innerH = h - padY * 2;
    const midY = padY + innerH * 0.5;

    ctx.lineWidth = 1;
    [-12, -6, 0, 6, 12].forEach((db) => {
      const y = midY - (db / 14) * (innerH * 0.5);
      ctx.beginPath();
      ctx.moveTo(padX, y);
      ctx.lineTo(w - padX, y);
      ctx.strokeStyle = db === 0 ? "rgba(245, 158, 11, 0.35)" : "rgba(148, 163, 184, 0.12)";
      ctx.stroke();
    });

    const bands = state.dsp.eqEnabled ? state.dsp.eqBands : new Array(10).fill(0);
    const bass = state.dsp.bassBoostDb || 0;
    const clarity = state.dsp.clarityDb || 0;

    const pts = [];
    const steps = 140;
    for (let s = 0; s <= steps; s++) {
      const t = s / steps;
      const logF = Math.log10(24) + t * (Math.log10(20000) - Math.log10(24));
      const f = Math.pow(10, logF);

      let db = 0;
      for (let i = 0; i < 10; i++) {
        const oct = Math.log2(f / FREQS[i]);
        db += (bands[i] || 0) * Math.exp(-oct * oct * 2.1);
      }

      if (bass > 0) {
        const shelf = 1 / (1 + Math.pow(f / 90, 2.2));
        db += bass * shelf;
      }

      if (clarity > 0) {
        const octC = Math.log2(f / 2800);
        db += clarity * Math.exp(-octC * octC * 1.9);
      }

      db = Math.max(-13.5, Math.min(13.5, db));
      const x = padX + t * innerW;
      const y = midY - (db / 14) * (innerH * 0.5);
      pts.push({ x, y });
    }

    const grad = ctx.createLinearGradient(0, padY, 0, h - padY);
    grad.addColorStop(0, "rgba(245, 158, 11, 0.36)");
    grad.addColorStop(0.5, "rgba(245, 158, 11, 0.08)");
    grad.addColorStop(1, "rgba(34, 211, 238, 0.18)");

    ctx.beginPath();
    ctx.moveTo(pts[0].x, midY);
    pts.forEach((p) => ctx.lineTo(p.x, p.y));
    ctx.lineTo(pts[pts.length - 1].x, midY);
    ctx.closePath();
    ctx.fillStyle = grad;
    ctx.fill();

    ctx.beginPath();
    pts.forEach((p, idx) => (idx === 0 ? ctx.moveTo(p.x, p.y) : ctx.lineTo(p.x, p.y)));
    ctx.strokeStyle = state.dsp.eqEnabled ? "#fbbf24" : "#64748b";
    ctx.lineWidth = 2.4;
    ctx.stroke();

    for (let i = 0; i < 10; i++) {
      const t = (Math.log10(FREQS[i]) - Math.log10(24)) / (Math.log10(20000) - Math.log10(24));
      const x = padX + t * innerW;
      const db = bands[i] || 0;
      const y = midY - (db / 14) * (innerH * 0.5);
      ctx.beginPath();
      ctx.arc(x, y, 3.6, 0, Math.PI * 2);
      ctx.fillStyle = "#090c11";
      ctx.fill();
      ctx.strokeStyle = "#fbbf24";
      ctx.lineWidth = 2;
      ctx.stroke();
    }
  }

  // --- Live 24-Band Spectrum Canvas ---
  function drawSpectrum(bands) {
    const canvas = $("spectrumCanvas");
    if (!canvas) return;
    const dpr = window.devicePixelRatio || 1;
    const w = canvas.clientWidth || 420;
    const h = canvas.clientHeight || 110;
    if (canvas.width !== w * dpr || canvas.height !== h * dpr) {
      canvas.width = w * dpr;
      canvas.height = h * dpr;
    }

    const ctx = canvas.getContext("2d");
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    ctx.clearRect(0, 0, w, h);

    const n = bands.length;
    const padX = 12;
    const padY = 10;
    const gap = 5;
    const barW = Math.max(4, (w - padX * 2 - gap * (n - 1)) / n);
    const maxH = h - padY * 2;

    for (let i = 0; i < n; i++) {
      const val = Math.max(0.03, Math.min(1, bands[i] || 0));
      const bh = val * maxH;
      const x = padX + i * (barW + gap);
      const y = h - padY - bh;

      const grad = ctx.createLinearGradient(0, h - padY, 0, padY);
      grad.addColorStop(0, "#d97706");
      grad.addColorStop(0.55, "#fbbf24");
      grad.addColorStop(1, "#22d3ee");

      ctx.fillStyle = grad;
      ctx.beginPath();
      ctx.roundRect(x, y, barW, bh, 3);
      ctx.fill();
    }
  }

  // --- Interactive 360° Speaker Shifter Radar ---
  const radar = $("radarCanvas");

  function getRadarMetrics() {
    const size = 420;
    return { size, cx: size / 2, cy: size / 2, maxR: 168 };
  }

  function speakerToXY(spk) {
    const { cx, cy, maxR } = getRadarMetrics();
    const rot = state.dsp?.surroundRotationDeg || 0;
    const rad = ((spk.angleDeg + rot - 90) * Math.PI) / 180;
    const r = Math.max(0.35, Math.min(1.0, spk.distance)) * maxR;
    return { x: cx + Math.cos(rad) * r, y: cy + Math.sin(rad) * r };
  }

  function drawRadar() {
    if (!radar || !state.dsp) return;
    const dpr = window.devicePixelRatio || 1;
    const { size, cx, cy, maxR } = getRadarMetrics();
    if (radar.width !== size * dpr || radar.height !== size * dpr) {
      radar.width = size * dpr;
      radar.height = size * dpr;
    }

    const ctx = radar.getContext("2d");
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    ctx.clearRect(0, 0, size, size);

    const enabled = !!state.dsp.surroundEnabled;
    const d = T();

    const bgGrad = ctx.createRadialGradient(cx, cy, 18, cx, cy, maxR + 28);
    bgGrad.addColorStop(0, enabled ? "rgba(34, 211, 238, 0.14)" : "rgba(148, 163, 184, 0.06)");
    bgGrad.addColorStop(1, "rgba(9, 12, 17, 0)");
    ctx.fillStyle = bgGrad;
    ctx.beginPath();
    ctx.arc(cx, cy, maxR + 28, 0, Math.PI * 2);
    ctx.fill();

    [0.35, 0.65, 1.0].forEach((f, idx) => {
      ctx.beginPath();
      ctx.arc(cx, cy, maxR * f, 0, Math.PI * 2);
      ctx.strokeStyle = idx === 2
        ? (enabled ? "rgba(34, 211, 238, 0.42)" : "rgba(148, 163, 184, 0.22)")
        : "rgba(148, 163, 184, 0.14)";
      ctx.lineWidth = idx === 2 ? 1.6 : 1;
      ctx.stroke();
    });

    ctx.strokeStyle = "rgba(148, 163, 184, 0.12)";
    ctx.lineWidth = 1;
    ctx.beginPath();
    ctx.moveTo(cx, cy - maxR - 8);
    ctx.lineTo(cx, cy + maxR + 8);
    ctx.moveTo(cx - maxR - 8, cy);
    ctx.lineTo(cx + maxR + 8, cy);
    ctx.stroke();

    ctx.fillStyle = "#64748b";
    ctx.font = "700 10.5px 'Segoe UI'";
    ctx.textAlign = "center";
    ctx.fillText(d.cardFront, cx, cy - maxR - 14);
    ctx.fillText(d.cardRear, cx, cy + maxR + 22);
    ctx.fillText(d.cardLeft, cx - maxR - 22, cy + 4);
    ctx.fillText(d.cardRight, cx + maxR + 22, cy + 4);

    ctx.beginPath();
    ctx.arc(cx, cy, 24, 0, Math.PI * 2);
    ctx.fillStyle = "#161d2d";
    ctx.fill();
    ctx.strokeStyle = enabled ? "#22d3ee" : "#475569";
    ctx.lineWidth = 2;
    ctx.stroke();

    ctx.fillStyle = enabled ? "#22d3ee" : "#94a3b8";
    ctx.font = "800 11px 'Segoe UI'";
    ctx.textAlign = "center";
    ctx.fillText("712", cx, cy + 4);

    const speakers = state.dsp.speakers || [];
    speakers.forEach((spk) => {
      const pos = speakerToXY(spk);
      const isActive = draggingSpeakerId === spk.id || activeTestTarget === spk.id;

      ctx.beginPath();
      ctx.moveTo(cx, cy);
      ctx.lineTo(pos.x, pos.y);
      ctx.strokeStyle = isActive
        ? "rgba(251, 191, 36, 0.65)"
        : enabled
          ? "rgba(34, 211, 238, 0.24)"
          : "rgba(100, 116, 139, 0.16)";
      ctx.lineWidth = isActive ? 2 : 1.2;
      ctx.stroke();

      ctx.beginPath();
      ctx.arc(pos.x, pos.y, isActive ? 22 : 19, 0, Math.PI * 2);
      ctx.fillStyle = isActive
        ? "#f59e0b"
        : spk.id === "LFE"
          ? "#1e293b"
          : enabled
            ? "#132334"
            : "#161d2d";
      ctx.fill();
      ctx.strokeStyle = isActive
        ? "#fde68a"
        : spk.id === "LFE"
          ? "#f59e0b"
          : enabled
            ? "#22d3ee"
            : "#475569";
      ctx.lineWidth = isActive ? 2.5 : 1.8;
      ctx.stroke();

      ctx.fillStyle = isActive ? "#090c11" : "#eef2f8";
      ctx.font = "800 11px 'Segoe UI'";
      ctx.textAlign = "center";
      ctx.fillText(spk.id, pos.x, pos.y + 4);
    });
  }

  function getCanvasMouse(e) {
    const rect = radar.getBoundingClientRect();
    const scaleX = 420 / rect.width;
    const scaleY = 420 / rect.height;
    return {
      x: (e.clientX - rect.left) * scaleX,
      y: (e.clientY - rect.top) * scaleY
    };
  }

  let dragMoved = false;

  radar.addEventListener("mousedown", (e) => {
    if (!state.dsp) return;
    const pt = getCanvasMouse(e);
    dragMoved = false;
    for (const spk of state.dsp.speakers || []) {
      const pos = speakerToXY(spk);
      if (Math.hypot(pt.x - pos.x, pt.y - pos.y) <= 23) {
        draggingSpeakerId = spk.id;
        drawRadar();
        break;
      }
    }
  });

  window.addEventListener("mousemove", (e) => {
    if (!draggingSpeakerId || !state.dsp) return;
    dragMoved = true;
    const pt = getCanvasMouse(e);
    const { cx, cy, maxR } = getRadarMetrics();
    const dx = pt.x - cx;
    const dy = pt.y - cy;
    const dist = Math.max(0.35, Math.min(1.0, Math.hypot(dx, dy) / maxR));
    const absDeg = (Math.atan2(dy, dx) * 180) / Math.PI + 90;
    const relDeg = normalizeDeg(absDeg - (state.dsp.surroundRotationDeg || 0));

    const spk = state.dsp.speakers.find((s) => s.id === draggingSpeakerId);
    if (spk) {
      spk.angleDeg = Math.round(relDeg);
      spk.distance = Number(dist.toFixed(2));
      drawRadar();
      pushDspUpdate();
    }
  });

  window.addEventListener("mouseup", () => {
    if (!draggingSpeakerId) return;
    const clickedId = draggingSpeakerId;
    draggingSpeakerId = null;
    if (!dragMoved) {
      activeTestTarget = clickedId;
      send("playSoundTest", { target: clickedId });
      setTimeout(() => {
        if (activeTestTarget === clickedId) {
          activeTestTarget = null;
          drawRadar();
        }
      }, 780);
    } else {
      renderSpeakerTestButtons();
    }
    drawRadar();
  });

  function normalizeDeg(d) {
    let a = d % 360;
    if (a > 180) a -= 360;
    if (a < -180) a += 360;
    return a;
  }

  // --- Incoming Messages from C# Host ---
  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener("message", (event) => {
      const msg = event.data;
      if (!msg || !msg.type) return;

      switch (msg.type) {
        case "snapshot":
          applySnapshot(msg.data);
          break;
        case "apoStatus":
          state.apo = msg.data;
          renderApo(msg.data);
          break;
        case "remoteEvent":
          if (msg.data?.text) $("remoteToast").textContent = msg.data.text;
          break;
        case "meter":
          if (msg.data) {
            $("meterLeft").style.width = `${Math.round((msg.data.peakLeft || 0) * 100)}%`;
            $("meterRight").style.width = `${Math.round((msg.data.peakRight || 0) * 100)}%`;
            $("meterMic").style.width = `${Math.round((msg.data.micPeak || 0) * 100)}%`;
            if (Array.isArray(msg.data.spectrum)) {
              lastSpectrum = msg.data.spectrum;
              if ($("tab-eq").classList.contains("active")) {
                drawSpectrum(lastSpectrum);
              }
            }
          }
          break;
      }
    });
  }

  window.addEventListener("resize", () => {
    drawEqCurve();
    drawSpectrum(lastSpectrum);
  });

  applyLanguage("tr");
  send("getState");
})();
