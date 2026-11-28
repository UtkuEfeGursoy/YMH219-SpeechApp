#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Speech.Synthesis;
using System.Threading;
using NAudio.Wave;

namespace YMH219_SpeechApp.Services;

/// <summary>
/// Windows OneCore (Türkçe Microsoft Tolga dâhil) ve SAPI5 ses profillerini kullanarak
/// gerçek zamanlı Text-to-Speech oynatma, duraklatma ve .wav dışa aktarma servisi.
/// </summary>
public class TextToSpeechService : IDisposable
{
    private sealed record VoiceDescriptor(string DisplayName, string? TokenId, bool IsTurkish);

    private const int SapiFormat22kHz16BitMono = 22;

    private readonly List<VoiceDescriptor> _voices = new();
    private readonly System.Timers.Timer _progressTimer;
    private WaveOutEvent? _waveOut;
    private MemoryStream? _audioStream;
    private WaveStream? _waveReader;
    private string _currentText = string.Empty;
    private int _totalBytes;
    private SynthesizerState _state = SynthesizerState.Ready;
    private bool _disposed;

    public SynthesizerState State => _state;

    public event Action<SynthesizerState>? StateChanged;
    public event Action<int, int>? SpeakProgress;
    public event Action<string>? ErrorOccurred;

    public TextToSpeechService()
    {
        _progressTimer = new System.Timers.Timer(90);
        _progressTimer.Elapsed += ProgressTimer_Elapsed;
        RefreshInstalledVoices();
    }

    public List<string> GetInstalledVoices()
    {
        RefreshInstalledVoices();
        return _voices.Select(v => v.DisplayName).ToList();
    }

    private void RefreshInstalledVoices()
    {
        _voices.Clear();
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // 1) Windows OneCore sesleri (ör. Microsoft Tolga - Turkish (Turkey))
        LoadSapiCategoryTokens(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Speech_OneCore\Voices", seenIds);

        // 2) Klasik SAPI5 sesleri
        LoadSapiCategoryTokens(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Speech\Voices", seenIds);

        // 3) System.Speech yedek kontrolü
        try
        {
            using SpeechSynthesizer probe = new();
            foreach (var v in probe.GetInstalledVoices().Where(v => v.Enabled))
            {
                string name = v.VoiceInfo.Name;
                if (!_voices.Any(x => x.DisplayName.Contains(name, StringComparison.OrdinalIgnoreCase)))
                {
                    bool tr = v.VoiceInfo.Culture.Name.StartsWith("tr", StringComparison.OrdinalIgnoreCase);
                    _voices.Add(new VoiceDescriptor($"{name} ({v.VoiceInfo.Culture.DisplayName})", null, tr));
                }
            }
        }
        catch
        {
            // SAPI COM erişimi yeterlidir.
        }

        // Türkçe ses profilini en başa al
        _voices.Sort((a, b) =>
        {
            int trCmp = b.IsTurkish.CompareTo(a.IsTurkish);
            return trCmp != 0 ? trCmp : string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase);
        });
    }

    private void LoadSapiCategoryTokens(string categoryId, HashSet<string> seenIds)
    {
        try
        {
            Type? catType = Type.GetTypeFromProgID("SAPI.SpObjectTokenCategory");
            if (catType is null) return;

            dynamic cat = Activator.CreateInstance(catType)!;
            cat.SetId(categoryId, false);
            dynamic tokens = cat.EnumerateTokens();
            int count = (int)tokens.Count;

            for (int i = 0; i < count; i++)
            {
                dynamic tok = tokens.Item(i);
                string id = (string)tok.Id;
                string desc = (string)tok.GetDescription();
                if (!seenIds.Add(id)) continue;

                bool isTr = desc.Contains("Turkish", StringComparison.OrdinalIgnoreCase) ||
                            desc.Contains("Türkçe", StringComparison.OrdinalIgnoreCase) ||
                            desc.Contains("Tolga", StringComparison.OrdinalIgnoreCase) ||
                            id.Contains("trTR", StringComparison.OrdinalIgnoreCase);

                string label = isTr && !desc.Contains("[Türkçe]", StringComparison.OrdinalIgnoreCase)
                    ? $"{desc} [Türkçe]"
                    : desc;

                _voices.Add(new VoiceDescriptor(label, id, isTr));
            }
        }
        catch
        {
            // İlgili kayıt defteri dalı yoksa sessizce devam et.
        }
    }

    public byte[] SynthesizePcmBytes(string text, string? voiceName, int rate, int volume)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Seslendirilecek metin boş olamaz.", nameof(text));
        }

        VoiceDescriptor? selected = SelectDescriptor(voiceName);

        // SAPI TokenId bulunursa OneCore + SAPI5 seslerini birleşik COM üzerinden sentezle
        if (selected?.TokenId is not null)
        {
            Type? voiceType = Type.GetTypeFromProgID("SAPI.SpVoice");
            Type? memType = Type.GetTypeFromProgID("SAPI.SpMemoryStream");
            Type? tokType = Type.GetTypeFromProgID("SAPI.SpObjectToken");

            if (voiceType is not null && memType is not null && tokType is not null)
            {
                dynamic spVoice = Activator.CreateInstance(voiceType)!;
                dynamic spMem = Activator.CreateInstance(memType)!;
                dynamic spTok = Activator.CreateInstance(tokType)!;

                spTok.SetId(selected.TokenId);
                spVoice.Voice = spTok;
                spVoice.Rate = Math.Clamp(rate, -10, 10);
                spVoice.Volume = Math.Clamp(volume, 0, 100);

                dynamic format = spMem.Format;
                format.Type = SapiFormat22kHz16BitMono;
                spVoice.AudioOutputStream = spMem;

                spVoice.Speak(text, 0);
                object raw = spMem.GetData();
                if (raw is byte[] bytes)
                {
                    return bytes;
                }
            }
        }

