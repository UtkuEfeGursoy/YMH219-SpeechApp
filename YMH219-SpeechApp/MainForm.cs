using System;
using System.Collections.Generic;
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
        _ttsService.ErrorOccurred += msg => ShowWarning(msg);

        _sttService.SpeechRecognized += SttService_SpeechRecognized;
        _sttService.SpeechHypothesized += SttService_SpeechHypothesized;
        _sttService.ListeningStateChanged += SttService_ListeningStateChanged;
        _sttService.ErrorOccurred += msg => ShowWarning(msg);
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        Shown += (_, _) =>
        {
            int w = splitAna.ClientSize.Width;
            if (w > 600) splitAna.SplitterDistance = w / 2;
        };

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

            _ttsService.SpeakAsync(rtbTtsMetin.Inner.Text, selectedVoice, sldHiz.Value, sldSesSeviyesi.Value);
            footerBar.SetStatus("Text-to-Speech seslendirmesi başlatıldı.", null, StudioTheme.RoyalBlue);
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
        footerBar.SetStatus("Seslendirme durduruldu.", "Hazır", StudioTheme.TextMuted);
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
            footerBar.SetStatus($"Metin dosyası yüklendi: {Path.GetFileName(dialog.FileName)}", null, StudioTheme.Emerald);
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
            footerBar.SetStatus("Mikrofon dinleniyor — konuşmanız metne dönüştürülüyor.", "Mikrofon Aktif", StudioTheme.Emerald);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Mikrofon / Konuşma Servisi Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            footerBar.SetStatus("Mikrofon veya konuşma servisi başlatılamadı.", "Uyarı", StudioTheme.Amber);
        }
    }

    private void BtnSttDurdur_Click(object? sender, EventArgs e)
    {
        _sttService.StopListening();
        footerBar.SetStatus("Mikrofon dinlemesi durduruldu.", "Hazır", StudioTheme.TextMuted);
    }

    private void BtnSttTemizle_Click(object? sender, EventArgs e)
    {
        rtbSttSonuc.Inner.Clear();
        lstTanimaGecmisi.Items.Clear();
        footerBar.SetStatus("Konuşma tanıma alanı temizlendi.", null, StudioTheme.RoyalBlue);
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
        if (InvokeRequired) BeginInvoke(() => footerBar.SetStatus($"Seslendiriliyor... (%{pct})", $"{charPos + charCount}/{total} karakter", StudioTheme.RoyalBlue));
        else footerBar.SetStatus($"Seslendiriliyor... (%{pct})", $"{charPos + charCount}/{total} karakter", StudioTheme.RoyalBlue);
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
        if (InvokeRequired) BeginInvoke(() => footerBar.SetStatus($"Algılanıyor: {text}", "Dinleniyor", StudioTheme.Emerald));
        else footerBar.SetStatus($"Algılanıyor: {text}", "Dinleniyor", StudioTheme.Emerald);
    }

    private void UpdateActiveIndicator()
    {
        bool speaking = _ttsService.State == SynthesizerState.Speaking;
        bool paused = _ttsService.State == SynthesizerState.Paused;
        bool listening = _sttService.IsListening;

        btnTtsDuraklat.Enabled = speaking || paused;
        btnTtsDurdur.Enabled = speaking || paused;
        btnTtsDuraklat.Text = paused ? "Devam Et" : "Duraklat";
        btnTtsDuraklat.Glyph = paused ? StudioGlyph.Play : StudioGlyph.Pause;

        btnSttBaslat.Enabled = !listening;
        btnSttDurdur.Enabled = listening;

        waveTts.Active = speaking;
        waveStt.Active = listening;

        if (listening)
        {
            headerBar.SetBadge("Aktif İşlem: Mikrofon Dinleniyor", StudioTheme.EmeraldSoft, StudioTheme.EmeraldHover, StudioTheme.Emerald);
        }
        else if (speaking)
        {
            headerBar.SetBadge("Aktif İşlem: Metin Seslendiriliyor", StudioTheme.RoyalBlueSoft, StudioTheme.RoyalBlueHover, StudioTheme.RoyalBlue);
        }
        else if (paused)
        {
            headerBar.SetBadge("Aktif İşlem: Okuma Duraklatıldı", StudioTheme.AmberSoft, StudioTheme.Amber, StudioTheme.Amber);
        }
        else
        {
            headerBar.SetBadge("Aktif İşlem: Boşta", StudioTheme.NeutralFill, StudioTheme.TextSecondary, StudioTheme.TextMuted);
        }
    }

    private void ShowWarning(string message)
    {
        if (IsDisposed) return;
        if (InvokeRequired)
        {
            BeginInvoke(() =>
            {
                footerBar.SetStatus(message, "Uyarı", StudioTheme.Amber);
                MessageBox.Show(message, "Konuşma Servisi Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });
        }
        else
        {
            footerBar.SetStatus(message, "Uyarı", StudioTheme.Amber);
            MessageBox.Show(message, "Konuşma Servisi Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _ttsService.Dispose();
        _sttService.Dispose();
    }
}
