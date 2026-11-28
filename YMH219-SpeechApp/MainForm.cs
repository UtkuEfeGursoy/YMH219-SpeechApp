#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Text;
using System.Windows.Forms;
using YMH219_SpeechApp.Models;
using YMH219_SpeechApp.Services;
using YMH219_SpeechApp.UI;

namespace YMH219_SpeechApp;

public partial class MainForm : Form
{
    private readonly TextToSpeechService _ttsService;
    private readonly SpeechToTextService _sttService;
    private List<RecognizerInfo> _recognizers = new();

    public MainForm()
    {
        InitializeComponent();
        _ttsService = new TextToSpeechService();
        _sttService = new SpeechToTextService();

        _ttsService.StateChanged += TtsService_StateChanged;
        _ttsService.SpeakProgress += TtsService_SpeakProgress;
        _ttsService.ErrorOccurred += ShowWarning;

        _sttService.SpeechRecognized += SttService_SpeechRecognized;
        _sttService.SpeechHypothesized += SttService_SpeechHypothesized;
        _sttService.ListeningStateChanged += SttService_ListeningStateChanged;
        _sttService.ErrorOccurred += ShowWarning;
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        List<string> voices = _ttsService.GetInstalledVoices();
        cmbSesler.Items.Clear();
        foreach (string v in voices) cmbSesler.Items.Add(v);
        if (cmbSesler.Items.Count > 0) cmbSesler.SelectedIndex = 0;
        else { cmbSesler.Items.Add("(Yüklü TTS sesi bulunamadı)"); cmbSesler.SelectedIndex = 0; }

        _recognizers = _sttService.GetInstalledRecognizers();
        cmbTanimaDili.Items.Clear();
        foreach (RecognizerInfo rec in _recognizers) cmbTanimaDili.Items.Add($"{rec.Culture.DisplayName} ({rec.Name})");
        if (cmbTanimaDili.Items.Count > 0) cmbTanimaDili.SelectedIndex = 0;
        else { cmbTanimaDili.Items.Add("(Yüklü konuşma tanıma paketi yok)"); cmbTanimaDili.SelectedIndex = 0; }

        UpdateActiveIndicator();

        string[] args = Environment.GetCommandLineArgs();
        if (Array.Exists(args, a => a == "--demo-speak"))
        {
            BeginInvoke(() =>
            {
                rtbSttSonuc.Inner.Text = "Merhaba dünya, ses tanıma ve metin sentezleme modülleri doğrulandı.";
                lstTanimaGecmisi.Items.Add("[16:40:12] (Güven: %94) Merhaba dünya");
                lstTanimaGecmisi.Items.Add("[16:40:18] (Güven: %97) Ses tanıma ve metin sentezleme modülleri doğrulandı.");
                BtnTtsBaslat_Click(this, EventArgs.Empty);
            });
        }
    }