        // Yedek: System.Speech.Synthesis bellek akışı
        using SpeechSynthesizer synth = new();
        using MemoryStream wavMs = new();
        if (!string.IsNullOrWhiteSpace(voiceName))
        {
            try
            {
                string cleanName = voiceName.Split('(')[0].Trim();
                synth.SelectVoice(cleanName);
            }
            catch { }
        }
        synth.Rate = Math.Clamp(rate, -10, 10);
        synth.Volume = Math.Clamp(volume, 0, 100);
        synth.SetOutputToWaveStream(wavMs);
        synth.Speak(text);
        wavMs.Position = 0;

        using WaveFileReader r = new(wavMs);
        using WaveFormatConversionStream pcm16 = new(new WaveFormat(22050, 16, 1), r);
        using MemoryStream outMs = new();
        pcm16.CopyTo(outMs);
        return outMs.ToArray();
    }

    public void SynthesizeToWavFile(string text, string? voiceName, int rate, int volume, string wavFilePath)
    {
        byte[] pcm = SynthesizePcmBytes(text, voiceName, rate, volume);
        using WaveFileWriter writer = new(wavFilePath, new WaveFormat(22050, 16, 1));
        writer.Write(pcm, 0, pcm.Length);
    }

    public void SpeakAsync(string text, string? voiceName, int rate, int volume)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Seslendirilecek metin boş olamaz.", nameof(text));
        }

        try
        {
            Stop();

            byte[] pcmBytes = SynthesizePcmBytes(text, voiceName, rate, volume);
            _currentText = text;
            _totalBytes = Math.Max(1, pcmBytes.Length);

            _audioStream = new MemoryStream(pcmBytes);
            _waveReader = new RawSourceWaveStream(_audioStream, new WaveFormat(22050, 16, 1));
            _waveOut = new WaveOutEvent();
            _waveOut.PlaybackStopped += WaveOut_PlaybackStopped;
            _waveOut.Init(_waveReader);
            _waveOut.Play();

            SetState(SynthesizerState.Speaking);
            _progressTimer.Start();
        }
        catch (Exception ex)
        {
            CleanupAudio();
            SetState(SynthesizerState.Ready);
            ErrorOccurred?.Invoke($"Seslendirme başlatılamadı: {ex.Message}");
            throw new InvalidOperationException($"Seslendirme başlatılamadı: {ex.Message}", ex);
        }
    }

    public void PauseOrResume()
    {
        if (_waveOut is null) return;

        if (_waveOut.PlaybackState == PlaybackState.Playing)
        {
            _waveOut.Pause();
            _progressTimer.Stop();
            SetState(SynthesizerState.Paused);
        }
        else if (_waveOut.PlaybackState == PlaybackState.Paused)
        {
            _waveOut.Play();
            _progressTimer.Start();
            SetState(SynthesizerState.Speaking);
        }
    }

    public void Stop()
    {
        _progressTimer.Stop();
        if (_waveOut is not null)
        {
            _waveOut.PlaybackStopped -= WaveOut_PlaybackStopped;
            try { _waveOut.Stop(); } catch { }
        }
        CleanupAudio();
        SetState(SynthesizerState.Ready);
    }

    private VoiceDescriptor? SelectDescriptor(string? voiceName)
    {
        if (_voices.Count == 0) RefreshInstalledVoices();
        if (string.IsNullOrWhiteSpace(voiceName))
        {
            return _voices.FirstOrDefault(v => v.IsTurkish) ?? _voices.FirstOrDefault();
        }

        return _voices.FirstOrDefault(v => string.Equals(v.DisplayName, voiceName, StringComparison.OrdinalIgnoreCase))
            ?? _voices.FirstOrDefault(v => v.DisplayName.Contains(voiceName, StringComparison.OrdinalIgnoreCase))
            ?? _voices.FirstOrDefault();
    }

    private void ProgressTimer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
    {
        if (_waveOut is null || _waveOut.PlaybackState != PlaybackState.Playing || _totalBytes <= 0) return;

        long played = _waveOut.GetPosition();
        double ratio = Math.Clamp((double)played / _totalBytes, 0.0, 1.0);
        int len = Math.Max(1, _currentText.Length);
        int pos = (int)Math.Round(ratio * len);
        SpeakProgress?.Invoke(pos, Math.Max(0, Math.Min(1, len - pos)));
    }

    private void WaveOut_PlaybackStopped(object? sender, StoppedEventArgs e)
    {
        _progressTimer.Stop();
        if (_totalBytes > 0 && _currentText.Length > 0)
        {
            SpeakProgress?.Invoke(_currentText.Length, 0);
        }
        CleanupAudio();
        SetState(SynthesizerState.Ready);
    }

    private void SetState(SynthesizerState next)
    {
        if (_state != next)
        {
            _state = next;
            StateChanged?.Invoke(next);
        }
    }

    private void CleanupAudio()
    {
        _waveOut?.Dispose();
        _waveOut = null;
        _waveReader?.Dispose();
        _waveReader = null;
        _audioStream?.Dispose();
        _audioStream = null;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _progressTimer.Stop();
        _progressTimer.Dispose();
        Stop();
    }
}
