# YMH 219 — Speech-to-Text ve Text-to-Speech Uygulaması

## Proje Adı ve Kısa Açıklama
**YMH219-SpeechApp**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C#, Windows Forms ve `System.Speech` kütüphanesi kullanılarak geliştirilmiş, ses ve metin arasında çift yönlü dönüşüm yapan bir masaüstü uygulamasıdır. Arayüzü Apple Voice Memos / Dictation tasarım mimarisine uygun olarak hazırlanmıştır.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0-windows`)
- **Arayüz:** Windows Forms + Apple HIG özel çizimli GDI+ kontrolleri (`AppleButton`, `AppleCardPanel`, `AppleStatusBadge`)
- **NuGet Paketi:** `System.Speech` (`8.0.0`)

## Kurulum ve Çalıştırma Adımları
### Visual Studio ile Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/UtkuEfeGursoy/YMH219-SpeechApp.git
   ```
2. `YMH219-SpeechApp.sln` çözüm dosyasını Visual Studio 2022+ ile açın (NuGet paketleri otomatik geri yüklenir).
3. `F5` ile uygulamayı başlatın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-SpeechApp
dotnet run --project YMH219-SpeechApp/YMH219-SpeechApp.csproj
```

## Uygulamanın Temel Özellikleri
- **Text-to-Speech (TTS):** Girilen metni `SpeechSynthesizer` üzerinden sesli okuma; `Sesli Oku`, `Duraklat / Devam Et`, `Durdur` ve `Temizle` kontrolleri.
- **Speech-to-Text (STT):** `SpeechRecognitionEngine` ve `DictationGrammar` ile mikrofondan alınan konuşmayı metin alanına aktarma.
- **Aktif İşlem Göstergesi:** Üst kısımda o anda hangi işlemin aktif olduğunu (`Boşta`, `Metin Seslendiriliyor`, `Okuma Duraklatıldı`, `Mikrofon Dinleniyor`) renkli rozet ile gösterir.
- **Hata Yönetimi:** Mikrofon bulunamadığında veya Windows Konuşma Tanıma dil paketi eksik olduğunda uygulama çökmeden açıklayıcı uyarı verir.
- **Ek Geliştirmeler:**
  - Yüklü sistem sesleri arasından seçim yapma, okuma hızı (`-10..+10`) ve ses seviyesi (`0..100`) ayarı
  - Dönüştürülen metni `.txt` dosyasına kaydetme
  - Konuşma tanıma sonuçlarını zaman damgası ve güven yüzdesiyle listeleme

## Ekran Görüntüleri

### Ana Ekran (Boşta Durumu)
![Ana Ekran](docs/screenshot-1.png)

### Text-to-Speech Aktif Seslendirme Görünümü
![Aktif Seslendirme Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- `System.Speech.Recognition` Windows işletim sisteminde kurulu konuşma tanıma dil paketlerine (`InstalledRecognizers`) bağlıdır. Sisteminizde yalnızca belirli diller yüklüyse (ör. İngilizce) o dil paketi üzerinden dikte algılanır; Türkçe için ek Windows Konuşma paketi gerekebilir.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
