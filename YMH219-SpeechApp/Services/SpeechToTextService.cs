#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Speech.Recognition;
using System.Text;
using System.Text.Json;
using NAudio.Wave;
using Vosk;
using YMH219_SpeechApp.Models;

namespace YMH219_SpeechApp.Services;

/// <summary>
/// Yerleşik çevrimdışı Türkçe Vosk akustik modeli (Models/vosk-model-small-tr-0.3) + NAudio mikrofon
/// akışıyla çalışan Speech-to-Text servisi. Windows SAPI tanıma motorları varsa ek seçenek olarak sunar.
/// </summary>
public class SpeechToTextService : IDisposable
{
    private const string BuiltInTurkishEngineName = "Türkçe — Yerleşik Çevrimdışı Motor (Vosk tr-TR)";

    private readonly string _voskModelDir;
    private Model? _voskModel;
    private VoskRecognizer? _recognizer;
    private WaveInEvent? _waveIn;
    private SpeechRecognitionEngine? _sapiEngine;
    private bool _isListening;
    private readonly object _recLock = new();

    public bool IsListening => _isListening;
    public bool HasBuiltInTurkishModel =>
        Directory.Exists(_voskModelDir) &&
        (File.Exists(Path.Combine(_voskModelDir, "final.mdl")) ||
         File.Exists(Path.Combine(_voskModelDir, "am", "final.mdl")));

    public event Action<RecognitionLogEntry>? SpeechRecognized;
    public event Action<string>? SpeechHypothesized;
    public event Action<string>? ErrorOccurred;
    public event Action<bool>? ListeningStateChanged;

    public SpeechToTextService(string? voskModelDir = null)
    {
        _voskModelDir = voskModelDir ?? Path.Combine(AppContext.BaseDirectory, "Models", "vosk-model-small-tr-0.3");
        Vosk.Vosk.SetLogLevel(-1);
    }

    public List<string> GetAvailableEngines()
    {
        var list = new List<string>();
        if (HasBuiltInTurkishModel)
        {
            list.Add(BuiltInTurkishEngineName);
        }

        foreach (RecognizerInfo rec in GetInstalledRecognizers())
        {
            list.Add($"{rec.Culture.DisplayName} ({rec.Name})");
        }

        return list;
    }

    public List<RecognizerInfo> GetInstalledRecognizers()
    {
        try
        {
            return SpeechRecognitionEngine.InstalledRecognizers().ToList();
        }
        catch
        {
            return new List<RecognizerInfo>();
        }
    }

    public void StartListening(string? selectedEngineName = null)
    {
        if (_isListening) return;

        bool useVosk = string.IsNullOrWhiteSpace(selectedEngineName) ||
                       selectedEngineName.Contains("Vosk", StringComparison.OrdinalIgnoreCase) ||
                       selectedEngineName.Contains("Türkçe", StringComparison.OrdinalIgnoreCase);

        if (useVosk)
        {
            StartVoskMicrophone();
            return;
        }

        RecognizerInfo? rec = GetInstalledRecognizers()
            .FirstOrDefault(r => selectedEngineName!.Contains(r.Name, StringComparison.OrdinalIgnoreCase));
        StartSapiListening(rec);
    }

