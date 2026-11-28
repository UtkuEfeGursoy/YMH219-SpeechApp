# YMH 219 — Voice & Speech Studio (Speech-to-Text / Text-to-Speech)

## Proje Adı ve Kısa Açıklama
**YMH219-SpeechApp**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C#, Windows Forms ve `System.Speech` kullanılarak geliştirilmiş, ses ve metin arasında çift yönlü dönüşüm yapan masaüstü uygulamasıdır. **v2.0 Studio Pro** güncellemesiyle özel GDI+ kaydırıcılar (`StudioSlider`), canlı animasyonlu ses dalga çubuğu (`StudioWaveMeter`), seslendirme ilerleme yüzdesi ve `.txt` metin yükleme eklenmiştir.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0-windows`)
- **Arayüz:** Windows Forms + Özel GDI+ `StudioControls`, `StudioSlider`, `StudioWaveMeter`
- **NuGet Paketi:** `System.Speech` (`8.0.0`)

## Kurulum ve Çalıştırma Adımları
```bash
git clone https://github.com/UtkuEfeGursoy/YMH219-SpeechApp.git
cd YMH219-SpeechApp
dotnet run --project YMH219-SpeechApp/YMH219-SpeechApp.csproj
```

## Uygulamanın Temel Özellikleri
- **Text-to-Speech (TTS):** Girilen veya `.txt Aç` ile yüklenen metni `SpeechSynthesizer` üzerinden sesli okuma; `Sesli Oku`, `Duraklat / Devam Et`, `Durdur`, ses seçimi, hız/ses seviyesi ayarı ve canlı okuma yüzdesi (`SpeakProgress`).
- **Speech-to-Text (STT):** `SpeechRecognitionEngine` ve `DictationGrammar` ile mikrofondan alınan konuşmayı metne aktarma, zaman damgalı ve güven yüzdeli geçmiş listesi, `.txt Kaydet`.
- **Aktif İşlem Göstergesi & Dalga Çubuğu:** Başlıktaki rozet ve kart içi `StudioWaveMeter` aktif işlemi anlık görselleştirir.
- **Hata Yönetimi:** Mikrofon veya konuşma tanıma paketi eksikliğinde kullanıcıya açıklayıcı hata bildirilir.

## Tasarım Mimarisi ve Metrikleri (Studio Pro UI)
- **Izgara ve Bileşenler:** `18px` dış boşluk, iki simetrik `StudioCard` paneli, `StudioSlider` (`6px` ray + `16px` başlık), `24px` dinamik ses dalga çubuğu ve `32px` ilerleme çubuklu `StudioFooterBar`.

## Değişiklik Geçmişi / Neler Değişti (v2.0)
- **Yeni İşlevler:** `TextToSpeechService.SpeakProgress` olayı ile canlı okuma yüzdesi/karakter sayacı ve `.txt Aç` dosya yükleme özelliği eklendi.
- **Özel Kontroller:** Standart Win32 `TrackBar` yerine özel GDI+ `StudioSlider`, animasyonlu `StudioWaveMeter` ve `StudioControls` tasarımı uygulandı; `StudioHeaderBar` içindeki `&` karakteri `NoPrefix` ile düzeltildi.

## Ekran Görüntüleri

### Ana Ekran (Boşta Durumu ve Özel Kaydırıcılar)
![Ana Ekran](docs/screenshot-1.png)

### Aktif Text-to-Speech Seslendirme ve Canlı Dalga Çubuğu
![Aktif Seslendirme Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- `System.Speech.Recognition` Windows üzerinde yüklü konuşma tanıma dil paketlerine (`InstalledRecognizers`) bağlıdır.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
