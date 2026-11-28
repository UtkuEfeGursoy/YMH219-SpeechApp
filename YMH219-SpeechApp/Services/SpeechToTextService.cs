using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;
using YMH219_SpeechApp.Models;

namespace YMH219_SpeechApp.Services;

/// <summary>
/// System.Speech.Recognition tabanlı mikrofon Speech-to-Text servis sınıfı.
/// Mikrofon veya konuşma tanıma paketi eksikliğinde güvenli hata bildirimi sağlar.
/// </summary>
public class SpeechToTextService : IDisposable
{
    private SpeechRecognitionEngine? _engine;
    private bool _isListening;

    public bool IsListening => _isListening;

    public event Action<RecognitionLogEntry>? SpeechRecognized;
    public event Action<string>? SpeechHypothesized;
    public event Action<string>? ErrorOccurred;
    public event Action<bool>? ListeningStateChanged;

    public List<RecognizerInfo> GetInstalledRecognizers()
    {
        try
        {
            return SpeechRecognitionEngine.InstalledRecognizers().ToList();
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"Konuşma tanıma motorları sorgulanamadı: {ex.Message}");
            return new List<RecognizerInfo>();
        }
    }

    public void StartListening(RecognizerInfo? selectedRecognizer = null)
    {
        if (_isListening) return;

        List<RecognizerInfo> recognizers = GetInstalledRecognizers();
        if (recognizers.Count == 0)
        {
            throw new InvalidOperationException(
                "Windows üzerinde yüklü bir Konuşma Tanıma (Speech Recognition) dil paketi bulunamadı. " +
                "Denetim Masası / Windows Ayarları > Konuşma bölümünden bir tanıma dili yükleyebilirsiniz.");
        }

        RecognizerInfo target = selectedRecognizer ?? recognizers[0];

        try
        {
            DisposeEngine();
            _engine = new SpeechRecognitionEngine(target);
            _engine.LoadGrammar(new DictationGrammar());
            _engine.SetInputToDefaultAudioDevice();

            _engine.SpeechRecognized += (_, e) =>
            {
                if (e.Result is not null && !string.IsNullOrWhiteSpace(e.Result.Text))
                {
                    SpeechRecognized?.Invoke(new RecognitionLogEntry(e.Result.Text, e.Result.Confidence));
                }
            };

            _engine.SpeechHypothesized += (_, e) =>
            {
                if (e.Result is not null && !string.IsNullOrWhiteSpace(e.Result.Text))
                {
                    SpeechHypothesized?.Invoke(e.Result.Text);
                }
            };

            _engine.RecognizeCompleted += (_, e) =>
            {
                _isListening = false;
                ListeningStateChanged?.Invoke(false);
                if (e.Error is not null)
                {
                    ErrorOccurred?.Invoke($"Konuşma tanıma hatası: {e.Error.Message}");
                }
            };

            _engine.RecognizeAsync(RecognizeMode.Multiple);
            _isListening = true;
            ListeningStateChanged?.Invoke(true);
        }
        catch (Exception ex)
        {
            DisposeEngine();
            _isListening = false;
            ListeningStateChanged?.Invoke(false);
            throw new InvalidOperationException(
                $"Mikrofon veya konuşma tanıma servisine erişilemedi: {ex.Message}", ex);
        }
    }

    public void StopListening()
    {
        if (!_isListening || _engine is null) return;

        try
        {
            _engine.RecognizeAsyncCancel();
        }
        catch
        {
            // İptal sırasında oluşabilecek kaynak hatalarını yoksay
        }
        finally
        {
            _isListening = false;
            ListeningStateChanged?.Invoke(false);
        }
    }

    private void DisposeEngine()
    {
        if (_engine is not null)
        {
            try { _engine.RecognizeAsyncCancel(); } catch { }
            _engine.Dispose();
            _engine = null;
        }
    }

    public void Dispose()
    {
        StopListening();
        DisposeEngine();
    }
}