    private void StartVoskMicrophone()
    {
        if (!HasBuiltInTurkishModel)
        {
            throw new DirectoryNotFoundException(
                $"Yerleşik Türkçe konuşma modeli bulunamadı: '{_voskModelDir}'. " +
                "Models/vosk-model-small-tr-0.3 klasörünün mevcut olduğundan emin olun.");
        }

        if (WaveInEvent.DeviceCount == 0)
        {
            throw new InvalidOperationException(
                "Sistemde aktif mikrofon giriş aygıtı bulunamadı. " +
                "Mikrofon bağlayabilir veya '.wav Çevir' ile Türkçe ses dosyası yazıya aktarabilirsiniz.");
        }

        try
        {
            EnsureVoskModel();
            lock (_recLock)
            {
                _recognizer?.Dispose();
                _recognizer = new VoskRecognizer(_voskModel!, 16000.0f);
                _recognizer.SetWords(true);
            }

            _waveIn = new WaveInEvent
            {
                DeviceNumber = 0,
                WaveFormat = new WaveFormat(16000, 16, 1),
                BufferMilliseconds = 160
            };

            _waveIn.DataAvailable += WaveIn_DataAvailable;
            _waveIn.RecordingStopped += WaveIn_RecordingStopped;
            _waveIn.StartRecording();

            _isListening = true;
            ListeningStateChanged?.Invoke(true);
        }
        catch (Exception ex)
        {
            StopListening();
            throw new InvalidOperationException($"Türkçe mikrofon dinlemesi başlatılamadı: {ex.Message}", ex);
        }
    }

    private void WaveIn_DataAvailable(object? sender, WaveInEventArgs e)
    {
        if (!_isListening || e.BytesRecorded <= 0) return;

        string? recognizedJson = null;
        string? partialJson = null;

        lock (_recLock)
        {
            if (_recognizer is null) return;
            if (_recognizer.AcceptWaveform(e.Buffer, e.BytesRecorded))
            {
                recognizedJson = _recognizer.Result();
            }
            else
            {
                partialJson = _recognizer.PartialResult();
            }
        }

        if (recognizedJson is not null)
        {
            var (text, conf) = ParseVoskResult(recognizedJson);
            if (!string.IsNullOrWhiteSpace(text))
            {
                SpeechRecognized?.Invoke(new RecognitionLogEntry(text, conf));
            }
        }
        else if (partialJson is not null)
        {
            string partial = ParseJsonField(partialJson, "partial");
            if (!string.IsNullOrWhiteSpace(partial))
            {
                SpeechHypothesized?.Invoke(partial);
            }
        }
    }

    private void WaveIn_RecordingStopped(object? sender, StoppedEventArgs e)
    {
        string? finalJson = null;
        lock (_recLock)
        {
            if (_recognizer is not null)
            {
                finalJson = _recognizer.FinalResult();
            }
        }

        if (finalJson is not null)
        {
            var (text, conf) = ParseVoskResult(finalJson);
            if (!string.IsNullOrWhiteSpace(text))
            {
                SpeechRecognized?.Invoke(new RecognitionLogEntry(text, conf));
            }
        }

        _isListening = false;
        ListeningStateChanged?.Invoke(false);
        if (e.Exception is not null)
        {
            ErrorOccurred?.Invoke($"Mikrofon kaydı durdu: {e.Exception.Message}");
        }
    }

    public List<RecognitionLogEntry> TranscribeWavFile(string wavFilePath)
    {
        if (string.IsNullOrWhiteSpace(wavFilePath) || !File.Exists(wavFilePath))
        {
            throw new FileNotFoundException("Belirtilen .wav ses dosyası bulunamadı.", wavFilePath);
        }

        if (!HasBuiltInTurkishModel)
        {
            throw new DirectoryNotFoundException($"Yerleşik Türkçe model klasörü bulunamadı: '{_voskModelDir}'.");
        }

        EnsureVoskModel();
        var entries = new List<RecognitionLogEntry>();

        using WaveFileReader reader = new(wavFilePath);
        WaveFormat targetFmt = new(16000, 16, 1);
        IWaveProvider sourceProvider = reader.WaveFormat.Equals(targetFmt)
            ? reader
            : new MediaFoundationResampler(reader, targetFmt) { ResamplerQuality = 60 };

        try
        {
            using VoskRecognizer rec = new(_voskModel!, 16000.0f);
            rec.SetWords(true);

            byte[] buffer = new byte[4096];
            int bytesRead;
            while ((bytesRead = sourceProvider.Read(buffer, 0, buffer.Length)) > 0)
            {
                if (rec.AcceptWaveform(buffer, bytesRead))
                {
                    var (txt, conf) = ParseVoskResult(rec.Result());
                    if (!string.IsNullOrWhiteSpace(txt))
                    {
                        entries.Add(new RecognitionLogEntry(txt, conf));
                    }
                }
            }

            var (finalTxt, finalConf) = ParseVoskResult(rec.FinalResult());
            if (!string.IsNullOrWhiteSpace(finalTxt))
            {
                entries.Add(new RecognitionLogEntry(finalTxt, finalConf));
            }
        }
        finally
        {
            if (sourceProvider is IDisposable disp && !ReferenceEquals(sourceProvider, reader))
            {
                disp.Dispose();
            }
        }

        return entries;
    }

