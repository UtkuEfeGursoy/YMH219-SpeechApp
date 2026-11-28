<div align="center">

# Dual-Deck Speech Studio — Türkçe TTS & Çevrimdışı STT

**Yerleşik Türkçe Ses Sentezleme (`Tolga tr-TR`) ve Çevrimdışı Konuşma Tanıma (`Vosk tr-TR`)**

`YMH 219 · Nesne Tabanlı Programlama · Utku Efe Gürsoy (250542005)`

[![.NET](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?style=flat-square)](#)
[![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4?style=flat-square)](#)
[![NuGet](https://img.shields.io/badge/NuGet-Vosk%20%2B%20NAudio-14B8A6?style=flat-square)](#)

<br>

<img src="docs/screenshot-2.png" alt="Dual-Deck Türkçe Ses Konsolu" width="820">

</div>

---

## Proje Adı ve Kısa Açıklama
**YMH219-SpeechApp**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında geliştirilmiş; yazılı Türkçe metinleri seslendiren (**Text-to-Speech**) ve mikrofondan veya `.wav` dosyasından alınan Türkçe konuşmayı internet bağlantısı olmadan metne dönüştüren (**Speech-to-Text**) çift yönlü bir Windows Forms uygulamasıdır.

---

## Sınıf ve Mimari Yapı (OOP)

| Sınıf | Konum | Sorumluluk |
| :--- | :--- | :--- |
| `TextToSpeechService` | `Services/TextToSpeechService.cs` | Windows OneCore/SAPI5 Türkçe ses keşfi, hız/ses ayarı, `NAudio` oynatma ve `.wav` sentezi |
| `SpeechToTextService` | `Services/SpeechToTextService.cs` | Yerleşik çevrimdışı `Vosk tr-TR` modeli ve `NAudio.WaveInEvent` ile canlı dikte / `.wav` çözümü |
| `RecognitionLogEntry` | `Models/RecognitionLogEntry.cs` | Tanınan metin, güven yüzdesi ve zaman damgası modeli |
| `AudioDeckControls` | `UI/AudioDeckControls.cs` | Çift kanallı konsol düzeni, `StudioSlider` kaydırıcıları ve `StudioWaveMeter` göstergesi |

```mermaid
classDiagram
    class MainForm
    class TextToSpeechService {
        +GetInstalledVoices()
        +SpeakAsync()
        +PauseOrResume()
        +Stop()
        +SynthesizeToWavFile()
    }
    class SpeechToTextService {
        +GetAvailableEngines()
        +StartListening()
        +StopListening()
        +TranscribeWavFile()
    }
    class RecognitionLogEntry {
        +Text
        +Confidence
        +Timestamp
    }

    MainForm --> TextToSpeechService
    MainForm --> SpeechToTextService
    SpeechToTextService ..> RecognitionLogEntry
```

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Bileşen | Kullanım |
| :--- | :--- |
| **Dil ve Çatı** | C# 12 / `.NET 8.0` (`net8.0-windows`, `x64`, Windows Forms) |
| **`Vosk` (`0.3.38`)** | Yerleşik `Models/vosk-model-small-tr-0.3` ile çevrimdışı Türkçe konuşma tanıma |
| **`NAudio` (`2.2.1`)** | Mikrofon (`WaveInEvent`), gerçek zamanlı oynatma (`WaveOutEvent`) ve `.wav` örnekleyici |
| **`System.Speech` (`8.0.0`)** | Windows ses sentezi/tanıma arayüzü ve OneCore (`Microsoft Tolga - tr-TR`) desteği |

---

## Kurulum ve Çalıştırma Adımları

### Visual Studio 2022+ ile Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/UtkuEfeGursoy/YMH219-SpeechApp.git`
2. `YMH219-SpeechApp.sln` dosyasını açın; NuGet paketleri geri yüklendikten sonra `F5` ile çalıştırın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-SpeechApp
dotnet run --project YMH219-SpeechApp/YMH219-SpeechApp.csproj
```

---

## Uygulamanın Temel Özellikleri
- **Yerleşik Türkçe Text-to-Speech:** Windows OneCore (`Microsoft Tolga - Turkish`) ses profili doğrudan seçilebilir olarak sunulur; `Sesli Oku`, `Duraklat / Devam Et`, `Durdur`, hız (`-10..+10`), ses seviyesi (`0..100`) ve canlı okuma yüzdesi desteklenir.
- **Çevrimdışı Türkçe Speech-to-Text (`Vosk tr-TR`):** Harici bulut API veya Windows dil paketi kurulumuna gerek kalmadan mikrofondan canlı Türkçe dikte yapar ve `.wav Çevir` butonuyla ses dosyalarını metne döker.
- **Aktif İşlem Göstergesi ve Dışa Aktarma:** Animasyonlu ses dalga çubuğu (`StudioWaveMeter`) ve durum rozeti aktif modülü gösterir; sonuçlar `.txt` dosyasına kaydedilebilir.
- **Hata Yönetimi:** Mikrofon aygıtı bulunamadığında kullanıcı uyarılır ve alternatif `.wav Çevir` yolu gösterilir.

---

## Arayüz Düzeni ve Yapılan İyileştirmeler
- Ekran **sol Deck A (TTS)** ve **sağ Deck B (STT)** olacak şekilde eşit iki panele ayrıldı; standart `TrackBar` yerine özel GDI+ `StudioSlider` ve `StudioWaveMeter` bileşenleri kullanıldı.
- Tolga Türkçe TTS sentezi çıktısı doğrudan yerleşik `Vosk tr-TR` modeline verilerek çevrimdışı Türkçe tanıma uçtan uca test edilip doğrulandı.

| Bölge | Renk | Açıklama |
| :--- | :--- | :--- |
| **Konsol Zemini** | `#11131A` | Yüksek kontrastlı koyu stüdyo arka planı ve alt telemetri çubuğu |
| **Deck A (TTS)** | `#14B8A6` | Teal vurgulu Türkçe ses sentezleyici, fader'lar ve ilerleme çubuğu |
| **Deck B (STT)** | `#F97316` | Mercan vurgulu çevrimdışı `Vosk tr-TR` dikte ve zaman damgalı kayıt listesi |

---

## Ekran Görüntüleri

<table>
  <tr>
    <td align="center"><img src="docs/screenshot-1.png" alt="Ana Ekran" width="420"><br><sub>Ana Ekran (Türkçe TTS & Çevrimdışı Vosk tr-TR Hazır)</sub></td>
    <td align="center"><img src="docs/screenshot-2.png" alt="Aktif Türkçe Seslendirme ve Dikte" width="420"><br><sub>Aktif Türkçe Seslendirme, Dalga Ekolayzeri ve Tanıma Çıktısı</sub></td>
  </tr>
</table>

---

## Bilinen Sınırlamalar / Geliştirme Notları

> [!NOTE]
> Farklı bilgisayarlarda ve Visual Studio 2022+ sürümlerinde uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan **`.NET 8.0`** hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil daha yeni SDK'larla sorunsuz derlenip çalışır.

- Çevrimdışı Türkçe konuşma tanıma (`Vosk`) nedeniyle proje `x64` hedef mimarisiyle derlenir ve `Models/vosk-model-small-tr-0.3/` akustik model dosyalarını içerir.

---

## Öğrenci Bilgileri

| Bilgi | Değer |
| :--- | :--- |
| **Adı Soyadı** | Utku Efe Gürsoy |
| **Öğrenci Numarası** | `250542005` |
| **Ders** | Nesne Tabanlı Programlama (`YMH 219`) |
