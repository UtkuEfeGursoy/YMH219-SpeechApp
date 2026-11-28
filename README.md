# YMH 219 — Dual-Deck Ses Mastering Konsolu (STT / TTS)

## Proje Adı ve Kısa Açıklama
**YMH219-SpeechApp**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C#, Windows Forms ve `System.Speech` kullanılarak geliştirilmiş, ses ve metin arasında çift yönlü dönüşüm yapan masaüstü uygulamasıdır. **v3.0 Dual-Deck Mastering Console** güncellemesiyle yatay üst bar tamamen kaldırılmış; iki eş stüdyo güvertesinden (**Deck A: TTS** ve **Deck B: STT**) oluşan koyu bir ses işleme arayüzüne geçilmiştir.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0-windows`)
- **Arayüz:** Windows Forms + Özel GDI+ `AudioDeckControls` (`DeckPanel`, `DeckButton`, `StudioSlider`, `StudioWaveMeter`, `DeckRichPad`)
- **NuGet Paketi:** `System.Speech` (`8.0.0`)

## Kurulum ve Çalıştırma Adımları
```bash
git clone https://github.com/UtkuEfeGursoy/YMH219-SpeechApp.git
cd YMH219-SpeechApp
dotnet run --project YMH219-SpeechApp/YMH219-SpeechApp.csproj
```

## Uygulamanın Temel Özellikleri
- **Deck A — Text-to-Speech (`#14B8A6` Teal):** Metni veya `.txt Aç` ile yüklenen dosyayı `SpeechSynthesizer` üzerinden sesli okuma; `Sesli Oku`, `Duraklat / Devam Et`, `Durdur`, ses profili seçimi, özel `StudioSlider` hız/ses fader'ları, canlı ilerleme çubuğu ve eşitlik çubuğu (`StudioWaveMeter`).
- **Deck B — Speech-to-Text (`#F97316` Coral):** `SpeechRecognitionEngine` ve `DictationGrammar` ile mikrofondan konuşmayı metne dönüştürme, zaman damgalı ve güven yüzdeli tanıma geçmişi listesi, `.txt Kaydet`.
- **Hata Yönetimi:** Mikrofon veya konuşma tanıma dil paketi eksikliğinde kullanıcıya açıklayıcı uyarı verir.

## Tasarım Mimarisi ve Metrikleri (Dark Dual-Deck Mastering UI)
- **Üst Barsız Çift Güverte (50% / 50% `TableLayoutPanel`):** Koyu Antrasit zemin (`#11131A`) üzerine `16px` yuvarlatılmış iki `DeckPanel` (`#191D28`), üst kenar renkli stüdyo şeridi ve `28px` alt telemetri satırı.
- **Özel Koyu Kontroller:** `StudioSlider` (koyu ray + Teal vurgulu tutamak), `StudioWaveMeter` (canlı animasyonlu ekolayzer çubukları) ve `DeckRichPad` odak çerçeveli metin alanı.

## Son Güncelleme — Neler Değişti (v3.0)?
- **Yatay Üst Bar Kaldırıldı:** Önceki ortak üst/alt barlar kaldırılarak ses donanımı stüdyolarından ilham alan çift kanallı koyu mastering konsolu (`AudioDeckControls.cs`) uygulandı.
- **Uçtan Uca (E2E) Doğrulama ve Başlık Düzeltmesi:** `TextToSpeechService` ve `SpeechToTextService` sistem sorguları ile tanıma paketi yokluğu hata yönetimi test edildi; Deck A / Deck B başlıklarının daralma olmadan görünmesi sağlandı.

## Ekran Görüntüleri

### Dual-Deck Konsol — Boşta Durumu (Deck A Teal & Deck B Coral)
![Ana Ekran](docs/screenshot-1.png)

### Aktif TTS Seslendirme, Dalga Ekolayzeri ve Tanıma Geçmişi
![Aktif Seslendirme Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- `System.Speech.Recognition` Windows üzerinde yüklü konuşma tanıma dil paketlerine (`InstalledRecognizers`) bağlıdır.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
