using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp.Services;

/// <summary>
/// System.Speech.Synthesis tabanlı Text-to-Speech (metinden sese) servis sınıfı.
/// </summary>
public class TextToSpeechService : IDisposable
{
    private readonly SpeechSynthesizer _synthesizer;
    private bool _disposed;

    public SynthesizerState State => _synthesizer.State;

    public event Action<SynthesizerState>? StateChanged;
    public event Action<int, int>? SpeakProgress;
    public event Action<string>? ErrorOccurred;

    public TextToSpeechService()
    {
        _synthesizer = new SpeechSynthesizer();
        _synthesizer.SetOutputToDefaultAudioDevice();
        _synthesizer.StateChanged += (_, args) => StateChanged?.Invoke(args.State);
        _synthesizer.SpeakProgress += (_, args) => SpeakProgress?.Invoke(args.CharacterPosition, args.CharacterCount);
    }

    public List<string> GetInstalledVoices()
    {
        try
        {
            return _synthesizer.GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => v.VoiceInfo.Name)
                .ToList();
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"Yüklü sesler alınamadı: {ex.Message}");
            return new List<string>();
        }
    }

    public void SpeakAsync(string text, string? voiceName, int rate, int volume)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Seslendirilecek metin boş olamaz.", nameof(text));
        }

        try
        {
            _synthesizer.SpeakAsyncCancelAll();
            if (!string.IsNullOrWhiteSpace(voiceName))
            {
                _synthesizer.SelectVoice(voiceName);
            }
            _synthesizer.Rate = Math.Clamp(rate, -10, 10);
            _synthesizer.Volume = Math.Clamp(volume, 0, 100);
            _synthesizer.SpeakAsync(text);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Seslendirme başlatılamadı: {ex.Message}", ex);
        }
    }

    public void PauseOrResume()
    {
        if (_synthesizer.State == SynthesizerState.Speaking)
        {
            _synthesizer.Pause();
        }
        else if (_synthesizer.State == SynthesizerState.Paused)
        {
            _synthesizer.Resume();
        }
    }

    public void Stop()
    {
        _synthesizer.SpeakAsyncCancelAll();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        try { _synthesizer.SpeakAsyncCancelAll(); } catch { }
        _synthesizer.Dispose();
    }
}