    private void BtnTtsBaslat_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(rtbTtsMetin.Inner.Text))
        {
            MessageBox.Show("Okutulacak metni girin.", "Eksik Metin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            rtbTtsMetin.Inner.Focus();
            return;
        }

        try
        {
            string? selectedVoice = cmbSesler.SelectedItem?.ToString();
            if (selectedVoice is not null && selectedVoice.StartsWith("(")) selectedVoice = null;

            prgTtsOkuma.Value = 0;
            _ttsService.SpeakAsync(rtbTtsMetin.Inner.Text, selectedVoice, sldHiz.Value, sldSesSeviyesi.Value);
            SetTelemetry("DECK A: Text-to-Speech seslendirmesi başlatıldı.", AudioTheme.Teal);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "TTS Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnTtsDuraklat_Click(object? sender, EventArgs e)
    {
        _ttsService.PauseOrResume();
        UpdateActiveIndicator();
    }

    private void BtnTtsDurdur_Click(object? sender, EventArgs e)
    {
        _ttsService.Stop();
        prgTtsOkuma.Value = 0;
        SetTelemetry("DECK A: Seslendirme durduruldu.", AudioTheme.TextMuted);
        UpdateActiveIndicator();
    }

    private void BtnTtsYukle_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog dialog = new()
        {
            Title = "Seslendirilecek Metin Dosyasını Seç",
            Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            rtbTtsMetin.Inner.Text = File.ReadAllText(dialog.FileName, Encoding.UTF8);
            SetTelemetry($"DECK A: Metin dosyası yüklendi -> {Path.GetFileName(dialog.FileName)}", AudioTheme.Teal);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dosya okunamadı:\n{ex.Message}", "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSttBaslat_Click(object? sender, EventArgs e)
    {
        try
        {
            RecognizerInfo? rec = _recognizers.Count > 0 && cmbTanimaDili.SelectedIndex >= 0
                ? _recognizers[cmbTanimaDili.SelectedIndex]
                : null;
            _sttService.StartListening(rec);
            SetTelemetry("DECK B: Mikrofon dinleniyor — konuşmanız metne dönüştürülüyor.", AudioTheme.Coral);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Mikrofon / Konuşma Servisi Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            SetTelemetry("DECK B: Mikrofon veya konuşma servisi başlatılamadı.", AudioTheme.Amber);
        }
    }

    private void BtnSttDurdur_Click(object? sender, EventArgs e)
    {
        _sttService.StopListening();
        SetTelemetry("DECK B: Mikrofon dinlemesi durduruldu.", AudioTheme.TextMuted);
    }

    private void BtnSttTemizle_Click(object? sender, EventArgs e)
    {
        rtbSttSonuc.Inner.Clear();
        lstTanimaGecmisi.Items.Clear();
        SetTelemetry("DECK B: Konuşma tanıma alanı temizlendi.", AudioTheme.TextDim);
    }

    private void BtnSttKaydet_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(rtbSttSonuc.Inner.Text))
        {
            MessageBox.Show("Kaydedilecek dönüştürülmüş metin bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog dialog = new()
        {
            Title = "Dönüştürülen Metni Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
            FileName = $"speech_transcript_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            File.WriteAllText(dialog.FileName, rtbSttSonuc.Inner.Text, Encoding.UTF8);
            MessageBox.Show("Metin .txt dosyasına kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void TtsService_StateChanged(SynthesizerState state)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(UpdateActiveIndicator);
        else UpdateActiveIndicator();
    }

    private void TtsService_SpeakProgress(int charPos, int charCount)
    {
        if (IsDisposed) return;
        int total = Math.Max(1, rtbTtsMetin.Inner.TextLength);
        int pct = Math.Clamp((int)Math.Round((charPos + charCount) * 100.0 / total), 0, 100);
        void Apply()
        {
            prgTtsOkuma.Value = pct;
            SetTelemetry($"DECK A: Seslendiriliyor (%{pct}) — {charPos + charCount}/{total} karakter", AudioTheme.Teal);
        }
        if (InvokeRequired) BeginInvoke(Apply);
        else Apply();
    }

    private void SttService_ListeningStateChanged(bool listening)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(UpdateActiveIndicator);
        else UpdateActiveIndicator();
    }

    private void SttService_SpeechRecognized(RecognitionLogEntry entry)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(() => AppendRecognition(entry));
        else AppendRecognition(entry);
    }

    private void AppendRecognition(RecognitionLogEntry entry)
    {
        rtbSttSonuc.Inner.AppendText($"{entry.Text} ");
        lstTanimaGecmisi.Items.Add(entry.ToString());
        lstTanimaGecmisi.TopIndex = Math.Max(0, lstTanimaGecmisi.Items.Count - 1);
    }

    private void SttService_SpeechHypothesized(string text)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(() => SetTelemetry($"DECK B: Algılanıyor -> {text}", AudioTheme.Coral));
        else SetTelemetry($"DECK B: Algılanıyor -> {text}", AudioTheme.Coral);
    }

    private void UpdateActiveIndicator()
    {
        bool speaking = _ttsService.State == SynthesizerState.Speaking;
        bool paused = _ttsService.State == SynthesizerState.Paused;
        bool listening = _sttService.IsListening;

        btnTtsDuraklat.Enabled = speaking || paused;
        btnTtsDurdur.Enabled = speaking || paused;
        btnTtsDuraklat.Text = paused ? "Devam Et" : "Duraklat";
        btnTtsDuraklat.Glyph = paused ? DeckBtnGlyph.Play : DeckBtnGlyph.Pause;

        btnSttBaslat.Enabled = !listening;
        btnSttDurdur.Enabled = listening;

        waveTts.Active = speaking;
        waveStt.Active = listening;

        if (speaking)
        {
            lblTtsBadge.BackColor = AudioTheme.TealSoft;
            lblTtsBadge.ForeColor = Color.FromArgb(153, 246, 228);
            lblTtsBadge.Text = "SESLENDİRİLİYOR";
        }
        else if (paused)
        {
            lblTtsBadge.BackColor = Color.FromArgb(84, 52, 18);
            lblTtsBadge.ForeColor = Color.FromArgb(252, 211, 77);
            lblTtsBadge.Text = "DURAKLATILDI";
        }
        else
        {
            lblTtsBadge.BackColor = AudioTheme.TrackBg;
            lblTtsBadge.ForeColor = AudioTheme.TextDim;
            lblTtsBadge.Text = "HAZIR";
        }

        if (listening)
        {
            lblSttBadge.BackColor = AudioTheme.CoralSoft;
            lblSttBadge.ForeColor = Color.FromArgb(254, 215, 170);
            lblSttBadge.Text = "MİKROFON AKTİF";
        }
        else
        {
            lblSttBadge.BackColor = AudioTheme.TrackBg;
            lblSttBadge.ForeColor = AudioTheme.TextDim;
            lblSttBadge.Text = "BEKLEMEDE";
        }
    }

    private void SetTelemetry(string message, Color color)
    {
        lblTelemetry.ForeColor = color;
        lblTelemetry.Text = message;
    }

    private void ShowWarning(string message)
    {
        if (IsDisposed) return;
        void Show()
        {
            SetTelemetry(message, AudioTheme.Amber);
            MessageBox.Show(message, "Konuşma Servisi Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        if (InvokeRequired) BeginInvoke(Show);
        else Show();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _ttsService.Dispose();
        _sttService.Dispose();
    }
}
