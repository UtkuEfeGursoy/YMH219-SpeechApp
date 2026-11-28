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
        _ttsService.ErrorOccurred += msg => ShowWarning(msg);

        _sttService.SpeechRecognized += SttService_SpeechRecognized;
        _sttService.SpeechHypothesized += SttService_SpeechHypothesized;
        _sttService.ListeningStateChanged += SttService_ListeningStateChanged;
        _sttService.ErrorOccurred += msg => ShowWarning(msg);
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        splitAna.SplitterDistance = splitAna.ClientSize.Width / 2;

        List<string> voices = _ttsService.GetInstalledVoices();
        cmbSesler.Items.Clear();
        foreach (string v in voices)
        {
            cmbSesler.Items.Add(v);
        }
        if (cmbSesler.Items.Count > 0)
        {
            cmbSesler.SelectedIndex = 0;
        }
        else
        {
            cmbSesler.Items.Add("(Yüklü TTS sesi bulunamadı)");
            cmbSesler.SelectedIndex = 0;
        }

        _recognizers = _sttService.GetInstalledRecognizers();
        cmbTanimaDili.Items.Clear();
        foreach (RecognizerInfo rec in _recognizers)
        {
            cmbTanimaDili.Items.Add($"{rec.Culture.DisplayName} ({rec.Name})");
        }
        if (cmbTanimaDili.Items.Count > 0)
        {
            cmbTanimaDili.SelectedIndex = 0;
        }
        else
        {
            cmbTanimaDili.Items.Add("(Yüklü konuşma tanıma paketi yok)");
            cmbTanimaDili.SelectedIndex = 0;
        }

        UpdateActiveIndicator();
    }

    private void BtnTtsBaslat_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(rtbTtsMetin.Text))
        {
            MessageBox.Show("Okutulacak metni girin.", "Eksik Metin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            rtbTtsMetin.Focus();
            return;
        }

        try
        {
            string? selectedVoice = cmbSesler.SelectedItem?.ToString();
            if (selectedVoice is not null && selectedVoice.StartsWith("(")) selectedVoice = null;

            _ttsService.SpeakAsync(rtbTtsMetin.Text, selectedVoice, trkHiz.Value, trkSesSeviyesi.Value);
            lblDurum.Text = "Text-to-Speech seslendirmesi başlatıldı.";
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
        lblDurum.Text = "Seslendirme durduruldu.";
        UpdateActiveIndicator();
    }

    private void BtnSttBaslat_Click(object? sender, EventArgs e)
    {
        try
        {
            RecognizerInfo? rec = _recognizers.Count > 0 && cmbTanimaDili.SelectedIndex >= 0
                ? _recognizers[cmbTanimaDili.SelectedIndex]
                : null;
            _sttService.StartListening(rec);
            lblDurum.Text = "Mikrofon dinleniyor — konuşmanız metne dönüştürülüyor.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Mikrofon / Konuşma Servisi Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            lblDurum.Text = "Mikrofon veya konuşma servisi başlatılamadı.";
        }
    }

    private void BtnSttDurdur_Click(object? sender, EventArgs e)
    {
        _sttService.StopListening();
        lblDurum.Text = "Mikrofon dinlemesi durduruldu.";
    }

    private void BtnSttTemizle_Click(object? sender, EventArgs e)
    {
        rtbSttSonuc.Clear();
        lstTanimaGecmisi.Items.Clear();
        lblDurum.Text = "Konuşma tanıma alanı temizlendi.";
    }

    private void BtnSttKaydet_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(rtbSttSonuc.Text))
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
            File.WriteAllText(dialog.FileName, rtbSttSonuc.Text, Encoding.UTF8);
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
        if (InvokeRequired) { BeginInvoke(UpdateActiveIndicator); }
        else { UpdateActiveIndicator(); }
    }

    private void SttService_ListeningStateChanged(bool listening)
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(UpdateActiveIndicator); }
        else { UpdateActiveIndicator(); }
    }

    private void SttService_SpeechRecognized(RecognitionLogEntry entry)
    {
        if (IsDisposed) return;
        if (InvokeRequired)
        {
            BeginInvoke(() => AppendRecognition(entry));
        }
        else
        {
            AppendRecognition(entry);
        }
    }

    private void AppendRecognition(RecognitionLogEntry entry)
    {
        rtbSttSonuc.AppendText($"{entry.Text} ");
        lstTanimaGecmisi.Items.Add(entry.ToString());
        lstTanimaGecmisi.TopIndex = Math.Max(0, lstTanimaGecmisi.Items.Count - 1);
    }

    private void SttService_SpeechHypothesized(string text)
    {
        if (IsDisposed) return;
        if (InvokeRequired)
        {
            BeginInvoke(() => lblDurum.Text = $"Algılanıyor: {text}");
        }
        else
        {
            lblDurum.Text = $"Algılanıyor: {text}";
        }
    }

    private void UpdateActiveIndicator()
    {
        bool speaking = _ttsService.State == SynthesizerState.Speaking;
        bool paused = _ttsService.State == SynthesizerState.Paused;
        bool listening = _sttService.IsListening;

        btnTtsDuraklat.Enabled = speaking || paused;
        btnTtsDurdur.Enabled = speaking || paused;
        btnTtsDuraklat.Text = paused ? "Devam Et" : "Duraklat";

        btnSttBaslat.Enabled = !listening;
        btnSttDurdur.Enabled = listening;

        if (listening)
        {
            badgeAktifIslem.BadgeBackColor = AppleTheme.SystemGreenBg;
            badgeAktifIslem.DotColor = AppleTheme.SystemGreenDot;
            badgeAktifIslem.BadgeTextColor = AppleTheme.SystemGreen;
            badgeAktifIslem.Text = "Aktif İşlem: Mikrofon Dinleniyor";
        }
        else if (speaking)
        {
            badgeAktifIslem.BadgeBackColor = AppleTheme.SystemBlueBg;
            badgeAktifIslem.DotColor = AppleTheme.SystemBlue;
            badgeAktifIslem.BadgeTextColor = AppleTheme.SystemBlueHover;
            badgeAktifIslem.Text = "Aktif İşlem: Metin Seslendiriliyor";
        }
        else if (paused)
        {
            badgeAktifIslem.BadgeBackColor = AppleTheme.SystemOrangeBg;
            badgeAktifIslem.DotColor = AppleTheme.SystemOrangeDot;
            badgeAktifIslem.BadgeTextColor = AppleTheme.SystemOrange;
            badgeAktifIslem.Text = "Aktif İşlem: Okuma Duraklatıldı";
        }
        else
        {
            badgeAktifIslem.BadgeBackColor = AppleTheme.NeutralFill;
            badgeAktifIslem.DotColor = AppleTheme.TextSecondary;
            badgeAktifIslem.BadgeTextColor = AppleTheme.TextPrimary;
            badgeAktifIslem.Text = "Aktif İşlem: Boşta";
        }
    }

    private void ShowWarning(string message)
    {
        if (IsDisposed) return;
        if (InvokeRequired)
        {
            BeginInvoke(() =>
            {
                lblDurum.Text = message;
                MessageBox.Show(message, "Konuşma Servisi Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });
        }
        else
        {
            lblDurum.Text = message;
            MessageBox.Show(message, "Konuşma Servisi Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _ttsService.Dispose();
        _sttService.Dispose();
    }
}
