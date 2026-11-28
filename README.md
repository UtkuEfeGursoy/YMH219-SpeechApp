# YMH219-SpeechApp — Speech-to-Text ve Text-to-Speech Uygulaması

## Proje Adı ve Kısa Açıklama
**YMH219-SpeechApp**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında `System.Speech` kütüphanesi kullanılarak geliştirilmiş, yazılı metni seslendiren (Text-to-Speech) ve mikrofondan alınan konuşmayı metne dönüştüren (Speech-to-Text) çift yönlü bir Windows Forms uygulamasıdır.

## Sınıf ve Mimari Yapı (OOP)
| Sınıf | Konum | Sorumluluk |
| :--- | :--- | :--- |
| `TextToSpeechService` | `Services/TextToSpeechService.cs` | `SpeechSynthesizer` yönetimi, ses seçimi, hız/ses ayarı ve okuma ilerleme olayları |
| `SpeechToTextService` | `Services/SpeechToTextService.cs` | `SpeechRecognitionEngine` ile mikrofon dinleme, tanıma olayları ve donanım/paket hata kontrolü |
| `RecognitionLogEntry` | `Models/RecognitionLogEntry.cs` | Tanınan metin, güven yüzdesi ve zaman damgası modeli |
| `AudioDeckControls` | `UI/AudioDeckControls.cs` | Çift kanallı konsol düzeni, `StudioSlider` kaydırıcıları ve `StudioWaveMeter` göstergesi |

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / `.NET 8.0` (`net8.0-windows`, Windows Forms)
- **NuGet Paketi:** `System.Speech` (`8.0.0`)

## Kurulum ve Çalıştırma Adımları
### Visual Studio 2022+ ile Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/UtkuEfeGursoy/YMH219-SpeechApp.git`
2. `YMH219-SpeechApp.sln` dosyasını açın; `System.Speech` paketi geri yüklendikten sonra `F5` ile çalıştırın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-SpeechApp
dotnet run --project YMH219-SpeechApp/YMH219-SpeechApp.csproj
```

## Uygulamanın Temel Özellikleri
- **Text-to-Speech (TTS):** Metin alanındaki veya `.txt Aç` ile yüklenen metni sesli okuma; `Sesli Oku`, `Duraklat / Devam Et`, `Durdur`, ses seçimi, hız (`-10..+10`) / ses seviyesi (`0..100`) ayarı ve ilerleme yüzdesi.
- **Speech-to-Text (STT):** Mikrofondan alınan konuşmayı metin alanına aktarma, zaman damgalı ve güven yüzdeli geçmiş listesi, `.txt Kaydet` ve `Temizle`.
- **Aktif İşlem Göstergesi:** Hangi modülün çalıştığı kart üzerindeki durum rozeti, animasyonlu ses dalga çubuğu (`StudioWaveMeter`) ve alt durum satırıyla gösterilir.
- **Hata Yönetimi:** Mikrofon veya konuşma tanıma paketi bulunamadığında kullanıcıya anlaşılır hata mesajı verilir.

## Arayüz Düzeni ve Yapılan İyileştirmeler
- Önceki ortak üst bar kaldırılarak ekran **sol Deck A (TTS)** ve **sağ Deck B (STT)** olacak şekilde eşit iki panele ayrıldı; standart Win32 `TrackBar` yerine özel GDI+ `StudioSlider` ve `StudioWaveMeter` bileşenleri kullanıldı.
- Kurulu TTS sesleri ve STT tanıma paketlerinin sorgulanması ile eksik paket hata yönetimi test edilerek doğrulandı; başlık taşmaları giderildi.

## Ekran Görüntüleri

### Ana Ekran (Boşta Durumu)
![Ana Ekran](docs/screenshot-1.png)

### Aktif TTS Seslendirme, Ses Dalga Göstergesi ve Tanıma Kayıtları
![Aktif Seslendirme Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Farklı bilgisayarlarda ve Visual Studio 2022+ sürümlerinde uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan `.NET 8.0` hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil daha yeni SDK'larla sorunsuz derlenip çalışır.
- `SpeechToTextService` işlevi Windows üzerinde yüklü konuşma tanıma dil paketlerine (`InstalledRecognizers`) ve bağlı bir mikrofona gereksinim duyar.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (`YMH 219`)
