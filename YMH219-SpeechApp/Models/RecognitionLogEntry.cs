using System;

namespace YMH219_SpeechApp.Models;

/// <summary>
/// Konuşma tanıma (Speech-to-Text) sonucunda elde edilen zaman damgalı kaydı temsil eder.
/// </summary>
public class RecognitionLogEntry
{
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string Text { get; set; } = string.Empty;
    public float Confidence { get; set; }

    public RecognitionLogEntry() { }

    public RecognitionLogEntry(string text, float confidence)
    {
        Timestamp = DateTime.Now;
        Text = text;
        Confidence = confidence;
    }

    public override string ToString()
    {
        int pct = (int)Math.Round(Confidence * 100);
        return $"[{Timestamp:HH:mm:ss}] (%{pct}) {Text}";
    }
}
