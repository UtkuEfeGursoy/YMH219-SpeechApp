<div align="center">

# Dual-Deck Mastering Console — TTS & STT (`YMH219-SpeechApp`)

**Ses donanımı konsollarından ilham alan çift güverteli koyu arayüzde Text-to-Speech sentezi ve mikrofon Speech-to-Text dikte.**

[![.NET](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[![NuGet](https://img.shields.io/badge/NuGet-System.Speech%208.0.0-14B8A6?style=flat-square)](#kullanılan-teknoloji-ve-nuget-paketleri)
[![UI](https://img.shields.io/badge/UI-Dual--Deck%20Console-F97316?style=flat-square)](#tasarım-sistemi-ve-uiux-mimarisi)
[![E2E](https://img.shields.io/badge/E2E%20Doğrulama-Geçti-10B981?style=flat-square)](#bilinen-sınırlamalar--geliştirme-notları)

</div>

---

## Proje Adı ve Kısa Açıklama

**YMH219-SpeechApp**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında geliştirilmiş, yazılı metinleri seslendiren (**Deck A — TTS**) ve mikrofondan alınan konuşmayı zaman damgalı metne dönüştüren (**Deck B — STT**) çift yönlü bir ses işleme uygulamasıdır.

> [!NOTE]
> **Stüdyo Güvertesi (Dual-Deck) Yaklaşımı:** Yatay üst banner yerine pencerenin tamamını iki eşit (%50 / %50) donanım modülü olarak bölen, Teal (`#14B8A6`) TTS ve Coral (`#F97316`) STT kimlikli koyu ses mastering konsolu tasarlandı.

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Katman | Teknoloji / Bileşen | Rolü |
| :--- | :--- | :--- |
| **Hedef Çatı** | `.NET 8.0 (LTS)` (`net8.0-windows`) | Geniş Visual Studio 2022+ desteği ve `System.Speech` API kararlılığı |
| **Dil & Arayüz** | C# 12 + Windows Forms + `AudioDeckControls` | Özel GDI+ `DeckPanel`, `StudioSlider`, `StudioWaveMeter`, `DeckRichPad` |
| **NuGet Paketi** | **`System.Speech` (`8.0.0`)** | `SpeechSynthesizer` (TTS) ve `SpeechRecognitionEngine` (STT) altyapısı |

---

## Kurulum ve Çalıştırma Adımları

### 1. Visual Studio 2022+ ile Çalıştırma
```bash
git clone https://github.com/UtkuEfeGursoy/YMH219-SpeechApp.git
```
1. `YMH219-SpeechApp.sln` çözüm dosyasını Visual Studio'da açın.
2. NuGet paketi (`System.Speech`) otomatik geri yüklendikten sonra **`F5`** ile başlatın.

### 2. .NET CLI ile Çalıştırma
```bash
cd YMH219-SpeechApp
dotnet run --project YMH219-SpeechApp/YMH219-SpeechApp.csproj
```

---

## Uygulamanın Temel Özellikleri

- **Deck A — Text-to-Speech Sentezleyici:** Kurulu TTS ses profili seçimi, özel `StudioSlider` ile okuma hızı (`-10..+10`) ve ses seviyesi (`0..100`) ayarı, `.txt Aç` yükleme, `Sesli Oku` / `Duraklat` / `Durdur` ve canlı okuma ilerleme çubuğu (`SpeakProgress`).
- **Deck B — Speech-to-Text Dikte:** Yüklü Windows konuşma tanıma motorlarını listeleme, `Dinlemeyi Başlat` / `Durdur`, canlı dikte metni ve güven yüzdeli zaman damgalı geçmiş listesi (`[HH:mm:ss] (Güven: %XX)`), `.txt Kaydet`.
- **Reaktif Dalga Göstergesi (`StudioWaveMeter`):** Hangi deck aktifse ilgili güvertede gerçek zamanlı 24 çubuklu ekolayzer animasyonu ve durum rozeti güncellenir.
- **Güvenli Hata Yönetimi:** Mikrofon veya Windows konuşma tanıma dil paketi bulunamadığında çökmeden açıklayıcı Türkçe yönlendirme mesajı verir.

---

## Tasarım Sistemi ve UI/UX Mimarisi

| Tasarım Boyutu | Uygulanan Karar |
| :--- | :--- |
| **Yerleşim Geometrisi** | Üst barsız tam boy `TableLayoutPanel` (2 eşit sütun) + `28px` alt telemetri satırı |
| **Renk Paleti** | Konsol Zemin `#11131A` · Güverte Yüzeyi `#191D28` · Deck A Teal `#14B8A6` · Deck B Coral `#F97316` |
| **Özel Kontroller** | `StudioSlider` (koyu ray + parlak başlık), `StudioWaveMeter` ve odak çerçeveli `DeckRichPad` (`UI/AudioDeckControls.cs`) |

---

## Son Güncelleme — Neler Değişti (v3.0)?

- **Üst Bar Kaldırıldı:** Ortak başlık/altlık barları yerine koyu **Dual-Deck Audio Mastering** tasarımına geçildi.
- **E2E Doğrulama & Başlık Yerleşimi:** Yüklü TTS/STT motor sorguları ve eksik tanıma paketi hata yönetimi doğrulandı; `Deck A` / `Deck B` başlık alanları genişletilerek kırpılma tamamen önlendi.

---

## Ekran Görüntüleri

### 1. Dual-Deck Konsol — Boşta Durumu (Deck A Teal & Deck B Coral)
![Ana Ekran](docs/screenshot-1.png)

### 2. Aktif TTS Seslendirme, Ekolayzer Dalgaları ve Zaman Damgalı Kayıtlar
![Aktif Seslendirme Ekranı](docs/screenshot-2.png)

---

## Bilinen Sınırlamalar / Geliştirme Notları

- **Neden `.NET 8.0 (LTS)` Seçildi?** Farklı bilgisayarlarda ve Visual Studio 2022+ kurulumlarında uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan `.NET 8.0` hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil güncel SDK'larla sorunsuz derlenir.
- `System.Speech.Recognition` özelliği, Windows Ayarları > Konuşma altında yüklü konuşma tanıma dil paketlerine (`InstalledRecognizers`) ve aktif bir mikrofona bağlıdır.

---

## Öğrenci Bilgileri

| Alan | Bilgi |
| :--- | :--- |
| **Adı Soyadı** | Utku Efe Gürsoy |
| **Öğrenci Numarası** | `250542005` |
| **Ders** | Nesne Tabanlı Programlama (`YMH 219`) |