    private void StartSapiListening(RecognizerInfo? target)
    {
        if (target is null)
        {
            throw new InvalidOperationException("Windows üzerinde seçili konuşma tanıma paketi bulunamadı.");
        }

        try
        {
            _sapiEngine?.Dispose();
            _sapiEngine = new SpeechRecognitionEngine(target);
            _sapiEngine.LoadGrammar(new DictationGrammar());
            _sapiEngine.SetInputToDefaultAudioDevice();
            _sapiEngine.SpeechRecognized += (_, e) =>
            {
                if (e.Result is not null && !string.IsNullOrWhiteSpace(e.Result.Text))
                {
                    SpeechRecognized?.Invoke(new RecognitionLogEntry(e.Result.Text, e.Result.Confidence));
                }
            };
            _sapiEngine.SpeechHypothesized += (_, e) =>
            {
                if (e.Result is not null && !string.IsNullOrWhiteSpace(e.Result.Text))
                {
                    SpeechHypothesized?.Invoke(e.Result.Text);
                }
            };
            _sapiEngine.RecognizeAsync(RecognizeMode.Multiple);
            _isListening = true;
            ListeningStateChanged?.Invoke(true);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Windows Konuşma Tanıma başlatılamadı: {ex.Message}", ex);
        }
    }

    public void StopListening()
    {
        if (_waveIn is not null)
        {
            try { _waveIn.StopRecording(); } catch { }
            _waveIn.Dispose();
            _waveIn = null;
        }

        if (_sapiEngine is not null)
        {
            try { _sapiEngine.RecognizeAsyncCancel(); } catch { }
            _sapiEngine.Dispose();
            _sapiEngine = null;
        }

        _isListening = false;
        ListeningStateChanged?.Invoke(false);
    }

    private void EnsureVoskModel()
    {
        _voskModel ??= new Model(_voskModelDir);
    }

    private static string ParseJsonField(string json, string prop)
    {
        try
        {
            using JsonDocument doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty(prop, out var el) ? (el.GetString() ?? string.Empty).Trim() : string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private static (string Text, float Confidence) ParseVoskResult(string json)
    {
        try
        {
            using JsonDocument doc = JsonDocument.Parse(json);
            string text = doc.RootElement.TryGetProperty("text", out var tEl) ? (tEl.GetString() ?? string.Empty).Trim() : string.Empty;
            float avgConf = 0.90f;
            if (doc.RootElement.TryGetProperty("result", out var arr) && arr.ValueKind == JsonValueKind.Array && arr.GetArrayLength() > 0)
            {
                double sum = 0;
                int count = 0;
                foreach (JsonElement item in arr.EnumerateArray())
                {
                    if (item.TryGetProperty("conf", out var cEl))
                    {
                        sum += cEl.GetDouble();
                        count++;
                    }
                }
                if (count > 0) avgConf = (float)(sum / count);
            }
            return (text, avgConf);
        }
        catch
        {
            return (string.Empty, 0.0f);
        }
    }

    public void Dispose()
    {
        StopListening();
        lock (_recLock)
        {
            _recognizer?.Dispose();
            _recognizer = null;
        }
        _voskModel?.Dispose();
        _voskModel = null;
    }
}
